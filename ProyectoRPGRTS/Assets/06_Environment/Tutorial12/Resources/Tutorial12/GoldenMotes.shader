Shader "Aethernia/Golden Motes"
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
