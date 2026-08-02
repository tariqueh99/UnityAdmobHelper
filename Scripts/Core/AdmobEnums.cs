namespace AdmobHelper
{
    public enum AdType
    {
        Banner,
        Interstitial,
        Rewarded,
        RewardedInterstitial,
        AppOpen
    }

    public enum AdLoadState
    {
        NotLoaded,
        Loading,
        Loaded,
        FailedToLoad,
        Showing,
        FailedToShow
    }

    public enum BannerPosition
    {
        Top,
        Bottom,
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight,
        Center
    }

    public enum BannerSize
    {
        Standard,
        Large,
        MediumRectangle,
        FullWidth,
        Adaptive
    }
}
