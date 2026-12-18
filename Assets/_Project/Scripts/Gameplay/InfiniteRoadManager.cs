using System.Collections.Generic;
using UnityEngine;
using DesiRacer.Core;

namespace DesiRacer.Gameplay
{
    public class InfiniteRoadManager : MonoBehaviour
    {
        public Transform playerTransform;
        public int segmentCount = 10;
        public float segmentLength = 36f;
        public float roadWidth = 13.6f; // 4 lanes ~3.4m each

        private readonly List<GameObject> _segments = new List<GameObject>();
        private Material _roadMat;
        private Material _lineMat;
        private Material _curbMat;
        private Material _terrainMat;
        private Material _foliageMat;
        private Material _lampBulbMat;
        private Material _poleMat;
        private Material _gantryMat;
        private List<Light> _lampLights = new List<Light>();

        private void Awake()
        {
            BuildSharedMaterials();
            BuildPool();
        }

        private void BuildSharedMaterials()
        {
            Texture2D asphaltTex = ProceduralMaterials.CreateAsphaltTexture(512);
            _roadMat = ProceduralMaterials.CreatePBR(new Color(0.16f, 0.15f, 0.18f), 0.15f, 0.62f);
            if (_roadMat.HasProperty("_BaseMap")) _roadMat.SetTexture("_BaseMap", asphaltTex);
            if (_roadMat.HasProperty("_MainTex")) _roadMat.SetTexture("_MainTex", asphaltTex);
            _roadMat.mainTextureScale = new Vector2(2f, 5f);

            _lineMat = ProceduralMaterials.CreatePBR(new Color(0.95f, 0.90f, 0.72f), 0.0f, 0.4f, true, new Color(1f, 0.92f, 0.65f), 0.45f);
            _curbMat = ProceduralMaterials.CreatePBR(new Color(0.60f, 0.54f, 0.48f), 0.1f, 0.35f);
            _terrainMat = ProceduralMaterials.CreatePBR(new Color(0.32f, 0.18f, 0.14f), 0.0f, 0.18f);
            _foliageMat = ProceduralMaterials.CreatePBR(new Color(0.14f, 0.22f, 0.12f), 0.0f, 0.2f);
            _poleMat = ProceduralMaterials.CreatePBR(new Color(0.24f, 0.25f, 0.28f), 0.75f, 0.55f);
            _lampBulbMat = ProceduralMaterials.CreatePBR(new Color(1f, 0.8f, 0.4f), 0.0f, 0.9f, true, new Color(1.0f, 0.68f, 0.26f), 4.5f);
            _gantryMat = ProceduralMaterials.CreatePBR(new Color(0.06f, 0.38f, 0.22f), 0.2f, 0.55f);
        }

        private void BuildPool()
        {
            for (int i = 0; i < segmentCount; i++)
            {
                var seg = CreateRoadSegment(i);
                seg.transform.SetParent(transform, false);
                seg.transform.position = new Vector3(0f, 0f, (i - 1) * segmentLength);
                _segments.Add(seg);
            }
        }

