using System.Collections.Generic;
using System.Text;

namespace BallSort.UserSegment
{
    public class SegmentKeyBuilder : ISegmentKeyBuilder
    {
        private readonly IReadOnlyList<ISegmentDimension> _dimensions;
        private readonly StringBuilder _sb = new StringBuilder();

        public SegmentKeyBuilder(IReadOnlyList<ISegmentDimension> dimensions)
        {
            _dimensions = dimensions;
        }

        public string Build(SegmentTrackingData data)
        {
            _sb.Clear();
            for (int i = 0; i < _dimensions.Count; i++)
            {
                var token = _dimensions[i].Resolve(data);
                if (string.IsNullOrEmpty(token))
                    continue;

                if (_sb.Length > 0)
                    _sb.Append(',');
                _sb.Append(token);
            }

            return _sb.ToString();
        }
    }
}
