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

        /// <summary>How far this run has gone from where it started: the run's score.</summary>
        float RunDistance  { get; }

        /// <summary>The last checkpoint reached this run, shown from 1; 0 before the first.</summary>
        int Checkpoint     { get; }
        void SetCheckpoint(int checkpoint);
        int   Combo        { get; }
        float BestDistance { get; }
        bool  LastRunWasBest { get; }

        void Begin(int balls, int ballsPerShot, float speed, int lives, float startDistance);

        /// <summary>The furthest zone ever reached and the zone the next run starts in, both from zero.</summary>
        int BestZone  { get; }
        int StartZone { get; }

        /// <summary>Remembers <paramref name="zone"/> as reached if it is further than any before.</summary>
        /// <summary>Raises the furthest zone reached; true when this zone was never reached before.</summary>
        bool RaiseBestZone(int zone);

        /// <summary>The next run picks up at the start of the zone this distance lies in.</summary>
        void ContinueFrom(float distance);

        /// <summary>Moves the start zone by <paramref name="step"/>, kept between the first zone and the best one.</summary>
        void ShiftStartZone(int step);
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

        int   BossesDefeated { get; }
        void  RecordBoss();
        void CompleteRun();

        /// <summary>The power-up in effect, and the real seconds it has left.</summary>
        Enums.PowerUp ActivePower { get; }
        float PowerSecondsLeft { get; }

        /// <summary>How fast the world runs when nothing else holds it: 1, or slower in slow motion.</summary>
        float BaseTimeScale { get; }

        void ActivatePower(Enums.PowerUp power, float seconds);
        void ClearPower();

        /// <summary>Counts the power-up down; true on the frame it runs out.</summary>
        bool TickPower(float realSeconds);

        /// <summary>Real seconds left of a slow-motion moment; 0 when none is playing.</summary>
        float MomentSecondsLeft { get; }
        void StartMoment(float realSeconds);

        /// <summary>Counts the moment down; true on the frame it ends.</summary>
        bool TickMoment(float realSeconds);
    }
}
