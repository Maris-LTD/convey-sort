using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.DailyTasks
{
    [CreateAssetMenu(fileName = nameof(DailyTasksConfig), menuName = "Games/DailyTasks/" + nameof(DailyTasksConfig))]
    public class DailyTasksConfig : ScriptableObject
    {
        [Header("Cycle")]
        [SerializeField, Min(1)] private int startAtLevel = 1;

        [Header("Tasks")]
        [SerializeField] private List<DailyTaskConfigEntry> tasks = new();

        [Header("Chest Milestones")]
        [SerializeField] private List<DailyChestMilestone> chestMilestones = new();

        public int StartAtLevel => Mathf.Max(1, startAtLevel);
        public IReadOnlyList<DailyTaskConfigEntry> Tasks => tasks;
        public IReadOnlyList<DailyChestMilestone> ChestMilestones => chestMilestones;

        public void SetStartAtLevel(int level)
        {
            startAtLevel = Mathf.Max(1, level);
        }

        public void SetTasks(IEnumerable<DailyTaskConfigEntry> entries)
        {
            tasks = entries != null ? new List<DailyTaskConfigEntry>(entries) : new List<DailyTaskConfigEntry>();
        }

        public void SetChestMilestones(IEnumerable<DailyChestMilestone> milestones)
        {
            chestMilestones = milestones != null ? new List<DailyChestMilestone>(milestones) : new List<DailyChestMilestone>();
        }
    }
}
