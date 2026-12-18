using System;
using UnityEngine;
using UnityEngine.Rendering;
using DesiRacer.Audio;
using DesiRacer.Gameplay;
using DesiRacer.Monetization;
using DesiRacer.UI;

namespace DesiRacer.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Scene References")]
        public PlayerCarController playerCar;
        public ChaseCameraController chaseCamera;
        public InfiniteRoadManager roadManager;
        public TrafficSpawner trafficSpawner;
        public VfxManager vfxManager;
        public ProceduralAudioManager audioManager;
        public GraphicsQualityManager graphicsManager;
        public GameUIManager uiManager;
        public AdManager adManager;
        public IAPManager iapManager;

        [Header("Environment References")]
        public Light sunLight;
        public Material skyboxMaterial;
        public Volume postProcessVolume;

        public GameState State { get; private set; } = GameState.MainMenu;
        public MapPreset ActiveMapPreset { get; private set; }
        public CarSpec ActiveCarSpec { get; private set; }

        public float RunScore { get; private set; }
        public float RunDistanceKm { get; private set; }
        public int RunCoins { get; private set; }
        public int RunNearMisses { get; private set; }
        public int ComboCount { get; private set; }
        public bool UsedReviveThisRun { get; private set; }
        public bool DoubledCoinsThisRun { get; private set; }
        public bool IsTestDriveRun { get; private set; }
        public string TestDriveCarId { get; private set; }

        private float _comboTimer;
        private float _maxSpeedReachedKmh;
        private bool _runCommittedToSave;

        public event Action<GameState> OnStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            SaveManager.Load();
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void Start()
        {
            if (graphicsManager != null)
            {
                graphicsManager.Initialize(sunLight, postProcessVolume);
            }

            if (audioManager != null)
            {
                audioManager.Initialize(SaveManager.Data.masterVolume);
            }

            if (vfxManager != null && playerCar != null)
            {
                vfxManager.Initialize(playerCar.transform);
            }

            if (uiManager != null)
            {
                uiManager.WireButtons(this, playerCar);
            }

            if (adManager != null) adManager.Initialize();
            if (iapManager != null) iapManager.Initialize();

            ApplyMapPreset((MapVibe)SaveManager.Data.selectedMapVibe, false);
            EquipCar(SaveManager.Data.selectedCarId, false);

            SetState(GameState.MainMenu);
        }

        private void Update()
        {
            if (State != GameState.Playing || playerCar == null) return;

            float speedMs = playerCar.CurrentSpeedMs;
            float speedKmh = playerCar.CurrentSpeedKmh;
            if (speedKmh > _maxSpeedReachedKmh) _maxSpeedReachedKmh = speedKmh;

            float distDelta = speedMs * Time.deltaTime;
            RunDistanceKm += distDelta / 1000f;

            // High-speed bonus score multiplier
            float speedBonus = speedKmh > 120f ? 1.5f : 1.0f;
            float comboBonus = 1f + (ComboCount * 0.25f);
            RunScore += distDelta * 0.85f * speedBonus * comboBonus;

            if (_comboTimer > 0f)
            {
                _comboTimer -= Time.deltaTime;
                if (_comboTimer <= 0f)
                {
                    ComboCount = 0;
                }
            }

            if (audioManager != null)
            {
                audioManager.UpdateEngine(speedKmh, playerCar.EffectiveTopSpeedKmh, playerCar.IsNitroActive, playerCar.IsBraking);
            }

            if (uiManager != null)
            {
                uiManager.UpdateHud(
                    speedKmh,
                    RunDistanceKm,
                    Mathf.RoundToInt(RunScore),
                    SaveManager.Data.coins + RunCoins,
                    RunCoins,
                    playerCar.NitroNormalized,
                    ComboCount
                );
            }
        }

        public void SetState(GameState newState)
        {
            State = newState;
            Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;

            if (chaseCamera != null)
            {
                chaseCamera.SetMode(newState);
            }

            if (audioManager != null && newState != GameState.Playing)
            {
                audioManager.SetEngineIdle(newState == GameState.MainMenu);
            }

            if (uiManager != null)
            {
                uiManager.ShowScreen(newState);
            }

            OnStateChanged?.Invoke(newState);
        }

        public void StartRace(bool testDrive = false, string overrideCarId = null)
        {
            IsTestDriveRun = testDrive && !string.IsNullOrEmpty(overrideCarId);
            TestDriveCarId = IsTestDriveRun ? overrideCarId : null;

            string carToUse = IsTestDriveRun ? TestDriveCarId : SaveManager.Data.selectedCarId;
            EquipCar(carToUse, false);

            RunScore = 0f;
            RunDistanceKm = 0f;
            RunCoins = 0;
            RunNearMisses = 0;
            ComboCount = 0;
            _comboTimer = 0f;
            _maxSpeedReachedKmh = 0f;
            UsedReviveThisRun = false;
            DoubledCoinsThisRun = false;
            _runCommittedToSave = false;

            if (roadManager != null) roadManager.ResetRoad();
            if (trafficSpawner != null) trafficSpawner.ResetSpawner(ActiveMapPreset != null && ActiveMapPreset.twoWayTrafficDefault);
            if (playerCar != null) playerCar.ResetForRace();
            if (vfxManager != null) vfxManager.ResetEffects();

            SetState(GameState.Playing);
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (State == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        public void ReturnToMenu()
        {
            CommitRunIfNeeded();
            if (IsTestDriveRun)
            {
                IsTestDriveRun = false;
                EquipCar(SaveManager.Data.selectedCarId, false);
            }
            if (trafficSpawner != null) trafficSpawner.ClearAll();
            // Player teleports back to z=0, so the road must be rewound too (otherwise the menu shows an empty void).
            if (roadManager != null) roadManager.ResetRoad();
            if (playerCar != null) playerCar.ParkForMenu();
            SetState(GameState.MainMenu);
        }

        public void RegisterNearMiss(Vector3 sparkPos)
        {
            if (State != GameState.Playing) return;

            RunNearMisses++;
            ComboCount = Mathf.Min(10, ComboCount + 1);
            _comboTimer = 4.2f;

            int rewardCoins = 25 * ComboCount;
            RunCoins += rewardCoins;
            RunScore += 180 * ComboCount;

            if (playerCar != null) playerCar.AddNitro(0.24f);
            if (vfxManager != null) vfxManager.PlayNearMissSparks(sparkPos);
            if (chaseCamera != null) chaseCamera.AddShake(0.28f, 0.2f);
            if (audioManager != null) audioManager.PlayNearMiss();
            if (uiManager != null) uiManager.ShowToast($"NEAR MISS! +{rewardCoins} COINS  x{ComboCount}");
        }

        public void CollectCoin(Vector3 pos, int value = 15)
        {
            if (State != GameState.Playing) return;

            RunCoins += value;
            if (vfxManager != null) vfxManager.PlayCoinBurst(pos);
            if (audioManager != null) audioManager.PlayCoin();
        }

        public void HandlePlayerCrash(Vector3 hitPos)
        {
            if (State != GameState.Playing) return;

            if (vfxManager != null) vfxManager.PlayCrash(hitPos);
            if (chaseCamera != null) chaseCamera.AddShake(0.85f, 0.45f);
            if (audioManager != null) audioManager.PlayCrash();

            if (!UsedReviveThisRun && RunDistanceKm >= 0.08f)
            {
                SetState(GameState.RevivePrompt);
            }
            else
            {
                FinalizeGameOver();
            }
        }

        public void WatchAdToRevive()
        {
            if (adManager == null)
            {
                CompleteRevive();
                return;
            }

            adManager.ShowRewarded("revive_continue", success =>
            {
                if (success) CompleteRevive();
                else FinalizeGameOver();
            });
        }

        private void CompleteRevive()
        {
            UsedReviveThisRun = true;
            if (trafficSpawner != null && playerCar != null) trafficSpawner.ClearNearby(playerCar.transform.position.z, 55f);
            if (playerCar != null) playerCar.ReviveAfterCrash();
            if (uiManager != null) uiManager.ShowToast("FREE REPAIR! GO GO GO!");
            SetState(GameState.Playing);
        }

        public void SkipReviveAndFinish()
        {
            FinalizeGameOver();
        }

        public void FinalizeGameOver()
        {
            CommitRunIfNeeded();

            if (uiManager != null)
            {
                uiManager.PopulateGameOver(
                    Mathf.RoundToInt(RunScore),
                    SaveManager.Data.bestScore,
                    RunDistanceKm,
                    _maxSpeedReachedKmh,
                    RunNearMisses,
                    RunCoins,
                    !DoubledCoinsThisRun
                );
            }

            SetState(GameState.GameOver);

            if (adManager != null && !SaveManager.Data.adsRemoved)
            {
                adManager.TryShowInterstitialOnRunEnd();
            }
        }

        public void WatchAdForDoubleCoins()
        {
            if (DoubledCoinsThisRun || RunCoins <= 0) return;

            if (adManager == null)
            {
                GrantDoubleCoins();
                return;
            }

            adManager.ShowRewarded("double_coins", success =>
            {
                if (success) GrantDoubleCoins();
            });
        }

        private void GrantDoubleCoins()
        {
            DoubledCoinsThisRun = true;
            SaveManager.Data.coins += RunCoins;
            SaveManager.Save();

            if (uiManager != null)
            {
                uiManager.ShowToast($"2X BONUS! +{RunCoins} EXTRA COINS!");
                uiManager.PopulateGameOver(
                    Mathf.RoundToInt(RunScore),
                    SaveManager.Data.bestScore,
                    RunDistanceKm,
                    _maxSpeedReachedKmh,
                    RunNearMisses,
                    RunCoins * 2,
                    false
                );
            }
        }

        public void WatchAdForTestDrive(string carId)
        {
            if (adManager == null)
            {
                StartRace(true, carId);
                return;
            }

            adManager.ShowRewarded("test_drive_" + carId, success =>
            {
                if (success) StartRace(true, carId);
            });
        }

        private void CommitRunIfNeeded()
        {
            if (_runCommittedToSave) return;
            _runCommittedToSave = true;

            int finalScore = Mathf.RoundToInt(RunScore);
            SaveManager.Data.coins += RunCoins;
            SaveManager.Data.totalNearMisses += RunNearMisses;
            SaveManager.Data.totalRuns += 1;

            if (finalScore > SaveManager.Data.bestScore)
                SaveManager.Data.bestScore = finalScore;
            if (RunDistanceKm > SaveManager.Data.bestDistanceKm)
                SaveManager.Data.bestDistanceKm = RunDistanceKm;

            SaveManager.Save();
        }

        public void ApplyMapPreset(MapVibe vibe, bool persist = true)
        {
            ActiveMapPreset = MapPresetConfig.GetPreset(vibe);
            if (persist)
            {
                SaveManager.Data.selectedMapVibe = (int)vibe;
                SaveManager.Save();
            }

            // Skybox shader parameters
            if (skyboxMaterial != null)
            {
                skyboxMaterial.SetColor("_TopColor", ActiveMapPreset.skyTop);
                skyboxMaterial.SetColor("_MidColor", ActiveMapPreset.skyMid);
                skyboxMaterial.SetColor("_HorizonColor", ActiveMapPreset.skyHorizon);
                skyboxMaterial.SetColor("_GroundColor", ActiveMapPreset.groundColor);
                skyboxMaterial.SetColor("_SunColor", ActiveMapPreset.sunColor);
                skyboxMaterial.SetFloat("_Exposure", ActiveMapPreset.skyExposure);
                skyboxMaterial.SetFloat("_SunSize", ActiveMapPreset.sunSize);
                skyboxMaterial.SetFloat("_StarIntensity", ActiveMapPreset.starIntensity);

                Vector3 sunDir = Quaternion.Euler(ActiveMapPreset.sunEuler) * Vector3.back;
                skyboxMaterial.SetVector("_SunDirection", new Vector4(-sunDir.x, Mathf.Abs(sunDir.y) + 0.08f, -sunDir.z, 0f));

                RenderSettings.skybox = skyboxMaterial;
            }

            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(ActiveMapPreset.sunEuler);
                sunLight.color = ActiveMapPreset.sunColor;
                sunLight.intensity = ActiveMapPreset.sunIntensity;
            }

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ActiveMapPreset.ambientSky;
            RenderSettings.ambientEquatorColor = ActiveMapPreset.ambientEquator;
            RenderSettings.ambientGroundColor = ActiveMapPreset.ambientGround;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = ActiveMapPreset.fogColor;
            RenderSettings.fogDensity = ActiveMapPreset.fogDensity;

            if (roadManager != null) roadManager.ApplyMapTheme(ActiveMapPreset);
            if (vfxManager != null) vfxManager.SetRainEnabled(ActiveMapPreset.enableRain);
            DynamicGI.UpdateEnvironment();
        }

        public void EquipCar(string carId, bool persist = true)
        {
            ActiveCarSpec = CarCatalog.GetById(carId);
            if (persist)
            {
                SaveManager.Data.selectedCarId = ActiveCarSpec.id;
                SaveManager.Save();
            }

            if (playerCar != null)
            {
                var upg = SaveManager.GetUpgrades(ActiveCarSpec.id);
                playerCar.ApplyCarSpec(ActiveCarSpec, upg);
            }
        }

        public bool TryBuyCar(string carId)
        {
            CarSpec spec = CarCatalog.GetById(carId);
            if (SaveManager.OwnsCar(spec.id))
            {
                EquipCar(spec.id, true);
                return true;
            }

            if (SaveManager.Data.coins < spec.price)
            {
                if (uiManager != null) uiManager.ShowToast("Not enough coins!");
                return false;
            }

            SaveManager.Data.coins -= spec.price;
            SaveManager.Data.ownedCarIds.Add(spec.id);
            SaveManager.Data.selectedCarId = spec.id;
            SaveManager.Save();

            EquipCar(spec.id, true);
            if (audioManager != null) audioManager.PlayCoin();
            if (uiManager != null) uiManager.ShowToast($"UNLOCKED {spec.displayName.ToUpper()}!");
            return true;
        }

        public bool TryUpgradeStat(string carId, UpgradeStat stat)
        {
            if (!SaveManager.OwnsCar(carId)) return false;

            int level = SaveManager.GetStatLevel(carId, stat);
            if (level >= CarCatalog.MaxUpgradeLevel) return false;

            int cost = CarCatalog.GetUpgradeCost(level);
            if (SaveManager.Data.coins < cost)
            {
                if (uiManager != null) uiManager.ShowToast($"Need {cost} coins!");
                return false;
            }

            SaveManager.Data.coins -= cost;
            SaveManager.IncrementStatLevel(carId, stat);
            EquipCar(carId, false);
            if (audioManager != null) audioManager.PlayCoin();
            return true;
        }

        public void CycleGraphicsPreset()
        {
            int next = ((int)SaveManager.Data.graphicsPreset + 1) % 3;
            if (graphicsManager != null)
            {
                graphicsManager.ApplyPreset((GraphicsPreset)next, true);
            }
        }

        public void ToggleControlMode()
        {
            var next = SaveManager.Data.controlMode == (int)ControlMode.TouchButtons
                ? ControlMode.TiltSteering
                : ControlMode.TouchButtons;
            SaveManager.Data.controlMode = (int)next;
            SaveManager.Save();
            if (uiManager != null) uiManager.RefreshSettingsLabels();
        }

        public void TriggerHorn()
        {
            if (audioManager != null) audioManager.PlayHorn();
        }
    }
}
