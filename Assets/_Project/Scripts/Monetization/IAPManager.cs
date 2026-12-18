using System;
using UnityEngine;
using DesiRacer.Core;

namespace DesiRacer.Monetization
{
    /// <summary>
    /// Google Play Billing wrapper for India UPI micro-IAPs (₹19 / ₹29 / ₹49).
    /// Simulates purchases cleanly in Editor/dev builds until Unity IAP package is imported
    /// and IAP_ENABLED is added to Scripting Define Symbols.
    /// </summary>
    public class IAPManager : MonoBehaviour
    {
        public void Initialize()
        {
#if IAP_ENABLED
            Debug.Log("[IAPManager] IAP_ENABLED active — initialize Unity Purchasing builder here.");
#else
            Debug.Log("[IAPManager] Running in Dev Simulated Billing Mode.");
#endif
        }

        public void BuyRemoveAds(Action onSuccess)
        {
            if (SaveManager.Data.adsRemoved)
            {
                onSuccess?.Invoke();
                return;
            }
#if IAP_ENABLED
            Debug.Log($"[IAPManager] Triggering Play Billing flow: {PlayStoreConfig.ProductRemoveAds}");
#else
            Debug.Log($"[IAPManager - SIMULATED] Purchased {PlayStoreConfig.ProductRemoveAds} (₹29)");
            SaveManager.Data.adsRemoved = true;
            SaveManager.Save();
            onSuccess?.Invoke();
#endif
        }

        public void BuyStarterPack(Action onSuccess)
        {
            if (SaveManager.Data.starterPackOwned) return;
#if IAP_ENABLED
            Debug.Log($"[IAPManager] Triggering Play Billing flow: {PlayStoreConfig.ProductStarterPack}");
#else
            Debug.Log($"[IAPManager - SIMULATED] Purchased {PlayStoreConfig.ProductStarterPack} (₹49)");
            SaveManager.Data.starterPackOwned = true;
            SaveManager.Data.adsRemoved = true;
            SaveManager.Data.coins += 5000;
            if (!SaveManager.Data.ownedCarIds.Contains("konkan_swift"))
                SaveManager.Data.ownedCarIds.Add("konkan_swift");
            SaveManager.Save();
            onSuccess?.Invoke();
#endif
        }
    }
}
