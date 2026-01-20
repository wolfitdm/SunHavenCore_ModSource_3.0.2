// Decompiled with JetBrains decompiler
// Type: Wish.BackToTheBazaarCutscene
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

public class BackToTheBazaarCutscene : Cutscene
{
  [SerializeField]
  private GCGeneralStoreQuestManager generalStoreQuestManager;
  [SerializeField]
  private GameObject cinCam;
  private NPCAI curioShopmaster;
  private NPCAI gemmett;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("BackToTheBazaarQuest");
    this.generalStoreQuestManager.CancelCurioShopmasterDialogueOverride();
  }

  protected override IEnumerator SceneRoutine()
  {
    BackToTheBazaarCutscene theBazaarCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(theBazaarCutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(((Cutscene) theBazaarCutscene).Continue));
    yield return (object) theBazaarCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_CurioShopmaster);
    yield return (object) theBazaarCutscene.DialogueSingle(ScriptLocalization.BackToTheBazaar_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatsWrong, (UnityAction) null)
    }, false);
    yield return (object) theBazaarCutscene.DialogueSingle(ScriptLocalization.BackToTheBazaar_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToTheBazaar_O02, (UnityAction) null)
    }, false);
    yield return (object) theBazaarCutscene.DialogueSingle(ScriptLocalization.BackToTheBazaar_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToTheBazaar_O03, (UnityAction) null)
    }, false);
    yield return (object) theBazaarCutscene.DialogueSingle(ScriptLocalization.BackToTheBazaar_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BackToTheBazaar_O04a, (UnityAction) null),
      (ScriptLocalization.BackToTheBazaar_O04b, (UnityAction) null)
    }, false);
    yield return (object) theBazaarCutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters02_D12, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) theBazaarCutscene.DialogueSingleNoResponse(ScriptLocalization.BackToTheBazaar_D05, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(theBazaarCutscene.\u003CSceneRoutine\u003Eb__5_1));
    yield return (object) theBazaarCutscene.WaitForContinue();
    theBazaarCutscene.Complete();
  }
}
