using UnityEngine;

namespace Misc.Grass {
    [CreateAssetMenu(
        fileName = "GrassPositions",
        menuName = "Scriptable Objects/Grass Positions")]
    public class GrassPositionsAsset : ScriptableObject
    {
        public Vector3[] positions;
    }
}