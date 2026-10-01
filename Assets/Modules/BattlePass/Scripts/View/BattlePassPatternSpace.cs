using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    [RequireComponent(typeof(Graphic))]
    public class BattlePassPatternSpace : BaseMeshEffect
    {
        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureCanvasChannel();
        }

        protected override void OnCanvasHierarchyChanged()
        {
            base.OnCanvasHierarchyChanged();
            EnsureCanvasChannel();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive())
                return;

            EnsureCanvasChannel();
            Vector2 center = graphic.rectTransform.rect.center;
            UIVertex vertex = default;
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                vertex.uv1 = new Vector4(vertex.position.x - center.x, vertex.position.y - center.y, 0f, 0f);
                vh.SetUIVertex(vertex, i);
            }
        }

        private void EnsureCanvasChannel()
        {
            Canvas canvas = graphic != null ? graphic.canvas : null;
            if (canvas == null)
                return;

            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
        }
    }
}
