# Google Play Store India Launch Checklist

## Account & Testing Rules
- [ ] **Play Console Personal Account:** One-time **$25 USD** fee (no yearly renewal).
- [ ] **12-Tester Closed Testing Rule:** New personal accounts must run a Closed Test with at least **12 real opted-in testers continuously for 14 days**. Recruit **15–18 testers** so dropouts do not reset the clock, and push at least 1 feedback update during testing.
- [ ] **15% Service Fee Enrollment:** Manually opt in to Google Play's **15% fee tier** (applies up to first $1M annual earnings; does not activate automatically).
- [ ] **Zero Real-Money Gaming (RMG):** Keep purely casual (no cash entry fees, stakes, or cash prizes) to stay completely compliant with India's Online Gaming regulations.

## Technical Build Checklist
- [ ] Export format: **`.AAB` (Android App Bundle)** with Play App Signing enabled.
- [ ] **Scripting Backend:** `IL2CPP` + **Architecture:** `ARM64`.
- [ ] **Target API Level:** **API 36 (Android 16)** selected in Player Settings.
- [ ] **Keystore Backup:** Save your release `.keystore` + password in two safe offline places (losing it prevents future app updates).
- [ ] **Target Initial Size:** Aim for **120–250 MB** (keep extra maps/cars downloadable later via Play Asset Delivery if project grows).
- [ ] **Crash/Lag Verification:** Test on at least one **3–4 GB RAM budget Android phone** in `Low` and `Medium` presets.

## Store Listing & Legal Compliance
- [ ] **Copyright Safety:** Zero real car manufacturer logos or names (Tata, BMW, Ferrari, Mahindra, Suzuki, etc.). Keep original fictional names (*Calcutta Cruiser*, *Konkan GT*, *Deccan V8*, *Surya Hyper*).
- [ ] **Privacy Policy URL:** Host `Docs/privacy_policy.html` free on **GitHub Pages**, update contact email inside, and paste URL into Play Console + `PlayStoreConfig.cs`.
- [ ] **Data Safety Form:** Accurately declare AdMob SDK (Advertising ID / approximate analytics / crash diagnostics) and Play Billing purchase metadata.
- [ ] **IARC Content Rating:** Answer questionnaire honestly (usually `Everyone / 3+` for arcade racing without violence).
- [ ] **Visual Assets Ready:**
  - App Icon (`512 × 512` PNG)
  - Feature Graphic (`1024 × 500` PNG — Sunset Highway + sleek car + spark)
  - 4–8 Landscape Screenshots (`1920 × 1080` captured on `HIGH` preset!)
  - 15–30 sec YouTube Shorts/Reels trailer video showing a near-miss combo!
