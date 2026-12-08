using UnityEngine;
using UnityEngine.VFX;

namespace Misc.Grass {
    [RequireComponent(typeof(VisualEffect))]
    public class GrassVFXLoader : MonoBehaviour
    {
        [SerializeField] private GrassPositionsAsset positionsAsset;

        private VisualEffect vfx;
        private GraphicsBuffer positionBuffer;

        private static readonly int positionsID = Shader.PropertyToID("GrassPositions");
        private static readonly int countID = Shader.PropertyToID("GrassCount");

        private void Start() {
            if (!positionsAsset || positionsAsset.positions == null || positionsAsset.positions.Length == 0) {
                Debug.LogWarning("No grass positions found.", this);
                return;
            }
            Debug.Log("GrassVFXLoader start");
            vfx = GetComponent<VisualEffect>();
            var count = positionsAsset.positions.Length;

            positionBuffer = new GraphicsBuffer(
                GraphicsBuffer.Target.Structured,
                count,
                sizeof(float) * 3
            );

            positionBuffer.SetData(positionsAsset.positions);
            
            
            vfx.SetGraphicsBuffer(positionsID, positionBuffer);
            vfx.SetInt(countID, count);
            vfx.Reinit();
        }

        private void OnDestroy() {
            positionBuffer?.Release();
            positionBuffer = null;
        }
    }
}