using System;
using UnityEngine;

namespace AdmobHelper
{
    [CreateAssetMenu(fileName = "AdmobHelperConfig", menuName = "AdmobHelper/Config", order = 0)]
    public class AdmobHelperConfig : ScriptableObject
    {
        public bool TestMode = true;
        public bool AutoInitializeOnStart = true;

        public string AndroidAppId = "ca-app-pub-3940256099942544~3347511713";
        public string IosAppId = "ca-app-pub-3940256099942544~1458002511";

        public string AndroidBannerId = "ca-app-pub-3940256099942544/6300978111";
        public string AndroidInterstitialId = "ca-app-pub-3940256099942544/1033173712";
        public string AndroidRewardedId = "ca-app-pub-3940256099942544/5224354917";
        public string AndroidRewardedInterstitialId = "ca-app-pub-3940256099942544/5354046379";
        public string AndroidAppOpenId = "ca-app-pub-3940256099942544/9257395921";

        public string IosBannerId = "ca-app-pub-3940256099942544/2934735716";
        public string IosInterstitialId = "ca-app-pub-3940256099942544/4411468910";
        public string IosRewardedId = "ca-app-pub-3940256099942544/1712485313";
        public string IosRewardedInterstitialId = "ca-app-pub-3940256099942544/6978759866";
        public string IosAppOpenId = "ca-app-pub-3940256099942544/5575463023";

        public string GetAppId() =>
#if UNITY_IOS
            IosAppId;
#else
            AndroidAppId;
#endif

        public string GetAdUnitId(AdType type)
        {
#if UNITY_IOS
            switch (type)
            {
                case AdType.Banner: return IosBannerId;
                case AdType.Interstitial: return IosInterstitialId;
                case AdType.Rewarded: return IosRewardedId;
                case AdType.RewardedInterstitial: return IosRewardedInterstitialId;
                case AdType.AppOpen: return IosAppOpenId;
                default: return string.Empty;
            }
#else
            switch (type)
            {
                case AdType.Banner: return AndroidBannerId;
                case AdType.Interstitial: return AndroidInterstitialId;
                case AdType.Rewarded: return AndroidRewardedId;
                case AdType.RewardedInterstitial: return AndroidRewardedInterstitialId;
                case AdType.AppOpen: return AndroidAppOpenId;
                default: return string.Empty;
            }
#endif
        }
    }
}
