Shader "UI/GradientCirclePattern"
{
    Properties
    {
        [PerRenderData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _ColorTop ("Gradient Top", Color) = (0.1137, 0.4353, 0.9098, 1)
        _ColorMid ("Gradient Mid", Color) = (0.0863, 0.3314, 0.7000, 1)
        _ColorBottom ("Gradient Bottom", Color) = (0.0588, 0.2275, 0.4902, 1)
        _MidOffset ("Mid Offset", Range(0.01, 0.99)) = 0.5
        _GradStart ("Gradient Start (Top-Down UV)", Vector) = (0.5, 1, 0, 0)
        _GradEnd ("Gradient End (Top-Down UV)", Vector) = (0.5, 0, 0, 0)

        _PatternColor ("Pattern Color", Color) = (1, 1, 1, 0.075)
        _PatternSpacing ("Pattern Cell Spacing (px)", Float) = 124.45
        _PatternAngleDeg ("Pattern Angle (deg)", Float) = -5.0
        _ScrollSpeed ("Pattern Scroll Speed (px/s)", Float) = 18.0
        _DotSizeTop ("Dot Diameter Top (px)", Float) = 10.0
        _DotSizeBottom ("Dot Diameter Bottom (px)", Float) = 66.0
        _DotSizePower ("Dot Size Curve Power", Float) = 1.15
        _RefHeight ("Reference Height (px)", Float) = 2340.0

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
                float4 positionCS     : SV_POSITION;
                half4 color           : COLOR;
                float2 uv             : TEXCOORD0;
                float2 positionCanvas : TEXCOORD1;
                float4 positionNDC    : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 _MainTex_ST;
            half4 _Color;
            half4 _TextureSampleAdd;
            float4 _ClipRect;

            half4 _ColorTop;
            half4 _ColorMid;
            half4 _ColorBottom;
            float _MidOffset;
            float4 _GradStart;
            float4 _GradEnd;

            half4 _PatternColor;
            float _PatternSpacing;
            float _PatternAngleDeg;
            float _ScrollSpeed;
            float _DotSizeTop;
            float _DotSizeBottom;
            float _DotSizePower;
            float _RefHeight;

            float4 _CutoutCenter;
            float _CutoutRadius;
            float _CutoutFeather;

            float Get2DClipping(float2 position, float4 clipRect)
            {
                float2 inside = step(clipRect.xy, position) * step(position, clipRect.zw);
                return inside.x * inside.y;
            }

            float2 Rotate2D(float2 p, float rad)
            {
                float s = sin(rad);
                float c = cos(rad);
                return float2(p.x * c - p.y * s, p.x * s + p.y * c);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                VertexPositionInputs vertexInput = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = vertexInput.positionCS;
                OUT.positionNDC = vertexInput.positionNDC;
                OUT.positionCanvas = IN.positionOS.xy;
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) + _TextureSampleAdd;

                float2 screenUV = IN.positionNDC.xy / max(IN.positionNDC.w, 1e-5);
                float2 uvTopDown = float2(screenUV.x, 1.0 - screenUV.y);

                float2 gradDir = _GradEnd.xy - _GradStart.xy;
                float gradLenSq = max(dot(gradDir, gradDir), 1e-5);
                float gradT = saturate(dot(uvTopDown - _GradStart.xy, gradDir) / gradLenSq);

                half4 gradCol = gradT < _MidOffset
                    ? lerp(_ColorBottom, _ColorMid, gradT / max(_MidOffset, 1e-4))
                    : lerp(_ColorMid, _ColorTop, (gradT - _MidOffset) / max(1.0 - _MidOffset, 1e-4));

                float aspect = _ScreenParams.x / max(_ScreenParams.y, 1.0);
                float refHeight = max(_RefHeight, 1.0);
                float2 refPos = float2((uvTopDown.x - 0.5) * aspect * refHeight + 540.0, uvTopDown.y * refHeight);

                float angleRad = radians(_PatternAngleDeg);
                float spacing = max(_PatternSpacing, 4.0);
                float2 scrollOffset = float2(0.0, -_ScrollSpeed * _Time.y);
                float2 rotPos = (Rotate2D(refPos, -angleRad) - scrollOffset) / spacing;

                float2 cellA = round(rotPos);
                float2 cellB = round(rotPos - 0.5) + 0.5;
                float distA = length(rotPos - cellA);
                float distB = length(rotPos - cellB);
                float2 nearestCell = distA < distB ? cellA : cellB;

                float2 dotCenterRef = Rotate2D(nearestCell * spacing + scrollOffset, angleRad);
                float tY = saturate(dotCenterRef.y / refHeight);
                float dotDiam = lerp(_DotSizeTop, _DotSizeBottom, pow(tY, max(_DotSizePower, 0.01)));
                float dotRadius = dotDiam * 0.5;

                float distPx = length(refPos - dotCenterRef);
                float aa = max(1.5, refHeight / max(_ScreenParams.y, 1.0));
                float circleMask = 1.0 - smoothstep(dotRadius - aa, dotRadius + aa, distPx);

                half4 color = tex * gradCol;
                color.rgb = lerp(color.rgb, _PatternColor.rgb, _PatternColor.a * circleMask);
                color *= IN.color;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= Get2DClipping(IN.positionCanvas, _ClipRect);
                #endif

                float2 screenPx = screenUV * _ScreenParams.xy;
                float cutoutDist = distance(screenPx, _CutoutCenter.xy);
                color.a *= smoothstep(_CutoutRadius - _CutoutFeather, _CutoutRadius, cutoutDist);

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDHLSL
        }
    }
}
