Shader "UI/RoundedRadialProgress"
{
    Properties
    {
        [PerRenderData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint Color", Color) = (0.3, 0.85, 0.2, 1)
        _Progress ("Progress (0 to 1)", Range(0, 1)) = 0.35
        _Radius ("Ring Radius", Range(0.1, 0.5)) = 0.38
        _Thickness ("Thickness", Range(0.01, 0.2)) = 0.05
        _StartAngle ("Start Angle (Degrees)", Range(0, 360)) = 90
        _SweepAngle ("Sweep Angle (Degrees)", Range(1, 360)) = 240
        
        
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
                float4 vertex: POSITION;
                float4 color: COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float2 uv: TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _ClipRect;

            float _Progress;
            float _Radius;
            float _Thickness;
            float _StartAngle;
            float _SweepAngle;

            #define PI 3.14159265359

            float sdArc(float2 p, float scaA, float scaB, float ra, float rb)
            {
                p.x = abs(p.x);
                float k = (scaB * p.x > scaA * p.y) ? dot(p, float2(scaA, scaB)) : length(p);
                return sqrt(dot(p, p) + ra * ra - 2.0 * ra * k) - rb;
            }

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT)
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
                OUT.uv = v.texcoord;
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 texCol = tex2D(_MainTex, IN.uv);

                float2 p = IN.uv - float2(0.5, 0.5);

                float progress = clamp(_Progress, 0.0001, 1.0);
                float halfAngle = progress * radians(_SweepAngle) * 0.5;

                float midAngleRad = radians(_StartAngle) - halfAngle;
                float cosM = cos(-midAngleRad + PI * 0.5);
                float sinM = sin(-midAngleRad + PI * 0.5);
                float2 rotatedP = float2(
                    p.x * cosM - p.y * sinM,
                    p.x * sinM + p.y * cosM
                );

                float dist = sdArc(rotatedP, sin(halfAngle), cos(halfAngle), _Radius, _Thickness);
                float edgeDelta = fwidth(dist);
                float alpha = smoothstep(edgeDelta, -edgeDelta, dist);

                fixed4 col = IN.color * texCol;
                col.a *= alpha;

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