// Decompiled with JetBrains decompiler
// Type: Wish.BackgroundLoadingManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

public class BackgroundLoadingManager : SingletonBehaviour<BackgroundLoadingManager>
{
  private Dictionary<string, AsyncOperationHandle> _loadingOperations = new Dictionary<string, AsyncOperationHandle>();
  private Dictionary<string, bool> _loadingStatus = new Dictionary<string, bool>();
  private Dictionary<string, GameObject> _instantiatedObjects = new Dictionary<string, GameObject>();
  [SerializeField]
  private Dictionary<string, AssetReference> assetsToLoadOnStart = new Dictionary<string, AssetReference>();

  private void Start()
  {
    Debug.Log((object) "[BackgroundLoadingManager] Starting up...");
    this.LoadAssets(this.assetsToLoadOnStart);
  }

  public void LoadAssets(Dictionary<string, AssetReference> assetsToLoad)
  {
    Debug.Log((object) $"[BackgroundLoadingManager] Starting to load {assetsToLoad.Count} assets");
    foreach (KeyValuePair<string, AssetReference> keyValuePair in assetsToLoad)
    {
      if (!this._loadingOperations.ContainsKey(keyValuePair.Key))
      {
        Debug.Log((object) ("[BackgroundLoadingManager] Starting load for asset: " + keyValuePair.Key));
        this.StartCoroutine(this.LoadAsset(keyValuePair.Key, keyValuePair.Value));
        this._loadingStatus[keyValuePair.Key] = false;
      }
      else
        Debug.Log((object) ("[BackgroundLoadingManager] Asset already loading or loaded: " + keyValuePair.Key));
    }
  }

  private IEnumerator LoadAsset(string key, AssetReference assetReference)
  {
    BackgroundLoadingManager backgroundLoadingManager = this;
    AsyncOperationHandle<GameObject> operation = assetReference.LoadAssetAsync<GameObject>();
    backgroundLoadingManager._loadingOperations[key] = (AsyncOperationHandle) operation;
    yield return (object) operation;
    if (operation.Status == AsyncOperationStatus.Succeeded)
    {
      try
      {
        GameObject result = operation.Result;
        if ((UnityEngine.Object) result != (UnityEngine.Object) null)
        {
          GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(result, backgroundLoadingManager.transform);
          gameObject.name = key;
          backgroundLoadingManager._instantiatedObjects[key] = gameObject;
          Debug.Log((object) ("[BackgroundLoadingManager] Successfully loaded and instantiated asset: " + key));
        }
        else
          Debug.LogError((object) ("[BackgroundLoadingManager] Loaded asset is not a GameObject: " + key));
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"[BackgroundLoadingManager] Error instantiating asset {key}: {ex.Message}");
        backgroundLoadingManager._loadingOperations.Remove(key);
        backgroundLoadingManager._loadingStatus[key] = false;
        yield break;
      }
      backgroundLoadingManager._loadingStatus[key] = true;
    }
    else
    {
      Debug.LogError((object) ("[BackgroundLoadingManager] Failed to load asset: " + key));
      backgroundLoadingManager._loadingStatus[key] = false;
      backgroundLoadingManager._loadingOperations.Remove(key);
    }
  }

  public bool IsAssetLoaded(string key)
  {
    bool flag;
    return this._loadingStatus.TryGetValue(key, out flag) & flag;
  }

  public GameObject GetInstantiatedObject(string key)
  {
    GameObject gameObject;
    return !this._instantiatedObjects.TryGetValue(key, out gameObject) ? (GameObject) null : gameObject;
  }

  public GameObject GetLoadedPrefab(string key)
  {
    return !this.IsAssetLoaded(key) || !this._loadingOperations.ContainsKey(key) ? (GameObject) null : this._loadingOperations[key].Result as GameObject;
  }

  private new void OnDestroy()
  {
    foreach (GameObject gameObject in this._instantiatedObjects.Values)
    {
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) gameObject);
    }
    foreach (AsyncOperationHandle handle in this._loadingOperations.Values)
    {
      if (handle.IsValid())
        Addressables.Release(handle);
    }
  }
}
