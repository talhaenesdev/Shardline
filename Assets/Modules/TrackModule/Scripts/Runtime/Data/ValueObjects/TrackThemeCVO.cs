using System;
using Modules.TrackModule.Enums;
using UnityEngine;

namespace Modules.TrackModule.Data.ValueObjects
{
    /// <summary>One colour theme of the track: what the structures wear and what the air looks like.</summary>
    [Serializable]
    public class TrackThemeCVO
    {
        public string Name = "Dawn";

        /// <summary>What the zone is built of: its segments come from this district's set.</summary>
        public District District;

        [Header("Structures")]
        public Color Ground = new(0.92f, 0.95f, 0.95f);
        public Color Accent = new(0.45f, 0.82f, 0.72f);
        [ColorUsage(false, true)] public Color Glow = new(0.3f, 1.6f, 1.5f);
        public Color Cloud = new(0.9f, 0.93f, 0.97f);

        [Header("Glass")]
        [Tooltip("The edge glow of the plain glass panes spawned in this zone, picked to stand out against it.")]
        [ColorUsage(false, true)] public Color Glass = new(0.15f, 2.3f, 3.6f);

        [Header("Air")]
        public Color Sky = new(0.62f, 0.82f, 0.92f);
        public Color AmbientSky = new(0.75f, 0.88f, 0.95f);
        public Color AmbientEquator = new(0.7f, 0.82f, 0.86f);
        public Color AmbientGround = new(0.45f, 0.55f, 0.6f);
        public Color Sun = new(1f, 0.97f, 0.92f);

        /// <summary>Writes <paramref name="from"/> blended towards <paramref name="to"/> into this one.</summary>
        public void Blend(TrackThemeCVO from, TrackThemeCVO to, float t)
        {
            Name = t < 0.5f ? from.Name : to.Name;
            District = t < 0.5f ? from.District : to.District;
            Ground = Color.Lerp(from.Ground, to.Ground, t);
            Accent = Color.Lerp(from.Accent, to.Accent, t);
            Glow = Color.Lerp(from.Glow, to.Glow, t);
            Cloud = Color.Lerp(from.Cloud, to.Cloud, t);
            Glass = Color.Lerp(from.Glass, to.Glass, t);
            Sky = Color.Lerp(from.Sky, to.Sky, t);
            AmbientSky = Color.Lerp(from.AmbientSky, to.AmbientSky, t);
            AmbientEquator = Color.Lerp(from.AmbientEquator, to.AmbientEquator, t);
            AmbientGround = Color.Lerp(from.AmbientGround, to.AmbientGround, t);
            Sun = Color.Lerp(from.Sun, to.Sun, t);
        }
    }
}