        private GameObject CreateRoadSegment(int index)
        {
            var seg = new GameObject($"RoadSegment_{index}");

            // Asphalt Surface
            AddBox(seg.transform, "Asphalt", new Vector3(0f, -0.1f, segmentLength * 0.5f), new Vector3(roadWidth, 0.2f, segmentLength), _roadMat);

            // Side shoulders / concrete guardrails
            AddBox(seg.transform, "GuardrailL", new Vector3(-roadWidth * 0.5f - 0.35f, 0.45f, segmentLength * 0.5f), new Vector3(0.7f, 0.9f, segmentLength), _curbMat);
            AddBox(seg.transform, "GuardrailR", new Vector3(roadWidth * 0.5f + 0.35f, 0.45f, segmentLength * 0.5f), new Vector3(0.7f, 0.9f, segmentLength), _curbMat);

            // Outer glowing edge lines
            AddBox(seg.transform, "EdgeL", new Vector3(-roadWidth * 0.47f, 0.01f, segmentLength * 0.5f), new Vector3(0.18f, 0.02f, segmentLength), _lineMat);
            AddBox(seg.transform, "EdgeR", new Vector3(roadWidth * 0.47f, 0.01f, segmentLength * 0.5f), new Vector3(0.18f, 0.02f, segmentLength), _lineMat);

            // Center double yellow median stripe + dashed lane markers
            AddBox(seg.transform, "CenterLine", new Vector3(0f, 0.012f, segmentLength * 0.5f), new Vector3(0.22f, 0.02f, segmentLength), _lineMat);
            for (int d = 0; d < 4; d++)
            {
                float zPos = d * (segmentLength / 4f) + 4.5f;
                AddBox(seg.transform, $"DashL_{d}", new Vector3(-roadWidth * 0.25f, 0.01f, zPos), new Vector3(0.14f, 0.02f, 3.8f), _lineMat);
                AddBox(seg.transform, $"DashR_{d}", new Vector3(roadWidth * 0.25f, 0.01f, zPos), new Vector3(0.14f, 0.02f, 3.8f), _lineMat);
            }

            // Vast stylized sunset desert / coastal ground planes
            AddBox(seg.transform, "GroundL", new Vector3(-75f, -0.35f, segmentLength * 0.5f), new Vector3(136f, 0.4f, segmentLength + 0.2f), _terrainMat);
            AddBox(seg.transform, "GroundR", new Vector3(75f, -0.35f, segmentLength * 0.5f), new Vector3(136f, 0.4f, segmentLength + 0.2f), _terrainMat);

            // Distant stylized hills / dunes for strong silhouette depth
            if (index % 2 == 0)
            {
                AddHill(seg.transform, new Vector3(-42f, 3.2f, 18f), new Vector3(28f, 9f, 28f));
                AddHill(seg.transform, new Vector3(48f, 4.5f, 22f), new Vector3(34f, 12f, 32f));
            }

            // Streetlights (alternating lightweight point lights)
            CreateStreetLamp(seg.transform, -roadWidth * 0.5f - 0.85f, 9f, 1f, index % 2 == 0);
            CreateStreetLamp(seg.transform, roadWidth * 0.5f + 0.85f, 27f, -1f, index % 2 == 1);

            // Palm trees & power towers (sunset highway iconic silhouette!)
            CreateStylizedPalm(seg.transform, new Vector3(-roadWidth * 0.5f - 5.5f, 0f, 14f));
            CreateStylizedPalm(seg.transform, new Vector3(roadWidth * 0.5f + 6.0f, 0f, 30f));

            if (index % 3 == 0)
            {
                CreatePowerTower(seg.transform, new Vector3(22f, 0f, 16f));
            }

            // Overhead green Indian Expressway sign gantry every 4th segment
            if (index % 4 == 2)
            {
                CreateHighwayGantry(seg.transform, 18f);
            }

            return seg;
        }

        private void CreateStreetLamp(Transform parent, float x, float z, float inwardDir, bool addRealLight)
        {
            var pole = new GameObject("StreetLamp");
            pole.transform.SetParent(parent, false);
            pole.transform.localPosition = new Vector3(x, 0f, z);

            AddBox(pole.transform, "Pole", new Vector3(0f, 3.6f, 0f), new Vector3(0.18f, 7.2f, 0.18f), _poleMat);
            AddBox(pole.transform, "Arm", new Vector3(inwardDir * 1.15f, 7.05f, 0f), new Vector3(2.4f, 0.14f, 0.14f), _poleMat);
            AddBox(pole.transform, "Bulb", new Vector3(inwardDir * 2.15f, 6.92f, 0f), new Vector3(0.55f, 0.14f, 0.30f), _lampBulbMat);

            if (addRealLight)
            {
                var lg = new GameObject("LampGlow");
                lg.transform.SetParent(pole.transform, false);
                lg.transform.localPosition = new Vector3(inwardDir * 2.15f, 6.4f, 0f);
                var light = lg.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 19f;
                light.intensity = 2.6f;
                light.color = new Color(1.0f, 0.68f, 0.26f);
                light.shadows = LightShadows.None;
                _lampLights.Add(light);
            }
        }

        private void CreateStylizedPalm(Transform parent, Vector3 pos)
        {
            var tree = new GameObject("Palm");
            tree.transform.SetParent(parent, false);
            tree.transform.localPosition = pos;
            AddBox(tree.transform, "Trunk", new Vector3(0f, 3.6f, 0f), new Vector3(0.32f, 7.2f, 0.32f), _terrainMat);
            for (int f = 0; f < 5; f++)
            {
                var leaf = AddBox(tree.transform, $"Leaf_{f}", new Vector3(0f, 7.15f, 0f), new Vector3(0.55f, 0.10f, 3.2f), _foliageMat);
                leaf.transform.localRotation = Quaternion.Euler(22f, f * 72f, 0f);
                leaf.transform.localPosition += leaf.transform.forward * 1.15f;
            }
        }

