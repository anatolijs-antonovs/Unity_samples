using UnityEngine;

namespace Misc.Grass {
    [ExecuteAlways]
    public class GrassPointGenerator : MonoBehaviour {
        [SerializeField] private MeshFilter surface;
        [SerializeField] private Transform grassVFXTransform;
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private int pointCount = 1000;
        [SerializeField] private float clearanceRadius = 0.3f;
        [SerializeField, Range(0f, 90f)] private float maxSlopeAngle = 45f;

        [SerializeField, HideInInspector] private Vector3[] points;
        
        [SerializeField] private GrassPositionsAsset positionsAsset;

        [ContextMenu("Generate Grass Points")]
        public void Generate() {
            if (!surface || !surface.sharedMesh) return;

            var mesh = surface.sharedMesh;
            var vertices = mesh.vertices;
            var triangles = mesh.triangles;

            // Calculate triangles
            
            var cumulativeAreas = new float[triangles.Length / 3];
            var totalArea = 0f;

            for (var i = 0; i < cumulativeAreas.Length; i++) {
                var a = surface.transform.TransformPoint(vertices[triangles[i * 3]]);
                var b = surface.transform.TransformPoint(vertices[triangles[i * 3 + 1]]);
                var c = surface.transform.TransformPoint(vertices[triangles[i * 3 + 2]]);
                
                // check slope angle, skipping if needed
                var normal = Vector3.Cross(b - a, c - a).normalized;
                var slopeAngle = Vector3.Angle(normal, Vector3.up);

                // check for angle
                if (slopeAngle <= maxSlopeAngle) {
                    totalArea += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
                }

                cumulativeAreas[i] = totalArea;
            }

            if (totalArea <= 0f) return;

            var generated = new System.Collections.Generic.List<Vector3>();

            var attempts = 0;
            var maxAttempts = pointCount * 10;

            while (generated.Count < pointCount && attempts < maxAttempts) {
                attempts++;

                var randomArea = Random.value * totalArea;
                var triangleIndex = System.Array.BinarySearch(cumulativeAreas, randomArea);

                if (triangleIndex < 0) triangleIndex = ~triangleIndex;

                var t = triangleIndex * 3;

                var a = vertices[triangles[t]];
                var b = vertices[triangles[t + 1]];
                var c = vertices[triangles[t + 2]];

                // Random dot inside triangle
                var r1 = Mathf.Sqrt(Random.value);
                var r2 = Random.value;
                
                // local vector against surface
                var localPoint =
                    (1f - r1) * a +
                    r1 * (1f - r2) * b +
                    r1 * r2 * c;
                
                // global vector, required since Physics.CheckSphere works with global coordinates system only
                Vector3 worldPoint =
                    surface.transform.TransformPoint(localPoint);
                
                // check for obstacle
                if (Physics.CheckSphere(worldPoint, clearanceRadius, obstacleMask, QueryTriggerInteraction.Ignore)) {
                    continue;
                }
                
                // new local vector against parent container of the grass, will be used in VFX Graph
                var vfxLocalPoint =
                    grassVFXTransform.InverseTransformPoint(worldPoint);
                generated.Add(vfxLocalPoint);
            }

            points = generated.ToArray();
            
#if UNITY_EDITOR
            if (positionsAsset) {
                positionsAsset.positions = points;

                UnityEditor.EditorUtility.SetDirty(positionsAsset);
                UnityEditor.AssetDatabase.SaveAssets();

                Debug.Log($"Saved {points.Length} grass positions.");
            }
#endif

            Debug.Log($"Generated {points.Length} grass points in {attempts} attempts.");
        }

        // Enable gizmos to see generated points
        private void OnDrawGizmosSelected() {
            if (points == null) return;

            Gizmos.color = Color.red;
            foreach (var point in points) Gizmos.DrawSphere(
                grassVFXTransform.TransformPoint(point),
                0.05f);
        }
    }
}