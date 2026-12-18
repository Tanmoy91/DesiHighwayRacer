using System.Collections.Generic;
using UnityEngine;
using DesiRacer.Core;

namespace DesiRacer.Gameplay
{
    public class VehicleVisualRefs
    {
        public Transform visualRoot;
        public List<Transform> spinWheels = new List<Transform>();
        public List<Transform> steerWheels = new List<Transform>();
        public Renderer[] bodyRenderers;
        public Material paintMaterial;
        public Material accentMaterial;
        public Transform exhaustLeft;
        public Transform exhaustRight;
        // Materials created for this car; destroyed together with the visual so they don't leak.
        public List<Material> ownedMaterials = new List<Material>();
    }

    /// <summary>
    /// Builds crisp, stylized low-poly vehicles using scaled primitives & glossy PBR materials.
    /// Swap in Asset Store / Blender FBX prefabs later without changing gameplay code.
    /// </summary>
    public static class ProceduralVehicleBuilder
    {
        // Traffic spawns constantly; building ~10 new materials per vehicle leaked memory and broke batching.
        private static readonly Dictionary<string, Material> _trafficMatCache = new Dictionary<string, Material>();

        private static Material TM(string key, Color baseColor, float metallic, float smoothness, bool enableEmission = false, Color emissionColor = default, float emissionIntensity = 0f)
        {
            if (_trafficMatCache.TryGetValue(key, out var cached) && cached != null) return cached;
            var m = ProceduralMaterials.CreatePBR(baseColor, metallic, smoothness, enableEmission, emissionColor, emissionIntensity);
            _trafficMatCache[key] = m;
            return m;
        }

