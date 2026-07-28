Shader "UIFX/UITK/InnerShadowFilter"
{
	Properties
	{
		_MainTex ("Texture", 2D) = "white" {}
		_OffsetX ("OffsetX", Range(-256.0, 256.0)) = 4
		_OffsetY ("OffsetY", Range(-256.0, 256.0)) = -4
		_Blur ("Blur", Float) = 4
		_Color ("Color", Color) = (0, 0, 0, 1)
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
				float2 pixelOffset : TEXCOORD2;
				float4 color : TEXCOORD3;
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _MainTex_TexelSize;
			float _OffsetX;
			float _OffsetY;
			float _Blur;
			float4 _Color;

			v2f vert (FilterVertexInput v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.rectIndex = GetFilterRectIndex(v);
				o.pixelOffset = _MainTex_TexelSize.xy * float2(_OffsetX, _OffsetY);
				
				o.color = _Color;
				#if _UIE_OUTPUT_LINEAR
				o.color.rgb = LinearToGammaSpace(o.color.rgb);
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

			float Blur2D(float2 uv, float4 rect, float2 offset,float2 texelSize)
			{
				float accum = 0.0;
				float weights = 0.0;
				int m = round(max(0.0, _Blur));
				for (int i = -m; i <= m; i++)
				{
					for (int j = -m; j <= m; j++)
					{
						float2 pos = uv + texelSize * float2(i, j) + offset;

						float w = 1.0;
						// Tent blur weights
						float wx = 1.0-(abs((float)i) / (float)m);
						float wy = 1.0-(abs((float)j) / (float)m);
						w = wx * wy;

						if (pos.x >= rect.x && pos.x <= rect.z && pos.y >= rect.y && pos.y <= rect.w)
						{
							accum += tex2Dlod(_MainTex, float4(pos, 0, 0)).a * w;
						}
						weights += w;
					}
				}

				return accum / weights;
			}

			// Discards the source pixels that do not cover destination pixels.
			float4 AlphaComp_ATop(float4 src, float4 dst)
			{
				float alpha = dst.a;
				float3 color = dst.a * src.rgb + (1.0 - src.a) * dst.rgb;
				return float4(color, alpha);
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
				
				float blurMask = Blur2D(uv, bounds, i.pixelOffset, _MainTex_TexelSize.xy);
				blurMask = 1.0 - blurMask;
				float4 shadowColor = blurMask * i.color;
				color = AlphaComp_ATop(shadowColor, color);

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