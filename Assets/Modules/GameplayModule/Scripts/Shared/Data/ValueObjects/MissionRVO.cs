using System;

namespace Modules.GameplayModule.Shared.Data.ValueObjects
{
    /// <summary>One of today's missions as a screen shows it.</summary>
    [Serializable]
    public class MissionRVO
    {
        public string Text;
        public int    Progress;
        public int    Target;
        public int    Reward;
        public bool   IsDone;
    }
}
