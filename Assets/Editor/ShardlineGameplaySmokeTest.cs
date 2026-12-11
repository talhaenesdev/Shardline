#if UNITY_EDITOR
using FlowIoC.BaseModule.Signals;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Entities;
using Modules.GameplayModule.Models;
using UnityEditor;
using UnityEngine;

namespace Shardline.Editor
{
    public static class ShardlineGameplaySmokeTest
    {
        private const string BallPath = "Assets/Modules/ShooterModule/Prefabs/PB_Ball.prefab";
        private const string PanePath = "Assets/Modules/GlassModule/Prefabs/PB_GlassPane.prefab";

        public static void RunBallPaneCollision()
        {
            var ballPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BallPath);
            var panePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PanePath);
            if (ballPrefab == null || panePrefab == null)
                throw new System.InvalidOperationException("Ball or pane prefab is missing.");

            GameObject ball = null;
            GameObject pane = null;
            try
            {
                pane = Object.Instantiate(panePrefab, new Vector3(0f, 2f, 10f), Quaternion.identity);
                ball = Object.Instantiate(ballPrefab, new Vector3(0f, 2f, 0f), Quaternion.identity);

                int hits = 0;
                var hitSignal = new Signal<PaneHitVO>();
                hitSignal.AddListener(_ => hits++);
                pane.GetComponent<GlassPane>().Arm(1, hitSignal);

                var body = ball.GetComponent<Rigidbody>();
                body.useGravity = false;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                body.linearVelocity = Vector3.forward * 40f;
                Physics.SyncTransforms();

                Physics.SyncTransforms();
                if (!Physics.Raycast(ball.transform.position, Vector3.forward, out RaycastHit paneHit,
                        20f, ~0, QueryTriggerInteraction.Collide) || paneHit.collider.gameObject != pane)
                    throw new System.InvalidOperationException("The ball flight path does not intersect the pane collider.");

                pane.SendMessage("OnTriggerEnter", ball.GetComponent<Collider>());

                if (hits != 1)
                    throw new System.InvalidOperationException($"Expected one pane hit, observed {hits}.");

                var run = new RunModel();
                run.Begin(1, 1, 8f, RunModel.MaxLives, 0f);
                run.SpendBall();
                run.End();
                run.Begin(25, 1, 8f, RunModel.MaxLives, 0f);
                if (!run.IsRunning || run.Balls != 25 || run.Distance != 0f)
                    throw new System.InvalidOperationException("Run state did not reset to its initial values.");

                Debug.Log("Shardline gameplay smoke test passed: ball/pane collision and run-state reset are valid.");
            }
            finally
            {
                if (ball != null) Object.DestroyImmediate(ball);
                if (pane != null) Object.DestroyImmediate(pane);
            }
        }
    }
}
#endif
