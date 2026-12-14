exec((__import__("pathlib").Path("Tools/Refinement11/patch_camp_grid.py").read_text()).split('patch(Path("World/')[0])
patch(Path("Kingdom/KingdomPanel.Contextual.cs"),'if(b.Id=="barracks")ContextAction','if(b.Id=="house"&&flow.Front.Refinement11)ContextAction(0,"rest-base","Descansar\\n2 alimentos",()=>{Close();flow.GetComponent<CampRestSystem>()?.OpenBase();},"Recuperación completa del grupo superviviente.");\n            if(b.Id=="barracks")ContextAction')
patch(Path("Kingdom/KingdomManagementWorld.cs"),'toast.SetActive(false);\n        }','''toast.SetActive(false);
            if(flow.Front.Refinement11)
            {
                r.sizeDelta=new Vector2(540,144);r.anchoredPosition=new Vector2(0,-138);
                caption.rectTransform.anchoredPosition=new Vector2(110,-14);caption.rectTransform.sizeDelta=new Vector2(412,68);caption.fontSizeMax=21;
                var icon=ProductionUiSkin.Icon(r,"Class milestone",ProductionUiSkin.Head(flow.Session.State.RaceId,flow.Session.State.ClassId),16,16,78);
                ui.Button(r,"View learned skills","Ver habilidades",110,94,412,36,()=>{until=0;flow.ExistingHud.SelectPage(ExplorationPage.Character);});
                alpha.blocksRaycasts=true;alpha.interactable=true;
            }
        }''')
patch(Path("Presentation/RuntimeClassPreview.cs"),'private float yaw,shownYaw,zoom=1.08f;','private Material stageMaterial;\n        private float yaw,shownYaw,zoom=1.08f;')
patch(Path("Presentation/RuntimeClassPreview.cs"),'ShowClass(id);EnsureTarget();','''if(interactive){
                stageMaterial=new Material(Shader.Find("Universal Render Pipeline/Unlit"));stageMaterial.SetColor("_BaseColor",new Color(.15f,.18f,.17f));stageMaterial.SetInt("_Cull",0);
                var backdrop=GameObject.CreatePrimitive(PrimitiveType.Quad);backdrop.name="Studio stone backdrop";backdrop.transform.SetParent(studio.transform,false);backdrop.transform.localPosition=new Vector3(0,2,-1.2f);backdrop.transform.localScale=new Vector3(10,8,1);Destroy(backdrop.GetComponent<Collider>());backdrop.GetComponent<Renderer>().sharedMaterial=stageMaterial;backdrop.layer=31;
            }
            ShowClass(id);EnsureTarget();''')
patch(Path("Presentation/RuntimeClassPreview.cs"),'private void OnDestroy(){Release();','private void OnDestroy(){if(stageMaterial!=null)Destroy(stageMaterial);Release();')
print("Base rest, milestone and studio patched")
