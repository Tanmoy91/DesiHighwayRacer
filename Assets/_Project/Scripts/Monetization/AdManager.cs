using System;
using UnityEngine;
using DesiRacer.Core;

namespace DesiRacer.Monetization
{
    /// <summary>
    /// AdMob Rewarded + Interstitial wrapper.
    /// Runs cleanly in Simulator mode until Google Mobile Ads Unity SDK is imported
    /// and ADMOB_ENABLED is added to Player Settings -> Scripting Define Symbols.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        private float _lastInterstitialTime = -999f;
        private int _runsSinceStart = 0;

        public void Initialize()
        {
#if ADMOB_ENABLED
            // GoogleMobileAds.Api.MobileAds.Initialize(_ => {
            //     LoadRewarded();
            //     LoadInterstitial();
            // });
            Debug.Log("[AdManager] ADMOB_ENABLED active — wire live SDK calls here.");
#else
            Debug.Log("[AdManager] Running in Editor/Dev Simulated Ad Mode (Rewarded & Interstitial ready).");
#endif
        }

        public void ShowRewarded(string placementName, Action<bool> onComplete)
        {
#if ADMOB_ENABLED
            // Replace with live RewardedAd.Show callback
            Debug.Log($"[AdManager] Showing live rewarded ad for: {placementName}");
            onComplete?.Invoke(true);
#else
            Debug.Log($"[AdManager - SIMULATED] Rewarded Video completed for placement: {placementName}");
            onComplete?.Invoke(true);
#endif
        }

        public void TryShowInterstitialOnRunEnd()
        {
            _runsSinceStart++;
            if (SaveManager.Data.adsRemoved) return;
            if (_runsSinceStart < PlayStoreConfig.MinRunsBeforeFirstInterstitial) return;
            if (Time.unscaledTime - _lastInterstitialTime < PlayStoreConfig.MinInterstitialIntervalSeconds) return;

            _lastInterstitialTime = Time.unscaledTime;
#if ADMOB_ENABLED
            Debug.Log("[AdManager] Showing live interstitial ad (cooldown respected).");
#else
            Debug.Log("[AdManager - SIMULATED] Interstitial displayed after run end (cooldown respected).");
#endif
        }
    }
}
