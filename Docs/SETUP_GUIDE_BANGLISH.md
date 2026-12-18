# Setup Guide (Banglish) — Desi Highway Racer (Unity 6 URP)

## Step 1: Unity 6 Install & Project Create
1. **Unity Hub** install korun (Windows PC te smoothly chole).
2. **Installs** tab theke latest **Unity 6 LTS** install korun — oboshoy **Android Build Support** (OpenJDK + Android SDK & NDK Tools checkbox) tick kore niben!
3. **Projects → New Project → Universal 3D (URP)** template select korun.
   - *Project Name:* `DesiHighwayRacer`
   - *Create Project* click korun.

## Step 2: Zip Extract & Scene Auto-Build
1. Ei zip theke `Assets/_Project` folder ta copy kore apnar Unity project er `Assets/` folder er bhetore paste korun.
2. Unity window open korle 15–20 sec compile hobe (Console tab e red error na thakle ready!).
3. Top menu bar theke click korun:
   - **`Desi Highway Racer → 1. Build Complete Golden Sunset Scene`**
   - Tarpor **`Desi Highway Racer → 2. Apply Android Play Store Settings`**
4. **Play** button click korun — Golden Sunset Highway, glossy car, sunset sky, engine sound, traffic, coins ar full mobile HUD ready!

## Step 3: "High Graphics, Low Lag" URP Visual Polish Checklist
Scene builder already Bloom + ACES Tonemapping + Sunset Skybox + Wet/Glossy PBR setup kore dey. Aro rich look dite চাইলে:
1. **Asset Store Free/Low-Cost Upgrade:** Stylized low-poly Indian/sports car FBX packs import kore `ProceduralVehicleBuilder.cs` er mesh swap korun (same collider & wheel hierarchy rekhe).
2. **PBR Asphalt Upgrade:** Poly Haven / ambientCG (CC0 free) theke real Asphalt Albedo + Normal + Roughness texture download kore `InfiniteRoadManager` er `_roadMat` e lagan — headlight reflections ar rain glow 2x realistic hobe!
3. **ASTC Compression:** Build Settings / Texture Import e Android override `ASTC 6x6` use korun size choto rakhar jonno.
4. **Post-Processing:** `Assets/_Project/Materials/GoldenSunsetPostProcess.asset` select kore Bloom Intensity `0.5–0.7` ar Color Adjustments (Contrast `+12`, Saturation `+10`) tune korte paren.
5. **Reels / Shorts Recording Mode:** Video record korar somoy Menu theke `GRAPHICS: HIGH` select korun!

## Step 4: AdMob & UPI Micro-IAP Live Korar Niyom
Starter kit e dev mode e ads ar IAP safely simulated chole. Launch er age:
1. **Google AdMob Unity Plugin** download & import korun.
2. `Assets/_Project/Scripts/Monetization/PlayStoreConfig.cs` e live **App ID, Rewarded ID, Interstitial ID** bosan *(testing e always Google Test ID use korben, nijer ad e click korben na!)*.
3. **Project Settings → Player → Other Settings → Scripting Define Symbols** e `ADMOB_ENABLED` ar `IAP_ENABLED` add korun.
4. **Unity In-App Purchasing** package (`Window → Package Manager`) install kore Play Console product IDs (`remove_ads_29`, `starter_garage_49`, `coins_pack_19`) match korun.

## Step 5: Input Handling Note (Unity 6)
Code ta **New Input System (`Keyboard.current`)** ar **Legacy Input Manager** duitoi auto-detect kore (`#if ENABLE_INPUT_SYSTEM`). Tai kono `InvalidOperationException` asbe na. Touch button multi-touch Android device e natively kaj korbe.

## Step 6: First Android Test Build (.APK)
1. Phone e Developer Options → **USB Debugging ON** korun.
2. Unity te **`File → Build Profiles` (ba `Build Settings`) → Android**.
3. First local test er jonno `Build App Bundle (Google Play)` **uncheck** kore `Build And Run` din — phone e direct `.apk` install hoye run hobe!
4. FPS check korun (Low/Medium preset e budget phone smooth ache kina).
