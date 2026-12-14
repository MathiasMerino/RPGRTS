from pathlib import Path
root=Path(r'C:\Users\Mathy\Desktop\PROYECTO GAME');assert Path.cwd()==root
runtime=root/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
p=runtime/'Presentation/ProductionPresentation.cs';s=p.read_text(encoding='utf-8')
s=s.replace('resources.Flow=flow;Refresh();','resources.Flow=flow;var journal=gameObject.GetComponent<ProductionJournalView>()??gameObject.AddComponent<ProductionJournalView>();journal.Flow=flow;Refresh();')
a=s.index('            float height=neck!=null?');b=s.index('            accessory=Instantiate',a)
s=s[:a]+'''            var centre=neck!=null?neck.position-model.transform.up*(.22f*size):bone.position;
            float forward=MeasureChestFront(model,centre,size);
            charmAnchor.position=centre+model.transform.forward*forward;
            charmAnchor.rotation=model.transform.rotation;
'''+s[b:]
s=s.replace('new Vector3(-.045f,.105f,-.022f),new Vector3(0,.043f,0),new Vector3(.045f,.105f,-.022f)','new Vector3(-.055f,.17f,-.035f),new Vector3(0,.050f,.01f),new Vector3(.055f,.17f,-.035f)')
insert='''        private static float MeasureChestFront(CharacterVisualModel model,Vector3 centre,float size)
        {
            float distance=.12f*size;
            var baked=new Mesh();
            try
            {
                foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    if(!skin.enabled||!skin.gameObject.activeInHierarchy)continue;
                    skin.BakeMesh(baked);
                    foreach(var v in baked.vertices)
                    {
                        var delta=skin.transform.TransformPoint(v)-centre;
                        if(Mathf.Abs(Vector3.Dot(delta,model.transform.right))>.075f*size||Mathf.Abs(Vector3.Dot(delta,model.transform.up))>.045f*size)continue;
                        distance=Mathf.Max(distance,Vector3.Dot(delta,model.transform.forward)+.018f*size);
                    }
                    baked.Clear();
                }
            }
            finally{Destroy(baked);}
            return Mathf.Clamp(distance,.12f*size,.35f*size);
        }
'''
s=s.replace('        private void CreateLoot()',insert+'        private void CreateLoot()')
p.write_text(s,encoding='utf-8')
# Keep line endings and accents uniform in the known mixed-encoding file.
p=runtime/'UI/CoreTacticalHud.cs';s=p.read_bytes().decode('utf-8').replace('\r\r\n','\n').replace('\r\n','\n').replace('\r','\n')
old='var art=hostile||classId==null?null:(title==flow.Session.State.Name?ProductionUiSkin.Head(flow.Session.State.RaceId,classId):null)??flow.Front.Presentation?.Find(classId)?.Portrait;'
new='''var companion=flow.Session.State.Companions.FirstOrDefault(c=>c.Id==id);
                var party=flow.GetComponent<PartyWorld>();
                var portraitClass=companion!=null?party?.Roles.Find(companion.Role)?.VisualClass:classId;
                var portraitRace=companion!=null?companion.RaceId:flow.Session.State.RaceId;
                var art=hostile||portraitClass==null?null:ProductionUiSkin.Head(portraitRace,portraitClass)??flow.Front.Presentation?.Find(portraitClass)?.Portrait;'''
assert old in s;s=s.replace(old,new);p.write_bytes(s.encode('utf-8'))
print('Accessory surface fit, companion portraits and journal adapter prepared')
