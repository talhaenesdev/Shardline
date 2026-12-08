using System.Collections.Generic;
using Modules.GameplayModule.Shared.Data.ValueObjects;
using UnityEngine;

namespace Modules.GameplayModule.Shared.Data.UnityObjects
{
    /// <summary>Every ball skin in the order the collection shows them. The first is free and owned from the start.</summary>
    [CreateAssetMenu(fileName = "CD_BallSkins", menuName = "Shardline/Gameplay/CD_BallSkins")]
    public class CD_BallSkins : ScriptableObject
    {
        public List<BallSkinCVO> Skins = new();
    }
}
