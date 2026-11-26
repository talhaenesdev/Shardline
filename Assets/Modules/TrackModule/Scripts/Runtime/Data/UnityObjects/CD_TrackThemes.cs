using System.Collections.Generic;
using Modules.TrackModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.TrackModule.Data.UnityObjects
{
    [CreateAssetMenu(fileName = "CD_TrackThemes", menuName = "Shardline/Track/CD_TrackThemes")]
    public class CD_TrackThemes : ScriptableObject
    {
        [Tooltip("Travelled in order along the track, then from the top again.")]
        public List<TrackThemeCVO> Themes = new();

        [Tooltip("How many metres each theme spans, its blend into the next included.")]
        [Min(20f)] public float ThemeLength = 220f;

        [Tooltip("How much of each theme's span is spent blending into the next one, 0 to 1. " +
                 "High values keep the world always slowly changing colour.")]
        [Range(0f, 1f)] public float BlendShare = 0.7f;
    }
}
