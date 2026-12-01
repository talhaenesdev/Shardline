namespace Modules.GameplayModule.Models
{
    public interface IRunModel
    {
        /// <summary>The frame tick should run. Cleared to end the loop.</summary>
        bool IsTicking { get; set; }

        /// <summary>A frame callback is on the update provider.</summary>
        bool IsHooked { get; set; }

        /// <summary>The run is frozen by the player.</summary>
        bool IsPaused { get; }
        void SetPaused(bool paused);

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
        int MaxCombo    { get; }
        int PanesBroken { get; }

        /// <summary>A throw left the hand. True when it broke the combo because the throw before missed.</summary>
        bool RegisterShot();

        /// <summary>A pane broke: one more pane, one more combo step.</summary>
        void RecordPane();

        /// <summary>Lives left in this run.</summary>
        int Lives { get; }

        /// <summary>The run ended because the lives ran out, not the balls.</summary>
        bool EndedByCrash { get; }

        /// <summary>Flew into a pane: one life less, and the combo breaks.</summary>
        void LoseLife();
        int   CrystalsBroken { get; }
        void  RecordCrystal();
        void CompleteRun();
    }
}
