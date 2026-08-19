using UnityEngine;

namespace BallSort.MapTool
{
    /// <summary>
    /// Marker trên khung xích preview do editor sinh ra (một cái cho mỗi groupId, nằm dưới map root) để
    /// tool tìm và dọn khi dựng lại preview. Mirror <see cref="LongMoverGroupPreview"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public class ChainedGroupPreview : MonoBehaviour
    {
    }
}
