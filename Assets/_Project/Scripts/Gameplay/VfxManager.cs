using UnityEngine;

namespace DesiRacer.Gameplay
{
    /// <summary>
    /// Procedural VFX manager for tire smoke, near-miss sparks, nitro flames, coin bursts & monsoon rain.
    /// Zero external textures required! Initializes cleanly at runtime so particles survive scene reloads.
    /// </summary>
    public class VfxManager : MonoBehaviour
    {
        private ParticleSystem _smokePs;
        private ParticleSystem _sparkPs;
        private ParticleSystem _nitroPs;
        private ParticleSystem _crashPs;
        private ParticleSystem _rainPs;
        private ParticleSystem _coinPs;
        private Transform _followTarget;
        private Material _softParticleMat;
        private bool _initialized;

        public void Initialize(Transform playerTransform)
        {
            _followTarget = playerTransform;
            if (_initialized) return;
            _initialized = true;

            Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (particleShader == null) particleShader = Shader.Find("Particles/Standard Unlit");
            if (particleShader == null) particleShader = Shader.Find("Sprites/Default");

            _softParticleMat = new Material(particleShader);
            MakeTransparent(_softParticleMat);
            Texture2D circle = ProceduralMaterials.CreateSoftCircleTexture(64);
            if (_softParticleMat.HasProperty("_BaseMap")) _softParticleMat.SetTexture("_BaseMap", circle);
            if (_softParticleMat.HasProperty("_MainTex")) _softParticleMat.SetTexture("_MainTex", circle);

            _smokePs = CreateSystem("TireSmoke", new Color(0.92f, 0.88f, 0.86f, 0.50f), 0.7f, 1.3f, 0f, 200);
            _sparkPs = CreateSystem("NearMissSparks", new Color(1.0f, 0.72f, 0.22f, 1.0f), 0.32f, 0.16f, 14f, 180);
            _nitroPs = CreateSystem("NitroFlame", new Color(0.25f, 0.78f, 1.0f, 0.95f), 0.16f, 0.42f, 0f, 150);
            _crashPs = CreateSystem("CrashBurst", new Color(1.0f, 0.45f, 0.10f, 1.0f), 0.65f, 0.55f, 10f, 220);
            _coinPs = CreateSystem("CoinBurst", new Color(1.0f, 0.86f, 0.22f, 1.0f), 0.35f, 0.24f, 2f, 100);
            CreateRainSystem();
        }

        // URP Particles/Unlit defaults to Opaque, which turns the soft-circle sprites into solid squares.
        private static void MakeTransparent(Material m)
        {
            if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
            if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
            if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHATEST_ON");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        private ParticleSystem CreateSystem(string goName, Color startColor, float lifetime, float size, float gravity, int maxParticles)
        {
            var go = new GameObject(goName);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = startColor;
            main.startLifetime = lifetime;
            main.startSize = size;
            main.gravityModifier = gravity * 0.12f;
            main.maxParticles = maxParticles;

            var em = ps.emission;
            em.enabled = false;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = _softParticleMat;
            return ps;
        }

        private void CreateRainSystem()
        {
            var go = new GameObject("MonsoonRain");
            go.transform.SetParent(transform, false);
            _rainPs = go.AddComponent<ParticleSystem>();
            var main = _rainPs.main;
            main.playOnAwake = false;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = new Color(0.75f, 0.86f, 1.0f, 0.48f);
            main.startLifetime = 0.65f;
            main.startSpeed = 0f; // fall speed comes from velocityOverLifetime; Box shape would otherwise push drops forward (+Z)
            main.startSize = 0.12f;
            main.maxParticles = 600;

            var shape = _rainPs.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(36f, 1f, 55f);

            var em = _rainPs.emission;
            em.rateOverTime = 260f;

            var vel = _rainPs.velocityOverLifetime;
            vel.enabled = true;
            vel.y = -32f;
            vel.z = -10f;

            var renderer = _rainPs.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = _softParticleMat;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 6.5f;

            go.SetActive(false);
        }

        public void SetRainEnabled(bool enabled)
        {
            if (_rainPs == null) return;
            _rainPs.gameObject.SetActive(enabled);
            if (enabled) _rainPs.Play();
            else _rainPs.Stop();
        }

        public void ResetEffects()
        {
            if (_smokePs != null) _smokePs.Clear();
            if (_sparkPs != null) _sparkPs.Clear();
            if (_nitroPs != null) _nitroPs.Clear();
            if (_crashPs != null) _crashPs.Clear();
            if (_coinPs != null) _coinPs.Clear();
        }

        private void LateUpdate()
        {
            if (_rainPs != null && _rainPs.gameObject.activeSelf && _followTarget != null)
            {
                _rainPs.transform.position = _followTarget.position + new Vector3(0f, 16f, 22f);
            }
        }

        public void UpdateCarEffects(Vector3 carPos, Transform exL, Transform exR, bool nitroActive, bool drifting, bool braking)
        {
            if ((drifting || braking) && _smokePs != null)
            {
                var p = new ParticleSystem.EmitParams
                {
                    position = carPos + new Vector3(Random.Range(-0.85f, 0.85f), 0.15f, -1.6f),
                    velocity = new Vector3(Random.Range(-1.2f, 1.2f), 0.6f, -3f)
                };
                _smokePs.Emit(p, 1);
            }

            if (nitroActive && _nitroPs != null)
            {
                if (exL != null)
                {
                    _nitroPs.Emit(new ParticleSystem.EmitParams { position = exL.position, velocity = new Vector3(0f, 0f, -14f) }, 2);
                }
                if (exR != null)
                {
                    _nitroPs.Emit(new ParticleSystem.EmitParams { position = exR.position, velocity = new Vector3(0f, 0f, -14f) }, 2);
                }
            }
        }

        public void PlayNearMissSparks(Vector3 worldPos)
        {
            if (_sparkPs == null) return;
            for (int i = 0; i < 20; i++)
            {
                var p = new ParticleSystem.EmitParams
                {
                    position = worldPos,
                    velocity = Random.insideUnitSphere * 9f + new Vector3(0f, 3f, -4f)
                };
                _sparkPs.Emit(p, 1);
            }
        }

        public void PlayCoinBurst(Vector3 worldPos)
        {
            if (_coinPs == null) return;
            for (int i = 0; i < 10; i++)
            {
                var p = new ParticleSystem.EmitParams
                {
                    position = worldPos,
                    velocity = Random.insideUnitSphere * 4.5f + Vector3.up * 2.5f
                };
                _coinPs.Emit(p, 1);
            }
        }

        public void PlayCrash(Vector3 worldPos)
        {
            if (_crashPs == null) return;
            for (int i = 0; i < 38; i++)
            {
                var p = new ParticleSystem.EmitParams
                {
                    position = worldPos,
                    velocity = Random.insideUnitSphere * 12f + Vector3.up * 4f
                };
                _crashPs.Emit(p, 1);
            }
        }
    }
}
