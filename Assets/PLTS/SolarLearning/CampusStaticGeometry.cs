using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ITPLN.SolarLearning
{
    // Batch rendering only. Keep each original object, transform and collider.
    internal static class CampusStaticGeometry
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BatchArchitecture()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/ITPLNCampusPLTS.unity") return;
            var objects = new List<GameObject>(800);
            var renderers = new List<MeshRenderer>();
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name is not ("Campus Architectural Details" or
                    "ITPLN Campus - Photo Based Approximation" or "Exterior reference finishing" or
                    "PLTS Laboratory Interior" or "Laboratory Video Details")) continue;
                root.GetComponentsInChildren(false, renderers);
                foreach (var r in renderers)
                {
                    if (!r.enabled || r.isPartOfStaticBatch || r.HasPropertyBlock()) continue;
                    var material = r.sharedMaterial;
                    if (!material || material.renderQueue > 2500) continue;
                    bool fixedPart = material.name switch
                    {
                        "Warm ceramic" => r.name == "Resized room ceramic tile",
                        "Light Grey Tile" => r.name == "Veranda ceramic tile",
                        "Dark Windows" => r.name is "Front Window" or "Rear Window" or "Side Window",
                        "Building Ivory" => r.name is "Facade Vertical Fin" or "Window Sill" or "Side Window Sill",
                        _ => false
                    };
                    if (!fixedPart || !r.TryGetComponent<MeshFilter>(out var filter) ||
                        !filter.sharedMesh || !filter.sharedMesh.isReadable || filter.sharedMesh.subMeshCount!=1 ||
                        r.GetComponentInParent<MonoBehaviour>(true) || r.GetComponentInParent<Rigidbody>() ||
                        r.GetComponentInParent<Animator>() || r.GetComponentInParent<Animation>()) continue;
                    objects.Add(r.gameObject);
                }
            }
            if (objects.Count>1) StaticBatchingUtility.Combine(objects.ToArray(), null);
        }
    }
}
