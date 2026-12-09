Shader"Custom/PureWhiteTilemap2D_URP"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite Texture", 2D) = "white" {}
        _WhiteColor ("Pure White Color", Color) = (1, 1, 1, 1)
        [MaterialToggle] _ForceWhite ("Force Pure White", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

Cull Off

Blend SrcAlpha
OneMinusSrcAlpha
        ZWriteOff

        Pass
        {
Name"Unlit"
            Tags
{"LightMode" = "Universal2D"
}

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core"

struct Attributes
{
    float3 positionOS : POSITION;
    float4 color : COLOR;
    float2 uv : TEXCOORD0;
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    half4 color : COLOR;
    float2 uv : TEXCOORD0;
};

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
float4 _MainTex_ST;
half4 _WhiteColor;
half _ForceWhite;
CBUFFER_END

            Varyingsvert(
Attributes IN)
            {
Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.
color;
                return
OUT;
            }

half4 frag(Varyings IN) : SV_Target
{
    half4 texColor = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
    half3 normalRgb = texColor.rgb * IN.color.rgb;
    half3 finalRgb = lerp(normalRgb, _WhiteColor.rgb, saturate(_ForceWhite));
    return half4(finalRgb, texColor.a * IN.color.a);
}
            ENDHLSL
        }
    }
}