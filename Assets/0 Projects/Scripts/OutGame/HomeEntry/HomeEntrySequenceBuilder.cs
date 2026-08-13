using System.Collections.Generic;

namespace BallSort.OutGame.HomeEntry
{
    public class HomeEntrySequenceBuilder
    {
        private readonly List<IHomeEntryStep> _steps = new();

        public HomeEntrySequenceBuilder Add(IHomeEntryStep step)
        {
            if (step != null)
                _steps.Add(step);

            return this;
        }

        public HomeEntrySequenceBuilder AddRange(IEnumerable<IHomeEntryStep> steps)
        {
            if (steps == null)
                return this;

            foreach (IHomeEntryStep step in steps)
                Add(step);

            return this;
        }

        public HomeEntrySequence Build() => new(_steps);
    }
}
