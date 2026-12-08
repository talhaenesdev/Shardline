namespace Modules.GameplayModule.Data.ValueObjects
{
    /// <summary>One daily mission: its saved state, and the words and reward its type and target make.</summary>
    public class MissionVO
    {
        public MissionSVO Save;
        public string     Text;
        public int        Reward;
    }
}
