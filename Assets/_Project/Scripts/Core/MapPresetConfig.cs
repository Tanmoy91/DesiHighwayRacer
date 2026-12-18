using System;
using UnityEngine;

namespace DesiRacer.Core
{
    [Serializable]
    public class MapPreset
    {
        public MapVibe vibe;
        public string displayName;
        public string highwaySignText;
        public Color skyTop;
        public Color skyMid;
        public Color skyHorizon;
        public Color groundColor;
        public Color sunColor;
        public Vector3 sunEuler;
        public float sunIntensity;
        public float skyExposure;
        public float sunSize;
        public float starIntensity;
        public Color ambientSky;
        public Color ambientEquator;
        public Color ambientGround;
        public Color fogColor;
        public float fogDensity;
        public Color roadColor;
        public float roadSmoothness;
        public Color dividerColor;
        public Color terrainColor;
        public Color foliageColor;
        public Color lampLightColor;
        public float lampIntensity;
        public bool enableRain;
        public bool twoWayTrafficDefault;
    }

    public static class MapPresetConfig
    {
        public static MapPreset GetPreset(MapVibe vibe)
        {
            switch (vibe)
            {
                case MapVibe.MonsoonNight:
                    return new MapPreset
                    {
                        vibe = MapVibe.MonsoonNight,
                        displayName = "Monsoon Night Flyover",
                        highwaySignText = "HOWRAH EXPRESSWAY  8 KM",
                        skyTop = new Color(0.03f, 0.05f, 0.14f),
                        skyMid = new Color(0.07f, 0.14f, 0.28f),
                        skyHorizon = new Color(0.18f, 0.28f, 0.45f),
                        groundColor = new Color(0.02f, 0.03f, 0.06f),
                        sunColor = new Color(0.65f, 0.78f, 1.0f),
                        sunEuler = new Vector3(24f, -15f, 0f),
                        sunIntensity = 0.65f,
                        skyExposure = 0.95f,
                        sunSize = 0.045f,
                        starIntensity = 0.35f,
                        ambientSky = new Color(0.12f, 0.18f, 0.32f),
                        ambientEquator = new Color(0.10f, 0.13f, 0.22f),
                        ambientGround = new Color(0.04f, 0.05f, 0.08f),
                        fogColor = new Color(0.08f, 0.14f, 0.24f),
                        fogDensity = 0.0085f,
                        roadColor = new Color(0.10f, 0.11f, 0.14f),
                        roadSmoothness = 0.86f, // glossy wet asphalt reflections
                        dividerColor = new Color(0.32f, 0.34f, 0.40f),
                        terrainColor = new Color(0.06f, 0.09f, 0.12f),
                        foliageColor = new Color(0.06f, 0.16f, 0.12f),
                        lampLightColor = new Color(1.0f, 0.72f, 0.32f),
                        lampIntensity = 4.2f,
                        enableRain = true,
                        twoWayTrafficDefault = false
                    };

                case MapVibe.FoggyPahari:
                    return new MapPreset
                    {
                        vibe = MapVibe.FoggyPahari,
                        displayName = "Foggy Pahari Road",
                        highwaySignText = "DARJEELING PASS  14 KM",
                        skyTop = new Color(0.28f, 0.42f, 0.56f),
                        skyMid = new Color(0.58f, 0.68f, 0.76f),
                        skyHorizon = new Color(0.84f, 0.88f, 0.90f),
                        groundColor = new Color(0.18f, 0.22f, 0.22f),
                        sunColor = new Color(1.0f, 0.96f, 0.86f),
                        sunEuler = new Vector3(19f, 22f, 0f),
                        sunIntensity = 1.15f,
                        skyExposure = 1.05f,
                        sunSize = 0.06f,
                        starIntensity = 0.0f,
                        ambientSky = new Color(0.52f, 0.60f, 0.68f),
                        ambientEquator = new Color(0.45f, 0.50f, 0.54f),
                        ambientGround = new Color(0.18f, 0.22f, 0.18f),
                        fogColor = new Color(0.76f, 0.82f, 0.85f),
                        fogDensity = 0.0115f,
                        roadColor = new Color(0.22f, 0.23f, 0.25f),
                        roadSmoothness = 0.52f,
                        dividerColor = new Color(0.55f, 0.54f, 0.50f),
                        terrainColor = new Color(0.20f, 0.31f, 0.22f),
                        foliageColor = new Color(0.10f, 0.24f, 0.14f),
                        lampLightColor = new Color(1.0f, 0.86f, 0.55f),
                        lampIntensity = 2.0f,
                        enableRain = false,
                        twoWayTrafficDefault = true
                    };

                case MapVibe.GoldenSunset:
                default:
                    return new MapPreset
                    {
                        vibe = MapVibe.GoldenSunset,
                        displayName = "Golden Sunset Highway",
                        highwaySignText = "NH-19 EXPRESSWAY  12 KM",
                        skyTop = new Color(0.14f, 0.08f, 0.34f),
                        skyMid = new Color(0.74f, 0.26f, 0.38f),
                        skyHorizon = new Color(1.0f, 0.56f, 0.20f),
                        groundColor = new Color(0.14f, 0.08f, 0.10f),
                        sunColor = new Color(1.0f, 0.72f, 0.38f),
                        sunEuler = new Vector3(11f, -12f, 0f),
                        sunIntensity = 1.95f,
                        skyExposure = 1.18f,
                        sunSize = 0.095f,
                        starIntensity = 0.0f,
                        ambientSky = new Color(0.46f, 0.25f, 0.42f),
                        ambientEquator = new Color(0.78f, 0.42f, 0.28f),
                        ambientGround = new Color(0.20f, 0.11f, 0.12f),
                        fogColor = new Color(0.88f, 0.46f, 0.32f),
                        fogDensity = 0.0068f,
                        roadColor = new Color(0.14f, 0.13f, 0.16f),
                        roadSmoothness = 0.62f,
                        dividerColor = new Color(0.62f, 0.54f, 0.48f),
                        terrainColor = new Color(0.32f, 0.18f, 0.14f),
                        foliageColor = new Color(0.14f, 0.20f, 0.12f),
                        lampLightColor = new Color(1.0f, 0.68f, 0.26f),
                        lampIntensity = 2.6f,
                        enableRain = false,
                        twoWayTrafficDefault = false
                    };
            }
        }
    }
}
