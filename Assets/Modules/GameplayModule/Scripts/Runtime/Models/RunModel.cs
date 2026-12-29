using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Data.UnityObjects;
using UnityEngine;

namespace Modules.GameplayModule.Models
{
    public class RunModel : IRunModel
    {
        [Inject] private ISharedDataModel _sharedData { get; set; }

        private SD_ShardlineProgress Progress => _sharedData.GetScriptable<SD_ShardlineProgress>();

        public bool IsTicking { get; set; }
        public bool IsHooked  { get; set; }
        public bool IsPaused  { get; private set; }

        public void SetPaused(bool paused) => IsPaused = paused;

        public bool  IsRunning    { get; private set; }
        public int   Balls        { get; private set; }
        private int  _comboBallsPerShot;
        public int   BallsPerShot => ActivePower == Enums.PowerUp.TripleShot ? Mathf.Max(3, _comboBallsPerShot) : _comboBallsPerShot;
        public float Speed        { get; private set; }
        public float Distance     { get; private set; }
        public float RunDistance  => Mathf.Max(0f, Distance - _startDistance);
        private float _startDistance;
        public int Checkpoint { get; private set; }

        public void SetCheckpoint(int checkpoint) => Checkpoint = checkpoint;
        public int   Combo        { get; private set; }
        public float BestDistance => Progress.BestDistance;
        public int   CrystalsBroken { get; private set; }
        public bool  LastRunWasBest { get; private set; }
        public int   MaxCombo     { get; private set; }
        public int   PanesBroken  { get; private set; }
        public int   Lives        { get; private set; }
        public bool  EndedByCrash => Lives <= 0;

        /// <summary>Lives a run starts with before upgrades; flying into a blocking pane costs one.</summary>
        public const int MaxLives = 3;

        private float _startSpeed;

        /// <summary>
        /// How far the camera may travel after a throw before that throw counts as a miss. A ball
        /// reaches the panes ahead well within this, so a quick second tap never breaks a combo
        /// the first ball is still on its way to keep.
        /// </summary>
        private const float MissWindow = 6f;

        private bool  _shotUnscored;
        private float _lastShotDistance;

        public int BestZone  => Progress.BestZone;
        public int StartZone => Mathf.Clamp(Progress.StartZone, 0, Progress.BestZone);

        public bool RaiseBestZone(int zone)
        {
            if (zone <= Progress.BestZone)
                return false;
            Progress.BestZone = zone;
            return true;
        }

        public void ContinueFrom(float distance) =>
            Progress.StartZone = Mathf.Clamp(Mathf.FloorToInt(distance / Constants.RunConstants.ZoneLength), 0, Progress.BestZone);

        public void ShiftStartZone(int step) => Progress.StartZone = Mathf.Clamp(StartZone + step, 0, Progress.BestZone);

        public void Begin(int balls, int ballsPerShot, float speed, int lives, float startDistance)
        {
            IsRunning    = true;
            Checkpoint   = 0;
            Balls        = balls;
            _comboBallsPerShot = ballsPerShot;
            ClearPower();
            _startSpeed  = speed;
            CrystalsBroken = 0;
            BossesDefeated = 0;
            Distance     = startDistance;
            _startDistance = startDistance;
            Speed        = SpeedNow();
            _lastShotDistance = startDistance;
            Lives        = lives;
            Combo        = 0;
            MaxCombo     = 0;
            PanesBroken  = 0;
            LastRunWasBest = false;
            _shotUnscored = false;
        }

        public bool RegisterShot()
        {
            bool missed = _shotUnscored && Distance - _lastShotDistance > MissWindow && Combo > 0;
            if (missed)
            {
                Combo = 0;
                UpdateBallsPerShot();
            }

            _shotUnscored = true;
            _lastShotDistance = Distance;
            return missed;
        }

        public void RecordPane()
        {
            PanesBroken++;
            Combo++;
            if (Combo > MaxCombo)
                MaxCombo = Combo;
            _shotUnscored = false;
            UpdateBallsPerShot();
        }

        public void LoseLife()
        {
            if (Lives > 0)
                Lives--;
            Combo = 0;
            UpdateBallsPerShot();
        }

        /// <summary>A long combo throws more balls at once: 2 from x8, 3 from x20, 4 from x40.</summary>
        private void UpdateBallsPerShot() =>
            _comboBallsPerShot = Combo >= 40 ? 4 : Combo >= 20 ? 3 : Combo >= 8 ? 2 : 1;

        public void End()
        {
            IsRunning = false;
            ClearPower();
            MomentSecondsLeft = 0f;
        }

        public Enums.PowerUp ActivePower { get; private set; }
        public float PowerSecondsLeft { get; private set; }
        public float BaseTimeScale => Mathf.Min(
            ActivePower == Enums.PowerUp.SlowMotion ? Constants.RunConstants.SlowMotionScale : 1f,
            MomentSecondsLeft > 0f ? Constants.RunConstants.MomentScale : 1f);

        public float MomentSecondsLeft { get; private set; }

        public void StartMoment(float realSeconds) => MomentSecondsLeft = Mathf.Max(MomentSecondsLeft, realSeconds);

        public bool TickMoment(float realSeconds)
        {
            if (MomentSecondsLeft <= 0f || IsPaused)
                return false;

            MomentSecondsLeft -= realSeconds;
            if (MomentSecondsLeft > 0f)
                return false;

            MomentSecondsLeft = 0f;
            return true;
        }

        public void ActivatePower(Enums.PowerUp power, float seconds)
        {
            ActivePower = power;
            PowerSecondsLeft = seconds;
        }

        public void ClearPower()
        {
            ActivePower = Enums.PowerUp.None;
            PowerSecondsLeft = 0f;
        }

        public bool TickPower(float realSeconds)
        {
            // A shield has no clock: it lasts until a crash uses it.
            if (ActivePower == Enums.PowerUp.None || ActivePower == Enums.PowerUp.Shield || IsPaused)
                return false;

            PowerSecondsLeft -= realSeconds;
            if (PowerSecondsLeft > 0f)
                return false;

            ClearPower();
            return true;
        }

        public void SpendBall()
        {
            if (Balls > 0)
                Balls--;
        }

        public void AddBalls(int count)
        {
            if (count > 0)
                Balls += count;
        }

        public void Advance(float deltaTime)
        {
            Distance += Speed * deltaTime;
            Speed = SpeedNow();
        }

        private float SpeedNow() => _startSpeed
            + Constants.RunConstants.MapSpeedGain * Mathf.Clamp01(Distance / Constants.RunConstants.MapSpeedMetres)
            + Constants.RunConstants.RunSpeedGain * Mathf.Clamp01(RunDistance / Constants.RunConstants.RunSpeedMetres);


        public void RecordCrystal() => CrystalsBroken++;

        public int BossesDefeated { get; private set; }

        public void RecordBoss() => BossesDefeated++;

        /// <summary>Folds the finished run into the saved records and totals.</summary>
        public void CompleteRun()
        {
            SD_ShardlineProgress progress = Progress;
            // The score is what this run covered, wherever on the map it began.
            LastRunWasBest = RunDistance > progress.BestDistance;
            if (LastRunWasBest)
                progress.BestDistance = RunDistance;
            if (MaxCombo > progress.BestCombo)
                progress.BestCombo = MaxCombo;
            progress.TotalRuns++;
            progress.TotalDistance += RunDistance;
            progress.TotalPanes    += PanesBroken;
            progress.TotalCrystals += CrystalsBroken;
            if (EndedByCrash)
                progress.TotalCrashes++;
        }
    }
}
