//--------------------------------------------------------------------------//
// Copyright 2023-2026 Chocolate Dinosaur Ltd. All rights reserved.         //
// For full documentation visit https://www.chocolatedinosaur.com           //
//--------------------------------------------------------------------------//

using UnityEngine;
using UnityEngine.UIElements;

namespace ChocDino.UIFX.UITK
{
	public class DropShadowFilter
	{
		#if UNITY_EDITOR
		[UnityEditor.InitializeOnLoadMethod]
		static void RegisterUsedShaders()
		{
			ShaderUsageRegistry.Register("UITK." + nameof(DropShadowFilter), "Drop Shadow", ShaderUsageCategory.UIToolkitFilters, new[]
			{
				"UIFX/UITK/DropShadowFilter"
			});
		}
		#endif

#if UIFX_UITK_FILTERS && UNITY_6000_3_OR_NEWER

		private const float MaxRadius = 256f;
		private const float MaxBlur = 128f;

		private const int IndexAngle = 0;
		private const int IndexRadius = 1;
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
				_ffd = Resources.Load<FilterFunctionDefinition>("UIFX-Drop-Shadow");
				if (_ffd != null)
				{
					//_ffd.passes[0].computeRequiredReadMarginsCallback = ComputeMargins;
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

			float blur = func.GetParameter(IndexBlur).floatValue;
			blur = Mathf.Clamp(blur, 0f, MaxBlur) * context.scaledPixelsPerPoint;

			float angle = func.GetParameter(IndexAngle).floatValue;
			angle *= -Mathf.Deg2Rad;
			if (paramRadius.floatValue < 0f)
			{
				angle += Mathf.PI;
			}
			float offsetx = Mathf.Sin(-angle) * radius;
			float offsety = Mathf.Cos(angle) * radius;

			mpb.SetFloat(Prop.OffsetX, offsetx);
			mpb.SetFloat(Prop.OffsetY, offsety);
			mpb.SetFloat(Prop.Blur, blur);

			Color color = func.GetParameter(IndexColor).colorValue;
			mpb.SetColor(Prop.Color, new Color(color.r * color.a, color.g * color.a, color.b * color.a, color.a));
		}

		static PostProcessingMargins ComputeReadMargins(FilterFunction func)
		{
			return new PostProcessingMargins()
			{
				left = 1f,
				top = 1f,
				right = 1f,
				bottom = 1f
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

			float blur = func.GetParameter(IndexBlur).floatValue;
			// NOTE: Expand slightly to prevent the shadowMask from including
			// the blurred perimeter.  This makes the blur much slower so should
			// make this value smarter, based on a function instead of fixed.
			blur = Mathf.Clamp(blur, 0f, MaxBlur) * 2f;
			left += blur;
			right += blur;
			down += blur;
			up += blur;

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