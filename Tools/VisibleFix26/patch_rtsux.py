from pathlib import Path
r=Path.cwd();assert str(r).lower()==r'C:\Users\Mathy\Desktop\PROYECTO GAME'.lower()
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Demo/DemoRtsOverlay.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('private TMP_Text orderText;','private TMP_Text orderText;\n        private bool battleShown;')
s=s.replace('input=Flow.GetComponent<DemoRtsInput>();','Aethernia21Skin.Apply(panel);input=Flow.GetComponent<DemoRtsInput>();')
s=s.replace('panel.gameObject.SetActive(show);','panel.gameObject.SetActive(show);if(show&&!battleShown)Flow.CameraRig.FocusOn(Flow.Director.Hero.transform.position);battleShown=rts.Active;')
s=s.replace('orderText.alignment=TextAlignmentOptions.TopRight;','orderText.alignment=TextAlignmentOptions.Center;var receipt=orderText.rectTransform;receipt.anchorMin=receipt.anchorMax=receipt.pivot=Vector2.zero;receipt.anchoredPosition=new Vector2(16,146);receipt.sizeDelta=new Vector2(354,24);orderText.fontSize=14;')
s=s.replace('unit.Hero?"HÉROE "+unit.Health+"/"+unit.Maximum:unit.Role+" "+unit.Health','unit.Hero?"HÉROE":unit.Role+" "+unit.Health')
p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Rts/RtsDeployment.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('private static bool TryDeploymentPoint','private string deploymentFailure="No hay una ruta entre las posiciones de despliegue.";\n        public string DeploymentFailure=>deploymentFailure;\n        private bool TryDeploymentPoint')
s=s.replace('if (!NavMesh.SamplePosition(floor.point, out var hit, radius, NavMesh.AllAreas)) return false;','if (!NavMesh.SamplePosition(floor.point, out var hit, radius, NavMesh.AllAreas)) {deploymentFailure="Falta suelo navegable en el despliegue.";return false;}')
s=s.replace('if (blocker.GetComponentInParent<ExplorationUnit>() == null) return false;','if (blocker.GetComponentInParent<ExplorationUnit>() == null) {deploymentFailure="Un obstáculo ocupa el despliegue.";return false;}')
s=s.replace('''            return false;
        }''','''            deploymentFailure="No se encuentra suelo físico para desplegar.";
            return false;
        }''')
p.write_text(s,encoding='utf-8')
p=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime/Rts/RtsBattleController.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('if (Active) return false;\n            // Validate','if (Active) return false;\n            deploymentFailure="No hay una ruta entre las posiciones de despliegue.";\n            // Validate')
s=s.replace('session.Say("Zona de despliegue RTS bloqueada. Se conserva el mundo; prueba en una partida con esa zona libre.");','session.Say(deploymentFailure+" Retira el bloqueo y vuelve a intentarlo.");')
p.write_text(s,encoding='utf-8')
print('RTS: compact receipt, first-entry camera focus, specific preserved-safety messages.')
