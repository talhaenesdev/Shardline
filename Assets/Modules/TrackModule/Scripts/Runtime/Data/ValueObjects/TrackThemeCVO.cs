using System;
using UnityEngine;

namespace Modules.TrackModule.Data.ValueObjects
{
    /// <summary>One colour theme of the track: what the segments wear and what the air looks like.</summary>
    [Serializable]
    public class TrackThemeCVO
    {
        public string Name = "Morning";

        [Header("Segments")]
        public Color Ground = new(0.91f, 0.96f, 0.96f);
        public Color Accent = new(0.34f, 0.72f, 0.73f);
        [ColorUsage(false, true)] public Color Glow = new(0.16f, 1.4f, 1.65f);

        [Header("Air")]
        public Color Sky = new(0.69f, 0.87f, 0.94f);
        public Color AmbientSky = new(0.72f, 0.88f, 0.95f);
        public Color AmbientEquator = new(0.55f, 0.75f, 0.78f);
        public Color AmbientGround = new(0.26f, 0.38f, 0.4f);
        public Color Sun = new(0.92f, 0.97f, 1f);

        public void CopyFrom(TrackThemeCVO other)
        {
            Name = other.Name;
            Ground = other.Ground;
            Accent = other.Accent;
            Glow = other.Glow;
            Sky = other.Sky;
            AmbientSky = other.AmbientSky;
            AmbientEquator = other.AmbientEquator;
            AmbientGround = other.AmbientGround;
            Sun = other.Sun;
        }

        /// <summary>Writes the air of <paramref name="from"/> blended towards <paramref name="to"/> into this one.</summary>
        public void BlendAir(TrackThemeCVO from, TrackThemeCVO to, float t)
        {
            Sky = Color.Lerp(from.Sky, to.Sky, t);
            AmbientSky = Color.Lerp(from.AmbientSky, to.AmbientSky, t);
            AmbientEquator = Color.Lerp(from.AmbientEquator, to.AmbientEquator, t);
            AmbientGround = Color.Lerp(from.AmbientGround, to.AmbientGround, t);
            Sun = Color.Lerp(from.Sun, to.Sun, t);
        }
    }
}
