using System;

namespace AdmobHelper
{
    [Serializable]
    public class AdmobError
    {
        public AdType Type;
        public int Code;
        public string Message;

        public override string ToString() => $"[{Type}] ({Code}) {Message}";
    }

    [Serializable]
    public class AdRevenueInfo
    {
        public AdType Type;
        public string AdUnitId;
        public double RevenueUsd;
        public string Precision;
        public string NetworkPlacementName;
    }

    [Serializable]
    public class AdShowOptions
    {
        public string PlacementName = "default";
        public BannerPosition BannerPosition = BannerPosition.Bottom;
        public BannerSize BannerSize = BannerSize.Adaptive;

        public static AdShowOptions Default => new AdShowOptions();
    }
}
