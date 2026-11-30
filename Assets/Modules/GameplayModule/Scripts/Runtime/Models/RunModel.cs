using UnityEngine;

namespace Modules.GameplayModule.Models
{
    public class RunModel : IRunModel
    {
        private const string BestDistanceKey = "shardline.bestDistance";
        public bool IsTicking { get; set; }
        public bool IsHooked  { get; set; }

        public bool  IsRunning    { get; private set; }
        public int   Balls        { get; private set; }
        public int   BallsPerShot { get; private set; }
        public float Speed        { get; private set; }
        public float Distance     { get; private set; }
        public int   Combo        { get; private set; }
        public float BestDistance { get; private set; } = PlayerPrefs.GetFloat(BestDistanceKey, 0f);
        public bool  LastRunWasBest { get; private set; }

        public void Begin(int balls, int ballsPerShot, float speed)
        {
            IsRunning    = true;
            Balls        = balls;
            BallsPerShot = ballsPerShot;
            Speed        = speed;
            Distance     = 0f;
            Combo        = 0;
            LastRunWasBest = false;
        }

        public void End() => IsRunning = false;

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

        public void Advance(float deltaTime) => Distance += Speed * deltaTime;

        public void AddCombo() => Combo++;

        public void CompleteRun()
        {
            LastRunWasBest = Distance > BestDistance;
            if (!LastRunWasBest)
                return;

            BestDistance = Distance;
            PlayerPrefs.SetFloat(BestDistanceKey, BestDistance);
            PlayerPrefs.Save();
        }
    }
}
