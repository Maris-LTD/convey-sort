using MNV;

namespace BallSort.UserSegment
{
    public class RemoteSegmentConfigSource : ISegmentConfigSource
    {
        private const string SegmentConfigKey = "CONFIG_SEGMENT";

        private const string DefaultString =
            "H4sIAAAAAAAA/32UbW+jMAzHv1BVQdeuN/pq2t3uJnVS1Z50r03wIGpIuCSF0U9/huMhoXQv8c/+245tYqWMRb1MsECZoLRHsBiFu3hqf5OvXBsbBYvtACFNNRrDS2yjgsVmBr0CFx1eDdhYTaaUs4a8c/kFhE9PeICO7kg1ArOU9PmDvhoPr14lRX3Ecqx3RJkCnaAeM66m6E2W9AxK19GYjqdSaTcqnKIxarVDmUKKOX0vJVYxx1PzQkpGaxcxlWMM7PwTiu9QG8rmwuyiJaXjipI9ukSoGsRepVweUDOytO05Dhl1waikU5H4CdvIxhouNsHOnLkQy0Krdty/qfBg8c2xjq/+0FmBZRxL1O9gWXYQUEePE0IqzynQlKchTo4+pp9va/ejRuRUsb6BtE79wz4FfUOxUOyMyR4c3U3HqBhi0hHd+uS2M40CPv9v2LCDHhmSrHa5kmj5tRmaXFYZCNzbMgqpNI/kXEpV0RodLpplYDDazjkcq+5CPZYoUWRcutHhRL9QlqbNQXQKGx9D8qfpkpa5au4xvE9p0dc+/dCIJy5I/kUoMx5XrugWOxfQOeofZf+HaZbqBr8I4Pl93I6hxR6kgymoFjqyPUJ3wyTwNO9zJJOYy2EUo8fh17YMOdeD7/ELRdHO/b4G/r1g+8vc+LVoPFyuV4HuczzMu9zpudsyVyCc4U4n4T8PQqdw6gUAAA==";

        public int Version => RemoteConfigManager.Generation;

        public string GetRawConfig()
        {
            var remoteString = RemoteConfigManager.GetString(SegmentConfigKey, DefaultString);
            if (string.IsNullOrEmpty(remoteString))
            {
                return DefaultString;
            }

            return remoteString;
        }
    }
}
