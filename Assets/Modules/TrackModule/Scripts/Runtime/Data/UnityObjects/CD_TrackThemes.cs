using System.Collections.Generic;
using Modules.TrackModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.TrackModule.Data.UnityObjects
{
    [CreateAssetMenu(fileName = "CD_TrackThemes", menuName = "Shardline/Track/CD_TrackThemes")]
    public class CD_TrackThemes : ScriptableObject
    {
        [Tooltip("Played in order along the track, then from the top again.")]
        public List<TrackThemeCVO> Themes = new();

        [Tooltip("How many segments each theme lasts.")]
        [Min(1)] public int SegmentsPerTheme = 12;

        [Tooltip("Over how many metres before a theme change the air blends into the next theme.")]
        [Min(1f)] public float BlendLength = 60f;
    }
}
