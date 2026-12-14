using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
namespace Aethernia.Tests.Editor
{
    public sealed class VisualWorld06DiagnosticsTests
    {
        [UnityTest]public IEnumerator NativeFoliageVisibility()
        {
            EditorSceneManager.OpenScene("Assets/01_Scenes/02_SUPPORT/Aethernia_Visual_Comparison_06.unity");
            yield return new EnterPlayMode();yield return null;yield return null;
            var f=Object.FindAnyObjectByType<DemoFlow>();f.SlotPath="Logs/VisualWorld06/foliage-qa.json";f.Director.SavePathOverride=f.SlotPath;
            Assert.IsTrue(f.StartNew("Vegetación QA","warrior","human"));f.CompleteIntro();
            foreach(var m in Chapter01Log.For(f.Session.State))
            {foreach(var o in m.Objectives)f.Session.State.Facts.Add(o.Key);f.Session.State.Facts.Add(m.Completion);}
            Assert.IsTrue(Object.FindAnyObjectByType<DungeonExpedition>().Travel(true));
            f.CameraRig.FollowTarget=null;f.CameraRig.SetRegion(new Vector3(80,0,0));f.CameraRig.FocusOn(new Vector3(70,0,-5.5f));f.CameraRig.SetZoom(2.5f);
            yield return UxExperienceRoute.Wait(.5f);
            var root=GameObject.Find("VWE06 · sotobosque del Umbral");Assert.IsNotNull(root);
            File.WriteAllLines("Logs/VisualWorld06/foliage-visibility.txt",root.GetComponentsInChildren<Renderer>(true)
                .Select(r=>$"{r.name}|enabled={r.enabled}|forceOff={r.forceRenderingOff}|active={r.gameObject.activeInHierarchy}|visible={r.isVisible}|bounds={r.bounds}|layer={r.gameObject.layer}|mask={Camera.main.cullingMask}|mat={r.sharedMaterial?.name}"));
            yield return DemoCapture.Save("Logs/VisualWorld06/foliage-normal.png",1920,1080);
            foreach(var group in root.GetComponentsInChildren<LODGroup>())group.ForceLOD(0);
            yield return UxExperienceRoute.Wait(.3f);
            yield return DemoCapture.Save("Logs/VisualWorld06/foliage-force-lod0.png",1920,1080);
            yield return new ExitPlayMode();
        }
    }
}
