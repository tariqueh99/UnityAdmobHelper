using UnityEngine;

namespace AdmobHelper.Example
{
    public class AdmobHelperExampleUsage : MonoBehaviour
    {
        private void Start()
        {
            if (AdmobHelperManager.Instance == null) return;

            AdmobHelperManager.Instance.Initialized += () =>
            {
                AdmobHelperManager.Instance.LoadAd(AdType.Interstitial);
                AdmobHelperManager.Instance.LoadAd(AdType.Rewarded);
            };

            AdmobHelperManager.Instance.AdLoaded += (type, unitId) => Debug.Log($"[AdmobHelper] Loaded {type}");
            AdmobHelperManager.Instance.AdFailedToLoad += (type, error) => Debug.LogWarning($"[AdmobHelper] Failed: {error}");
            AdmobHelperManager.Instance.RewardEarned += (type, placement) => Debug.Log($"[AdmobHelper] Reward earned from {type}");
            AdmobHelperManager.Instance.AdRevenuePaid += info => Debug.Log($"[AdmobHelper] Revenue ${info.RevenueUsd:0.0000}");
        }

        public void ShowInterstitial()
        {
            if (AdmobHelperManager.Instance == null) return;

            if (AdmobHelperManager.Instance.IsReady(AdType.Interstitial))
                AdmobHelperManager.Instance.ShowAd(AdType.Interstitial);
            else
                AdmobHelperManager.Instance.LoadAd(AdType.Interstitial);
        }

        public void ShowRewarded()
        {
            if (AdmobHelperManager.Instance == null) return;

            if (AdmobHelperManager.Instance.IsReady(AdType.Rewarded))
                AdmobHelperManager.Instance.ShowAd(AdType.Rewarded, new AdShowOptions { PlacementName = "level_complete" });
        }

        public void ShowBanner()
        {
            if (AdmobHelperManager.Instance == null) return;

            AdmobHelperManager.Instance.ShowAd(AdType.Banner, new AdShowOptions
            {
                BannerPosition = BannerPosition.Bottom,
                BannerSize = BannerSize.Adaptive
            });
        }

        public void HideBanner()
        {
            AdmobHelperManager.Instance?.HideBanner();
        }

        public void ShowAppOpen()
        {
            if (AdmobHelperManager.Instance == null) return;

            if (AdmobHelperManager.Instance.IsReady(AdType.AppOpen))
                AdmobHelperManager.Instance.ShowAd(AdType.AppOpen);
            else
                AdmobHelperManager.Instance.LoadAd(AdType.AppOpen);
        }
    }
}
