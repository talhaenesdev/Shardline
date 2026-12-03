using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using FlowIoC.ConsoleModule;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Shared.Data.UnityObjects;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Writes the best distance, mute and graphics quality into the shared RD_GameplayRecord.</summary>
    internal class PublishGameplayRecordCommand : Command
    {
        [Inject] private IRunModel             _runModel      { get; set; }
        [Inject] private IAudioFeedbackModel   _audioModel    { get; set; }
        [Inject] private IGraphicsQualityModel _qualityModel  { get; set; }
        [Inject] private ISharedDataModel      _sharedData    { get; set; }

        public override void Execute()
        {
            RD_GameplayRecord record = _sharedData.GetScriptable<RD_GameplayRecord>();
            if (record == null)
            {
                FlowLogger.LogError("PublishGameplayRecordCommand - no RD_GameplayRecord is filed as shared; file it on GameplaySystemRoot.");
                return;
            }

            record.BestDistance = _runModel.BestDistance;
            record.IsMuted = _audioModel.IsMuted;
            record.IsVibrationOn = _audioModel.IsVibrationOn;
            record.IsCameraMotionOn = _audioModel.IsCameraMotionOn;
            record.GraphicsQuality = _qualityModel.Level;
        }
    }
}
