Shader "UI/DiamondStarPattern"
{
    Properties
    {
        [PerRenderData] _MainTex ("Mask Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [NoScaleOffset] _PatternTex ("Pattern Texture", 2D) = "white" {}
        _StarSize ("Star Size (canvas units)", Float) = 52
        _Spacing ("Diamond Width (X) / Height (Y)", Vector) = (120, 120, 0, 0)
        _Offset ("Offset (canvas units)", Vector) = (0, 0, 0, 0)
        _ScrollSpeed ("Scroll Speed (canvas units/s)", Vector) = (0, 0, 0, 0)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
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
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float2 patternCoord : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                float2 patternPos : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            sampler2D _PatternTex;
            fixed4 _Color;
            float4 _ClipRect;
            float _StarSize;
            float4 _Spacing;
            float4 _Offset;
            float4 _ScrollSpeed;

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.uv = v.texcoord;
                OUT.color = v.color * _Color;
                OUT.patternPos = v.patternCoord - _Offset.xy - _ScrollSpeed.xy * _Time.y;
                return OUT;
            }

            fixed4 SampleStar(float2 pos, float2 cellSize, float2 gridShift)
            {
                float2 shifted = pos - gridShift;
                float2 center = floor(shifted / cellSize + 0.5) * cellSize;
                float2 starUV = (shifted - center) / _StarSize + 0.5;
                float2 inside = step(0.0, starUV) * step(starUV, 1.0);
                return tex2D(_PatternTex, saturate(starUV)) * (inside.x * inside.y);
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 cellSize = max(_Spacing.xy, 0.001);

                fixed4 starA = SampleStar(IN.patternPos, cellSize, float2(0.0, 0.0));
                fixed4 starB = SampleStar(IN.patternPos, cellSize, cellSize * 0.5);

                fixed4 star;
                star.a = starA.a + starB.a * (1.0 - starA.a);
                star.rgb = (starA.rgb * starA.a + starB.rgb * starB.a * (1.0 - starA.a)) / max(star.a, 0.0001);

                fixed4 col = star * IN.color;
                col.a *= tex2D(_MainTex, IN.uv).a;

                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif

                return col;
            }
            ENDCG
        }
    }
}
