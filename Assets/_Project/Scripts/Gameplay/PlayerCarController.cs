using UnityEngine;
using DesiRacer.Core;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DesiRacer.Gameplay
{
    public class PlayerCarController : MonoBehaviour
    {
        [Header("Road Bounds")]
        public float halfRoadWidth = 5.45f; // 4-lane highway (-5.45 to +5.45)

        public float CurrentSpeedMs { get; private set; }
        public float CurrentSpeedKmh => CurrentSpeedMs * 3.6f;
        public float EffectiveTopSpeedKmh { get; private set; } = 190f;
        public float NitroNormalized { get; private set; } = 0.65f;
        public bool IsNitroActive { get; private set; }
        public bool IsBraking { get; private set; }
        public bool IsInvulnerable => _invulnerableTimer > 0f;

        private float _effectiveAccel = 18f;
        private float _effectiveBrake = 32f;
        private float _effectiveHandling = 9.0f;

        private float _targetX;
        private float _lateralVel;
        private float _invulnerableTimer;
        private VehicleVisualRefs _visual;
        private CarSpec _currentSpec;

        // Touch / UI input states
        private bool _touchLeft;
        private bool _touchRight;
        private bool _touchBrake;
        private bool _touchGas;
        private bool _touchNitro;

        public void SetTouchLeft(bool held) => _touchLeft = held;
        public void SetTouchRight(bool held) => _touchRight = held;
        public void SetTouchBrake(bool held) => _touchBrake = held;
        public void SetTouchGas(bool held) => _touchGas = held;
        public void SetTouchNitro(bool held) => _touchNitro = held;

        public void ApplyCarSpec(CarSpec spec, CarUpgradeData upgrades)
        {
            _currentSpec = spec;
            EffectiveTopSpeedKmh = spec.baseTopSpeedKmh + (upgrades.speedLevel * 14f);
            _effectiveAccel = spec.baseAccel + (upgrades.accelLevel * 2.4f);
            _effectiveBrake = spec.baseBrake + (upgrades.brakeLevel * 4.0f);
            _effectiveHandling = spec.baseHandling + (upgrades.handlingLevel * 0.9f);

            if (_visual != null)
            {
                if (_visual.visualRoot != null) Destroy(_visual.visualRoot.gameObject);
                for (int i = 0; i < _visual.ownedMaterials.Count; i++)
                {
                    if (_visual.ownedMaterials[i] != null) Destroy(_visual.ownedMaterials[i]);
                }
            }
            _visual = ProceduralVehicleBuilder.BuildPlayerCar(transform, spec);
        }

        public void ResetForRace()
        {
            transform.position = new Vector3(1.8f, 0f, 0f);
            transform.rotation = Quaternion.identity;
            _targetX = 1.8f;
            _lateralVel = 0f;
            CurrentSpeedMs = 14f; // snappy rolling start
            NitroNormalized = 0.70f;
            _invulnerableTimer = 1.2f;
            IsNitroActive = false;
            IsBraking = false;
        }

        public void ParkForMenu()
        {
            transform.position = new Vector3(0.4f, 0f, 0f);
            transform.rotation = Quaternion.identity;
            CurrentSpeedMs = 0f;
            IsNitroActive = false;
            IsBraking = false;
            if (_visual != null && _visual.visualRoot != null)
            {
                _visual.visualRoot.localRotation = Quaternion.identity;
                _visual.visualRoot.gameObject.SetActive(true);
            }
        }

        public void ReviveAfterCrash()
        {
            _invulnerableTimer = 3.0f;
            CurrentSpeedMs = Mathf.Max(CurrentSpeedMs, 16f);
            if (_visual != null && _visual.visualRoot != null)
            {
                _visual.visualRoot.gameObject.SetActive(true);
            }
        }

        public void AddNitro(float amount)
        {
            NitroNormalized = Mathf.Clamp01(NitroNormalized + amount);
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            {
                return;
            }

            if (_invulnerableTimer > 0f)
            {
                _invulnerableTimer -= Time.deltaTime;
                if (_visual != null && _visual.visualRoot != null)
                {
                    bool flash = Mathf.FloorToInt(_invulnerableTimer * 12f) % 2 == 0;
                    _visual.visualRoot.gameObject.SetActive(_invulnerableTimer <= 0.1f || flash);
                }
            }

            ReadInputs(out float steerInput, out bool gasHeld, out bool brakeHeld, out bool nitroHeld);

            // Auto-gas is ON by default for Indian mobile comfort; holding brake slows sharply.
            bool autoAccel = !brakeHeld;
            IsBraking = brakeHeld;

            IsNitroActive = nitroHeld && NitroNormalized > 0.04f && !brakeHeld;
            if (IsNitroActive)
            {
                NitroNormalized = Mathf.Max(0f, NitroNormalized - Time.deltaTime * 0.28f);
            }
            else
            {
                NitroNormalized = Mathf.Min(1f, NitroNormalized + Time.deltaTime * 0.045f);
            }

            float topMs = (EffectiveTopSpeedKmh / 3.6f) * (IsNitroActive ? 1.28f : 1.0f);
            float minMs = 11.5f; // keep traffic rhythm energetic

            if (brakeHeld)
            {
                CurrentSpeedMs = Mathf.Max(minMs, CurrentSpeedMs - _effectiveBrake * Time.deltaTime);
            }
            else if (IsNitroActive)
            {
                CurrentSpeedMs = Mathf.MoveTowards(CurrentSpeedMs, topMs, _effectiveAccel * 1.9f * Time.deltaTime);
            }
            else if (gasHeld || autoAccel)
            {
                float accelBoost = gasHeld ? 1.18f : 0.92f;
                CurrentSpeedMs = Mathf.MoveTowards(CurrentSpeedMs, topMs, _effectiveAccel * accelBoost * Time.deltaTime);
            }

            // Crisp lateral arcade steering
            float steerSpeed = _effectiveHandling * Mathf.Lerp(0.8f, 1.22f, CurrentSpeedKmh / 240f);
            _targetX = Mathf.Clamp(_targetX + steerInput * steerSpeed * Time.deltaTime, -halfRoadWidth, halfRoadWidth);

            Vector3 pos = transform.position;
            float newX = Mathf.SmoothDamp(pos.x, _targetX, ref _lateralVel, 0.065f);
            pos.x = newX;
            pos.z += CurrentSpeedMs * Time.deltaTime;
            transform.position = pos;

            // Body roll, pitch & visual wheel animation
            if (_visual != null && _visual.visualRoot != null)
            {
                float yaw = Mathf.Clamp(_lateralVel * 1.85f, -14f, 14f);
                float roll = Mathf.Clamp(-_lateralVel * 0.95f, -7.5f, 7.5f);
                float pitch = brakeHeld ? 2.4f : (IsNitroActive ? -2.2f : 0f);
                _visual.visualRoot.localRotation = Quaternion.Slerp(
                    _visual.visualRoot.localRotation,
                    Quaternion.Euler(pitch, yaw, roll),
                    Time.deltaTime * 11f
                );

                float wheelSpin = (CurrentSpeedMs / 0.35f) * Mathf.Rad2Deg * Time.deltaTime;
                for (int i = 0; i < _visual.spinWheels.Count; i++)
                {
                    _visual.spinWheels[i].Rotate(wheelSpin, 0f, 0f, Space.Self);
                }

                float steerAngle = steerInput * 24f;
                for (int i = 0; i < _visual.steerWheels.Count; i++)
                {
                    _visual.steerWheels[i].localRotation = Quaternion.Euler(0f, steerAngle, 0f);
                }
            }

            // Trigger VFX updates
            if (GameManager.Instance.vfxManager != null && _visual != null)
            {
                GameManager.Instance.vfxManager.UpdateCarEffects(
                    transform.position,
                    _visual.exhaustLeft,
                    _visual.exhaustRight,
                    IsNitroActive,
                    Mathf.Abs(steerInput) > 0.3f && CurrentSpeedKmh > 120f,
                    brakeHeld
                );
            }
        }

        private void ReadInputs(out float steer, out bool gas, out bool brake, out bool nitro)
        {
            steer = 0f;
            gas = _touchGas;
            brake = _touchBrake;
            nitro = _touchNitro;

            if (_touchLeft) steer -= 1f;
            if (_touchRight) steer += 1f;

            if (SaveManager.Data.controlMode == (int)ControlMode.TiltSteering && SystemInfo.supportsAccelerometer)
            {
#if ENABLE_INPUT_SYSTEM
                var accel = Accelerometer.current;
                if (accel != null)
                {
                    if (!accel.enabled) InputSystem.EnableDevice(accel);
                    float tilt = accel.acceleration.ReadValue().x;
                    if (Mathf.Abs(tilt) > 0.06f)
                    {
                        steer += Mathf.Clamp(tilt * 2.5f, -1f, 1f);
                    }
                }
#elif ENABLE_LEGACY_INPUT_MANAGER
                float tilt = Input.acceleration.x;
                if (Mathf.Abs(tilt) > 0.06f)
                {
                    steer += Mathf.Clamp(tilt * 2.5f, -1f, 1f);
                }
#endif
            }

#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) steer -= 1f;
                if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) steer += 1f;
                if (kb.upArrowKey.isPressed || kb.wKey.isPressed) gas = true;
                if (kb.downArrowKey.isPressed || kb.sKey.isPressed) brake = true;
                if (kb.spaceKey.isPressed || kb.leftShiftKey.isPressed) nitro = true;
                if (kb.hKey.wasPressedThisFrame && GameManager.Instance != null) GameManager.Instance.TriggerHorn();
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            float h = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(h) > 0.01f) steer += h;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) gas = true;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) brake = true;
            if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.LeftShift)) nitro = true;
            if (Input.GetKeyDown(KeyCode.H) && GameManager.Instance != null) GameManager.Instance.TriggerHorn();
#endif

            steer = Mathf.Clamp(steer, -1f, 1f);
        }

        public Bounds GetPlayerBounds()
        {
            float w = _currentSpec != null ? _currentSpec.width * 0.84f : 1.6f;
            float l = _currentSpec != null ? _currentSpec.length * 0.88f : 3.8f;
            return new Bounds(transform.position + new Vector3(0f, 0.7f, 0f), new Vector3(w, 1.4f, l));
        }
    }
}
