Shader "Custom/Particles/AdditiveDither"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [MainColor] _Color("Tint", Color) = (1,1,1,1)

        _Intensity("Intensity", Range(0,8)) = 1

        _DitherStrength("Dither Strength", Range(0,4)) = 1

        _DitherThreshold("Apply Below Alpha", Range(0,1)) = 0.25
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "RenderPipeline"="UniversalPipeline"
            "IgnoreProjector"="True"
        }

        Blend SrcAlpha One
        ZWrite Off
        Cull Off
        Lighting Off

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float4 screenPos : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)

            float4 _BaseMap_ST;
            float4 _Color;

            float _Intensity;
            float _DitherStrength;
            float _DitherThreshold;

            CBUFFER_END

            //------------------------------------
            // hash noise
            //------------------------------------

            float Hash(float2 p)
            {
                p = frac(p * float2(443.8975,397.2973));
                p += dot(p,p+19.19);
                return frac(p.x*p.y);
            }

            //------------------------------------

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);

                OUT.positionCS = pos.positionCS;
                OUT.screenPos = ComputeScreenPos(pos.positionCS);

                OUT.uv = TRANSFORM_TEX(IN.uv,_BaseMap);
                OUT.color = IN.color;

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,IN.uv);

                half4 col = tex * IN.color * _Color;

                col.rgb *= _Intensity;

                //----------------------------------
                // Screen-space noise
                //----------------------------------

                float2 pixel =
                    (IN.screenPos.xy / IN.screenPos.w)
                    * _ScreenParams.xy;

                float noise = Hash(floor(pixel));

                //----------------------------------
                // only edge
                //----------------------------------

                float edge =
                    saturate(
                        (_DitherThreshold-col.a)
                        / _DitherThreshold);

                //----------------------------------
                // ±1 LSB
                //----------------------------------

                float dither =
                    (noise-0.5)
                    /255.0;

                col.rgb +=
                    dither
                    *edge
                    *_DitherStrength;

                return col;
            }

            ENDHLSL
        }
    }
}