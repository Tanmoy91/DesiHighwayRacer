namespace DesiRacer.Monetization
{
    public static class PlayStoreConfig
    {
        public const string AndroidPackageId = "com.desiracer.highwayexpress";
        public const string AppDisplayName = "Desi Highway Racer";

        // Google Official Android AdMob TEST IDs — replace with live IDs ONLY before Play Store release!
        public const string AdMobAppId = "ca-app-pub-3940256099942544~3347511713";
        public const string RewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
        public const string InterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";

        // India UPI Micro-IAP Product IDs (Configure matching products inside Play Console)
        public const string ProductRemoveAds = "remove_ads_29";
        public const string ProductStarterPack = "starter_garage_49";
        public const string ProductCoinsSmall = "coins_pack_19";

        // Retention-safe Interstitial cooldown (never pop mid-race!)
        public const float MinInterstitialIntervalSeconds = 150f;
        public const int MinRunsBeforeFirstInterstitial = 2;

        // Replace with your live GitHub Pages URL before Play Console submission
        public const string PrivacyPolicyUrl = "https://YOUR_GITHUB_USERNAME.github.io/desi-highway-racer/privacy_policy.html";
    }
}
