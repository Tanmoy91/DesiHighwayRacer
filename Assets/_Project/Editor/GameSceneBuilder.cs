using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using DesiRacer.Audio;
using DesiRacer.Core;
using DesiRacer.Gameplay;
using DesiRacer.Monetization;
using DesiRacer.UI;

namespace DesiRacer.EditorTools
{
    public static class GameSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/GoldenSunsetHighway.unity";
        private const string SkyMatPath = "Assets/_Project/Materials/GoldenSunsetSkybox.mat";

        [MenuItem("Desi Highway Racer/1. Build Complete Golden Sunset Scene", false, 1)]
        public static void BuildCompleteScene()
        {
            EnsureDirectories();
            EnsureAlwaysIncludedShaders();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Skybox Material
            Shader skyShader = Shader.Find("DesiRacer/SunsetGradientSkybox");
            if (skyShader == null)
            {
                EditorUtility.DisplayDialog("Shader Missing", "Could not find DesiRacer/SunsetGradientSkybox shader in Assets/_Project/Shaders/.", "OK");
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<Material>(SkyMatPath) != null)
                AssetDatabase.DeleteAsset(SkyMatPath);
            var skyMat = new Material(skyShader);
            AssetDatabase.CreateAsset(skyMat, SkyMatPath);
            RenderSettings.skybox = skyMat;

            // 2. Directional Sunset Light
            var sunGo = new GameObject("SunsetDirectionalLight");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.72f, 0.38f);
            sun.intensity = 1.95f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(11f, -12f, 0f);

            // 3. Global Post-Processing Volume (Bloom + ACES Tonemapping via reflection for URP safety)
            var volGo = new GameObject("GlobalPostProcessVolume");
            var volume = volGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.weight = 0.85f;
            TryConfigureUrpVolumeProfile(volume);

            // 4. Systems Root
            var systems = new GameObject("_GameSystems");
            var gm = systems.AddComponent<GameManager>();
            var road = systems.AddComponent<InfiniteRoadManager>();
            var traffic = systems.AddComponent<TrafficSpawner>();
            var vfx = systems.AddComponent<VfxManager>();
            var audio = systems.AddComponent<ProceduralAudioManager>();
            var gfx = systems.AddComponent<GraphicsQualityManager>();
            var ads = systems.AddComponent<AdManager>();
            var iap = systems.AddComponent<IAPManager>();

            // 5. Player Car
            var playerGo = new GameObject("PlayerCar");
            var player = playerGo.AddComponent<PlayerCarController>();

            // 6. Camera
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 380f;
            cam.fieldOfView = 58f;
            camGo.AddComponent<AudioListener>();
            var chaseCam = camGo.AddComponent<ChaseCameraController>();
            chaseCam.target = player;
            TryEnableUrpPostProcessingOnCamera(camGo);

            // 7. Wire Gameplay References
            road.playerTransform = playerGo.transform;
            traffic.playerCar = player;
            // VfxManager initializes at runtime in GameManager.Start() so particle refs stay alive.

            gm.playerCar = player;
            gm.chaseCamera = chaseCam;
            gm.roadManager = road;
            gm.trafficSpawner = traffic;
            gm.vfxManager = vfx;
            gm.audioManager = audio;
            gm.graphicsManager = gfx;
            gm.adManager = ads;
            gm.iapManager = iap;
            gm.sunLight = sun;
            gm.skyboxMaterial = skyMat;
            gm.postProcessVolume = volume;

            // 8. EventSystem & Complete Mobile Canvas UI
            CreateEventSystem();
            var ui = BuildMobileCanvas(gm, player);
            gm.uiManager = ui;

            EditorUtility.SetDirty(gm);
            EditorUtility.SetDirty(ui);

