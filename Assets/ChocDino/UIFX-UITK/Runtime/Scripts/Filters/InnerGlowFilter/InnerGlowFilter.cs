//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEngine.UIElements;

namespace ChocDino.UIFX.UITK
{
	public class InnerGlowFilter
	{

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register("UITK." + nameof(InnerGlowFilter), "Inner Glow", ShaderUsageCategory.UIToolkitFilters, new[]
			{
				"UIFX/UITK/InnerGlowFilter"
			});
		}
		#endif

#if UIFX_UITK_FILTERS && UNITY_6000_3_OR_NEWER
		private const float MaxBlur = 256f;

		private const int IndexBlur = 0;
		private const int IndexPower = 1;
		private const int IndexColor = 2;

		class Prop
		{
			internal static readonly int Blur = Shader.PropertyToID("_Blur");
			internal static readonly int Power = Shader.PropertyToID("_Power");
			internal static readonly int Color = Shader.PropertyToID("_Color");
		}

		private static FilterFunctionDefinition _ffd;

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		#else
		[RuntimeInitializeOnLoadMethod]
		#endif
		static void InitFilter()
		{
			if (_ffd == null)
			{
				_ffd = Resources.Load<FilterFunctionDefinition>("UIFX-Inner-Glow");
				if (_ffd != null)
				{
					_ffd.passes[0].applySettingsCallback = ApplyFilterPass;
				}
			}
		}

		static void ApplyFilterPass(MaterialPropertyBlock mpb, FilterPassContext context)
		{
			var func = context.filterFunction;
			float blur = func.GetParameter(IndexBlur).floatValue;
			blur = Mathf.Clamp(blur, 0f, MaxBlur) * context.scaledPixelsPerPoint;
			mpb.SetFloat(Prop.Blur, blur);

			mpb.SetFloat(Prop.Power, func.GetParameter(IndexPower).floatValue);

			Color color = func.GetParameter(IndexColor).colorValue;
			mpb.SetColor(Prop.Color, new Color(color.r * color.a, color.g * color.a, color.b * color.a, color.a));
		}
#endif
	}
}