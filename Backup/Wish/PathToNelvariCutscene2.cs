// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PathToNelvariCutscene2 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("PathToNelvari4Quest", "Edwin");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Edwin Cycle 0", true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene2 nelvariCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene2).Continue));
    yield return (object) nelvariCutscene2.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(274.5833f, 331.2f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Edwin);
    yield return (object) nelvariCutscene2.DialogueSingle(ScriptLocalization.PathToNelvari2_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari2_O01A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari2_O01B, (UnityAction) null)
    }, false);
    if (GameSave.CurrentCharacter.race == (byte) 1)
      yield return (object) nelvariCutscene2.DialogueSingle(" <sprite=\"race_dialogue_elf_icon\" index=0> " + ScriptLocalization.PathToNelvari2_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PathToNelvari2_O03, (UnityAction) null)
      }, true);
    else
      yield return (object) nelvariCutscene2.DialogueSingle(ScriptLocalization.PathToNelvari2_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PathToNelvari2_O03, (UnityAction) null)
      }, true);
    nelvariCutscene2.Complete();
  }
}
