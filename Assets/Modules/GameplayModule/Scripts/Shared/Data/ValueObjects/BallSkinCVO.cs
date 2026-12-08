using System;
using UnityEngine;

namespace Modules.GameplayModule.Shared.Data.ValueObjects
{
    /// <summary>A look for the balls: its name, what it costs in shards, and its two colours.</summary>
    [Serializable]
    public class BallSkinCVO
    {
        public string Name;
        [Min(0)] public int Price;
        public Color Ball  = Color.white;
        public Color Trail = Color.cyan;
    }
}
