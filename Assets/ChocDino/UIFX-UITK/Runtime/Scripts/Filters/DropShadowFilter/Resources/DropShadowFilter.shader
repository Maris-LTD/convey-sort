Shader "UIFX/UITK/DropShadowFilter"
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
				float4 pixelOffset : TEXCOORD2;
				float4 shadowColor : TEXCOORD3;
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
				o.pixelOffset.xy = _MainTex_TexelSize.xy * float2(_OffsetX, _OffsetY);
				o.pixelOffset.zw = _MainTex_TexelSize.xy * _Blur;

				o.shadowColor = _Color;
				#if _UIE_OUTPUT_LINEAR
				o.shadowColor.rgb = LinearToGammaSpace(o.shadowColor.rgb);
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

			float Blur2D(float2 uv, float2 texelSize)
			{
				float accum = 0.0;
				float weights = 0.0;
				int m = round(_Blur);
				for (int i = -m; i <= m; i++)
				{
					for (int j = -m; j <= m; j++)
					{
						accum += tex2Dlod(_MainTex, float4(uv + texelSize * float2(i, j), 0, 0)).a;
					}
				}

				weights = (m*2+1) * (m*2+1);

				return accum / weights;
			}

			float4 AlphaComp_Over(float4 src, float4 dst)
			{
				float alpha = src.a + (1.0 - src.a) * dst.a;
				float3 color = src.rgb + (1.0 - src.a) * dst.rgb;
				return float4(color, alpha);
			}

			fixed4 frag (v2f i) : SV_Target
			{
				float4 uvRect = GetFilterUVRect(i.rectIndex);
				float2 uv = NormalizeUVs(i.uv, uvRect);

				float2 blurOffset = i.pixelOffset.zw;
				float2 shadowUV = uv - i.pixelOffset.xy;
				float shadowMask = step(uvRect.x, shadowUV.x - blurOffset.x) * step(shadowUV.x, uvRect.x + uvRect.z - blurOffset.x) *
								   step(uvRect.y, shadowUV.y - blurOffset.y) * step(shadowUV.y, uvRect.y + uvRect.w - blurOffset.y);

				uv = MapToUVRect(uv, uvRect);

				float4 color = tex2D(_MainTex, uv);
				float blur = Blur2D(uv - i.pixelOffset.xy, _MainTex_TexelSize.xy);
				float4 blurColor = blur * i.shadowColor * shadowMask;
				color = AlphaComp_Over(color, blurColor);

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