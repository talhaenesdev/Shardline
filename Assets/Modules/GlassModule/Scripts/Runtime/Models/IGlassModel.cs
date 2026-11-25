using Modules.GlassModule.Data.ValueObjects;

namespace Modules.GlassModule.Models
{
    public interface IGlassModel
    {
        void AddPane(PaneVO pane);

        /// <summary>The pane with this id, or null when no pane registered under it.</summary>
        PaneVO GetPane(int id);

        void BreakPane(int id);
        void RestoreAll();
    }
}
