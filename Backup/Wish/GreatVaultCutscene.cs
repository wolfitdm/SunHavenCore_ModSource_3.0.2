// Decompiled with JetBrains decompiler
// Type: Wish.GreatVaultCutscene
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

public class GreatVaultCutscene : Cutscene
{
  [Header("NPCs")]
  [SerializeField]
  private NPCAI captainHolten;
  [SerializeField]
  private NPCAI guard01;
  [SerializeField]
  private NPCAI guard02;
  [SerializeField]
  private NPCAI mageCristus;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToMob;
  [Header("NPC Start Location")]
  [SerializeField]
  private List<PathDescription> captainHoltenPathToStart;
  [SerializeField]
  private List<PathDescription> guard01PathToStart;
  [SerializeField]
  private List<PathDescription> guard02PathToStart;
  [SerializeField]
  private List<PathDescription> mageCristusPathToStart;
  [Header("NPC Walk Paths")]
  [SerializeField]
  private List<PathDescription> captainHoltenPathToPlayer;
  [SerializeField]
  private List<PathDescription> guard01PathToPlayer;
  [SerializeField]
  private List<PathDescription> guard02PathToPlayer;
  [SerializeField]
  private List<PathDescription> mageCristusPathToPlayer;

  public override void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (GreatVaultCutscene)))
      return;
    this.Begin();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheWhirlpoolQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    GreatVaultCutscene greatVaultCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) greatVaultCutscene.DialogueSingleNoResponse(ScriptLocalization.GreatVaultCutscene_D01, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, onFadeComplete: new UnityAction(greatVaultCutscene.\u003CSceneRoutine\u003Eb__15_0));
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 60f, new UnityAction(((Cutscene) greatVaultCutscene).Continue));
    yield return (object) greatVaultCutscene.WaitForContinue();
    yield return (object) greatVaultCutscene.DialogueSingleNoResponse(ScriptLocalization.GreatVaultCutscene_D02, true);
    // ISSUE: reference to a compiler-generated method
    greatVaultCutscene.captainHolten.SetFullPath(greatVaultCutscene.captainHoltenPathToPlayer, new UnityAction(greatVaultCutscene.\u003CSceneRoutine\u003Eb__15_1), 0.0f, true);
    yield return (object) greatVaultCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_CaptainHolten);
    yield return (object) greatVaultCutscene.DialogueSingle(ScriptLocalization.GreatVaultCutscene_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GreatVaultCutscene_O03A, (UnityAction) null),
      (ScriptLocalization.GreatVaultCutscene_O03B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_GreatVaultGuard);
    yield return (object) greatVaultCutscene.DialogueSingleNoResponse(ScriptLocalization.GreatVaultCutscene_D04, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MageCristus);
    yield return (object) greatVaultCutscene.DialogueSingleNoResponse(ScriptLocalization.GreatVaultCutscene_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_CaptainHolten);
    yield return (object) greatVaultCutscene.DialogueSingle(ScriptLocalization.GreatVaultCutscene_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GreatVaultCutscene_O06A, (UnityAction) null),
      (ScriptLocalization.GreatVaultCutscene_O06B, (UnityAction) null)
    }, false);
    yield return (object) greatVaultCutscene.DialogueSingle(ScriptLocalization.GreatVaultCutscene_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AlrightTrailOff, (UnityAction) null),
      (ScriptLocalization.GreatVaultCutscene_D07B, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(greatVaultCutscene.\u003CSceneRoutine\u003Eb__15_2), new UnityAction(((Cutscene) greatVaultCutscene).Continue));
    yield return (object) greatVaultCutscene.WaitForContinue();
    greatVaultCutscene.Complete();
  }
}
