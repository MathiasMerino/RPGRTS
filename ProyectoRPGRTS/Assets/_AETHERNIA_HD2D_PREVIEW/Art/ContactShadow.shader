Shader "Aethernia/HD2D/Contact Shadow"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input { float3 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varying { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varying Vert(Input v) { Varying o; o.positionCS = TransformObjectToHClip(v.positionOS); o.uv=v.uv; return o; }
            half4 Frag(Varying i) : SV_Target
            {
                half alpha = 1 - smoothstep(.08, .49, length(i.uv-.5));
                return half4(.016h,.010h,.006h,alpha * .55h);
            }
            ENDHLSL
        }
    }
}
