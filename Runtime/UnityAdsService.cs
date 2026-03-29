using System;
using UnityEngine;

namespace Studio.ModuleAds
{
    using Studio.CoreInfra;

    /// <summary>
    /// Concrete implementation of IAdsService using Unity Ads SDK.
    /// This class lives in Module-Ads but depends on interfaces from Core-Infra.
    /// 
    /// The Game project wires this up at startup:
    ///   ServiceLocator.Register&lt;IAdsService&gt;(new UnityAdsService("your-game-id"));
    /// </summary>
    public class UnityAdsService : IAdsService
    {
        private readonly string _gameId;
        private bool _isInitialized;

        public bool IsInitialized => _isInitialized;

        public UnityAdsService(string gameId)
        {
            _gameId = gameId;
        }

        public void Initialize()
        {
            // In a real project, this would call:
            // UnityEngine.Advertisements.Advertisement.Initialize(_gameId, testMode);
            Debug.Log($"[UnityAdsService] Initialized with Game ID: {_gameId}");
            _isInitialized = true;
        }

        public void LoadBanner(string placementId)
        {
            Debug.Log($"[UnityAdsService] Loading banner at placement: {placementId}");
            // Advertisement.Banner.Load(placementId);
        }

        public void ShowInterstitial(string placementId, Action<bool> onComplete)
        {
            Debug.Log($"[UnityAdsService] Showing interstitial: {placementId}");
            // In production: Advertisement.Show(placementId, showOptions);
            onComplete?.Invoke(true);
        }

        public void ShowRewarded(string placementId, Action<bool> onRewarded)
        {
            Debug.Log($"[UnityAdsService] Showing rewarded video: {placementId}");
            // In production: Advertisement.Show(placementId, showOptions);
            onRewarded?.Invoke(true);
        }

        public bool IsRewardedReady(string placementId)
        {
            // In production: return Advertisement.IsReady(placementId);
            return _isInitialized;
        }
    }
}
