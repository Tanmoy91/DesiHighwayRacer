using UnityEngine;
using UnityEngine.UI;
using DesiRacer.Core;
using DesiRacer.Gameplay;

namespace DesiRacer.UI
{
    public class GameUIManager : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject mainMenuPanel;
        public GameObject hudPanel;
        public GameObject pausePanel;
        public GameObject revivePanel;
        public GameObject gameOverPanel;
        public GameObject garagePanel;

        [Header("Menu Text & Badges")]
        public Text menuCoinsText;
        public Text menuBestText;
        public Text mapButtonText;
        public Text graphicsButtonText;
        public Text controlButtonText;
        public Text removeAdsButtonText;

        [Header("HUD Elements")]
        public Text speedText;
        public Text distanceText;
        public Text scoreText;
        public Text coinsText;
        public Text comboText;
        public Image nitroFill;
        public Text toastText;

        [Header("Game Over Elements")]
        public Text goScoreText;
        public Text goBestText;
        public Text goStatsText;
        public Text goCoinsText;
        public Button doubleCoinsButton;

        [Header("Garage Elements")]
        public Text garageCoinsText;
        public Text garageCarNameText;
        public Text garageCarTaglineText;
        public Text garageCarStatsText;
        public Text garagePrimaryBtnText;
        public Button garageTestDriveBtn;
        public Text garageSpeedUpgText;
        public Text garageAccelUpgText;
        public Text garageBrakeUpgText;
        public Text garageHandlingUpgText;


        [Header("Interactive Buttons (Wired at Runtime)")]
        public Button playButton;
        public Button garageButton;
        public Button mapButton;
        public Button graphicsButton;
        public Button controlButton;
        public Button removeAdsButton;
        public Button pauseButton;
        public Button hornButton;
        public Button resumeButton;
        public Button pauseMenuButton;
        public Button reviveAdButton;
        public Button skipReviveButton;
        public Button retryButton;
        public Button gameOverMenuButton;
        public Button garageBackButton;
        public Button garagePrevButton;
        public Button garageNextButton;
        public Button garagePrimaryButton;
        public Button upgradeSpeedButton;
        public Button upgradeAccelButton;
        public Button upgradeBrakeButton;
        public Button upgradeHandlingButton;

        [Header("Touch Hold Controls")]
        public TouchHoldButton leftHoldButton;
        public TouchHoldButton rightHoldButton;
        public TouchHoldButton brakeHoldButton;
        public TouchHoldButton nitroHoldButton;

        private bool _buttonsWired;

        public void WireButtons(GameManager gm, PlayerCarController player)
        {
            if (_buttonsWired || gm == null) return;
            _buttonsWired = true;

            BindClick(playButton, () => gm.StartRace());
            BindClick(garageButton, OpenGarage);
            BindClick(mapButton, OnClickCycleMap);
            BindClick(graphicsButton, OnClickCycleGraphics);
            BindClick(controlButton, OnClickToggleControls);
            BindClick(removeAdsButton, OnClickBuyRemoveAds);
            BindClick(pauseButton, gm.TogglePause);
            BindClick(hornButton, gm.TriggerHorn);
            BindClick(resumeButton, gm.TogglePause);
            BindClick(pauseMenuButton, gm.ReturnToMenu);
            BindClick(reviveAdButton, gm.WatchAdToRevive);
            BindClick(skipReviveButton, gm.SkipReviveAndFinish);
            BindClick(doubleCoinsButton, gm.WatchAdForDoubleCoins);
            BindClick(retryButton, () => gm.StartRace());
            BindClick(gameOverMenuButton, gm.ReturnToMenu);
            BindClick(garageBackButton, CloseGarage);
            BindClick(garagePrevButton, GaragePrevCar);
            BindClick(garageNextButton, GarageNextCar);
            BindClick(garagePrimaryButton, GaragePrimaryAction);
            BindClick(garageTestDriveBtn, GarageTestDrive);
            BindClick(upgradeSpeedButton, () => GarageUpgrade(0));
            BindClick(upgradeAccelButton, () => GarageUpgrade(1));
            BindClick(upgradeBrakeButton, () => GarageUpgrade(2));
            BindClick(upgradeHandlingButton, () => GarageUpgrade(3));

            if (player != null)
            {
                if (leftHoldButton != null) leftHoldButton.onStateChanged = player.SetTouchLeft;
                if (rightHoldButton != null) rightHoldButton.onStateChanged = player.SetTouchRight;
                if (brakeHoldButton != null) brakeHoldButton.onStateChanged = player.SetTouchBrake;
                if (nitroHoldButton != null) nitroHoldButton.onStateChanged = player.SetTouchNitro;
            }
        }

