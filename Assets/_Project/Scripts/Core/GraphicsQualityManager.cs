using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace DesiRacer.Core
{
    public class GraphicsQualityManager : MonoBehaviour
    {
        public GraphicsPreset CurrentPreset { get; private set; } = GraphicsPreset.Medium;

        private Light _sunLight;
        private Volume _postProcessVolume;

        public void Initialize(Light sunLight, Volume postProcessVolume)
        {
            _sunLight = sunLight;
            _postProcessVolume = postProcessVolume;

            int saved = SaveManager.Data.graphicsPreset;
            if (!Enum.IsDefined(typeof(GraphicsPreset), saved))
            {
                saved = DetectRecommendedPreset();
            }

            ApplyPreset((GraphicsPreset)saved, false);
        }

        public static int DetectRecommendedPreset()
        {
            int ramMb = SystemInfo.systemMemorySize;
            if (ramMb <= 4200) return (int)GraphicsPreset.Low;
            if (ramMb <= 7000) return (int)GraphicsPreset.Medium;
            return (int)GraphicsPreset.High;
        }

        public void ApplyPreset(GraphicsPreset preset, bool persist = true)
        {
            CurrentPreset = preset;
            if (persist)
            {
                SaveManager.Data.graphicsPreset = (int)preset;
                SaveManager.Save();
            }

            QualitySettings.vSyncCount = 0;

            switch (preset)
            {
                case GraphicsPreset.Low:
                    Application.targetFrameRate = 30;
                    QualitySettings.shadowDistance = 0f;
                    QualitySettings.shadows = ShadowQuality.Disable;
                    QualitySettings.antiAliasing = 0;
                    QualitySettings.lodBias = 0.7f;
                    QualitySettings.pixelLightCount = 1;
                    TrySetUrpRenderScale(0.75f);
                    if (_sunLight != null) _sunLight.shadows = LightShadows.None;
                    if (_postProcessVolume != null) _postProcessVolume.weight = 0.0f;
                    break;

                case GraphicsPreset.Medium:
                    Application.targetFrameRate = 60;
                    QualitySettings.shadowDistance = 65f;
                    QualitySettings.shadows = ShadowQuality.HardOnly;
                    QualitySettings.antiAliasing = 2;
                    QualitySettings.lodBias = 1.0f;
                    QualitySettings.pixelLightCount = 2;
                    TrySetUrpRenderScale(0.9f);
                    if (_sunLight != null) _sunLight.shadows = LightShadows.Soft;
                    if (_postProcessVolume != null) _postProcessVolume.weight = 0.75f;
                    break;

                case GraphicsPreset.High:
                    Application.targetFrameRate = 60;
                    QualitySettings.shadowDistance = 115f;
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.antiAliasing = 4;
                    QualitySettings.lodBias = 1.5f;
                    QualitySettings.pixelLightCount = 4;
                    TrySetUrpRenderScale(1.0f);
                    if (_sunLight != null) _sunLight.shadows = LightShadows.Soft;
                    if (_postProcessVolume != null) _postProcessVolume.weight = 1.0f;
                    break;
            }

            Debug.Log($"[GraphicsQuality] Applied preset: {preset} (Target FPS: {Application.targetFrameRate})");
        }

        private void TrySetUrpRenderScale(float scale)
        {
            // Reflection keeps code compilable in both URP and Built-In RP without hard type errors.
            try
            {
                var rp = GraphicsSettings.currentRenderPipeline;
                if (rp == null) return;

                PropertyInfo renderScaleProp = rp.GetType().GetProperty("renderScale", BindingFlags.Public | BindingFlags.Instance);
                if (renderScaleProp != null && renderScaleProp.CanWrite)
                {
                    renderScaleProp.SetValue(rp, Mathf.Clamp(scale, 0.5f, 1.25f));
                }

                PropertyInfo msaaProp = rp.GetType().GetProperty("msaaSampleCount", BindingFlags.Public | BindingFlags.Instance);
                if (msaaProp != null && msaaProp.CanWrite)
                {
                    int msaa = scale >= 1.0f ? 4 : (scale >= 0.85f ? 2 : 1);
                    msaaProp.SetValue(rp, msaa);
                }
            }
            catch
            {
                // Ignore cleanly when pipeline asset is read-only or not URP
            }
        }
    }
}
