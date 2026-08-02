# AdmobHelper

A lightweight AdMob helper for Unity 2019.4.41f2. One manager, one dashboard,
strongly typed ad calls with `AdType` enums instead of strings, and support
for Banner, Interstitial, Rewarded, Rewarded Interstitial, and App Open ads.

## Requirements

- Unity 2019.4.41f2 (or later 2019.4 LTS patch)
- Internet access in the Editor for the dashboard's install step

## Installation

Choose one of the two options below.

### Option A: Import the .unitypackage

1. Download `AdmobHelper.unitypackage`.
2. In Unity: `Assets > Import Package > Custom Package...`, select the file, and import everything.
3. Continue at **Setup** below.

### Option B: Copy the raw scripts

1. Copy the `AdmobHelper` folder into your project's `Assets` directory (e.g. `Assets/AdmobHelper`).
2. Continue at **Setup** below.

## Setup

1. Open the menu: `AdmobHelper > Dashboard`.
2. Under **1. Install AdMob SDK**, click **Install AdMob**. This adds the
   AdMob SDK through the OpenUPM scoped registry and waits for it to
   actually resolve before marking itself installed.
3. Under **2. Scene Setup**, click **Setup AdmobHelper In Scene**. This
   creates a GameObject named `AdmobHelper` with the `AdmobHelperManager`
   component on it.
4. Under **3. Config & Keys**, if no config asset exists yet, click
   **Create AdmobHelperConfig Asset**. It's pre-filled with Google's
   official public test IDs so you can run everything end to end before
   you have your own AdMob account set up. Replace every ID with your own
   real App ID and ad unit IDs before you publish.
5. Press Play. `AdmobHelperManager.Instance` initializes automatically if
   `Auto Initialize On Start` is checked on the component (it is, by default).

## Using it in your game

Subscribe to events once, typically from a small bootstrap script:

```csharp
using AdmobHelper;
using UnityEngine;

public class GameAds : MonoBehaviour
{
    private void Start()
    {
        AdmobHelperManager.Instance.Initialized += () =>
        {
            AdmobHelperManager.Instance.LoadAd(AdType.Interstitial);
            AdmobHelperManager.Instance.LoadAd(AdType.Rewarded);
        };

        AdmobHelperManager.Instance.AdLoaded += (type, unitId) =>
            Debug.Log($"Loaded {type}");

        AdmobHelperManager.Instance.AdFailedToLoad += (type, error) =>
            Debug.LogWarning($"Failed to load {type}: {error}");

        AdmobHelperManager.Instance.RewardEarned += (type, placement) =>
            GrantPlayerReward();

        AdmobHelperManager.Instance.AdRevenuePaid += info =>
            Debug.Log($"Revenue: ${info.RevenueUsd:0.0000} from {info.Type}");
    }
}
```

### Showing an interstitial on a button

```csharp
public void OnInterstitialButtonPressed()
{
    if (AdmobHelperManager.Instance.IsReady(AdType.Interstitial))
        AdmobHelperManager.Instance.ShowAd(AdType.Interstitial);
    else
        AdmobHelperManager.Instance.LoadAd(AdType.Interstitial);
}
```

A fresh interstitial automatically starts loading again as soon as the
current one closes, so you don't need to manually reload after every show.

### Showing a rewarded ad and granting a reward

```csharp
AdmobHelperManager.Instance.RewardEarned += (type, placement) =>
{
    if (type == AdType.Rewarded && placement == "level_complete")
        currency += 50;
};

public void OnWatchAdButtonPressed()
{
    if (AdmobHelperManager.Instance.IsReady(AdType.Rewarded))
        AdmobHelperManager.Instance.ShowAd(AdType.Rewarded, new AdShowOptions
        {
            PlacementName = "level_complete"
        });
}
```

### Showing a banner

```csharp
AdmobHelperManager.Instance.ShowAd(AdType.Banner, new AdShowOptions
{
    BannerPosition = BannerPosition.Bottom,
    BannerSize = BannerSize.Adaptive
});
```

Call `AdmobHelperManager.Instance.HideBanner()` to hide it without destroying
it, or `AdmobHelperManager.Instance.DestroyAd(AdType.Banner)` to fully remove
it. Calling `ShowAd(AdType.Banner, ...)` again after a destroy recreates it
from scratch.

### Showing an App Open ad

```csharp
private void OnApplicationPause(bool paused)
{
    if (!paused && AdmobHelperManager.Instance.IsReady(AdType.AppOpen))
        AdmobHelperManager.Instance.ShowAd(AdType.AppOpen);
}
```

## AdType and AdShowOptions reference

`AdType`: `Banner`, `Interstitial`, `Rewarded`, `RewardedInterstitial`, `AppOpen`

`AdShowOptions`:
- `PlacementName` (string) — passed back through the `RewardEarned` event, useful for telling multiple rewarded placements apart
- `BannerPosition` — `Top`, `Bottom`, `TopLeft`, `TopRight`, `BottomLeft`, `BottomRight`, `Center`
- `BannerSize` — `Standard`, `Large`, `MediumRectangle`, `FullWidth`, `Adaptive`

## Events on AdmobHelperManager

- `Initialized` — fires once after `Initialize()` completes
- `AdLoaded(AdType, string adUnitId)`
- `AdFailedToLoad(AdType, AdmobError)`
- `AdShown(AdType, string adUnitId)`
- `AdFailedToShow(AdType, AdmobError)`
- `AdClicked(AdType, string adUnitId)`
- `AdClosed(AdType, string adUnitId)`
- `RewardEarned(AdType, string placementName)`
- `AdRevenuePaid(AdRevenueInfo)`

## Troubleshooting

**"No CastleAdsManager"-style null reference on `AdmobHelperManager.Instance`**
There's no `AdmobHelperManager` in your scene yet. Open the dashboard and
click **Setup AdmobHelper In Scene**.

**A package resolve error in the console after clicking Install AdMob**
Close Unity, open `Packages/manifest.json`, and check there isn't a stale or
invalid version pinned for `com.google.ads.mobile`. Delete that line, reopen
Unity, and reinstall from the dashboard.

**Compile errors mentioning Google Mobile Ads types right after import**
This is expected until you've clicked Install AdMob in the dashboard — the
real implementation only compiles in once the SDK is actually installed.
Every public method is a harmless no-op until then.

## License

This project is free and open source, released under the [MIT License](LICENSE). You're free to clone, modify, and use it however you like.
