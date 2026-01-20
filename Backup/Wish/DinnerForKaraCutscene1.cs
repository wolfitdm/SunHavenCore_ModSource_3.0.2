// Decompiled with JetBrains decompiler
// Type: Wish.DinnerForKaraCutscene1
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

public class DinnerForKaraCutscene1 : Cutscene
{
  private NPCAI pod;
  [SerializeField]
  private PathDescription podPath;
  [SerializeField]
  private PathDescription playerPath;

  private void OnDisable()
  {
    if (!(bool) (Object) this.pod)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.pod);
  }

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.pod);
    Player.Instance.QuestList.CompleteQuest("AskingPodQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DinnerForKaraCutscene1 forKaraCutscene1 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) forKaraCutscene1).Continue));
    yield return (object) forKaraCutscene1.WaitForContinue();
    UIHandler.Instance.HideAllUI();
    Player.Instance.facingDirection = Direction.North;
    Player.Instance.SetPosition((Vector3) forKaraCutscene1.playerPath.location);
    forKaraCutscene1.pod = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Pod", (Vector3) forKaraCutscene1.podPath.location);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) forKaraCutscene1.DialogueSingle(ScriptLocalization.DinnerForKara1_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DinnerForKara1_O1, (UnityAction) null)
    }, false);
    yield return (object) forKaraCutscene1.DialogueSingle(ScriptLocalization.DinnerForKara1_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DinnerForKara1_O2, (UnityAction) null)
    }, false);
    yield return (object) forKaraCutscene1.DialogueSingle(ScriptLocalization.DinnerForKara1_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DinnerForKara1_O3, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) forKaraCutscene1).Continue));
    yield return (object) forKaraCutscene1.WaitForContinue();
    forKaraCutscene1.Complete();
  }
}
