using System;
using System.Collections.Generic;
using UnityEngine;
#if ADMOBHELPER_INSTALLED
using GoogleMobileAds.Api;
#endif

namespace AdmobHelper
{
    public class AdmobHelperManager : MonoBehaviour
    {
        public static AdmobHelperManager Instance { get; private set; }

        [SerializeField] private AdmobHelperConfig config;
        [SerializeField] private bool autoReloadAfterClose = true;

        public bool IsInitialized { get; private set; }

        public event Action<AdType, string> AdLoaded;
        public event Action<AdType, AdmobError> AdFailedToLoad;
        public event Action<AdType, string> AdShown;
        public event Action<AdType, AdmobError> AdFailedToShow;
        public event Action<AdType, string> AdClicked;
        public event Action<AdType, string> AdClosed;
        public event Action<AdType, string> RewardEarned;
        public event Action<AdRevenueInfo> AdRevenuePaid;
        public event Action Initialized;

        private readonly Dictionary<AdType, AdLoadState> states = new Dictionary<AdType, AdLoadState>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (config != null && config.AutoInitializeOnStart) Initialize();
        }

        public bool IsReady(AdType type) => states.TryGetValue(type, out var s) && s == AdLoadState.Loaded;

#if ADMOBHELPER_INSTALLED
        private BannerView bannerView;
        private InterstitialAd interstitialAd;
        private RewardedAd rewardedAd;
        private RewardedInterstitialAd rewardedInterstitialAd;
        private AppOpenAd appOpenAd;

        public void Initialize(AdmobHelperConfig overrideConfig = null)
        {
            if (overrideConfig != null) config = overrideConfig;
            if (config == null) return;

            MobileAds.Initialize(status =>
            {
                IsInitialized = true;
                Initialized?.Invoke();
            });
        }

        public void LoadAd(AdType type)
        {
            var unitId = config.GetAdUnitId(type);
            if (string.IsNullOrEmpty(unitId)) return;

            states[type] = AdLoadState.Loading;
            var request = new AdRequest();

            switch (type)
            {
                case AdType.Interstitial:
                    InterstitialAd.Load(unitId, request, (InterstitialAd ad, LoadAdError error) =>
                    {
                        if (error != null || ad == null) { HandleFailedToLoad(type, error); return; }
                        interstitialAd = ad;
                        HookInterstitial(ad, type, unitId);
                        HandleLoaded(type, unitId);
                    });
                    break;

                case AdType.Rewarded:
                    RewardedAd.Load(unitId, request, (RewardedAd ad, LoadAdError error) =>
                    {
                        if (error != null || ad == null) { HandleFailedToLoad(type, error); return; }
                        rewardedAd = ad;
                        HookRewarded(ad, type, unitId);
                        HandleLoaded(type, unitId);
                    });
                    break;

                case AdType.RewardedInterstitial:
                    RewardedInterstitialAd.Load(unitId, request, (RewardedInterstitialAd ad, LoadAdError error) =>
                    {
                        if (error != null || ad == null) { HandleFailedToLoad(type, error); return; }
                        rewardedInterstitialAd = ad;
                        HookRewardedInterstitial(ad, type, unitId);
                        HandleLoaded(type, unitId);
                    });
                    break;

                case AdType.AppOpen:
                    AppOpenAd.Load(unitId, request, (AppOpenAd ad, LoadAdError error) =>
                    {
                        if (error != null || ad == null) { HandleFailedToLoad(type, error); return; }
                        appOpenAd = ad;
                        HookAppOpen(ad, type, unitId);
                        HandleLoaded(type, unitId);
                    });
                    break;

                case AdType.Banner:
                    LoadBanner(unitId, AdShowOptions.Default);
                    break;
            }
        }

