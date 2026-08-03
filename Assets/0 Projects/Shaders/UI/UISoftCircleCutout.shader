// Soft circular cutout for UI graphics (URP).
//
// Punches a feathered hole in the graphic instead of relying on a stencil Mask,
// so the boundary fades out over _CutoutFeather pixels rather than showing a
// hard edge. Center/radius/feather are in SCREEN PIXELS and are pushed from
// script (see MNV.LoadingPopup), which keeps the circle round regardless of the
// graphic's own aspect ratio.
Shader "UI/SoftCircleCutout"
{
    Properties
    {
        // Must stay the first texture property: CanvasRenderer binds the
        // graphic's texture into this slot at draw time.
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15

        _CutoutCenter ("Cutout Center (screen px)", Vector) = (0,0,0,0)
        _CutoutRadius ("Cutout Radius (screen px)", Float) = 0
        _CutoutFeather ("Cutout Feather (screen px)", Float) = 1

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS  : SV_POSITION;
                half4 color        : COLOR;
                float2 uv          : TEXCOORD0;
                float2 positionCanvas : TEXCOORD1;
                float4 positionNDC : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            // Left outside UnityPerMaterial on purpose: Canvas UI is drawn by the
            // UI system rather than the SRP Batcher, and _ClipRect/_TextureSampleAdd
            // are written per graphic by Unity's masking code.
            float4 _MainTex_ST;
            half4 _Color;
            half4 _TextureSampleAdd;
            float4 _ClipRect;

            float4 _CutoutCenter;
            float _CutoutRadius;
            float _CutoutFeather;

            // UnityUI.cginc is built-in-pipeline only, so the rect clip test is inlined.
            float SoftCircleGet2DClipping(float2 position, float4 clipRect)
            {
                float2 inside = step(clipRect.xy, position) * step(position, clipRect.zw);
                return inside.x * inside.y;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                VertexPositionInputs vertexInput = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = vertexInput.positionCS;
                OUT.positionNDC = vertexInput.positionNDC;

                // Canvas batches UI verts in canvas space, which is the space
                // _ClipRect is expressed in.
                OUT.positionCanvas = IN.positionOS.xy;

                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = (SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) + _TextureSampleAdd) * IN.color;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= SoftCircleGet2DClipping(IN.positionCanvas, _ClipRect);
                #endif

                // 0 inside the hole -> 1 outside, ramped over _CutoutFeather px.
                float2 screenPx = IN.positionNDC.xy / max(IN.positionNDC.w, 1e-5) * _ScreenParams.xy;
                float dist = distance(screenPx, _CutoutCenter.xy);
                color.a *= smoothstep(_CutoutRadius - _CutoutFeather, _CutoutRadius, dist);

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDHLSL
        }
    }
}