        private void CreatePowerTower(Transform parent, Vector3 pos)
        {
            var tower = new GameObject("PowerTower");
            tower.transform.SetParent(parent, false);
            tower.transform.localPosition = pos;
            AddBox(tower.transform, "LegL", new Vector3(-1.1f, 8f, 0f), new Vector3(0.30f, 16f, 0.30f), _poleMat);
            AddBox(tower.transform, "LegR", new Vector3(1.1f, 8f, 0f), new Vector3(0.30f, 16f, 0.30f), _poleMat);
            AddBox(tower.transform, "Bar1", new Vector3(0f, 14.5f, 0f), new Vector3(7.4f, 0.24f, 0.24f), _poleMat);
            AddBox(tower.transform, "Bar2", new Vector3(0f, 11.2f, 0f), new Vector3(5.8f, 0.22f, 0.22f), _poleMat);
        }

        private void CreateHighwayGantry(Transform parent, float z)
        {
            var g = new GameObject("ExpresswayGantry");
            g.transform.SetParent(parent, false);
            g.transform.localPosition = new Vector3(0f, 0f, z);
            AddBox(g.transform, "PillarL", new Vector3(-roadWidth * 0.5f - 1.1f, 3.8f, 0f), new Vector3(0.35f, 7.6f, 0.35f), _poleMat);
            AddBox(g.transform, "PillarR", new Vector3(roadWidth * 0.5f + 1.1f, 3.8f, 0f), new Vector3(0.35f, 7.6f, 0.35f), _poleMat);
            AddBox(g.transform, "Beam", new Vector3(0f, 7.4f, 0f), new Vector3(roadWidth + 2.5f, 0.38f, 0.38f), _poleMat);
            AddBox(g.transform, "SignBoard", new Vector3(0f, 6.75f, 0f), new Vector3(7.6f, 1.85f, 0.22f), _gantryMat);
        }

        private void AddHill(Transform parent, Vector3 localPos, Vector3 localScale)
        {
            var hill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hill.name = "Hill";
            Destroy(hill.GetComponent<Collider>());
            hill.transform.SetParent(parent, false);
            hill.transform.localPosition = localPos;
            hill.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
            hill.transform.localScale = localScale;
            hill.GetComponent<Renderer>().sharedMaterial = _terrainMat;
        }

        private static GameObject AddBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        public void ResetRoad()
        {
            for (int i = 0; i < _segments.Count; i++)
            {
                _segments[i].transform.position = new Vector3(0f, 0f, (i - 1) * segmentLength);
            }
        }

        public void ApplyMapTheme(MapPreset preset)
        {
            ProceduralMaterials.SetMaterialColor(_roadMat, preset.roadColor);
            if (_roadMat.HasProperty("_Smoothness")) _roadMat.SetFloat("_Smoothness", preset.roadSmoothness);
            if (_roadMat.HasProperty("_Glossiness")) _roadMat.SetFloat("_Glossiness", preset.roadSmoothness);

            ProceduralMaterials.SetMaterialColor(_curbMat, preset.dividerColor);
            ProceduralMaterials.SetMaterialColor(_terrainMat, preset.terrainColor);
            ProceduralMaterials.SetMaterialColor(_foliageMat, preset.foliageColor);
            ProceduralMaterials.SetMaterialColor(_lampBulbMat, preset.lampLightColor);
            if (_lampBulbMat.HasProperty("_EmissionColor"))
            {
                _lampBulbMat.SetColor("_EmissionColor", preset.lampLightColor * preset.lampIntensity * 1.4f);
            }

            for (int i = 0; i < _lampLights.Count; i++)
            {
                if (_lampLights[i] == null) continue;
                _lampLights[i].color = preset.lampLightColor;
                _lampLights[i].intensity = preset.lampIntensity;
            }
        }

        private void Update()
        {
            if (playerTransform == null) return;
            float playerZ = playerTransform.position.z;

            for (int i = 0; i < _segments.Count; i++)
            {
                var seg = _segments[i];
                if (seg.transform.position.z + segmentLength < playerZ - segmentLength)
                {
                    float maxZ = float.MinValue;
                    for (int j = 0; j < _segments.Count; j++)
                    {
                        if (_segments[j].transform.position.z > maxZ)
                            maxZ = _segments[j].transform.position.z;
                    }
                    seg.transform.position = new Vector3(0f, 0f, maxZ + segmentLength);
                }
            }
        }
    }
}
