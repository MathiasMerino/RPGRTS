from pathlib import Path
import subprocess
r=Path.cwd();b=r/'ProyectoRPGRTS/Assets/03_Scripts/Runtime'
paths=[b/'Tutorial12/TutorialLessons.cs',b/'Demo/GuidedIntroduction.cs',b/'Diagnostics/Tutorial12NativeChecks.cs',r/'ProyectoRPGRTS/Assets/06_Environment/Tutorial12/Resources/Tutorial12/GoldenMotes.shader',r/'Tools/Tutorial12/EditorQA.cs']
subprocess.run(['python','Tools/aeth-local.py','backup',*[str(p.relative_to(r)) for p in paths]],check=True)
p=paths[0];s=p.read_text(encoding='utf-8-sig').replace('LessonContext.Explore,f=>Has(f,"ch01:square")),','LessonContext.Explore),');s=s.replace('Selecciona tu arma y pulsa Equipar. Las bonificaciones se consultan en la ficha del personaje.','Selecciona la ranura del arma y pulsa Retirar; elige esa pieza en la bolsa y pulsa Equipar. Conservas el objeto y puedes comparar sus bonificaciones.');p.write_text(s,encoding='utf-8')
p=paths[1];s=p.read_text(encoding='utf-8-sig').replace('var candidates=TutorialLessons.All.Where','bool inventoryContext=flow.ExistingHud.CompactView.Inventory?.gameObject.activeInHierarchy==true;\n            var candidates=TutorialLessons.All.Where').replace('TutorialLessons.Available(flow,l)));','TutorialLessons.Available(flow,l))).Where(l=>!inventoryContext||reviewId!=null||(l.Id is "inventory" or "equipment" or "ration"));');p.write_text(s,encoding='utf-8')
p=paths[4];s=p.read_text(encoding='utf-8-sig').replace('f.Session.EquipItem("training-sword");await Task.Delay(200);','C(guide.CurrentLesson?.Id!="camera","inventory guide does not request blocked camera input");C(f.Session.UnequipItem(ItemKind.Weapon)&&f.Session.EquipItem("training-sword"),"native remove and re-equip starting weapon");await Task.Delay(200);C(TutorialLessons.Done(f.Session.State,"equipment"),"actual equipment action recorded");');p.write_text(s,encoding='utf-8')
# Same vertex/color/alpha logic; proper ShaderLab/preprocessor boundaries remove malformed debug line directives.
paths[3].write_text('''Shader "Aethernia/Golden Motes"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            V Vert(A v)
            {
                V o;
                o.p=TransformObjectToHClip(v.p.xyz);
                o.c=v.c;
                o.uv=v.uv;
                return o;
            }
            half4 Frag(V v) : SV_Target
            {
                half r=length(v.uv-.5h)*2;
                half a=saturate(1-r);
                a*=a;
                clip(a-.015h);
                return half4(v.c.rgb*1.6h,v.c.a*a);
            }
            ENDHLSL
        }
    }
}
''',encoding='utf-8')
print('Final scoped inventory context and shader correction applied')
