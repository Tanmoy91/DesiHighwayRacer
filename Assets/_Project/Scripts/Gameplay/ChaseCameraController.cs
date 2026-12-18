using UnityEngine;
using DesiRacer.Core;

namespace DesiRacer.Gameplay
{
    [RequireComponent(typeof(Camera))]
    public class ChaseCameraController : MonoBehaviour
    {
        public PlayerCarController target;

        [Header("Chase Offset")]
        public Vector3 baseOffset = new Vector3(0f, 3.15f, -7.2f);
        public Vector3 lookOffset = new Vector3(0f, 1.15f, 12f);

        private Camera _cam;
        private GameState _mode = GameState.MainMenu;
        private float _orbitAngle = -28f;
        private float _shakeIntensity;
        private float _shakeTimer;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
        }

        public void SetMode(GameState mode)
        {
            _mode = mode;
        }

        public void AddShake(float intensity, float duration)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPos;
            Vector3 lookAtTarget;
            float desiredFov = 58f;

            if (_mode == GameState.MainMenu)
            {
                _orbitAngle += Time.deltaTime * 11f;
                float rad = _orbitAngle * Mathf.Deg2Rad;
                desiredPos = target.transform.position + new Vector3(Mathf.Sin(rad) * 6.8f, 2.35f, Mathf.Cos(rad) * 6.8f);
                lookAtTarget = target.transform.position + new Vector3(0f, 0.85f, 0f);
                desiredFov = 48f;
            }
            else
            {
                float speedRatio = Mathf.Clamp01(target.CurrentSpeedKmh / 280f);
                float nitroBoost = target.IsNitroActive ? 1.15f : 0f;
                desiredPos = target.transform.position + baseOffset + new Vector3(0f, -speedRatio * 0.28f, -speedRatio * 0.85f - nitroBoost * 0.4f);
                desiredPos.x = Mathf.Lerp(transform.position.x, target.transform.position.x * 0.72f, Time.deltaTime * 8f);
                lookAtTarget = target.transform.position + lookOffset;
                desiredFov = 58f + speedRatio * 14f + (target.IsNitroActive ? 9f : 0f);
            }

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                Vector2 rand = Random.insideUnitCircle * _shakeIntensity;
                desiredPos += new Vector3(rand.x, rand.y, 0f);
                if (_shakeTimer <= 0f) _shakeIntensity = 0f;
            }

            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * (_mode == GameState.MainMenu ? 3.5f : 11f));
            transform.LookAt(lookAtTarget);
            _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, desiredFov, Time.deltaTime * 6f);
        }
    }
}
