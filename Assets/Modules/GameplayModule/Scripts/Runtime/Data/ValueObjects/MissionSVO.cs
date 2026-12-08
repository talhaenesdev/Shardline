using System;
using Modules.GameplayModule.Enums;

namespace Modules.GameplayModule.Data.ValueObjects
{
    /// <summary>What the save keeps of one daily mission.</summary>
    [Serializable]
    public class MissionSVO
    {
        public MissionType Type;
        public int  Target;
        public int  Progress;
        public bool IsDone;
    }
}
