# v3 Fix Notes (changes over v2)

**Scene builder fixed, so run `Desi Highway Racer -> 1. Build Complete Golden Sunset Scene` again** after copying `Assets/_Project`.

| File | Problem | Fix |
|---|---|---|
| `Editor/GameSceneBuilder.cs` | Post-processing (Bloom + ACES) was lost on Play: volume components were never saved as sub-assets of the profile | Components are now added to the profile asset and saved |
| `Editor/GameSceneBuilder.cs` | Runtime `Shader.Find()` shaders (URP Lit / Particles Unlit) get stripped from Android builds, so pink or crash on device | Builder adds them to Always Included Shaders |
| `Editor/GameSceneBuilder.cs` | `CreateAsset` could fail on a freshly created folder | `AssetDatabase.Refresh()` after creating folders |
| `Editor/GameSceneBuilder.cs` | New Input System UI module might have no default actions, so touch buttons dead | `AssignDefaultActions()` is called |
| `Editor/GameSceneBuilder.cs` | Toast ("Not enough coins!", "Equipped", etc.) lived under the HUD, so it was invisible in menu / garage / game over | Toast moved to the canvas root (always on top, with outline) |
| `Core/GameManager.cs` | After a run, returning to the menu teleported the car to z=0 but the road stayed far ahead, so the car stood on empty void | `ReturnToMenu()` now calls `roadManager.ResetRoad()` |
| `UI/TouchHoldButton.cs` | If the HUD closed while a finger was down (crash/pause), brake/nitro/steer stayed stuck on next race | Input released in `OnDisable` |
| `UI/GameUIManager.cs` | Test-drive hid the garage before the ad finished, so a failed ad left a blank screen | Garage stays open until the race actually starts |
| `Gameplay/VfxManager.cs` | URP Particles/Unlit was Opaque, so particles were solid squares | Material set to Transparent (alpha blend); rain no longer pushed forward |
| `Gameplay/ProceduralMaterials.cs` | Asphalt texture (0.24) x road colour made road nearly black; no safe shader fallback | Texture brightened (colour now controls the look); extra fallbacks + clear error |
| `Gameplay/ProceduralVehicleBuilder.cs` | ~10 new Materials per traffic car, never freed (memory leak and poor batching) | Traffic materials cached/shared; player car materials tracked |
| `Gameplay/PlayerCarController.cs` | Old car materials leaked on every garage refresh | Destroyed together with old visual |
| `link.xml` (new) | Reflection-based URP render-scale could be stripped in IL2CPP | URP runtime assembly preserved |
