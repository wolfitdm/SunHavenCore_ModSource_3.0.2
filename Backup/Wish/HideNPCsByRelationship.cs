// Decompiled with JetBrains decompiler
// Type: Wish.HideNPCsByRelationship
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class HideNPCsByRelationship : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private int relationshipAmtToDisplay;
  [SerializeField]
  private NPCAI[] availableNPCs;

  public int Order => 10;

  public void Initialize() => this.SetUpNPCs();

  private void SetUpNPCs()
  {
    foreach (NPCAI availableNpC in this.availableNPCs)
    {
      if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(availableNpC.OriginalName))
        availableNpC.gameObject.SetActive(false);
      if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(availableNpC.OriginalName) && SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(availableNpC.OriginalName) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[availableNpC.ActualNPCName] <= (double) this.relationshipAmtToDisplay)
        availableNpC.gameObject.SetActive(false);
    }
  }
}
