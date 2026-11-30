namespace Modules.GameplayModule.Shared.Data.ValueObjects
{
    /// <summary>How a finished run went, for the screen that shows the result.</summary>
    public class RunResultVO
    {
        public float Distance;
        public float BestDistance;
        public int   MaxCombo;
        public int   PanesBroken;
        public bool  IsNewBest;
    }
}
