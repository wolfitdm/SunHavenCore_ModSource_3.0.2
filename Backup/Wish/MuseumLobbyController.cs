// Decompiled with JetBrains decompiler
// Type: Wish.MuseumLobbyController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SunHaven.DataSystems;
using UnityEngine;

#nullable disable
namespace Wish;

public class MuseumLobbyController : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private NPCAI covington;
  [SerializeField]
  private TextAsset preTalkedTo;
  [SerializeField]
  private TextAsset postTalkedTo;
  [SerializeField]
  private DialogueDataType newPreTalkedTo;
  [SerializeField]
  private DialogueDataType newPostTalkedTo;

  public void Initialize()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MuseumTalkToCuratorCutscene"))
      this.covington._currentCycle = this.newPreTalkedTo;
    else
      this.covington._currentCycle = this.newPostTalkedTo;
  }

  public int Order => 1000;
}
