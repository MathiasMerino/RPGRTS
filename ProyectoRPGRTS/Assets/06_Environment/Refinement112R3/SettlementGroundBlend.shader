Shader "Aethernia/Settlement Ground Blend"
{
    Properties
    {
        _BaseMap("Earth albedo",2D)="white"{}
        _BaseColor("Tint",Color)=(.53,.57,.55,1)
        [Normal] _BumpMap("Existing earth normal",2D)="bump"{}
        _BumpScale("Normal strength",Float)=.65
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent" }
        Pass
        {
            Name "SettlementGround"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap);SAMPLER(sampler_BumpMap);
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;half4 _BaseColor;half _BumpScale;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION;float3 normalOS:NORMAL;float2 uv:TEXCOORD0;half4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;float3 normalWS:TEXCOORD1;float2 uv:TEXCOORD2;half alpha:TEXCOORD3;half fog:TEXCOORD4; };
            Varyings Vert(Attributes v)
            {
                Varyings o;VertexPositionInputs p=GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS=p.positionCS;o.positionWS=p.positionWS;o.normalWS=TransformObjectToWorldNormal(v.normalOS);
                o.uv=TRANSFORM_TEX(v.uv,_BaseMap);o.alpha=v.color.a;o.fog=ComputeFogFactor(o.positionCS.z);return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                half4 earth=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
                half noise=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv*3.7).g;
                half alpha=saturate(i.alpha+(noise-.5h)*.24h)*.91h;
                clip(alpha-.008h);
                half3 n=normalize(i.normalWS);
                half3 tangent=normalize(half3(n.y,-n.x,0));half3 bitangent=cross(n,tangent);
                half3 normalTS=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),_BumpScale);
                n=normalize(tangent*normalTS.x+bitangent*normalTS.y+n*normalTS.z);
                InputData data=(InputData)0;
                data.positionWS=i.positionWS;data.normalWS=n;data.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.positionWS);
                data.shadowCoord=TransformWorldToShadowCoord(i.positionWS);data.bakedGI=SampleSH(n);data.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.positionCS);data.shadowMask=half4(1,1,1,1);
                SurfaceData surface=(SurfaceData)0;
                surface.albedo=earth.rgb*_BaseColor.rgb;surface.normalTS=normalTS;surface.smoothness=.06h;surface.occlusion=1;surface.alpha=alpha;
                half4 lit=UniversalFragmentPBR(data,surface);lit.rgb=MixFog(lit.rgb,i.fog);lit.a=alpha;return lit;
            }
            ENDHLSL
        }
    }
}
