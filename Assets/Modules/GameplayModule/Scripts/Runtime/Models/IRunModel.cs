namespace Modules.GameplayModule.Models
{
    public interface IRunModel
    {
        /// <summary>The frame tick should run. Cleared to end the loop.</summary>
        bool IsTicking { get; set; }

        /// <summary>A frame callback is on the update provider.</summary>
        bool IsHooked { get; set; }

        bool  IsRunning    { get; }
        int   Balls        { get; }
        int   BallsPerShot { get; }
        float Speed        { get; }
        float Distance     { get; }
        int   Combo        { get; }
        float BestDistance { get; }
        bool  LastRunWasBest { get; }

        void Begin(int balls, int ballsPerShot, float speed);
        void End();
        void SpendBall();
        void AddBalls(int count);
        void Advance(float deltaTime);
        void AddCombo();
        void CompleteRun();
    }
}