            // 9. Save Scene & Register in Build Settings
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog(
                "Scene Ready!",
                "Golden Sunset Highway scene created and saved!\n\nPress PLAY to test.\nPC Controls: A/D or Arrow Keys to steer, Down/S to brake, Space/Shift for Nitro, H for Horn.",
                "Let's Race!"
            );
        }

        [MenuItem("Desi Highway Racer/2. Apply Android Play Store Settings", false, 2)]
        public static void ApplyAndroidPlayStoreSettings()
        {
            PlayerSettings.companyName = "DesiRacerStudio";
            PlayerSettings.productName = PlayStoreConfig.AppDisplayName;
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            var namedAndroid = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(namedAndroid, PlayStoreConfig.AndroidPackageId);
            PlayerSettings.SetScriptingBackend(namedAndroid, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            EditorUserBuildSettings.buildAppBundle = true;

            Debug.Log("[DesiRacer] Applied Android Settings: IL2CPP, ARM64, ASTC, AAB export, Landscape. Verify Target API Level 36 (Android 16) in Player Settings before uploading to Play Store.");
            EditorUtility.DisplayDialog("Android Settings Applied", "Configured:\n• IL2CPP + ARM64\n• ASTC Texture Compression\n• .AAB App Bundle Export\n• Landscape Orientation\n\nReminder: Confirm Android SDK API 36 (Android 16) is selected in Player Settings before final Play Console upload.", "OK");
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                "Assets/_Project/Scenes",
                "Assets/_Project/Materials",
                "Assets/_Project/Prefabs"
            };
            foreach (var d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
            // New folders must be known to the AssetDatabase before CreateAsset() can write into them.
            AssetDatabase.Refresh();
        }

        // Materials are created at runtime via Shader.Find(). Shaders that no build asset references get stripped
        // from Android builds (-> pink / crash on device), so force them into the build.
        private static void EnsureAlwaysIncludedShaders()
        {
            string[] shaderNames =
            {
                "Universal Render Pipeline/Lit",
                "Universal Render Pipeline/Simple Lit",
                "Universal Render Pipeline/Particles/Unlit"
            };

            try
            {
                var gs = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
                if (gs == null) return;
                var so = new SerializedObject(gs);
                var list = so.FindProperty("m_AlwaysIncludedShaders");
                if (list == null) return;

                bool changed = false;
                foreach (string shaderName in shaderNames)
                {
                    Shader sh = Shader.Find(shaderName);
                    if (sh == null) continue;

                    bool present = false;
                    for (int i = 0; i < list.arraySize; i++)
                    {
                        if (list.GetArrayElementAtIndex(i).objectReferenceValue == sh) { present = true; break; }
                    }
                    if (present) continue;

                    list.arraySize++;
                    list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = sh;
                    changed = true;
                }

                if (changed)
                {
                    so.ApplyModifiedProperties();
                    AssetDatabase.SaveAssets();
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DesiRacer] Could not update Always Included Shaders (add URP Lit + Particles/Unlit manually in Project Settings > Graphics): {ex.Message}");
            }
        }

        private static void CreateEventSystem()
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var inputType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputType != null)
            {
                var uiModule = es.AddComponent(inputType);
                // Make sure the default UI actions (Point/Click/Navigate...) are assigned so touch buttons work.
                inputType.GetMethod("AssignDefaultActions", BindingFlags.Public | BindingFlags.Instance)?.Invoke(uiModule, null);
            }
            else es.AddComponent<StandaloneInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        private static GameUIManager BuildMobileCanvas(GameManager gm, PlayerCarController player)
        {
            var canvasGo = new GameObject("GameCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var ui = canvasGo.AddComponent<GameUIManager>();
            Font font = LoadSafeFont();

            Color cardDark = new Color(0.06f, 0.05f, 0.11f, 0.80f);
            Color orangeBtn = new Color(0.98f, 0.44f, 0.10f, 0.96f);
            Color cyanBtn = new Color(0.12f, 0.68f, 0.92f, 0.92f);
            Color darkBtn = new Color(0.14f, 0.14f, 0.22f, 0.90f);
            Color greenBtn = new Color(0.14f, 0.64f, 0.34f, 0.94f);

            // ---------------- MAIN MENU ----------------
            var menu = CreatePanel("MainMenuPanel", canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.10f));
            ui.mainMenuPanel = menu;

            CreateText(menu.transform, "Title", "DESI HIGHWAY RACER", font, 62, FontStyle.Bold, new Color(1f, 0.90f, 0.62f),
                new Vector2(0.5f, 0.88f), new Vector2(1100f, 100f), TextAnchor.MiddleCenter);

            ui.menuCoinsText = CreateText(menu.transform, "Coins", "COINS: 1,200", font, 30, FontStyle.Bold, new Color(1f, 0.84f, 0.24f),
                new Vector2(0.14f, 0.92f), new Vector2(360f, 54f), TextAnchor.MiddleLeft);
            ui.menuBestText = CreateText(menu.transform, "Best", "BEST: 0", font, 28, FontStyle.Bold, Color.white,
                new Vector2(0.86f, 0.92f), new Vector2(360f, 54f), TextAnchor.MiddleRight);

            var playBtn = CreateButton(menu.transform, "PlayButton", "PLAY RACE", font, 36, orangeBtn,
                new Vector2(0.5f, 0.22f), new Vector2(380f, 96f));
            ui.playButton = playBtn;

            var garageBtn = CreateButton(menu.transform, "GarageButton", "GARAGE / UPGRADES", font, 24, darkBtn,
                new Vector2(0.20f, 0.22f), new Vector2(320f, 76f));
            ui.garageButton = garageBtn;

            var mapBtn = CreateButton(menu.transform, "MapBtn", "MAP: Golden Sunset Highway", font, 20, darkBtn,
                new Vector2(0.80f, 0.28f), new Vector2(380f, 64f));
            ui.mapButtonText = mapBtn.GetComponentInChildren<Text>();
            ui.mapButton = mapBtn;

            var gfxBtn = CreateButton(menu.transform, "GfxBtn", "GRAPHICS: MEDIUM", font, 20, darkBtn,
                new Vector2(0.80f, 0.20f), new Vector2(380f, 64f));
            ui.graphicsButtonText = gfxBtn.GetComponentInChildren<Text>();
            ui.graphicsButton = gfxBtn;

            var ctrlBtn = CreateButton(menu.transform, "CtrlBtn", "CONTROLS: TOUCH", font, 20, darkBtn,
                new Vector2(0.80f, 0.12f), new Vector2(380f, 64f));
            ui.controlButtonText = ctrlBtn.GetComponentInChildren<Text>();
            ui.controlButton = ctrlBtn;

            var noAdsBtn = CreateButton(menu.transform, "NoAdsBtn", "NO ADS  ₹29", font, 22, greenBtn,
                new Vector2(0.20f, 0.12f), new Vector2(320f, 64f));
            ui.removeAdsButtonText = noAdsBtn.GetComponentInChildren<Text>();
            ui.removeAdsButton = noAdsBtn;

            // ---------------- HUD ----------------
            var hud = CreatePanel("HudPanel", canvasGo.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.clear);
            ui.hudPanel = hud;

            ui.scoreText = CreateText(hud.transform, "Score", "SCORE 0", font, 30, FontStyle.Bold, Color.white,
                new Vector2(0.14f, 0.93f), new Vector2(360f, 52f), TextAnchor.MiddleLeft);
            ui.distanceText = CreateText(hud.transform, "Dist", "0.00 KM", font, 26, FontStyle.Bold, new Color(1f, 0.88f, 0.60f),
                new Vector2(0.14f, 0.87f), new Vector2(360f, 44f), TextAnchor.MiddleLeft);
            ui.coinsText = CreateText(hud.transform, "RunCoins", "₹ 0", font, 28, FontStyle.Bold, new Color(1f, 0.84f, 0.24f),
                new Vector2(0.50f, 0.93f), new Vector2(380f, 52f), TextAnchor.MiddleCenter);
            ui.comboText = CreateText(hud.transform, "Combo", "COMBO x2", font, 32, FontStyle.Bold, new Color(1f, 0.45f, 0.12f),
                new Vector2(0.50f, 0.84f), new Vector2(320f, 52f), TextAnchor.MiddleCenter);
            ui.comboText.gameObject.SetActive(false);

            ui.speedText = CreateText(hud.transform, "Speed", "0 KM/H", font, 44, FontStyle.Bold, Color.white,
                new Vector2(0.84f, 0.90f), new Vector2(280f, 66f), TextAnchor.MiddleRight);

            var pauseBtn = CreateButton(hud.transform, "PauseBtn", "II", font, 28, darkBtn,
                new Vector2(0.95f, 0.92f), new Vector2(72f, 64f));
            ui.pauseButton = pauseBtn;

            // Nitro Bar
            var nitroBg = CreatePanel("NitroBarBg", hud.transform, new Vector2(0.5f, 0.08f), new Vector2(0.5f, 0.08f), new Vector2(-160f, -14f), new Vector2(160f, 14f), cardDark);
            var nitroFillGo = new GameObject("NitroFill");
            nitroFillGo.transform.SetParent(nitroBg.transform, false);
            var nfRt = nitroFillGo.AddComponent<RectTransform>();
            nfRt.anchorMin = Vector2.zero; nfRt.anchorMax = Vector2.one;
            nfRt.offsetMin = new Vector2(4f, 4f); nfRt.offsetMax = new Vector2(-4f, -4f);
            var nfImg = nitroFillGo.AddComponent<Image>();
            nfImg.color = new Color(0.18f, 0.82f, 1.0f);
            nfImg.type = Image.Type.Filled;
            nfImg.fillMethod = Image.FillMethod.Horizontal;
            nfImg.fillAmount = 0.7f;
            ui.nitroFill = nfImg;
            CreateText(hud.transform, "NitroLabel", "NITRO", font, 18, FontStyle.Bold, new Color(0.68f, 0.94f, 1.0f),
                new Vector2(0.5f, 0.12f), new Vector2(180f, 30f), TextAnchor.MiddleCenter);

            // Touch Controls (Left/Right + Brake/Nitro/Horn)
            ui.leftHoldButton = AddHoldButton(hud.transform, "BtnLeft", "<", font, 46, darkBtn, new Vector2(0.09f, 0.18f), new Vector2(138f, 138f));
            ui.rightHoldButton = AddHoldButton(hud.transform, "BtnRight", ">", font, 46, darkBtn, new Vector2(0.19f, 0.18f), new Vector2(138f, 138f));
            ui.brakeHoldButton = AddHoldButton(hud.transform, "BtnBrake", "BRAKE", font, 22, new Color(0.75f, 0.14f, 0.18f, 0.9f), new Vector2(0.80f, 0.18f), new Vector2(142f, 138f));
            ui.nitroHoldButton = AddHoldButton(hud.transform, "BtnNitro", "NITRO", font, 22, cyanBtn, new Vector2(0.91f, 0.18f), new Vector2(142f, 138f));

            var hornBtn = CreateButton(hud.transform, "BtnHorn", "HORN", font, 18, orangeBtn, new Vector2(0.91f, 0.34f), new Vector2(120f, 64f));
            ui.hornButton = hornBtn;


            // ---------------- PAUSE ----------------
            var pause = CreatePanel("PausePanel", canvasGo.transform, new Vector2(0.28f, 0.25f), new Vector2(0.72f, 0.75f), Vector2.zero, Vector2.zero, cardDark);
            ui.pausePanel = pause;
            CreateText(pause.transform, "PTitle", "PAUSED", font, 44, FontStyle.Bold, Color.white, new Vector2(0.5f, 0.78f), new Vector2(400f, 70f), TextAnchor.MiddleCenter);
            ui.resumeButton = CreateButton(pause.transform, "ResumeBtn", "RESUME", font, 28, orangeBtn, new Vector2(0.5f, 0.50f), new Vector2(300f, 74f));
            ui.pauseMenuButton = CreateButton(pause.transform, "MenuBtn", "MAIN MENU", font, 24, darkBtn, new Vector2(0.5f, 0.28f), new Vector2(300f, 68f));

            // ---------------- REVIVE PROMPT ----------------
            var revive = CreatePanel("RevivePanel", canvasGo.transform, new Vector2(0.25f, 0.22f), new Vector2(0.75f, 0.78f), Vector2.zero, Vector2.zero, cardDark);
            ui.revivePanel = revive;
            CreateText(revive.transform, "RTitle", "CRASHED!", font, 48, FontStyle.Bold, new Color(1f, 0.42f, 0.20f), new Vector2(0.5f, 0.80f), new Vector2(520f, 72f), TextAnchor.MiddleCenter);
            CreateText(revive.transform, "RSub", "Watch a short ad for a free repair & keep your combo run alive!", font, 24, FontStyle.Normal, Color.white, new Vector2(0.5f, 0.62f), new Vector2(680f, 80f), TextAnchor.MiddleCenter);
            ui.reviveAdButton = CreateButton(revive.transform, "ReviveAdBtn", "WATCH AD: CONTINUE", font, 26, greenBtn, new Vector2(0.5f, 0.40f), new Vector2(420f, 82f));
            ui.skipReviveButton = CreateButton(revive.transform, "SkipBtn", "END RUN", font, 22, darkBtn, new Vector2(0.5f, 0.20f), new Vector2(260f, 62f));

            // ---------------- GAME OVER ----------------
            var goPanel = CreatePanel("GameOverPanel", canvasGo.transform, new Vector2(0.22f, 0.16f), new Vector2(0.78f, 0.84f), Vector2.zero, Vector2.zero, cardDark);
            ui.gameOverPanel = goPanel;
            CreateText(goPanel.transform, "GoTitle", "RUN COMPLETE", font, 44, FontStyle.Bold, new Color(1f, 0.86f, 0.45f), new Vector2(0.5f, 0.86f), new Vector2(520f, 68f), TextAnchor.MiddleCenter);
            ui.goScoreText = CreateText(goPanel.transform, "GoScore", "SCORE: 0", font, 38, FontStyle.Bold, Color.white, new Vector2(0.5f, 0.72f), new Vector2(600f, 56f), TextAnchor.MiddleCenter);
            ui.goBestText = CreateText(goPanel.transform, "GoBest", "BEST: 0", font, 26, FontStyle.Bold, new Color(1f, 0.84f, 0.24f), new Vector2(0.5f, 0.62f), new Vector2(480f, 44f), TextAnchor.MiddleCenter);
            ui.goStatsText = CreateText(goPanel.transform, "GoStats", "DIST: 0 KM | TOP: 0 KM/H | NEAR MISS: 0", font, 22, FontStyle.Normal, new Color(0.86f, 0.90f, 0.96f), new Vector2(0.5f, 0.52f), new Vector2(820f, 48f), TextAnchor.MiddleCenter);
            ui.goCoinsText = CreateText(goPanel.transform, "GoCoins", "EARNED: +0 COINS", font, 28, FontStyle.Bold, new Color(1f, 0.84f, 0.24f), new Vector2(0.5f, 0.42f), new Vector2(500f, 46f), TextAnchor.MiddleCenter);

            ui.doubleCoinsButton = CreateButton(goPanel.transform, "DoubleCoinsBtn", "WATCH AD: 2X COINS", font, 24, greenBtn, new Vector2(0.5f, 0.29f), new Vector2(390f, 68f));
            ui.retryButton = CreateButton(goPanel.transform, "RetryBtn", "RACE AGAIN", font, 28, orangeBtn, new Vector2(0.32f, 0.14f), new Vector2(280f, 70f));
            ui.gameOverMenuButton = CreateButton(goPanel.transform, "GoMenuBtn", "MENU", font, 24, darkBtn, new Vector2(0.68f, 0.14f), new Vector2(240f, 70f));

            // ---------------- GARAGE ----------------
            var garage = CreatePanel("GaragePanel", canvasGo.transform, new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.92f), Vector2.zero, Vector2.zero, new Color(0.04f, 0.04f, 0.08f, 0.72f));
            ui.garagePanel = garage;
            ui.garageCoinsText = CreateText(garage.transform, "GCoins", "COINS: 0", font, 28, FontStyle.Bold, new Color(1f, 0.84f, 0.24f), new Vector2(0.16f, 0.92f), new Vector2(360f, 50f), TextAnchor.MiddleLeft);
            ui.garageBackButton = CreateButton(garage.transform, "GBack", "BACK", font, 22, darkBtn, new Vector2(0.88f, 0.92f), new Vector2(180f, 56f));

            ui.garageCarNameText = CreateText(garage.transform, "GName", "Calcutta Cruiser", font, 40, FontStyle.Bold, Color.white, new Vector2(0.5f, 0.84f), new Vector2(680f, 60f), TextAnchor.MiddleCenter);
            ui.garageCarTaglineText = CreateText(garage.transform, "GTag", "", font, 22, FontStyle.Normal, new Color(0.85f, 0.88f, 0.95f), new Vector2(0.5f, 0.76f), new Vector2(780f, 44f), TextAnchor.MiddleCenter);
            ui.garageCarStatsText = CreateText(garage.transform, "GStats", "", font, 22, FontStyle.Bold, new Color(1f, 0.82f, 0.34f), new Vector2(0.5f, 0.69f), new Vector2(820f, 44f), TextAnchor.MiddleCenter);

            ui.garagePrevButton = CreateButton(garage.transform, "GPrev", "< PREV", font, 22, darkBtn, new Vector2(0.14f, 0.48f), new Vector2(170f, 70f));
            ui.garageNextButton = CreateButton(garage.transform, "GNext", "NEXT >", font, 22, darkBtn, new Vector2(0.86f, 0.48f), new Vector2(170f, 70f));

            var gPrim = CreateButton(garage.transform, "GPrimary", "EQUIPPED", font, 24, orangeBtn, new Vector2(0.38f, 0.28f), new Vector2(300f, 72f));
            ui.garagePrimaryButton = gPrim;
            ui.garagePrimaryBtnText = gPrim.GetComponentInChildren<Text>();

            ui.garageTestDriveBtn = CreateButton(garage.transform, "GTestDrive", "FREE 1-RACE TEST (AD)", font, 20, greenBtn, new Vector2(0.64f, 0.28f), new Vector2(320f, 72f));

            var bSpd = CreateButton(garage.transform, "UpdSpd", "SPEED", font, 18, darkBtn, new Vector2(0.20f, 0.12f), new Vector2(280f, 64f));
            ui.upgradeSpeedButton = bSpd;
            ui.garageSpeedUpgText = bSpd.GetComponentInChildren<Text>();

            var bAcc = CreateButton(garage.transform, "UpdAcc", "ACCEL", font, 18, darkBtn, new Vector2(0.40f, 0.12f), new Vector2(280f, 64f));
            ui.upgradeAccelButton = bAcc;
            ui.garageAccelUpgText = bAcc.GetComponentInChildren<Text>();

            var bBrk = CreateButton(garage.transform, "UpdBrk", "BRAKE", font, 18, darkBtn, new Vector2(0.60f, 0.12f), new Vector2(280f, 64f));
            ui.upgradeBrakeButton = bBrk;
            ui.garageBrakeUpgText = bBrk.GetComponentInChildren<Text>();

            var bHnd = CreateButton(garage.transform, "UpdHnd", "HANDLING", font, 18, darkBtn, new Vector2(0.80f, 0.12f), new Vector2(280f, 64f));
            ui.upgradeHandlingButton = bHnd;
            ui.garageHandlingUpgText = bHnd.GetComponentInChildren<Text>();

            // ---------------- TOAST (canvas root, last sibling = always on top, visible in every screen) ----------------
            ui.toastText = CreateText(canvasGo.transform, "Toast", "", font, 32, FontStyle.Bold, new Color(1f, 0.90f, 0.28f),
                new Vector2(0.5f, 0.72f), new Vector2(900f, 62f), TextAnchor.MiddleCenter);
            var toastOutline = ui.toastText.gameObject.AddComponent<Outline>();
            toastOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
            toastOutline.effectDistance = new Vector2(2f, -2f);
            ui.toastText.gameObject.SetActive(false);

            garage.SetActive(false);
            hud.SetActive(false);
            pause.SetActive(false);
            revive.SetActive(false);
            goPanel.SetActive(false);

            return ui;
        }

        private static Font LoadSafeFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color bgColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = bgColor.a > 0.01f;
            return go;
        }

        private static Text CreateText(Transform parent, string name, string content, Font font, int fontSize, FontStyle style, Color color, Vector2 anchorCenter, Vector2 size, TextAnchor align)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorCenter;
            rt.anchorMax = anchorCenter;
            rt.sizeDelta = size;
            rt.anchoredPosition = Vector2.zero;
            var t = go.AddComponent<Text>();
            t.text = content;
            t.font = font;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.supportRichText = true;
            t.raycastTarget = false;
            return t;
        }

        private static Button CreateButton(Transform parent, string name, string label, Font font, int fontSize, Color bgColor, Vector2 anchorCenter, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorCenter;
            rt.anchorMax = anchorCenter;
            rt.sizeDelta = size;
            rt.anchoredPosition = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            var txt = CreateText(go.transform, "Label", label, font, fontSize, FontStyle.Bold, Color.white, new Vector2(0.5f, 0.5f), size, TextAnchor.MiddleCenter);
            txt.GetComponent<RectTransform>().sizeDelta = size - new Vector2(12f, 8f);
            return btn;
        }

        private static TouchHoldButton AddHoldButton(Transform parent, string name, string label, Font font, int fontSize, Color bgColor, Vector2 anchorCenter, Vector2 size)
        {
            var btn = CreateButton(parent, name, label, font, fontSize, bgColor, anchorCenter, size);
            return btn.gameObject.AddComponent<TouchHoldButton>();
        }

        private static void TryConfigureUrpVolumeProfile(Volume volume)
        {
            try
            {
                string profilePath = "Assets/_Project/Materials/GoldenSunsetPostProcess.asset";
                if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath) != null)
                    AssetDatabase.DeleteAsset(profilePath);
                var profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);

                // Add URP Bloom & ACES Tonemapping dynamically if URP assembly exists
                Type bloomType = Type.GetType("UnityEngine.Rendering.Universal.Bloom, Unity.RenderPipelines.Universal.Runtime");
                if (bloomType != null && profile.Add(bloomType, true) is VolumeComponent bloom)
                {
                    PersistVolumeComponent(bloom, profile);
                    SetVolumeFloatParam(bloom, "threshold", 0.92f);
                    SetVolumeFloatParam(bloom, "intensity", 0.55f);
                    SetVolumeFloatParam(bloom, "scatter", 0.65f);
                }

                Type toneType = Type.GetType("UnityEngine.Rendering.Universal.Tonemapping, Unity.RenderPipelines.Universal.Runtime");
                if (toneType != null && profile.Add(toneType, true) is VolumeComponent tone)
                {
                    PersistVolumeComponent(tone, profile);
                    FieldInfo modeField = toneType.GetField("mode", BindingFlags.Public | BindingFlags.Instance);
                    if (modeField != null)
                    {
                        object param = modeField.GetValue(tone);
                        PropertyInfo ovrProp = param.GetType().GetProperty("overrideState");
                        PropertyInfo valProp = param.GetType().GetProperty("value");
                        ovrProp?.SetValue(param, true);
                        if (valProp != null) valProp.SetValue(param, Enum.ToObject(valProp.PropertyType, 2)); // ACES = 2
                    }
                }

                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
                volume.sharedProfile = profile;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DesiRacer] Skipped auto URP post-processing setup: {ex.Message}");
            }
        }

        private static void PersistVolumeComponent(VolumeComponent comp, VolumeProfile profile)
        {
            comp.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(comp, profile);
        }

        private static void SetVolumeFloatParam(VolumeComponent comp, string fieldName, float value)
        {
            FieldInfo f = comp.GetType().GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
            if (f == null) return;
            object param = f.GetValue(comp);
            PropertyInfo valProp = param?.GetType().GetProperty("value");
            PropertyInfo ovrProp = param?.GetType().GetProperty("overrideState");
            ovrProp?.SetValue(param, true);
            valProp?.SetValue(param, value);
        }

        private static void TryEnableUrpPostProcessingOnCamera(GameObject camGo)
        {
            try
            {
                Type urpCamDataType = Type.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");
                if (urpCamDataType == null) return;
                var comp = camGo.AddComponent(urpCamDataType);
                PropertyInfo ppProp = urpCamDataType.GetProperty("renderPostProcessing", BindingFlags.Public | BindingFlags.Instance);
                ppProp?.SetValue(comp, true);
            }
            catch { }
        }
    }
}
