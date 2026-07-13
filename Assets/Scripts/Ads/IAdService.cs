using System;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Ad Service interface — abstraction layer for ads.
    ///
    /// Strategy: Replace the original AdMobScript (which had hardcoded Google Mobile Ads
    /// dependencies) with a clean interface. NullAdService is the default — no ads.
    ///
    /// Original AdMobScript had:
    /// - Init(MainScript ms, float vol)
    /// - ShowBanner(), HideBanner(), DestroyBanner()
    /// - ShowInterstitial(), DestroyInterstitialAd()
    /// - ShowRewardedAd(Action onReward), DestroyRewardedAd()
    /// - consent handling (GatherConsent, ShowPrivacyOptionsForm)
    /// </summary>
    public interface IAdService
    {
        /// <summary>Initialize the ad service.</summary>
        void Init(float volume);

        /// <summary>Show a banner ad (if any).</summary>
        void ShowBanner();

        /// <summary>Hide the banner ad.</summary>
        void HideBanner();

        /// <summary>Destroy the banner ad.</summary>
        void DestroyBanner();

        /// <summary>Show an interstitial ad.</summary>
        void ShowInterstitial();

        /// <summary>Show a rewarded ad. Calls onReward when the user earns a reward.</summary>
        void ShowRewardedAd(Action onReward);

        /// <summary>Whether ads can be requested (consent given).</summary>
        bool ConsentCanRequestAds { get; }
    }

    /// <summary>
    /// Null Ad Service — no ads are shown. All methods are no-ops.
    /// This is the default implementation for our reconstructed game.
    /// </summary>
    public class NullAdService : IAdService
    {
        public void Init(float volume) { }
        public void ShowBanner() { }
        public void HideBanner() { }
        public void DestroyBanner() { }
        public void ShowInterstitial() { }
        public void ShowRewardedAd(Action onReward)
        {
            // For a no-ads build, immediately grant the reward
            onReward?.Invoke();
        }

        public bool ConsentCanRequestAds => false;
    }
}
