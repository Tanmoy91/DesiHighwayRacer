using UnityEngine;

namespace DesiRacer.Gameplay
{
    /// <summary>
    /// Creates glossy PBR materials safely in URP (and falls back cleanly in Built-In RP).
    /// Prevents missing/pink shaders across Unity 6 templates.
    /// </summary>
    public static class ProceduralMaterials
    {
        private static Shader _cachedLitShader;

        public static Shader LitShader
        {
            get
            {
                if (_cachedLitShader == null)
                {
                    _cachedLitShader = Shader.Find("Universal Render Pipeline/Lit");
                    if (_cachedLitShader == null) _cachedLitShader = Shader.Find("Universal Render Pipeline/Simple Lit");
                    if (_cachedLitShader == null) _cachedLitShader = Shader.Find("Standard");
                    if (_cachedLitShader == null) _cachedLitShader = Shader.Find("Unlit/Color");
                    if (_cachedLitShader == null) _cachedLitShader = Shader.Find("Sprites/Default");
                    if (_cachedLitShader == null)
                        Debug.LogError("[ProceduralMaterials] No usable shader found. Run Desi Highway Racer > 1. Build Complete Golden Sunset Scene again (it adds URP shaders to Always Included Shaders).");
                }
                return _cachedLitShader;
            }
        }

        public static Material CreatePBR(Color baseColor, float metallic, float smoothness, bool enableEmission = false, Color emissionColor = default, float emissionIntensity = 0f)
        {
            var mat = new Material(LitShader);

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);

            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);

            // URP clear-coat gloss for sports car paint pop
            if (metallic > 0.3f && smoothness > 0.75f && mat.HasProperty("_ClearCoatMask"))
            {
                mat.SetFloat("_ClearCoatMask", 0.65f);
                if (mat.HasProperty("_ClearCoatSmoothness")) mat.SetFloat("_ClearCoatSmoothness", 0.92f);
            }

            if (enableEmission)
            {
                mat.EnableKeyword("_EMISSION");
                Color finalEm = emissionColor * Mathf.LinearToGammaSpace(Mathf.Max(0.1f, emissionIntensity));
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", finalEm);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }

            return mat;
        }

        public static Texture2D CreateAsphaltTexture(int size = 512)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;

            var rand = new System.Random(1947);
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float streak = Mathf.Sin(y * 0.08f) * 0.015f;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float grain = (float)(rand.NextDouble() - 0.5) * 0.085f;
                    // Subtle tire wear tracks on left/right of tile
                    float wear = (Mathf.Abs(u - 0.28f) < 0.12f || Mathf.Abs(u - 0.72f) < 0.12f) ? -0.045f : 0f;
                    // Neutral-bright texture: it is MULTIPLIED by the road base colour, so a dark texture made the road pitch black.
                    float v = Mathf.Clamp01(0.86f + grain * 1.1f + wear * 2f + streak * 2f);
                    pixels[y * size + x] = new Color(v, v, v * 1.03f, 1f);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(true);
            return tex;
        }

        public static Texture2D CreateSoftCircleTexture(int size = 64)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float half = (size - 1) * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - dist);
                    a = a * a;
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        public static void SetMaterialColor(Material mat, Color color)
        {
            if (mat == null) return;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        }
    }
}