        public static VehicleVisualRefs BuildPlayerCar(Transform parent, CarSpec spec)
        {
            var refs = new VehicleVisualRefs();
            GameObject root = new GameObject("CarVisual");
            root.transform.SetParent(parent, false);
            refs.visualRoot = root.transform;

            var bodyMat = ProceduralMaterials.CreatePBR(spec.bodyColor, 0.78f, 0.92f);
            var accentMat = ProceduralMaterials.CreatePBR(spec.accentColor, 0.35f, 0.72f);
            var glassMat = ProceduralMaterials.CreatePBR(new Color(0.05f, 0.08f, 0.14f), 0.65f, 0.96f);
            var rubberMat = ProceduralMaterials.CreatePBR(new Color(0.08f, 0.08f, 0.09f), 0.05f, 0.28f);
            var rimMat = ProceduralMaterials.CreatePBR(new Color(0.84f, 0.86f, 0.90f), 0.92f, 0.85f);
            var headLightMat = ProceduralMaterials.CreatePBR(Color.white, 0.1f, 0.9f, true, new Color(1.0f, 0.94f, 0.76f), 4.0f);
            var tailLightMat = ProceduralMaterials.CreatePBR(new Color(0.8f, 0.05f, 0.05f), 0.1f, 0.9f, true, new Color(1.0f, 0.12f, 0.10f), 4.6f);
            var underbodyMat = ProceduralMaterials.CreatePBR(new Color(0.05f, 0.05f, 0.06f), 0.25f, 0.4f);
            refs.ownedMaterials.AddRange(new[] { bodyMat, accentMat, glassMat, rubberMat, rimMat, headLightMat, tailLightMat, underbodyMat });

            refs.paintMaterial = bodyMat;
            refs.accentMaterial = accentMat;

            var bodyList = new List<Renderer>();
            float w = spec.width;
            float l = spec.length;
            float h = spec.height;

            // Lower chassis
            bodyList.Add(AddBox(root.transform, "Chassis", new Vector3(0f, 0.50f, 0f), new Vector3(w, 0.52f, l), bodyMat).GetComponent<Renderer>());
            // Dark diffuser / side skirts
            AddBox(root.transform, "SideSkirt", new Vector3(0f, 0.27f, 0f), new Vector3(w * 1.01f, 0.14f, l * 0.90f), underbodyMat);
            // Tapered sculpted hood & cabin
            bodyList.Add(AddBox(root.transform, "Hood", new Vector3(0f, 0.70f, l * 0.26f), new Vector3(w * 0.90f, 0.20f, l * 0.36f), bodyMat).GetComponent<Renderer>());
            bodyList.Add(AddBox(root.transform, "Cabin", new Vector3(0f, 0.98f, -l * 0.04f), new Vector3(w * 0.80f, h * 0.42f, l * 0.48f), glassMat).GetComponent<Renderer>());
            bodyList.Add(AddBox(root.transform, "Roof", new Vector3(0f, 0.98f + h * 0.21f, -l * 0.06f), new Vector3(w * 0.76f, 0.09f, l * 0.34f), spec.isTaxiStyle ? accentMat : bodyMat).GetComponent<Renderer>());

            // Racing stripe
            if (!spec.isTaxiStyle)
            {
                AddBox(root.transform, "HoodStripe", new Vector3(0f, 0.805f, l * 0.26f), new Vector3(w * 0.16f, 0.02f, l * 0.35f), accentMat);
            }
            else
            {
                // Taxi roof beacon sign
                var beaconMat = ProceduralMaterials.CreatePBR(new Color(1f, 0.9f, 0.4f), 0.1f, 0.6f, true, new Color(1f, 0.82f, 0.25f), 2.5f);
                refs.ownedMaterials.Add(beaconMat);
                AddBox(root.transform, "TaxiSign", new Vector3(0f, 1.38f, -l * 0.04f), new Vector3(0.55f, 0.16f, 0.20f), beaconMat);
            }

            // Headlights & glowing LED brake bar
            AddBox(root.transform, "HeadLightL", new Vector3(-w * 0.34f, 0.56f, l * 0.505f), new Vector3(w * 0.22f, 0.12f, 0.06f), headLightMat);
            AddBox(root.transform, "HeadLightR", new Vector3(w * 0.34f, 0.56f, l * 0.505f), new Vector3(w * 0.22f, 0.12f, 0.06f), headLightMat);
            AddBox(root.transform, "TailLightBar", new Vector3(0f, 0.59f, -l * 0.505f), new Vector3(w * 0.82f, 0.09f, 0.06f), tailLightMat);

            // Side mirrors
            AddBox(root.transform, "MirrorL", new Vector3(-w * 0.51f, 0.86f, l * 0.12f), new Vector3(0.18f, 0.10f, 0.14f), bodyMat);
            AddBox(root.transform, "MirrorR", new Vector3(w * 0.51f, 0.86f, l * 0.12f), new Vector3(0.18f, 0.10f, 0.14f), bodyMat);

            // Rear Spoiler
            if (spec.hasSpoiler)
            {
                AddBox(root.transform, "WingStrutL", new Vector3(-w * 0.30f, 0.90f, -l * 0.44f), new Vector3(0.08f, 0.28f, 0.18f), accentMat);
                AddBox(root.transform, "WingStrutR", new Vector3(w * 0.30f, 0.90f, -l * 0.44f), new Vector3(0.08f, 0.28f, 0.18f), accentMat);
                AddBox(root.transform, "WingBlade", new Vector3(0f, 1.04f, -l * 0.46f), new Vector3(w * 0.94f, 0.06f, 0.28f), accentMat);
            }

            // Exhaust anchor points for nitro flame VFX
            var exL = new GameObject("ExhaustL");
            exL.transform.SetParent(root.transform, false);
            exL.transform.localPosition = new Vector3(-w * 0.26f, 0.30f, -l * 0.53f);
            var exR = new GameObject("ExhaustR");
            exR.transform.SetParent(root.transform, false);
            exR.transform.localPosition = new Vector3(w * 0.26f, 0.30f, -l * 0.53f);
            refs.exhaustLeft = exL.transform;
            refs.exhaustRight = exR.transform;

            // Real headlight spots for sunset/night reflections (lightweight range)
            AddSpotLight(root.transform, new Vector3(-w * 0.34f, 0.58f, l * 0.55f), new Color(1f, 0.95f, 0.80f), 26f, 6f, 44f);
            AddSpotLight(root.transform, new Vector3(w * 0.34f, 0.58f, l * 0.55f), new Color(1f, 0.95f, 0.80f), 26f, 6f, 44f);

            // 4 Wheels (front pair steer + spin)
            float wheelX = w * 0.49f;
            float wheelZ = l * 0.31f;
            float wheelRadius = 0.35f;

            Vector3[] positions =
            {
                new Vector3(-wheelX, wheelRadius, wheelZ),
                new Vector3(wheelX, wheelRadius, wheelZ),
                new Vector3(-wheelX, wheelRadius, -wheelZ),
                new Vector3(wheelX, wheelRadius, -wheelZ)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                var pivot = new GameObject($"WheelPivot_{i}").transform;
                pivot.SetParent(root.transform, false);
                pivot.localPosition = positions[i];
                if (i < 2) refs.steerWheels.Add(pivot);

                var wheelMesh = BuildWheel(pivot, wheelRadius, 0.26f, rubberMat, rimMat);
                refs.spinWheels.Add(wheelMesh);
            }

            refs.bodyRenderers = bodyList.ToArray();
            return refs;
        }

