// Toony Colors Pro+Mobile 2
// (c) 2014-2025 Jean Moreno
Shader "VCGame/TCP2 Tint RBG Outline"
{
	Properties
	{
		[TCP2HeaderHelp(Base)]
		_BaseColor1 ("Color", Color) = (1,1,1,1)
		[TCP2ColorNoAlpha] [HDR] _HColor ("Highlight Color", Color) = (0.75,0.75,0.75,1)
		[TCP2ColorNoAlpha] _SColor1 ("Shadow Color", Color) = (0.2,0.2,0.2,1)
		[MainTexture] _BaseMap1 ("Albedo", 2D) = "white" {}
		[TCP2Separator]
		[TCP2Header(Ramp Shading)]
		
		_RampThreshold1 ("Threshold", Range(0.01,1)) = 0.5
		_RampSmoothing1 ("Smoothing", Range(0.001,1)) = 0.5
		[TCP2Separator]
		
		[TCP2HeaderHelp(Specular)]
		[TCP2ColorNoAlpha] [HDR] _SpecularColor ("Specular Color", Color) = (0.5,0.5,0.5,1)
		_SpecularRoughnessPBR1 ("Roughness", Range(0,1)) = 0.5
		[TCP2Separator]
		[TCP2HeaderHelp(Ambient Lighting)]
		_AmbientIntensity ("Ambient Intensity", Float) = 0.45
		[TCP2Separator]
		
		[TCP2HeaderHelp(Outline)]
		_OutlineWidth ("Width", Range(0,4)) = 1
		_OutlineColorVertex ("Color", Color) = (0,0,0,1)
		// Outline Normals
		[TCP2MaterialKeywordEnumNoPrefix(Regular, _, Vertex Colors, TCP2_COLORS_AS_NORMALS, Tangents, TCP2_TANGENT_AS_NORMALS, UV1, TCP2_UV1_AS_NORMALS, UV2, TCP2_UV2_AS_NORMALS, UV3, TCP2_UV3_AS_NORMALS, UV4, TCP2_UV4_AS_NORMALS)]
		_NormalsSource ("Outline Normals Source", Float) = 0
		[TCP2MaterialKeywordEnumNoPrefix(Full XYZ, TCP2_UV_NORMALS_FULL, Compressed XY, _, Compressed ZW, TCP2_UV_NORMALS_ZW)]
		_NormalsUVType ("UV Data Type", Float) = 0
		[TCP2Separator]
		//================================
		// Injected Code for 'Properties/End'
		
				[HDR] _TintR    ("Tint R - mask R channel", Color) = (1,0,0,1)
				[HDR] _TintG    ("Tint G - mask G channel", Color) = (0,1,0,1)
				[HDR] _TintB    ("Tint B - mask B channel", Color) = (0,0,1,1)
				[NoScaleOffset] _MaskTex ("Tint Mask (RGB channels tint)", 2D) = "black" {}
				_ApplyBase ("Apply Base (bleach albedo before tint)", Range(0,1)) = 1
		
		// -----------------------------------------------------------------------------
		// Block 2: CBUFFER per-material — CHỈ _ApplyBase
		// _TintR/G/B đã move sang instancing buffer (Block 4). _MaskTex sampler ngoài CBUFFER (Block 3).
		// -----------------------------------------------------------------------------
		//================================
		[ToggleOff(_RECEIVE_SHADOWS_OFF)] _ReceiveShadowsOff ("Receive Shadows", Float) = 1
		// Avoid compile error if the properties are ending with a drawer
		[HideInInspector] __dummy__ ("unused", Float) = 0
	}
	SubShader
	{
		Tags
		{
			"RenderPipeline" = "UniversalPipeline"
			"RenderType"="Opaque"
		}
		HLSLINCLUDE
		#define fixed half
		#define fixed2 half2
		#define fixed3 half3
		#define fixed4 half4
		#if UNITY_VERSION >= 202020
			#define URP_10_OR_NEWER
		#endif
		#if UNITY_VERSION >= 202120
			#define URP_12_OR_NEWER
		#endif
		#if UNITY_VERSION >= 202220
			#define URP_14_OR_NEWER
		#endif
		// Texture/Sampler abstraction
		#define TCP2_TEX2D_WITH_SAMPLER(tex)						TEXTURE2D(tex); SAMPLER(sampler##tex)
		#define TCP2_TEX2D_NO_SAMPLER(tex)							TEXTURE2D(tex)
		#define TCP2_TEX2D_SAMPLE(tex, samplertex, coord)			SAMPLE_TEXTURE2D(tex, sampler##samplertex, coord)
		#define TCP2_TEX2D_SAMPLE_LOD(tex, samplertex, coord, lod)	SAMPLE_TEXTURE2D_LOD(tex, sampler##samplertex, coord, lod)
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
		// Uniforms
		// Shader Properties
		TCP2_TEX2D_WITH_SAMPLER(_BaseMap1);
		//================================
		// Injected Code for 'Variables/Outside CBuffer'
		
				TCP2_TEX2D_WITH_SAMPLER(_MaskTex);
		
		// -----------------------------------------------------------------------------
		// Block 4: UNITY_INSTANCING_BUFFER cho 3 tint color
		// Mỗi instance có TintR/G/B riêng → batch thành 1 instanced draw call.
		// Buffer name "TintRGBProps" độc lập với "VATProps" (VAT_Sampling.hlsl) — Unity
		// allow nhiều instancing buffer, không conflict.
		// -----------------------------------------------------------------------------
		
				UNITY_INSTANCING_BUFFER_START(TintRGBProps)
				    UNITY_DEFINE_INSTANCED_PROP(half4, _TintR)
				    UNITY_DEFINE_INSTANCED_PROP(half4, _TintG)
				    UNITY_DEFINE_INSTANCED_PROP(half4, _TintB)
				UNITY_INSTANCING_BUFFER_END(TintRGBProps)
		
		// -----------------------------------------------------------------------------
		// Block 5: REPLACE tint logic - access tint qua UNITY_ACCESS_INSTANCED_PROP
		// Khác TintRGB.txt: gọi UNITY_ACCESS_INSTANCED_PROP(TintRGBProps, _TintX) thay vì
		// dùng _TintX trực tiếp. Macro expand thành lookup instancing buffer slot tương
		// ứng với instance ID hiện tại.
		// -----------------------------------------------------------------------------
		//================================
		CBUFFER_START(UnityPerMaterial)
			
			// Shader Properties
			float _OutlineWidth;
			fixed4 _OutlineColorVertex;
			float4 _BaseMap1_ST;
			fixed4 _BaseColor1;
			float _AmbientIntensity;
			float _RampThreshold1;
			float _RampSmoothing1;
			fixed4 _SColor1;
			half4 _HColor;
			float _SpecularRoughnessPBR1;
			//================================
			// Injected Code for 'Variables/Inside CBuffer'
			
						half _ApplyBase;
			
			// -----------------------------------------------------------------------------
			// Block 3: Sampler outside CBUFFER cho mask texture
			// Texture không thể vào UNITY_INSTANCING_BUFFER — giữ per-material (mọi person
			// share cùng mask texture, OK case typical).
			// -----------------------------------------------------------------------------
			//================================
		CBUFFER_END
		// Instancing support for this shader. You need to check 'Enable Instancing' on materials that use the shader.
		// See https://docs.unity3d.com/Manual/GPUInstancing.html for more information about instancing.
		// #pragma instancing_options assumeuniformscaling
		UNITY_INSTANCING_BUFFER_START(Props)
			// Shader Properties
			half4 _SpecularColor;
		UNITY_INSTANCING_BUFFER_END(Props)
		//Specular help functions (from UnityStandardBRDF.cginc)
		inline float3 SpecSafeNormalize(float3 inVec)
		{
			half dp3 = max(0.001f, dot(inVec, inVec));
			return inVec * rsqrt(dp3);
		}
		
			//GGX
			#define TCP2_PI			3.14159265359
			#define TCP2_INV_PI		0.31830988618f
			#if defined(SHADER_API_MOBILE)
				#define TCP2_EPSILON 1e-4f
			#else
				#define TCP2_EPSILON 1e-7f
			#endif
			inline half GGX(half NdotH, half roughness)
			{
				half a2 = roughness * roughness;
				half d = (NdotH * a2 - NdotH) * NdotH + 1.0f;
				return TCP2_INV_PI * a2 / (d * d + TCP2_EPSILON);
			}
		
		// Built-in renderer (CG) to SRP (HLSL) bindings
		#define UnityObjectToClipPos TransformObjectToHClip
		#define _WorldSpaceLightPos0 _MainLightPosition
		
		ENDHLSL
		// Outline Include
		HLSLINCLUDE
		struct appdata_outline
		{
			float4 vertex : POSITION;
			float3 normal : NORMAL;
			#if TCP2_UV1_AS_NORMALS
			float4 texcoord0 : TEXCOORD0;
		#elif TCP2_UV2_AS_NORMALS
			float4 texcoord1 : TEXCOORD1;
		#elif TCP2_UV3_AS_NORMALS
			float4 texcoord2 : TEXCOORD2;
		#elif TCP2_UV4_AS_NORMALS
			float4 texcoord3 : TEXCOORD3;
		#endif
		#if TCP2_COLORS_AS_NORMALS
			float4 vertexColor : COLOR;
		#endif
		#if TCP2_TANGENT_AS_NORMALS
			float4 tangent : TANGENT;
		#endif
			UNITY_VERTEX_INPUT_INSTANCE_ID
		};
		struct v2f_outline
		{
			float4 vertex : SV_POSITION;
			float4 vcolor : TEXCOORD0;
			float3 pack1 : TEXCOORD1; /* pack1.xyz = worldPos */
			UNITY_VERTEX_INPUT_INSTANCE_ID
			UNITY_VERTEX_OUTPUT_STEREO
		};
		v2f_outline vertex_outline (appdata_outline v)
		{
			v2f_outline output = (v2f_outline)0;
			UNITY_SETUP_INSTANCE_ID(v);
			UNITY_TRANSFER_INSTANCE_ID(v, output);
			UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
			// Shader Properties Sampling
			float __outlineWidth = ( _OutlineWidth );
			float4 __outlineColorVertex = ( _OutlineColorVertex.rgba );
			float3 worldPos = mul(UNITY_MATRIX_M, v.vertex).xyz;
			output.pack1.xyz = worldPos;
		
		#ifdef TCP2_COLORS_AS_NORMALS
			//Vertex Color for Normals
			float3 normal = (v.vertexColor.xyz*2) - 1;
		#elif TCP2_TANGENT_AS_NORMALS
			//Tangent for Normals
			float3 normal = v.tangent.xyz;
		#elif TCP2_UV1_AS_NORMALS || TCP2_UV2_AS_NORMALS || TCP2_UV3_AS_NORMALS || TCP2_UV4_AS_NORMALS
			#if TCP2_UV1_AS_NORMALS
				#define uvChannel texcoord0
			#elif TCP2_UV2_AS_NORMALS
				#define uvChannel texcoord1
			#elif TCP2_UV3_AS_NORMALS
				#define uvChannel texcoord2
			#elif TCP2_UV4_AS_NORMALS
				#define uvChannel texcoord3
			#endif
		
			#if TCP2_UV_NORMALS_FULL
			//UV for Normals, full
			float3 normal = v.uvChannel.xyz;
			#else
			//UV for Normals, compressed
			#if TCP2_UV_NORMALS_ZW
				#define ch1 z
				#define ch2 w
			#else
				#define ch1 x
				#define ch2 y
			#endif
			float3 n;
			//unpack uvs
			v.uvChannel.ch1 = v.uvChannel.ch1 * 255.0/16.0;
			n.x = floor(v.uvChannel.ch1) / 15.0;
			n.y = frac(v.uvChannel.ch1) * 16.0 / 15.0;
			//- get z
			n.z = v.uvChannel.ch2;
			//- transform
			n = n*2 - 1;
			float3 normal = n;
			#endif
		#else
			float3 normal = v.normal;
		#endif
		
		#if TCP2_ZSMOOTH_ON
			//Correct Z artefacts
			normal = UnityObjectToViewPos(normal);
			normal.z = -_ZSmooth;
		#endif
			float size = 1;
		
		#if !defined(SHADOWCASTER_PASS)
			output.vertex = UnityObjectToClipPos(v.vertex.xyz + normal * __outlineWidth * size * 0.01);
		#else
			v.vertex = v.vertex + float4(normal,0) * __outlineWidth * size * 0.01;
		#endif
		
			output.vcolor.xyzw = __outlineColorVertex;
			return output;
		}
		float4 fragment_outline (v2f_outline input) : SV_Target
		{
			UNITY_SETUP_INSTANCE_ID(input);
			UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
			float3 positionWS = input.pack1.xyz;
			float3 normalWS = input.pack1.xyz;
			// Shader Properties Sampling
			float4 __outlineColor = ( float4(1,1,1,1) );
			half4 outlineColor = __outlineColor * input.vcolor.xyzw;
			return outlineColor;
		}
		ENDHLSL
		// Outline Include End
		Pass
		{
			Name "Main"
			Tags
			{
				"LightMode"="UniversalForward"
			}
			HLSLPROGRAM
			// Required to compile gles 2.0 with standard SRP library
			// All shaders must be compiled with HLSLcc and currently only gles is not using HLSLcc by default
			#pragma prefer_hlslcc gles
			#pragma exclude_renderers d3d11_9x
			#pragma target 3.0
			// -------------------------------------
			// Material keywords
			#pragma shader_feature_local _ _RECEIVE_SHADOWS_OFF
			// -------------------------------------
			// Universal Render Pipeline keywords
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
			#pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
			#pragma multi_compile _ SHADOWS_SHADOWMASK
			#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
			#include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
			// -------------------------------------
			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma vertex Vertex
			#pragma fragment Fragment
			// vertex input
			struct Attributes
			{
				float4 vertex       : POSITION;
				float3 normal       : NORMAL;
				float4 texcoord0 : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			// vertex output / fragment input
			struct Varyings
			{
				float4 positionCS     : SV_POSITION;
				float3 normal         : NORMAL;
				float4 worldPosAndFog : TEXCOORD0;
			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
				float4 shadowCoord    : TEXCOORD1; // compute shadow coord per-vertex for the main light
			#endif
			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				half3 vertexLights : TEXCOORD2;
			#endif
				float2 pack0 : TEXCOORD3; /* pack0.xy = texcoord0 */
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};
			#if USE_FORWARD_PLUS || USE_CLUSTER_LIGHT_LOOP
				// Fake InputData struct needed for Forward+ macro
				struct InputDataForwardPlusDummy
				{
					float3  positionWS;
					float2  normalizedScreenSpaceUV;
				};
			#endif
			Varyings Vertex(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
				// Texture Coordinates
				output.pack0.xy.xy = input.texcoord0.xy * _BaseMap1_ST.xy + _BaseMap1_ST.zw;
				float3 worldPos = mul(UNITY_MATRIX_M, input.vertex).xyz;
				VertexPositionInputs vertexInput = GetVertexPositionInputs(input.vertex.xyz);
			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
				output.shadowCoord = GetShadowCoord(vertexInput);
			#endif
				VertexNormalInputs vertexNormalInput = GetVertexNormalInputs(input.normal);
			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				// Vertex lighting
				output.vertexLights = VertexLighting(vertexInput.positionWS, vertexNormalInput.normalWS);
			#endif
				// world position
				output.worldPosAndFog = float4(vertexInput.positionWS.xyz, 0);
				// normal
				output.normal = normalize(vertexNormalInput.normalWS);
				// clip position
				output.positionCS = vertexInput.positionCS;
				return output;
			}
			half4 Fragment(Varyings input
			) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
				float3 positionWS = input.worldPosAndFog.xyz;
				float3 normalWS = normalize(input.normal);
				half3 viewDirWS = GetWorldSpaceNormalizeViewDir(positionWS);
				// Shader Properties Sampling
				float4 __albedo = ( TCP2_TEX2D_SAMPLE(_BaseMap1, _BaseMap1, input.pack0.xy).rgba );
				float4 __mainColor = ( _BaseColor1.rgba );
				float __alpha = ( __albedo.a * __mainColor.a );
				float __ambientIntensity = ( _AmbientIntensity );
				float __rampThreshold = ( _RampThreshold1 );
				float __rampSmoothing = ( _RampSmoothing1 );
				float3 __shadowColor = ( _SColor1.rgb );
				float3 __highlightColor = ( _HColor.rgb );
				float __specularRoughnessPbr = ( _SpecularRoughnessPBR1 );
				float3 __specularColor = ( UNITY_ACCESS_INSTANCED_PROP(Props, _SpecularColor).rgb );
				// main texture
				half3 albedo = __albedo.rgb;
				half alpha = __alpha;
				half3 emission = half3(0,0,0);
				
//================================
// Replaced through Code Injection:
				albedo *= __mainColor.rgb;
				
				// TintRGB on albedo (pre-lighting, per-instance tints).
				half4 _tintMaskV = TCP2_TEX2D_SAMPLE(_MaskTex, _MaskTex, input.pack0.xy);
				half3 _tintMul = half3(1, 1, 1);
				if (_tintMaskV.a > 0.0)
				{
				half4 _tR = UNITY_ACCESS_INSTANCED_PROP(TintRGBProps, _TintR);
				half4 _tG = UNITY_ACCESS_INSTANCED_PROP(TintRGBProps, _TintG);
				half4 _tB = UNITY_ACCESS_INSTANCED_PROP(TintRGBProps, _TintB);
				
				if      (_tintMaskV.g > 0.01) _tintMul = _tG.rgb;
				else if (_tintMaskV.b > 0.01) _tintMul = _tB.rgb;
				else if (_tintMaskV.r > 0.01) _tintMul = _tR.rgb;
				
				albedo.rgb = lerp(albedo.rgb, half3(1, 1, 1), _ApplyBase);
				albedo.rgb *= _tintMul;
				}
//================================
				// main light: direction, color, distanceAttenuation, shadowAttenuation
			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
				float4 shadowCoord = input.shadowCoord;
			#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
				float4 shadowCoord = TransformWorldToShadowCoord(positionWS);
			#else
				float4 shadowCoord = float4(0, 0, 0, 0);
			#endif
			#if defined(URP_10_OR_NEWER)
				#if defined(SHADOWS_SHADOWMASK) && defined(LIGHTMAP_ON)
					half4 shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);
				#elif !defined (LIGHTMAP_ON)
					half4 shadowMask = unity_ProbesOcclusion;
				#else
					half4 shadowMask = half4(1, 1, 1, 1);
				#endif
				Light mainLight = GetMainLight(shadowCoord, positionWS, shadowMask);
			#else
				Light mainLight = GetMainLight(shadowCoord);
			#endif
			#if defined(_SCREEN_SPACE_OCCLUSION) || defined(USE_FORWARD_PLUS) || defined(USE_CLUSTER_LIGHT_LOOP)
				float2 normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
			#endif
				// ambient or lightmap
				// Samples SH fully per-pixel. SampleSHVertex and SampleSHPixel functions
				// are also defined in case you want to sample some terms per-vertex.
				half3 bakedGI = SampleSH(normalWS);
				half occlusion = 1;
				half3 indirectDiffuse = bakedGI;
				indirectDiffuse *= occlusion * albedo * __ambientIntensity;
				half3 lightDir = mainLight.direction;
				half3 lightColor = mainLight.color.rgb;
				half atten = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
				half ndl = dot(normalWS, lightDir);
				half3 ramp;
				
				half rampThreshold = __rampThreshold;
				half rampSmooth = __rampSmoothing * 0.5;
				ndl = saturate(ndl);
				ramp = smoothstep(rampThreshold - rampSmooth, rampThreshold + rampSmooth, ndl);
				// apply attenuation
				ramp *= atten;
				// highlight/shadow colors
				ramp = lerp(__shadowColor, __highlightColor, ramp);
				
				// output color
				half3 color = half3(0,0,0);
				color += albedo * lightColor.rgb * ramp;
				half3 halfDir = SpecSafeNormalize(float3(lightDir) + float3(viewDirWS));
				
				//Specular: GGX
				half roughness = __specularRoughnessPbr*__specularRoughnessPbr;
				half nh = saturate(dot(normalWS, halfDir));
				half spec = GGX(nh, saturate(roughness));
				spec *= TCP2_PI * 0.05;
				#ifdef UNITY_COLORSPACE_GAMMA
					spec = max(0, sqrt(max(1e-4h, spec)));
					half surfaceReduction = 1.0 - 0.28 * roughness * __specularRoughnessPbr;
				#else
					half surfaceReduction = 1.0 / (roughness*roughness + 1.0);
				#endif
				spec = max(0, spec * ndl);
				spec *= surfaceReduction;
				spec *= atten;
				
				//Apply specular
				emission.rgb += spec * lightColor.rgb * __specularColor;
				// Additional lights loop
			#ifdef _ADDITIONAL_LIGHTS
				uint pixelLightCount = GetAdditionalLightsCount();
				#if USE_FORWARD_PLUS || USE_CLUSTER_LIGHT_LOOP
					// Additional directional lights in Forward+
					for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
					{
						CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
						Light light = GetAdditionalLight(lightIndex, positionWS, shadowMask);
						#if defined(_LIGHT_LAYERS)
							if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
						#endif
						{
							half atten = light.shadowAttenuation * light.distanceAttenuation;
							#if defined(_LIGHT_LAYERS)
								half3 lightDir = half3(0, 1, 0);
								half3 lightColor = half3(0, 0, 0);
								if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
								{
									lightColor = light.color.rgb;
									lightDir = light.direction;
								}
							#else
								half3 lightColor = light.color.rgb;
								half3 lightDir = light.direction;
							#endif
							half ndl = dot(normalWS, lightDir);
							half3 ramp;
							
							ndl = saturate(ndl);
							ramp = smoothstep(rampThreshold - rampSmooth, rampThreshold + rampSmooth, ndl);
							// apply attenuation (shadowmaps & point/spot lights attenuation)
							ramp *= atten;
							// apply highlight color
							ramp = lerp(half3(0,0,0), __highlightColor, ramp);
							
							// output color
							color += albedo * lightColor.rgb * ramp;
							half3 halfDir = SpecSafeNormalize(float3(lightDir) + float3(viewDirWS));
							
							//Specular: GGX
							half roughness = __specularRoughnessPbr*__specularRoughnessPbr;
							half nh = saturate(dot(normalWS, halfDir));
							half spec = GGX(nh, saturate(roughness));
							spec *= TCP2_PI * 0.05;
							#ifdef UNITY_COLORSPACE_GAMMA
								spec = max(0, sqrt(max(1e-4h, spec)));
								half surfaceReduction = 1.0 - 0.28 * roughness * __specularRoughnessPbr;
							#else
								half surfaceReduction = 1.0 / (roughness*roughness + 1.0);
							#endif
							spec = max(0, spec * ndl);
							spec *= surfaceReduction;
							spec *= atten;
							
							//Apply specular
							emission.rgb += spec * lightColor.rgb * __specularColor;
						}
					}
					// Data with dummy struct used in Forward+ macro (LIGHT_LOOP_BEGIN)
					InputDataForwardPlusDummy inputData;
					inputData.normalizedScreenSpaceUV = normalizedScreenSpaceUV;
					inputData.positionWS = positionWS;
				#endif
				LIGHT_LOOP_BEGIN(pixelLightCount)
				{
					#if defined(URP_10_OR_NEWER)
						Light light = GetAdditionalLight(lightIndex, positionWS, shadowMask);
					#else
						Light light = GetAdditionalLight(lightIndex, positionWS);
					#endif
					half atten = light.shadowAttenuation * light.distanceAttenuation;
					#if defined(_LIGHT_LAYERS)
						half3 lightDir = half3(0, 1, 0);
						half3 lightColor = half3(0, 0, 0);
						if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
						{
							lightColor = light.color.rgb;
							lightDir = light.direction;
						}
					#else
						half3 lightColor = light.color.rgb;
						half3 lightDir = light.direction;
					#endif
					half ndl = dot(normalWS, lightDir);
					half3 ramp;
					
					ndl = saturate(ndl);
					ramp = smoothstep(rampThreshold - rampSmooth, rampThreshold + rampSmooth, ndl);
					// apply attenuation (shadowmaps & point/spot lights attenuation)
					ramp *= atten;
					// apply highlight color
					ramp = lerp(half3(0,0,0), __highlightColor, ramp);
					
					// output color
					color += albedo * lightColor.rgb * ramp;
					half3 halfDir = SpecSafeNormalize(float3(lightDir) + float3(viewDirWS));
					
					//Specular: GGX
					half roughness = __specularRoughnessPbr*__specularRoughnessPbr;
					half nh = saturate(dot(normalWS, halfDir));
					half spec = GGX(nh, saturate(roughness));
					spec *= TCP2_PI * 0.05;
					#ifdef UNITY_COLORSPACE_GAMMA
						spec = max(0, sqrt(max(1e-4h, spec)));
						half surfaceReduction = 1.0 - 0.28 * roughness * __specularRoughnessPbr;
					#else
						half surfaceReduction = 1.0 / (roughness*roughness + 1.0);
					#endif
					spec = max(0, spec * ndl);
					spec *= surfaceReduction;
					spec *= atten;
					
					//Apply specular
					emission.rgb += spec * lightColor.rgb * __specularColor;
				}
				LIGHT_LOOP_END
			#endif
			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				color += input.vertexLights * albedo;
			#endif
				// apply ambient
				color += indirectDiffuse;
				color += emission;
				return half4(color, alpha);
			}
			ENDHLSL
		}
		// Outline
		Pass
		{
			Name "Outline"
			Tags { "LightMode" = "Outline" }
			Tags
			{
			}
			Cull Front
			HLSLPROGRAM
			#pragma vertex vertex_outline
			#pragma fragment fragment_outline
			#pragma target 3.0
			#pragma multi_compile _ TCP2_COLORS_AS_NORMALS TCP2_TANGENT_AS_NORMALS TCP2_UV1_AS_NORMALS TCP2_UV2_AS_NORMALS TCP2_UV3_AS_NORMALS TCP2_UV4_AS_NORMALS
			#pragma multi_compile _ TCP2_UV_NORMALS_FULL TCP2_UV_NORMALS_ZW
			#pragma multi_compile_instancing
			ENDHLSL
		}
		// Depth & Shadow Caster Passes
		HLSLINCLUDE
		#if defined(SHADOW_CASTER_PASS) || defined(DEPTH_ONLY_PASS)
			#define fixed half
			#define fixed2 half2
			#define fixed3 half3
			#define fixed4 half4
			float3 _LightDirection;
			float3 _LightPosition;
			struct Attributes
			{
				float4 vertex   : POSITION;
				float3 normal   : NORMAL;
				float4 texcoord0 : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			struct Varyings
			{
				float4 positionCS     : SV_POSITION;
			#if defined(DEPTH_NORMALS_PASS)
				float3 normalWS : TEXCOORD0;
			#endif
				float3 pack0 : TEXCOORD1; /* pack0.xyz = positionWS */
				float2 pack1 : TEXCOORD2; /* pack1.xy = texcoord0 */
			#if defined(DEPTH_ONLY_PASS)
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			#endif
			};
			float4 GetShadowPositionHClip(Attributes input)
			{
				float3 positionWS = TransformObjectToWorld(input.vertex.xyz);
				float3 normalWS = TransformObjectToWorldNormal(input.normal);
				#if _CASTING_PUNCTUAL_LIGHT_SHADOW
					float3 lightDirectionWS = normalize(_LightPosition - positionWS);
				#else
					float3 lightDirectionWS = _LightDirection;
				#endif
				float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
				#if UNITY_REVERSED_Z
					positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
				#else
					positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
				#endif
				return positionCS;
			}
			Varyings ShadowDepthPassVertex(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				#if defined(DEPTH_ONLY_PASS)
					UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
				#endif
				// Texture Coordinates
				output.pack1.xy.xy = input.texcoord0.xy * _BaseMap1_ST.xy + _BaseMap1_ST.zw;
				float3 worldPos = mul(UNITY_MATRIX_M, input.vertex).xyz;
				VertexPositionInputs vertexInput = GetVertexPositionInputs(input.vertex.xyz);
				output.pack0.xyz = vertexInput.positionWS;
				#if defined(DEPTH_ONLY_PASS)
					output.positionCS = TransformObjectToHClip(input.vertex.xyz);
					#if defined(DEPTH_NORMALS_PASS)
						float3 normalWS = TransformObjectToWorldNormal(input.normal);
						output.normalWS = normalWS; // already normalized in TransformObjectToWorldNormal
					#endif
				#elif defined(SHADOW_CASTER_PASS)
					output.positionCS = GetShadowPositionHClip(input);
				#else
					output.positionCS = float4(0,0,0,0);
				#endif
				return output;
			}
			half4 ShadowDepthPassFragment(
				Varyings input
	#if defined(DEPTH_NORMALS_PASS) && defined(_WRITE_RENDERING_LAYERS)
		#if UNITY_VERSION >= 60020000
				, out uint outRenderingLayers : SV_Target1
		#else
				, out float4 outRenderingLayers : SV_Target1
		#endif
	#endif
			) : SV_TARGET
			{
				#if defined(DEPTH_ONLY_PASS)
					UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
				#endif
				float3 positionWS = input.pack0.xyz;
				// Shader Properties Sampling
				float4 __albedo = ( TCP2_TEX2D_SAMPLE(_BaseMap1, _BaseMap1, input.pack1.xy).rgba );
				float4 __mainColor = ( _BaseColor1.rgba );
				float __alpha = ( __albedo.a * __mainColor.a );
				half3 viewDirWS = GetWorldSpaceNormalizeViewDir(positionWS);
				half3 albedo = half3(1,1,1);
				half alpha = __alpha;
				half3 emission = half3(0,0,0);
				#if defined(DEPTH_NORMALS_PASS)
					#if defined(_WRITE_RENDERING_LAYERS)
						#if UNITY_VERSION >= 60020000
							outRenderingLayers = EncodeMeshRenderingLayer();
						#else
							outRenderingLayers = float4(EncodeMeshRenderingLayer(GetMeshRenderingLayer()), 0, 0, 0);
						#endif
					#endif
					#if defined(URP_12_OR_NEWER)
						return float4(input.normalWS.xyz, 0.0);
					#else
						return float4(PackNormalOctRectEncode(TransformWorldToViewDir(input.normalWS, true)), 0.0, 0.0);
					#endif
				#endif
				return 0;
			}
		#endif
		ENDHLSL
		Pass
		{
			Name "ShadowCaster"
			Tags
			{
				"LightMode" = "ShadowCaster"
			}
			ZWrite On
			ZTest LEqual
			HLSLPROGRAM
			// Required to compile gles 2.0 with standard srp library
			#pragma prefer_hlslcc gles
			#pragma exclude_renderers d3d11_9x
			#pragma target 2.0
			// using simple #define doesn't work, we have to use this instead
			#pragma multi_compile SHADOW_CASTER_PASS
			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
			#pragma vertex ShadowDepthPassVertex
			#pragma fragment ShadowDepthPassFragment
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
			ENDHLSL
		}
		Pass
		{
			Name "DepthOnly"
			Tags
			{
				"LightMode" = "DepthOnly"
			}
			ZWrite On
			ColorMask 0
			HLSLPROGRAM
			// Required to compile gles 2.0 with standard srp library
			#pragma prefer_hlslcc gles
			#pragma exclude_renderers d3d11_9x
			#pragma target 2.0
			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			// using simple #define doesn't work, we have to use this instead
			#pragma multi_compile DEPTH_ONLY_PASS
			#pragma vertex ShadowDepthPassVertex
			#pragma fragment ShadowDepthPassFragment
			ENDHLSL
		}
		Pass
		{
			Name "DepthNormals"
			Tags
			{
				"LightMode" = "DepthNormals"
			}
			ZWrite On
			HLSLPROGRAM
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 2.0
			#pragma multi_compile_instancing
			// using simple #define doesn't work, we have to use this instead
			#pragma multi_compile DEPTH_ONLY_PASS
			#pragma multi_compile DEPTH_NORMALS_PASS
			#pragma vertex ShadowDepthPassVertex
			#pragma fragment ShadowDepthPassFragment
			ENDHLSL
		}
	}
	FallBack "Hidden/InternalErrorShader"
	CustomEditor "ToonyColorsPro.ShaderGenerator.MaterialInspector_SG2"
}
/* TCP_DATA u config(ver:"2.9.20";unity:"6000.3.6f1";tmplt:"SG2_Template_URP";features:list["UNITY_5_4","UNITY_5_5","UNITY_5_6","UNITY_2017_1","UNITY_2018_1","UNITY_2018_2","UNITY_2018_3","UNITY_2019_1","UNITY_2019_2","UNITY_2019_3","UNITY_2019_4","UNITY_2020_1","UNITY_2021_1","UNITY_2021_2","UNITY_2022_2","SPEC_PBR_GGX","SPECULAR","SHADOW_COLOR_MAIN_DIR","ENABLE_FORWARD_PLUS","UNITY_6000_2","UNITY_6000_1","UNITY_6000_0","ENABLE_DEPTH_NORMALS_PASS","TEMPLATE_LWRP","OUTLINE"];flags:list[];flags_extra:dict[];keywords:dict[RENDER_TYPE="Opaque",RampTextureDrawer="[TCP2Gradient]",RampTextureLabel="Ramp Texture",SHADER_TARGET="3.0"];shaderProperties:list[,,,sp(name:"Ambient Intensity";imps:list[imp_mp_float(def:0.45;prop:"_AmbientIntensity";md:"";gbv:False;custom:False;refs:"";pnlock:False;guid:"8ce7f81b-4b80-4190-9231-8030a1cfd6a0";op:Multiply;lbl:"Ambient Intensity";gpu_inst:False;dots_inst:False;locked:False;impl_index:-1)];layers:list[];unlocked:list[];layer_blend:dict[];custom_blend:dict[];clones:dict[];isClone:False),,,sp(name:"Highlight Color";imps:list[imp_mp_color(def:RGBA(0.75, 0.75, 0.75, 1);hdr:True;cc:3;chan:"RGB";prop:"_HColor";md:"";gbv:False;custom:False;refs:"";pnlock:False;guid:"b740b1b3-5b69-4cce-a15c-ffc86b4dd40d";op:Multiply;lbl:"Highlight Color";gpu_inst:False;dots_inst:False;locked:False;impl_index:0)];layers:list[];unlocked:list[];layer_blend:dict[];custom_blend:dict[];clones:dict[];isClone:False),,sp(name:"Specular Color";imps:list[imp_mp_color(def:RGBA(0.5, 0.5, 0.5, 1);hdr:True;cc:3;chan:"RGB";prop:"_SpecularColor";md:"";gbv:False;custom:False;refs:"";pnlock:False;guid:"3f0b8f87-0ed1-4858-8835-34bfd0b3d512";op:Multiply;lbl:"Specular Color";gpu_inst:True;dots_inst:False;locked:False;impl_index:0)];layers:list[];unlocked:list[];layer_blend:dict[];custom_blend:dict[];clones:dict[];isClone:False)];customTextures:list[];codeInjection:codeInjection(injectedFiles:list[injectedFile(guid:"3fb8e6cb729aff04ba9e1a60f8be6481";filename:"TintRGB_Instanced";injectedPoints:list[injectedPoint(name:__NULL__;enabled:True;replace:True;replaceMode:Replace;ignoreIndent:True;displayName:"TintRGB instanced - tint colors per-instance via MPB, batch GPU Instancing.";blockName:"TintRGB Apply Albedo Instanced";program:Undefined;shaderProperties:list[]),injectedPoint(name:"Properties/End";enabled:True;replace:False;replaceMode:Replace;ignoreIndent:True;displayName:__NULL__;blockName:"TintRGB Properties";program:Undefined;shaderProperties:list[]),injectedPoint(name:"Variables/Inside CBuffer";enabled:True;replace:False;replaceMode:Replace;ignoreIndent:True;displayName:__NULL__;blockName:"TintRGB CBuffer";program:Undefined;shaderProperties:list[]),injectedPoint(name:"Variables/Outside CBuffer";enabled:True;replace:False;replaceMode:Replace;ignoreIndent:True;displayName:__NULL__;blockName:"TintRGB Sampler";program:Undefined;shaderProperties:list[]),injectedPoint(name:"Variables/Outside CBuffer";enabled:True;replace:False;replaceMode:Replace;ignoreIndent:True;displayName:__NULL__;blockName:"TintRGB Instancing Buffer";program:Undefined;shaderProperties:list[])])];mark:False);matLayers:list[]) */
/* TCP_HASH bb03451b000e475490e5be3f079f8337 */
