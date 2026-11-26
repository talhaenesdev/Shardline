namespace Modules.GameplayModule.Models
{
    internal interface IGraphicsQualityModel
    {
        int Level { get; }
        void Cycle();
    }
}
