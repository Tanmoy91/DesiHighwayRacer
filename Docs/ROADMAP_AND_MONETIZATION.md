# Development Roadmap & Monetization Playbook

## 6-Week Solo Dev Launch Timeline
- **Week 1 (Playable Foundation):** Open starter kit in Unity 6 URP, test Golden Sunset / Monsoon Night / Foggy Pahari vibes, tune steering/speed curves & near-miss hitbox feel.
- **Week 2 (Visual Upgrade):** Swap procedural cars/traffic with polished Asset Store low-poly vehicles (re-branded in Blender to stay copyright-safe), apply CC0 PBR asphalt textures + baked side-building/lightmap props.
- **Week 3 (Audio & Juice):** Add real engine rev wav loops, tire screech, turbo blow-off, Indian highway ambience, hit-stop / radial speed lines during nitro.
- **Week 4 (Monetization & Testing):** Integrate AdMob SDK + Play Billing (`₹19 / ₹29 / ₹49`), add real Privacy Policy link, build signed `.APK` and benchmark FPS on budget Android phones.
- **Week 5–6 (Closed Testing + Hype):** Launch Closed Test (15+ testers, 14+ days). Post daily **15-second Reels / YouTube Shorts** (*"Day 1 vs Day 25: Making a Desi Highway Racer"*, *"250 km/h close call between an auto & bus!"*).

## Monetization Mix (India Sweet Spot)
| Stream | Implementation | Placement Rule |
| :--- | :--- | :--- |
| **Rewarded Video (Main)** | Free Repair / Revive, 2X Coins, 1-Race Free Supercar Test Drive | Strictly player-initiated (high retention & highest eCPM) |
| **Interstitial Video** | Cooldown enforced (`150s` min, starts after run #2) | End of run only — NEVER mid-race |
| **UPI Micro-IAP** | `₹19` Coins Pack · `₹29` Remove Forced Ads · `₹49` Starter Garage Pack | Impulse-buy friendly pricing for Indian UPI users |

## Post-Launch Scaling (V2+)
1. **Global Tier-1 Expansion:** Because HUD uses clean numbers & icons (language-light), launch an English-first global build once retention is strong — US/UK/EU rewarded eCPM is generally much higher than India.
2. **Async Ghost Racing:** Upload player best distance/time ghosts to a lightweight backend (e.g., FastAPI + DynamoDB/S3) with zero real-time multiplayer server cost.
3. **New Indian Highway Maps:** Coastal Konkan Sunset, Mumbai Sea-Link Night, NH-44 Desert Storm.
4. **Indus Appstore (Optional Bonus Channel):** After Play Store stabilizes, consider listing on PhonePe's Indus Appstore for additional organic Indian installs.
