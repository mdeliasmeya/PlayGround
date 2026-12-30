using System.Collections.Generic;
using UnityEngine;

namespace MEYA.BattleRoyale
{
    /// <summary>Deterministic, local-only low-poly test island. It is not network gameplay state.</summary>
    public sealed class MeyaIslandBootstrap : MonoBehaviour
    {
        [SerializeField] private int foliageCount = 36;
        private static readonly Color Grass = new Color(0.20f, 0.39f, 0.22f);
        private static readonly Color Water = new Color(0.08f, 0.31f, 0.39f);
        private static readonly Color Trunk = new Color(0.27f, 0.18f, 0.11f);
        private static readonly Color Canopy = new Color(0.13f, 0.31f, 0.17f);
        private static readonly Color Rock = new Color(0.36f, 0.38f, 0.34f);
        private static readonly Dictionary<Color, Material> Materials = new Dictionary<Color, Material>();

        private void Start()
        {
            if (GameObject.Find("MEYA_Island_Ground") != null) return;
            BuildIsland();
        }

        private void BuildIsland()
        {
            RenderSettings.ambientLight = new Color(0.63f, 0.70f, 0.68f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.58f, 0.72f, 0.72f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 150f;
            RenderSettings.fogEndDistance = 310f;

            CreatePrimitive("MEYA_Ocean", PrimitiveType.Plane, new Vector3(0, -4.5f, 0), new Vector3(90, 1, 90), Water);
            CreatePrimitive("MEYA_Island_Ground", PrimitiveType.Cylinder, new Vector3(0, -5f, 0), new Vector3(135, 5, 135), Rock);
            CreatePrimitive("MEYA_Grassland", PrimitiveType.Plane, Vector3.zero, new Vector3(27, 1, 27), Grass);
            CreatePrimitive("MEYA_Landing_Pad", PrimitiveType.Cylinder, new Vector3(0, 0.14f, 0), new Vector3(9, 0.25f, 9), new Color(0.46f, 0.48f, 0.35f));

            // Landmark shelters: inexpensive primitives, static colliders, shared deterministic layout.
            BuildShelter(new Vector3(34, 0, 26), new Color(0.48f, 0.32f, 0.19f));
            BuildShelter(new Vector3(-42, 0, -31), new Color(0.43f, 0.36f, 0.23f));
            BuildShelter(new Vector3(46, 0, -46), new Color(0.36f, 0.42f, 0.34f));
            BuildRockCluster(new Vector3(-34, 0, 38));
            BuildRockCluster(new Vector3(8, 0, -62));

            var random = new System.Random(2147);
            for (int i = 0; i < Mathf.Clamp(foliageCount, 0, 120); i++)
            {
                float x = (float)(random.NextDouble() * 190 - 95);
                float z = (float)(random.NextDouble() * 190 - 95);
                if (x * x + z * z < 22 * 22 || IsNearShelter(x, z)) continue;
                float h = 2.4f + (float)random.NextDouble() * 2.5f;
                CreatePrimitive("MEYA_Tree_Trunk", PrimitiveType.Cylinder, new Vector3(x, h * 0.30f, z), new Vector3(0.42f, h * 0.30f, 0.42f), Trunk);
                CreatePrimitive("MEYA_Tree_Canopy", PrimitiveType.Sphere, new Vector3(x, h * 0.88f, z), new Vector3(h * 0.39f, h * 0.43f, h * 0.39f), Canopy);
            }

            var sun = new GameObject("MEYA_Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.05f;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        private static void BuildShelter(Vector3 p, Color color)
        {
            CreatePrimitive("MEYA_Shelter", PrimitiveType.Cube, p + new Vector3(0, 1.4f, 0), new Vector3(8, 2.8f, 6), color);
            CreatePrimitive("MEYA_Roof", PrimitiveType.Cube, p + new Vector3(0, 3.05f, 0), new Vector3(8.7f, 0.45f, 6.7f), new Color(0.22f, 0.23f, 0.20f));
            CreatePrimitive("MEYA_Door", PrimitiveType.Cube, p + new Vector3(0, 0.95f, -3.03f), new Vector3(1.35f, 1.9f, 0.12f), new Color(0.20f, 0.16f, 0.12f));
        }

        private static void BuildRockCluster(Vector3 p)
        {
            CreatePrimitive("MEYA_Rock", PrimitiveType.Sphere, p + new Vector3(0, 1f, 0), new Vector3(3.2f, 2f, 2.4f), Rock);
            CreatePrimitive("MEYA_Rock", PrimitiveType.Sphere, p + new Vector3(2.6f, 0.7f, 1.2f), new Vector3(1.8f, 1.4f, 1.7f), Rock);
        }

        private static bool IsNearShelter(float x, float z)
        {
            return (new Vector2(x - 34, z - 26)).sqrMagnitude < 13 * 13 ||
                   (new Vector2(x + 42, z + 31)).sqrMagnitude < 13 * 13 ||
                   (new Vector2(x - 46, z + 46)).sqrMagnitude < 13 * 13;
        }

        private static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            if (!Materials.TryGetValue(color, out Material material))
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                material.color = color;
                Materials.Add(color, material);
            }
            renderer.sharedMaterial = material;
            return go;
        }
    }
}
