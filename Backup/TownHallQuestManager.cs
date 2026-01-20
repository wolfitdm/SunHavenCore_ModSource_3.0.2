// Decompiled with JetBrains decompiler
// Type: TownHallQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class TownHallQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  public MiyeonIntroCutscene miyeonIntroCutscene;

  public int Order => 3000;

  public void Initialize()
  {
    if ((bool) (Object) Player.Instance)
      this.SetInitial();
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() => this.SetInitial());
  }

  private void SetInitial()
  {
    if ((DayCycle.Day < 11 || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DealingWithADragon5Cutscene") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MiyeonIntroCutscene")) && (DayCycle.Day < 11 || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedNelvari") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWithergate") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MiyeonIntroCutscene")))
      return;
    this.miyeonIntroCutscene.Begin();
  }
}
