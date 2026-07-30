//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEngine.UIElements;

namespace ChocDino.UIFX.UITK
{
	public class LongShadowFilter
	{
		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register("UITK." + nameof(LongShadowFilter), "Long Shadow", ShaderUsageCategory.UIToolkitFilters, new[]
			{
				"UIFX/UITK/LongShadowFilter"
			});
		}
		#endif

#if UIFX_UITK_FILTERS && UNITY_6000_3_OR_NEWER
		private const float MaxRadius = 256f;

		private const int IndexAngle = 0;
		private const int IndexRadius = 1;
		private const int IndexColorFront = 2;
		private const int IndexColorBack = 3;

		class Prop
		{
			internal static readonly int Angle = Shader.PropertyToID("_Angle");
			internal static readonly int Radius = Shader.PropertyToID("_Radius");
			internal static readonly int ColorFront = Shader.PropertyToID("_ColorFront");
			internal static readonly int ColorBack = Shader.PropertyToID("_ColorBack");
		}

		private static FilterFunctionDefinition _ffd = null;

		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		#else
		[RuntimeInitializeOnLoadMethod]
		#endif
		static void InitFilter()
		{
			if (_ffd == null)
			{
				_ffd = Resources.Load<FilterFunctionDefinition>("UIFX-Long-Shadow");
				if (_ffd != null)
				{
					//_ffd.passes[0].computeRequiredReadMarginsCallback = ComputeReadMargins;
					_ffd.passes[0].computeRequiredWriteMarginsCallback = ComputeMargins;
					_ffd.passes[0].applySettingsCallback = ApplyFilterPass;
				}
			}
		}

		static void ApplyFilterPass(MaterialPropertyBlock mpb, FilterPassContext context)
		{
			var func = context.filterFunction;

			var paramRadius = func.GetParameter(IndexRadius);
			float radius = Mathf.Min(Mathf.Abs(paramRadius.floatValue), MaxRadius) * context.scaledPixelsPerPoint;

			float angle = func.GetParameter(IndexAngle).floatValue;
			angle *= -Mathf.Deg2Rad;
			if (paramRadius.floatValue < 0f)
			{
				angle += Mathf.PI;
			}

			mpb.SetFloat(Prop.Angle, angle);
			mpb.SetFloat(Prop.Radius, radius);

			Color color = func.GetParameter(IndexColorFront).colorValue;
			mpb.SetColor(Prop.ColorFront, new Color(color.r * color.a, color.g * color.a, color.b * color.a, color.a));
			color = func.GetParameter(IndexColorBack).colorValue;
			mpb.SetColor(Prop.ColorBack, new Color(color.r * color.a, color.g * color.a, color.b * color.a, color.a));
		}

		static PostProcessingMargins ComputeReadMargins(FilterFunction func)
		{
			return new PostProcessingMargins()
			{
				left = 0f,
				top = 0f,
				right = 0f,
				bottom = 0f
			};
		}

		static PostProcessingMargins ComputeMargins(FilterFunction func)
		{
			float radius = func.GetParameter(IndexRadius).floatValue;
			radius = Mathf.Sign(radius) * Mathf.Min(Mathf.Abs(radius), MaxRadius);

			float angle = Mathf.Deg2Rad * func.GetParameter(IndexAngle).floatValue;
			Vector2 dir = new Vector2(Mathf.Sin(angle) * radius, Mathf.Cos(-angle) * radius);
			
			float left = Mathf.CeilToInt(Mathf.Abs(Mathf.Min(0f, dir.x)));
			float right = Mathf.CeilToInt(Mathf.Max(0f, dir.x));
			float down = Mathf.CeilToInt(Mathf.Abs(Mathf.Min(0f, dir.y)));
			float up = Mathf.CeilToInt(Mathf.Max(0f, dir.y));

			return new PostProcessingMargins()
			{
				left = left,
				top = up,
				right = right,
				bottom = down
			};
		}
#endif
	}
}