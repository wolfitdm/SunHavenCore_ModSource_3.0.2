// Decompiled with JetBrains decompiler
// Type: Wish.AssetLoader`2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

public abstract class AssetLoader<T, U> : MonoBehaviour
  where T : UnityEngine.Object
  where U : AssetReferenceT<T>
{
  public U assetReference;
  protected T loadedAsset;
  private static Dictionary<string, T> assetCache = new Dictionary<string, T>();
  private static Dictionary<string, AsyncOperationHandle<T>> assetLoadingOperations = new Dictionary<string, AsyncOperationHandle<T>>();
  private static Dictionary<string, int> assetReferenceCount = new Dictionary<string, int>();
  public bool loadAssetOnStart = true;
  public bool loadOnEnableAndDisable;
  public UnityAction<T> OnLoadedAsset;

  private string GetCacheKey(string assetGUID, string subObjectName)
  {
    return $"{assetGUID}:{subObjectName}";
  }

  protected virtual void Awake()
  {
    if (!this.loadAssetOnStart || this.loadOnEnableAndDisable)
      return;
    this.LoadAsset();
  }

  private void OnEnable()
  {
    if (!this.loadOnEnableAndDisable)
      return;
    this.LoadAsset();
  }

  private void OnDisable()
  {
    if (!this.loadOnEnableAndDisable)
      return;
    this.UnloadAsset();
  }

  public void LoadAsset()
  {
    if (!this.assetReference.RuntimeKeyIsValid())
      return;
    string cacheKey = this.GetCacheKey(this.assetReference.AssetGUID, this.assetReference.SubObjectName);
    if (AssetLoader<T, U>.assetCache.ContainsKey(cacheKey))
    {
      this.loadedAsset = AssetLoader<T, U>.assetCache[cacheKey];
      this.SetAsset();
      UnityAction<T> onLoadedAsset = this.OnLoadedAsset;
      if (onLoadedAsset != null)
        onLoadedAsset(this.loadedAsset);
    }
    else if (AssetLoader<T, U>.assetLoadingOperations.ContainsKey(cacheKey))
    {
      AssetLoader<T, U>.assetLoadingOperations[cacheKey].Completed += this.AssetLoaded();
    }
    else
    {
      AsyncOperationHandle<T> asyncOperationHandle = this.assetReference.LoadAssetAsync<T>();
      AssetLoader<T, U>.assetLoadingOperations[cacheKey] = asyncOperationHandle;
      asyncOperationHandle.Completed += this.AssetLoaded();
      asyncOperationHandle.Completed += this.CompleteLoading();
    }
    this.IncrementReferenceCount(this.assetReference.AssetGUID);
  }

  protected abstract void SetAsset();

  protected abstract void OnUnload();

  private Action<AsyncOperationHandle<T>> AssetLoaded()
  {
    return (Action<AsyncOperationHandle<T>>) (handle =>
    {
      this.loadedAsset = handle.Result;
      this.SetAsset();
      UnityAction<T> onLoadedAsset = this.OnLoadedAsset;
      if (onLoadedAsset == null)
        return;
      onLoadedAsset(this.loadedAsset);
    });
  }

  private Action<AsyncOperationHandle<T>> CompleteLoading()
  {
    return (Action<AsyncOperationHandle<T>>) (handle =>
    {
      string cacheKey = this.GetCacheKey(this.assetReference.AssetGUID, this.assetReference.SubObjectName);
      AssetLoader<T, U>.assetCache[cacheKey] = this.loadedAsset;
      AssetLoader<T, U>.assetLoadingOperations.Remove(cacheKey);
    });
  }

  protected virtual void OnDestroy()
  {
    if (this.loadOnEnableAndDisable)
      return;
    this.UnloadAsset();
  }

  public void UnloadAsset()
  {
    if ((bool) (UnityEngine.Object) this.loadedAsset && this.assetReference.RuntimeKeyIsValid())
    {
      string cacheKey = this.GetCacheKey(this.assetReference.AssetGUID, this.assetReference.SubObjectName);
      if (!AssetLoader<T, U>.assetLoadingOperations.ContainsKey(cacheKey))
      {
        AssetLoader<T, U>.assetReferenceCount[this.assetReference.AssetGUID]--;
        if (AssetLoader<T, U>.assetReferenceCount[this.assetReference.AssetGUID] <= 0)
        {
          this.OnUnload();
          Addressables.Release<T>(AssetLoader<T, U>.assetCache[cacheKey]);
          AssetLoader<T, U>.assetCache.Remove(cacheKey);
          AssetLoader<T, U>.assetReferenceCount.Remove(this.assetReference.AssetGUID);
        }
      }
      else
      {
        AssetLoader<T, U>.assetLoadingOperations[cacheKey].Completed -= this.AssetLoaded();
        Addressables.Release<T>(AssetLoader<T, U>.assetLoadingOperations[cacheKey]);
        AssetLoader<T, U>.assetLoadingOperations.Remove(cacheKey);
      }
      this.loadedAsset = default (T);
    }
    else
    {
      string cacheKey = this.GetCacheKey(this.assetReference.AssetGUID, this.assetReference.SubObjectName);
      if (!AssetLoader<T, U>.assetReferenceCount.ContainsKey(cacheKey))
        return;
      AssetLoader<T, U>.assetReferenceCount[this.assetReference.AssetGUID]--;
      if (AssetLoader<T, U>.assetReferenceCount[this.assetReference.AssetGUID] > 0)
        return;
      this.OnUnload();
      Addressables.Release<T>(AssetLoader<T, U>.assetCache[cacheKey]);
      AssetLoader<T, U>.assetCache.Remove(cacheKey);
      AssetLoader<T, U>.assetReferenceCount.Remove(this.assetReference.AssetGUID);
    }
  }

  private void IncrementReferenceCount(string cacheKey)
  {
    if (AssetLoader<T, U>.assetReferenceCount.ContainsKey(cacheKey))
      AssetLoader<T, U>.assetReferenceCount[cacheKey]++;
    else
      AssetLoader<T, U>.assetReferenceCount[cacheKey] = 1;
  }
}
