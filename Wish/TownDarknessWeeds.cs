// Decompiled with JetBrains decompiler
// Type: Wish.TownDarknessWeeds
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TownDarknessWeeds : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private Progress progress;
  [SerializeField]
  private string saveName;
  [SerializeField]
  private RandomArray _foliage;

  public void Initialize()
  {
    int num = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID) ? 1 : 0;
    SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.saveName);
    if (num == 0)
      return;
    this.SpawnWeeds();
  }

  private void SpawnWeeds()
  {
    SceneSettings sceneSettings;
    if (!SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings))
      return;
    float num = Random.Range(-1000f, 1000f);
    foreach (Vector2Int key in sceneSettings.dataTileMapMain.Keys)
    {
      for (int index1 = 0; index1 < 6; ++index1)
      {
        for (int index2 = 0; index2 < 6; ++index2)
        {
          if (this._foliage.RandomItem().useItem is Placeable useItem)
          {
            Vector3Int position = new Vector3Int(key.x * 6 + index1, key.y * 6 + index2, 0);
            if ((double) Random.Range(0.7f, 1f) < (double) Mathf.PerlinNoise((float) ((double) position.x / 48.0 + (double) num / 3.130000114440918), (float) position.y / 32f + num) && SingletonBehaviour<GameManager>.Instance.CanPlaceFoliageSubTile(position, useItem.Decoration.size))
              SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, useItem._itemData.id, new byte[0], true, true, false, true);
          }
        }
      }
    }
  }

  public int Order => 1000;
}