        public static GameObject BuildTrafficVehicle(TrafficVehicleType type, out Vector3 hitboxSize, out float length)
        {
            var root = new GameObject($"Traffic_{type}");
            var glassMat = TM("glassMat", new Color(0.06f, 0.09f, 0.14f), 0.5f, 0.9f);
            var rubberMat = TM("rubberMat", new Color(0.07f, 0.07f, 0.08f), 0.05f, 0.3f);
            var rimMat = TM("rimMat", new Color(0.76f, 0.78f, 0.82f), 0.8f, 0.75f);
            var headMat = TM("headMat", Color.white, 0.1f, 0.9f, true, new Color(1.0f, 0.94f, 0.75f), 2.8f);
            var tailMat = TM("tailMat", new Color(0.8f, 0.05f, 0.05f), 0.1f, 0.9f, true, new Color(1.0f, 0.12f, 0.08f), 3.6f);

            float w = 1.9f, h = 1.5f;
            length = 4.2f;

            switch (type)
            {
                case TrafficVehicleType.AutoRickshaw:
                    w = 1.38f; h = 1.72f; length = 2.65f;
                    var autoYellow = TM("autoYellow", new Color(0.98f, 0.76f, 0.06f), 0.25f, 0.65f);
                    var autoGreen = TM("autoGreen", new Color(0.08f, 0.44f, 0.19f), 0.25f, 0.65f);
                    var canopy = TM("canopy", new Color(0.12f, 0.12f, 0.14f), 0.05f, 0.25f);
                    AddBox(root.transform, "Lower", new Vector3(0f, 0.52f, 0f), new Vector3(w, 0.60f, length), autoGreen);
                    AddBox(root.transform, "MidBand", new Vector3(0f, 0.88f, -0.05f), new Vector3(w * 0.98f, 0.22f, length * 0.90f), autoYellow);
                    AddBox(root.transform, "Canopy", new Vector3(0f, 1.50f, -0.18f), new Vector3(w * 0.96f, 0.24f, length * 0.76f), canopy);
                    AddBox(root.transform, "Windshield", new Vector3(0f, 1.24f, length * 0.26f), new Vector3(w * 0.80f, 0.44f, 0.12f), glassMat);
                    AddBox(root.transform, "HeadLight", new Vector3(0f, 0.58f, length * 0.51f), new Vector3(0.28f, 0.18f, 0.08f), headMat);
                    AddBox(root.transform, "TailL", new Vector3(-w * 0.36f, 0.52f, -length * 0.51f), new Vector3(0.18f, 0.12f, 0.06f), tailMat);
                    AddBox(root.transform, "TailR", new Vector3(w * 0.36f, 0.52f, -length * 0.51f), new Vector3(0.18f, 0.12f, 0.06f), tailMat);
                    BuildWheelAt(root.transform, new Vector3(0f, 0.26f, length * 0.36f), 0.26f, 0.18f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(-w * 0.46f, 0.26f, -length * 0.34f), 0.26f, 0.18f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(w * 0.46f, 0.26f, -length * 0.34f), 0.26f, 0.18f, rubberMat, rimMat);
                    break;

                case TrafficVehicleType.HighwayBus:
                    w = 2.48f; h = 3.15f; length = 9.2f;
                    var busBody = TM("busBody", new Color(0.14f, 0.44f, 0.82f), 0.35f, 0.72f);
                    var busStripe = TM("busStripe", new Color(0.98f, 0.78f, 0.18f), 0.25f, 0.65f);
                    AddBox(root.transform, "BusShell", new Vector3(0f, 1.65f, 0f), new Vector3(w, 2.65f, length), busBody);
                    AddBox(root.transform, "Stripe", new Vector3(0f, 1.08f, 0f), new Vector3(w * 1.01f, 0.30f, length * 1.005f), busStripe);
                    AddBox(root.transform, "Windows", new Vector3(0f, 2.08f, 0f), new Vector3(w * 1.015f, 0.78f, length * 0.90f), glassMat);
                    AddBox(root.transform, "HeadL", new Vector3(-w * 0.36f, 0.78f, length * 0.505f), new Vector3(0.42f, 0.22f, 0.08f), headMat);
                    AddBox(root.transform, "HeadR", new Vector3(w * 0.36f, 0.78f, length * 0.505f), new Vector3(0.42f, 0.22f, 0.08f), headMat);
                    AddBox(root.transform, "TailL", new Vector3(-w * 0.36f, 0.82f, -length * 0.505f), new Vector3(0.42f, 0.24f, 0.08f), tailMat);
                    AddBox(root.transform, "TailR", new Vector3(w * 0.36f, 0.82f, -length * 0.505f), new Vector3(0.42f, 0.24f, 0.08f), tailMat);
                    BuildWheelAt(root.transform, new Vector3(-w * 0.48f, 0.48f, length * 0.30f), 0.48f, 0.32f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(w * 0.48f, 0.48f, length * 0.30f), 0.48f, 0.32f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(-w * 0.48f, 0.48f, -length * 0.30f), 0.48f, 0.32f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(w * 0.48f, 0.48f, -length * 0.30f), 0.48f, 0.32f, rubberMat, rimMat);
                    break;

                case TrafficVehicleType.DesiPickup:
                    w = 2.15f; h = 2.65f; length = 6.2f;
                    var cabMat = TM("cabMat", new Color(0.92f, 0.34f, 0.12f), 0.35f, 0.65f);
                    var tarpMat = TM("tarpMat", new Color(0.18f, 0.44f, 0.28f), 0.08f, 0.32f);
                    var bedMat = TM("bedMat", new Color(0.88f, 0.72f, 0.22f), 0.2f, 0.5f);
                    AddBox(root.transform, "Cab", new Vector3(0f, 1.18f, length * 0.28f), new Vector3(w * 0.92f, 1.48f, length * 0.34f), cabMat);
                    AddBox(root.transform, "Windshield", new Vector3(0f, 1.45f, length * 0.45f), new Vector3(w * 0.80f, 0.55f, 0.10f), glassMat);
                    AddBox(root.transform, "CargoFrame", new Vector3(0f, 1.05f, -length * 0.14f), new Vector3(w, 1.12f, length * 0.62f), bedMat);
                    AddBox(root.transform, "CargoTarp", new Vector3(0f, 1.98f, -length * 0.14f), new Vector3(w * 0.96f, 0.92f, length * 0.60f), tarpMat);
                    AddBox(root.transform, "HeadL", new Vector3(-w * 0.32f, 0.72f, length * 0.455f), new Vector3(0.32f, 0.18f, 0.08f), headMat);
                    AddBox(root.transform, "HeadR", new Vector3(w * 0.32f, 0.72f, length * 0.455f), new Vector3(0.32f, 0.18f, 0.08f), headMat);
                    AddBox(root.transform, "TailL", new Vector3(-w * 0.36f, 0.65f, -length * 0.46f), new Vector3(0.32f, 0.16f, 0.08f), tailMat);
                    AddBox(root.transform, "TailR", new Vector3(w * 0.36f, 0.65f, -length * 0.46f), new Vector3(0.32f, 0.16f, 0.08f), tailMat);
                    BuildWheelAt(root.transform, new Vector3(-w * 0.48f, 0.42f, length * 0.28f), 0.42f, 0.28f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(w * 0.48f, 0.42f, length * 0.28f), 0.42f, 0.28f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(-w * 0.48f, 0.42f, -length * 0.28f), 0.42f, 0.28f, rubberMat, rimMat);
                    BuildWheelAt(root.transform, new Vector3(w * 0.48f, 0.42f, -length * 0.28f), 0.42f, 0.28f, rubberMat, rimMat);
                    break;

                case TrafficVehicleType.YellowTaxi:
                    w = 1.88f; h = 1.48f; length = 4.28f;
                    var taxiMat = TM("taxiMat", new Color(0.98f, 0.78f, 0.12f), 0.52f, 0.80f);
                    BuildBasicSedan(root.transform, w, h, length, taxiMat, glassMat, rubberMat, rimMat, headMat, tailMat);
                    break;

                case TrafficVehicleType.CompactHatch:
                default:
                    w = 1.82f; h = 1.40f; length = 3.85f;
                    Color[] palette =
                    {
                        new Color(0.86f, 0.88f, 0.90f),
                        new Color(0.22f, 0.55f, 0.78f),
                        new Color(0.75f, 0.16f, 0.20f),
                        new Color(0.22f, 0.60f, 0.42f),
                        new Color(0.32f, 0.34f, 0.38f)
                    };
                    int hatchIdx = Random.Range(0, palette.Length);
                    var hatchMat = TM("hatch" + hatchIdx, palette[hatchIdx], 0.55f, 0.82f);
                    BuildBasicSedan(root.transform, w, h, length, hatchMat, glassMat, rubberMat, rimMat, headMat, tailMat);
                    break;
            }

            hitboxSize = new Vector3(w * 0.86f, h, length * 0.90f);
            return root;
        }