        private static void BindClick(Button btn, UnityEngine.Events.UnityAction action)
        {
            if (btn == null || action == null) return;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(action);
        }

        private int _garageIndex = 0;
        private float _toastTimer;

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && toastText != null)
                {
                    toastText.gameObject.SetActive(false);
                }
            }
        }

        public void ShowScreen(GameState state)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(state == GameState.MainMenu);
            if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (revivePanel != null) revivePanel.SetActive(state == GameState.RevivePrompt);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);
            if (garagePanel != null) garagePanel.SetActive(false);

            if (state == GameState.MainMenu) RefreshMenuInfo();
        }

        public void RefreshMenuInfo()
        {
            if (menuCoinsText != null) menuCoinsText.text = $"COINS: {SaveManager.Data.coins:N0}";
            if (menuBestText != null) menuBestText.text = $"BEST: {SaveManager.Data.bestScore:N0}";
            RefreshSettingsLabels();
        }

        public void RefreshSettingsLabels()
        {
            if (mapButtonText != null)
            {
                var preset = MapPresetConfig.GetPreset((MapVibe)SaveManager.Data.selectedMapVibe);
                mapButtonText.text = $"MAP: {preset.displayName}";
            }
            if (graphicsButtonText != null)
            {
                var g = (GraphicsPreset)SaveManager.Data.graphicsPreset;
                graphicsButtonText.text = $"GRAPHICS: {g.ToString().ToUpper()}";
            }
            if (controlButtonText != null)
            {
                var c = (ControlMode)SaveManager.Data.controlMode;
                controlButtonText.text = c == ControlMode.TouchButtons ? "CONTROLS: TOUCH" : "CONTROLS: TILT";
            }
            if (removeAdsButtonText != null)
            {
                removeAdsButtonText.text = SaveManager.Data.adsRemoved ? "ADS REMOVED ✓" : "NO ADS  ₹29";
            }
        }

        public void UpdateHud(float speedKmh, float distKm, int score, int totalCoins, int runCoins, float nitroNorm, int combo)
        {
            if (speedText != null) speedText.text = $"{Mathf.RoundToInt(speedKmh)} <size=20>KM/H</size>";
            if (distanceText != null) distanceText.text = $"{distKm:0.00} KM";
            if (scoreText != null) scoreText.text = $"SCORE {score:N0}";
            if (coinsText != null) coinsText.text = $"₹ {totalCoins:N0} (+{runCoins})";
            if (nitroFill != null) nitroFill.fillAmount = Mathf.Clamp01(nitroNorm);
            if (comboText != null)
            {
                comboText.gameObject.SetActive(combo > 1);
                if (combo > 1) comboText.text = $"COMBO x{combo}";
            }
        }

        public void ShowToast(string message)
        {
            if (toastText == null) return;
            toastText.text = message;
            toastText.gameObject.SetActive(true);
            _toastTimer = 2.2f;
        }

        public void PopulateGameOver(int score, int bestScore, float distKm, float maxSpeedKmh, int nearMisses, int earnedCoins, bool canDoubleCoins)
        {
            if (goScoreText != null) goScoreText.text = $"SCORE: {score:N0}";
            if (goBestText != null) goBestText.text = $"BEST: {bestScore:N0}";
            if (goStatsText != null) goStatsText.text = $"DIST: {distKm:0.00} KM  |  TOP: {Mathf.RoundToInt(maxSpeedKmh)} KM/H  |  NEAR MISS: {nearMisses}";
            if (goCoinsText != null) goCoinsText.text = $"EARNED: +{earnedCoins:N0} COINS";
            if (doubleCoinsButton != null) doubleCoinsButton.interactable = canDoubleCoins && earnedCoins > 0;
        }

        // -------- Garage Controls --------
        public void OpenGarage()
        {
            if (garagePanel == null) return;
            _garageIndex = CarCatalog.GetIndex(SaveManager.Data.selectedCarId);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            garagePanel.SetActive(true);
            RefreshGarageCard();
        }

        public void CloseGarage()
        {
            if (garagePanel != null) garagePanel.SetActive(false);
            GameManager.Instance.EquipCar(SaveManager.Data.selectedCarId, false);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            RefreshMenuInfo();
        }

        public void GarageNextCar()
        {
            _garageIndex = (_garageIndex + 1) % CarCatalog.AllCars.Count;
            RefreshGarageCard();
        }

        public void GaragePrevCar()
        {
            _garageIndex = (_garageIndex - 1 + CarCatalog.AllCars.Count) % CarCatalog.AllCars.Count;
            RefreshGarageCard();
        }

        public void GaragePrimaryAction()
        {
            var car = CarCatalog.AllCars[_garageIndex];
            if (SaveManager.OwnsCar(car.id))
            {
                GameManager.Instance.EquipCar(car.id, true);
                ShowToast($"EQUIPPED {car.displayName.ToUpper()}!");
            }
            else
            {
                GameManager.Instance.TryBuyCar(car.id);
            }
            RefreshGarageCard();
        }

        public void GarageTestDrive()
        {
            var car = CarCatalog.AllCars[_garageIndex];
            // Keep the garage open: if the ad fails the player must not be left on a blank screen.
            // GameManager.StartRace -> ShowScreen() hides the garage automatically on success.
            GameManager.Instance.WatchAdForTestDrive(car.id);
        }

        public void GarageUpgrade(int statIndex)
        {
            var car = CarCatalog.AllCars[_garageIndex];
            GameManager.Instance.TryUpgradeStat(car.id, (UpgradeStat)statIndex);
            RefreshGarageCard();
        }

        private void RefreshGarageCard()
        {
            var car = CarCatalog.AllCars[_garageIndex];
            GameManager.Instance.EquipCar(car.id, false);
            bool owned = SaveManager.OwnsCar(car.id);
            bool equipped = SaveManager.Data.selectedCarId == car.id;
            var upg = SaveManager.GetUpgrades(car.id);

            if (garageCoinsText != null) garageCoinsText.text = $"COINS: {SaveManager.Data.coins:N0}";
            if (garageCarNameText != null) garageCarNameText.text = car.displayName;
            if (garageCarTaglineText != null) garageCarTaglineText.text = car.tagline;
            if (garageCarStatsText != null)
            {
                float top = car.baseTopSpeedKmh + upg.speedLevel * 14f;
                garageCarStatsText.text = $"TOP {top:0} KM/H   •   ACCEL {car.baseAccel + upg.accelLevel * 2.4f:0.0}   •   HANDLING {car.baseHandling + upg.handlingLevel * 0.9f:0.0}";
            }

            if (garagePrimaryBtnText != null)
            {
                garagePrimaryBtnText.text = equipped ? "EQUIPPED" : (owned ? "SELECT CAR" : $"BUY  ({car.price:N0})");
            }
            if (garageTestDriveBtn != null)
            {
                garageTestDriveBtn.gameObject.SetActive(!owned);
            }

            UpdateUpgradeLabel(garageSpeedUpgText, "SPEED", upg.speedLevel, owned);
            UpdateUpgradeLabel(garageAccelUpgText, "ACCEL", upg.accelLevel, owned);
            UpdateUpgradeLabel(garageBrakeUpgText, "BRAKE", upg.brakeLevel, owned);
            UpdateUpgradeLabel(garageHandlingUpgText, "HANDLING", upg.handlingLevel, owned);
        }

        private void UpdateUpgradeLabel(Text label, string name, int level, bool owned)
        {
            if (label == null) return;
            if (!owned) label.text = $"{name}  LV {level}/5";
            else if (level >= CarCatalog.MaxUpgradeLevel) label.text = $"{name}  MAX";
            else label.text = $"{name}  LV {level}/5  ({CarCatalog.GetUpgradeCost(level)})";
        }

        // -------- Quick Actions wired by Menu Buttons --------
        public void OnClickCycleMap()
        {
            int next = ((int)SaveManager.Data.selectedMapVibe + 1) % 3;
            GameManager.Instance.ApplyMapPreset((MapVibe)next, true);
            RefreshSettingsLabels();
        }

        public void OnClickCycleGraphics()
        {
            GameManager.Instance.CycleGraphicsPreset();
            RefreshSettingsLabels();
        }

        public void OnClickToggleControls()
        {
            GameManager.Instance.ToggleControlMode();
        }

        public void OnClickBuyRemoveAds()
        {
            if (GameManager.Instance.iapManager != null)
            {
                GameManager.Instance.iapManager.BuyRemoveAds(() =>
                {
                    RefreshSettingsLabels();
                    ShowToast("FORCED ADS REMOVED! THANK YOU!");
                });
            }
        }
    }
}
