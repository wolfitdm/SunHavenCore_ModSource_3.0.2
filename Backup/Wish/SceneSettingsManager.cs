// Decompiled with JetBrains decompiler
// Type: Wish.SceneSettingsManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class SceneSettingsManager : SerializedMonoBehaviour
{
  private static SceneSettingsManager _instance;
  [SerializeField]
  public Dictionary<int, SceneSettings> sceneDictionary = new Dictionary<int, SceneSettings>();
  [SerializeField]
  public Dictionary<string, SceneSettings> sceneNameDictionary = new Dictionary<string, SceneSettings>();
  [SerializeField]
  public Dictionary<string, int> sceneIndexDictionary = new Dictionary<string, int>();
  private SceneSettings currentSceneSettings;

  public static SceneSettingsManager Instance
  {
    get
    {
      if ((Object) SceneSettingsManager._instance == (Object) null)
        SceneSettingsManager._instance = Object.FindObjectOfType<SceneSettingsManager>();
      return SceneSettingsManager._instance;
    }
  }

  public SceneSettings GetCurrentSceneSettings => this.currentSceneSettings;

  private void Update()
  {
    SceneSettings sceneSettings;
    this.currentSceneSettings = !this.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings) || !(bool) (Object) sceneSettings ? (SceneSettings) null : sceneSettings;
  }

  private void Start() => this.StartCoroutine(this.PreloadSceneDataCoroutine());

  private IEnumerator PreloadSceneDataCoroutine()
  {
    Debug.Log((object) "[SceneSettingsManager] Starting scene data preload...");
    int processedCount = 0;
    foreach (SceneSettings sceneSettings in this.sceneDictionary.Values)
    {
      if ((Object) sceneSettings != (Object) null)
      {
        Dictionary<Vector2Int, SerializedDataTile2> dataTileMapMain = sceneSettings.dataTileMapMain;
        ++processedCount;
        if (processedCount % 100 == 0)
        {
          Debug.Log((object) $"[SceneSettingsManager] Preloaded {processedCount} scenes...");
          yield return (object) null;
        }
      }
    }
    Debug.Log((object) $"[SceneSettingsManager] Finished preloading {processedCount} scenes");
  }
}
