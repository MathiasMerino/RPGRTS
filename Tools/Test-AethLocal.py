"""Small local-tool smoke suite. Does not launch Unity or touch Assets."""
import argparse
import contextlib
import importlib.util
import io
import json
from pathlib import Path
import re
import tempfile
import unittest
from unittest.mock import patch

spec=importlib.util.spec_from_file_location("aeth_local",Path(__file__).with_name("aeth-local.py"))
a=importlib.util.module_from_spec(spec)
spec.loader.exec_module(a)

class LocalToolsSmoke(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        folder=a.ROOT/"ProyectoRPGRTS/Logs/LocalTools"
        folder.mkdir(parents=True,exist_ok=True)
        cls.temporary=tempfile.TemporaryDirectory(prefix="smoke-",dir=folder)
        cls.folder=Path(cls.temporary.name)
        assert cls.folder.resolve().is_relative_to(folder.resolve())
    @classmethod
    def tearDownClass(cls):
        cls.temporary.cleanup()
    def test_project_boundary(self):
        with self.assertRaises(ValueError):a.local(a.ROOT.parent/"outside.txt")
        with self.assertRaises(ValueError):a.local(a.ROOT/".git/config")
        with self.assertRaises(ValueError):a.local("AGENTS.md",assets=True)
    def test_backup_includes_meta(self):
        source=self.folder/"fixture.txt"
        source.write_text("original",encoding="utf-8")
        Path(str(source)+".meta").write_text("guid: "+"a"*32,encoding="utf-8")
        result=a.backup([str(source)],"smoke")
        self.assertEqual(result["files"],2)
        target=a.ROOT/result["backup"]
        self.assertFalse(target.is_relative_to(a.ASSETS))
        for row in json.loads((target/"manifest.json").read_text()):
            self.assertEqual(a.digest(target/row["path"]),row["sha256"])
    def test_log_summary_limits_and_redacts(self):
        log=self.folder/"fixture.log"
        log.write_text("noise\n"+"\n".join("error CS1000: case "+str(n) for n in range(20))+"\nException api_key=secret-sentinel",encoding="utf-8")
        result=a.errors(log,3)
        self.assertEqual(len(result["errors"]),3)
        self.assertNotIn("secret-sentinel",json.dumps(result))
    def xml(self,name,total,passed,failed,result):
        p=self.folder/(name+".xml")
        p.write_text(f'<test-run total="{total}" passed="{passed}" failed="{failed}" result="{result}"/>')
        return p
    def test_saved_results_pass(self):
        result=a.tests(self.xml("pass",1,1,0,"Passed"))
        self.assertEqual(result["passed"],1)
    def test_saved_results_fail_exit(self):
        p=self.xml("fail",1,0,1,"Failed")
        with patch("sys.argv",["aeth-local.py","tests",str(p)]),contextlib.redirect_stdout(io.StringIO()):
            self.assertEqual(a.main(),1)
    def test_zero_tests_rejected(self):
        with self.assertRaises(ValueError):a.tests(self.xml("zero",0,0,0,"Passed"))
    def test_state_line_limit_preserves_file(self):
        before=a.digest(a.STATE)
        with self.assertRaises(ValueError):a.update_state("pruebas","\n".join(["line"]*61))
        self.assertEqual(a.digest(a.STATE),before)
    def test_busy_editor_never_launches(self):
        args=argparse.Namespace(mode="compile",filter="",dry_run=False,graphics=False,minutes=1)
        with patch.object(a,"busy",return_value=["simulated-editor"]),patch.object(a.subprocess,"Popen") as launch:
            with self.assertRaises(RuntimeError):a.unity(args)
            launch.assert_not_called()
    def test_explicit_test_filter_required(self):
        args=argparse.Namespace(mode="test",filter="",dry_run=True,graphics=False,minutes=1)
        with self.assertRaises(ValueError):a.unity(args)
    def test_skill_frontmatter_without_optional_yaml(self):
        for name in ("unity-validator","character-pipeline","audio-pipeline"):
            text=(a.ROOT/".agents/skills"/name/"SKILL.md").read_text(encoding="utf-8")
            match=re.match(r"^---\nname: ([a-z-]+)\ndescription: ([^\n]+)\n---\n",text)
            self.assertIsNotNone(match)
            self.assertEqual(match[1],name)
            self.assertLessEqual(len(text.splitlines()),16)
            self.assertNotIn("?",text)

if __name__=="__main__":unittest.main(verbosity=1)
