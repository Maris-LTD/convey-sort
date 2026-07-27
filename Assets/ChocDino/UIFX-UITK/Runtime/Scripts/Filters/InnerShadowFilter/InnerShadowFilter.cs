//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEngine.UIElements;

namespace ChocDino.UIFX.UITK
{
	public class InnerShadowFilter
	{
		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register("UITK." + nameof(InnerShadowFilter), "Inner Shadow", ShaderUsageCategory.UIToolkitFilters, new[]
			{
				"UIFX/UITK/InnerShadowFilter"
			});
		}
		#endif

#if UIFX_UITK_FILTERS && UNITY_6000_3_OR_NEWER
		private const float MaxRadius = 256f;
		private const float MinBlur = 1f;
		private const float MaxBlur = 256f;

		private const int IndexAngle = 0;
		private const int IndexDistance = 1;
		private const int IndexBlur = 2;
		private const int IndexColor = 3;

		class Prop
		{
			internal static readonly int OffsetX = Shader.PropertyToID("_OffsetX");
			internal static readonly int OffsetY = Shader.PropertyToID("_OffsetY");
			internal static readonly int Blur = Shader.PropertyToID("_Blur");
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
				_ffd = Resources.Load<FilterFunctionDefinition>("UIFX-Inner-Shadow");
				if (_ffd != null)
				{
					_ffd.passes[0].applySettingsCallback = ApplyFilterPass;
				}
			}
		}

		static void ApplyFilterPass(MaterialPropertyBlock mpb, FilterPassContext context)
		{
			var func = context.filterFunction;

			var paramRadius = func.GetParameter(IndexDistance);
			float radius = Mathf.Min(Mathf.Abs(paramRadius.floatValue), MaxRadius)* context.scaledPixelsPerPoint;

			float blur = func.GetParameter(IndexBlur).floatValue;
			blur = Mathf.Clamp(blur, MinBlur, MaxBlur) * context.scaledPixelsPerPoint;

			float angle = func.GetParameter(IndexAngle).floatValue;
			angle *= -Mathf.Deg2Rad;
			if (paramRadius.floatValue < 0f)
			{
				angle += Mathf.PI;
			}
			float offsetx = -Mathf.Sin(-angle) * radius;
			float offsety = -Mathf.Cos(angle) * radius;

			mpb.SetFloat(Prop.OffsetX, offsetx);
			mpb.SetFloat(Prop.OffsetY, offsety);
			mpb.SetFloat(Prop.Blur, blur);

			Color color = func.GetParameter(IndexColor).colorValue;
			mpb.SetColor(Prop.Color, new Color(color.r * color.a, color.g * color.a, color.b * color.a, color.a));
		}
#endif
	}
}