        private static void BuildBasicSedan(Transform root, float w, float h, float l, Material body, Material glass, Material rubber, Material rim, Material head, Material tail)
        {
            AddBox(root, "Body", new Vector3(0f, 0.56f, 0f), new Vector3(w, 0.60f, l), body);
            AddBox(root, "Cabin", new Vector3(0f, 1.08f, -0.15f), new Vector3(w * 0.82f, h * 0.42f, l * 0.54f), glass);
            AddBox(root, "Roof", new Vector3(0f, 1.38f, -0.15f), new Vector3(w * 0.78f, 0.10f, l * 0.38f), body);
            AddBox(root, "HeadL", new Vector3(-w * 0.33f, 0.60f, l * 0.505f), new Vector3(0.32f, 0.14f, 0.06f), head);
            AddBox(root, "HeadR", new Vector3(w * 0.33f, 0.60f, l * 0.505f), new Vector3(0.32f, 0.14f, 0.06f), head);
            AddBox(root, "TailL", new Vector3(-w * 0.33f, 0.62f, -l * 0.505f), new Vector3(0.34f, 0.14f, 0.06f), tail);
            AddBox(root, "TailR", new Vector3(w * 0.33f, 0.62f, -l * 0.505f), new Vector3(0.34f, 0.14f, 0.06f), tail);
            BuildWheelAt(root, new Vector3(-w * 0.47f, 0.33f, l * 0.30f), 0.33f, 0.22f, rubber, rim);
            BuildWheelAt(root, new Vector3(w * 0.47f, 0.33f, l * 0.30f), 0.33f, 0.22f, rubber, rim);
            BuildWheelAt(root, new Vector3(-w * 0.47f, 0.33f, -l * 0.30f), 0.33f, 0.22f, rubber, rim);
            BuildWheelAt(root, new Vector3(w * 0.47f, 0.33f, -l * 0.30f), 0.33f, 0.22f, rubber, rim);
        }

