Shader "UIFX/UITK/InnerGlowFilter"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_Blur ("Blur", Float) = 16
		_Power ("Power", Float) = 1
		_Color ("Color", Color) = (1, 1, 1, 1)
	}

	SubShader
	{
		Tags { "RenderType"="Opaque" }
		Blend One OneMinusSrcAlpha
		ZWrite Off
		ZTest Always
		Cull Off

		Pass
		{
			CGPROGRAM

			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile _ _UIE_OUTPUT_LINEAR
			
			#include "UnityCG.cginc"

#if UNITY_VERSION >= 60030000
			#include "UnityUIEFilter.cginc"

			struct v2f
			{
				float4 vertex : SV_POSITION;
				float2 uv : TEXCOORD0;
				uint rectIndex : TEXCOORD1;
				float4 glowColor : TEXCOORD2;
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _MainTex_TexelSize;
			float _Blur;
			float _Power;
			float4 _Color;

			v2f vert (FilterVertexInput v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.rectIndex = GetFilterRectIndex(v);

				o.glowColor = _Color;
#if _UIE_OUTPUT_LINEAR
				o.glowColor.rgb = LinearToGammaSpace(o.glowColor.rgb);
#endif
				return o;
			}

			float2 NormalizeUVs(float2 uv, float4 uvRect)
			{
				// Normalize UV coordinates based on the atlas rect
				return float2(
					(uv.x - uvRect.x) / uvRect.z,
					(uv.y - uvRect.y) / uvRect.w
				);
			}

			float2 MapToUVRect(float2 uv, float4 uvRect)
			{
				// Map UV coordinates to the atlas rect
				return float2(
					uv.x * uvRect.z + uvRect.x,
					uv.y * uvRect.w + uvRect.y
				);
			}

			float Blur2D(float2 uv, float4 rect,float2 texelSize)
			{
				float accum = 0.0;
				float weights = 0.0;
				int m = round(max(0.0, _Blur));
				for (int i = -m; i <= m; i++)
				{
					for (int j = -m; j <= m; j++)
					{
						float2 pos = uv + texelSize * float2(i, j);

						// Box filter weights
						if (pos.x >= rect.x && pos.x <= rect.z && pos.y >= rect.y && pos.y <= rect.w) 
						{
							accum += tex2Dlod(_MainTex, float4(pos, 0, 0)).a;
						}
					}
				}

				weights = (m*2+1) * (m*2+1);

				return accum / weights;
			}

			fixed4 frag (v2f i) : SV_Target
			{
				float4 uvRect = GetFilterUVRect(i.rectIndex);
				float2 uv = NormalizeUVs(i.uv, uvRect);

				uv = MapToUVRect(uv, uvRect);

				float4 bounds = uvRect;
				bounds.z = uvRect.x + uvRect.z;
				bounds.w = uvRect.y + uvRect.w;

				float4 color = tex2D(_MainTex, uv);
				
				float blurMask = Blur2D(uv, bounds, _MainTex_TexelSize.xy);
				blurMask = 1.0-pow(blurMask, max(0.0, _Power));
				float4 glowColor = blurMask * i.glowColor;

				// Additive
				color.rgb = color.rgb + glowColor.rgb * color.a;

				#if _UIE_OUTPUT_LINEAR
				color.rgb = GammaToLinearSpace(color.rgb);
				#endif

				return color;
			}

		#else

			void vert()
			{
			}

			fixed4 frag() : SV_Target
			{
				return 1;
			}
			
		#endif
			ENDCG
		}
	}

	Fallback "Unlit/Color"
}