        public void ShowAd(AdType type, AdShowOptions options = null)
        {
            if (options == null) options = AdShowOptions.Default;

            switch (type)
            {
                case AdType.Interstitial:
                    interstitialAd?.Show();
                    break;

                case AdType.Rewarded:
                    rewardedAd?.Show(reward => RewardEarned?.Invoke(type, options.PlacementName));
                    break;

                case AdType.RewardedInterstitial:
                    rewardedInterstitialAd?.Show(reward => RewardEarned?.Invoke(type, options.PlacementName));
                    break;

                case AdType.AppOpen:
                    appOpenAd?.Show();
                    break;

                case AdType.Banner:
                    if (bannerView == null) LoadBanner(config.GetAdUnitId(type), options);
                    else bannerView.Show();
                    break;
            }
        }

        public void HideBanner() => bannerView?.Hide();

        public void DestroyAd(AdType type)
        {
            switch (type)
            {
                case AdType.Interstitial: interstitialAd?.Destroy(); interstitialAd = null; break;
                case AdType.Rewarded: rewardedAd?.Destroy(); rewardedAd = null; break;
                case AdType.RewardedInterstitial: rewardedInterstitialAd?.Destroy(); rewardedInterstitialAd = null; break;
                case AdType.AppOpen: appOpenAd?.Destroy(); appOpenAd = null; break;
                case AdType.Banner: bannerView?.Destroy(); bannerView = null; break;
            }
            states[type] = AdLoadState.NotLoaded;
        }

        private void LoadBanner(string unitId, AdShowOptions options)
        {
            if (bannerView != null)
            {
                bannerView.LoadAd(new AdRequest());
                return;
            }

            var size = ToAdSize(options.BannerSize);
            var position = ToAdPosition(options.BannerPosition);
            bannerView = new BannerView(unitId, size, position);

            bannerView.OnBannerAdLoaded += () => HandleLoaded(AdType.Banner, unitId);
            bannerView.OnBannerAdLoadFailed += (LoadAdError err) => HandleFailedToLoad(AdType.Banner, err);
            bannerView.OnAdClicked += () => AdClicked?.Invoke(AdType.Banner, unitId);
            bannerView.OnAdPaid += (AdValue value) => AdRevenuePaid?.Invoke(new AdRevenueInfo
            {
                Type = AdType.Banner, AdUnitId = unitId,
                RevenueUsd = value.Value / 1_000_000.0, Precision = value.Precision.ToString()
            });

            bannerView.LoadAd(new AdRequest());
        }

        private void HookInterstitial(InterstitialAd ad, AdType type, string unitId)
        {
            ad.OnAdFullScreenContentClosed += () => { interstitialAd = null; HandleClosed(type, unitId); };
            ad.OnAdFullScreenContentFailed += (AdError err) => AdFailedToShow?.Invoke(type, ToAdmobError(type, err));
            ad.OnAdFullScreenContentOpened += () => AdShown?.Invoke(type, unitId);
            ad.OnAdClicked += () => AdClicked?.Invoke(type, unitId);
            ad.OnAdPaid += (AdValue value) => AdRevenuePaid?.Invoke(new AdRevenueInfo
            {
                Type = type, AdUnitId = unitId,
                RevenueUsd = value.Value / 1_000_000.0, Precision = value.Precision.ToString()
            });
        }

        private void HookRewarded(RewardedAd ad, AdType type, string unitId)
        {
            ad.OnAdFullScreenContentClosed += () => { rewardedAd = null; HandleClosed(type, unitId); };
            ad.OnAdFullScreenContentFailed += (AdError err) => AdFailedToShow?.Invoke(type, ToAdmobError(type, err));
            ad.OnAdFullScreenContentOpened += () => AdShown?.Invoke(type, unitId);
            ad.OnAdClicked += () => AdClicked?.Invoke(type, unitId);
            ad.OnAdPaid += (AdValue value) => AdRevenuePaid?.Invoke(new AdRevenueInfo
            {
                Type = type, AdUnitId = unitId,
                RevenueUsd = value.Value / 1_000_000.0, Precision = value.Precision.ToString()
            });
        }