        private static Transform BuildWheel(Transform pivot, float radius, float width, Material rubber, Material rim)
        {
            var wheelRoot = new GameObject("WheelSpin").transform;
            wheelRoot.SetParent(pivot, false);

            var tire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tire.name = "Tire";
            Object.Destroy(tire.GetComponent<Collider>());
            tire.transform.SetParent(wheelRoot, false);
            tire.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            tire.transform.localScale = new Vector3(radius * 2f, width * 0.5f, radius * 2f);
            tire.GetComponent<Renderer>().sharedMaterial = rubber;

            var hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "Rim";
            Object.Destroy(hub.GetComponent<Collider>());
            hub.transform.SetParent(wheelRoot, false);
            hub.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            hub.transform.localScale = new Vector3(radius * 1.18f, width * 0.53f, radius * 1.18f);
            hub.GetComponent<Renderer>().sharedMaterial = rim;

            return wheelRoot;
        }

        private static void BuildWheelAt(Transform parent, Vector3 localPos, float radius, float width, Material rubber, Material rim)
        {
            var pivot = new GameObject("Wheel").transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = localPos;
            BuildWheel(pivot, radius, width, rubber, rim);
        }

        private static GameObject AddBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static void AddSpotLight(Transform parent, Vector3 localPos, Color col, float range, float intensity, float angle)
        {
            var go = new GameObject("HeadlightSpot");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = col;
            light.range = range;
            light.intensity = intensity;
            light.spotAngle = angle;
            light.shadows = LightShadows.None;
        }
    }
}
