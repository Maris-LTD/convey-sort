using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class TCP2_Demo_InvertedMaskImage : Image
{
	private Material _customMaterial;

	public override Material materialForRendering
	{
		get
		{
			if (_customMaterial == null)
			{
				_customMaterial = new Material(base.materialForRendering);
				_customMaterial.SetInt("_StencilComp", (int)CompareFunction.NotEqual);
			}
			return _customMaterial;
		}
	}

	protected override void OnDestroy()
	{
		if (_customMaterial != null)
		{
			DestroyImmediate(_customMaterial);
		}
		base.OnDestroy();
	}
}