        private void HookRewardedInterstitial(RewardedInterstitialAd ad, AdType type, string unitId)
        {
            ad.OnAdFullScreenContentClosed += () => { rewardedInterstitialAd = null; HandleClosed(type, unitId); };
            ad.OnAdFullScreenContentFailed += (AdError err) => AdFailedToShow?.Invoke(type, ToAdmobError(type, err));
            ad.OnAdFullScreenContentOpened += () => AdShown?.Invoke(type, unitId);
            ad.OnAdClicked += () => AdClicked?.Invoke(type, unitId);
            ad.OnAdPaid += (AdValue value) => AdRevenuePaid?.Invoke(new AdRevenueInfo
            {
                Type = type, AdUnitId = unitId,
                RevenueUsd = value.Value / 1_000_000.0, Precision = value.Precision.ToString()
            });
        }

        private void HookAppOpen(AppOpenAd ad, AdType type, string unitId)
        {
            ad.OnAdFullScreenContentClosed += () => { appOpenAd = null; HandleClosed(type, unitId); };
            ad.OnAdFullScreenContentFailed += (AdError err) => AdFailedToShow?.Invoke(type, ToAdmobError(type, err));
            ad.OnAdFullScreenContentOpened += () => AdShown?.Invoke(type, unitId);
            ad.OnAdClicked += () => AdClicked?.Invoke(type, unitId);
            ad.OnAdPaid += (AdValue value) => AdRevenuePaid?.Invoke(new AdRevenueInfo
            {
                Type = type, AdUnitId = unitId,
                RevenueUsd = value.Value / 1_000_000.0, Precision = value.Precision.ToString()
            });
        }

        private void HandleLoaded(AdType type, string unitId)
        {
            states[type] = AdLoadState.Loaded;
            AdLoaded?.Invoke(type, unitId);
        }

        private void HandleFailedToLoad(AdType type, LoadAdError error)
        {
            states[type] = AdLoadState.FailedToLoad;
            AdFailedToLoad?.Invoke(type, new AdmobError
            {
                Type = type,
                Code = error != null ? error.GetCode() : -1,
                Message = error != null ? error.GetMessage() : "null_ad"
            });
        }

        private void HandleClosed(AdType type, string unitId)
        {
            states[type] = AdLoadState.NotLoaded;
            AdClosed?.Invoke(type, unitId);

            if (autoReloadAfterClose && type != AdType.Banner)
                LoadAd(type);
        }

        private AdmobError ToAdmobError(AdType type, AdError err) => new AdmobError
        {
            Type = type,
            Code = err != null ? err.GetCode() : -1,
            Message = err != null ? err.GetMessage() : "unknown_error"
        };

        private AdSize ToAdSize(BannerSize size)
        {
            switch (size)
            {
                case BannerSize.Large: return AdSize.Leaderboard;
                case BannerSize.MediumRectangle: return AdSize.MediumRectangle;
                case BannerSize.FullWidth: return AdSize.Banner;
                case BannerSize.Adaptive: return AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
                default: return AdSize.Banner;
            }
        }

        private AdPosition ToAdPosition(BannerPosition position)
        {
            switch (position)
            {
                case BannerPosition.Top: return AdPosition.Top;
                case BannerPosition.Bottom: return AdPosition.Bottom;
                case BannerPosition.TopLeft: return AdPosition.TopLeft;
                case BannerPosition.TopRight: return AdPosition.TopRight;
                case BannerPosition.BottomLeft: return AdPosition.BottomLeft;
                case BannerPosition.BottomRight: return AdPosition.BottomRight;
                default: return AdPosition.Center;
            }
        }
#else
        public void Initialize(AdmobHelperConfig overrideConfig = null) { }
        public void LoadAd(AdType type) { }
        public void ShowAd(AdType type, AdShowOptions options = null) { }
        public void HideBanner() { }
        public void DestroyAd(AdType type) { }
#endif
    }
}
