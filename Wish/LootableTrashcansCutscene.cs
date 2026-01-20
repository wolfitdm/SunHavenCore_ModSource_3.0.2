// Decompiled with JetBrains decompiler
// Type: Wish.LootableTrashcansCutscene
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

public class LootableTrashcansCutscene : Cutscene
{
  public NPCAI npc;
  private NPCAI spawnNPC;
  [SerializeField]
  private CinematicCamera cinCamera;
  private string npcOneLiner;
  [SerializeField]
  private bool spawnRight;
  [SerializeField]
  private bool spawnLeft;

  public override void Complete()
  {
    this.ExitCutscene();
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    LootableTrashcansCutscene trashcansCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(trashcansCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) trashcansCutscene).Continue));
    yield return (object) trashcansCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.LootableTrashcans_D1
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) trashcansCutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) trashcansCutscene.WaitForContinue();
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = !trashcansCutscene.spawnRight ? (!trashcansCutscene.spawnLeft ? Direction.South : Direction.West) : Direction.East;
    trashcansCutscene.spawnNPC.AddRelationship(-3f);
    DialogueController.Instance.SetDialogueBustVisuals(trashcansCutscene.spawnNPC.Bust, trashcansCutscene.spawnNPC._bustOffset, trashcansCutscene.spawnNPC.NPCName);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.Emote(EmoteType.Mad);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      trashcansCutscene.npcOneLiner
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) trashcansCutscene).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) trashcansCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(trashcansCutscene.\u003CSceneRoutine\u003Eb__7_1), new UnityAction(((Cutscene) trashcansCutscene).Continue));
    yield return (object) trashcansCutscene.WaitForContinue();
    trashcansCutscene.Complete();
  }

  private void PickNPCOneLinerSet()
  {
    switch (Random.Range(0, 3))
    {
      case 0:
        this.SetNPCOneLinerSetOne(this.spawnNPC);
        break;
      case 1:
        this.SetNPCOneLinerSetTwo(this.spawnNPC);
        break;
      case 2:
        this.SetNPCOneLinerSetThree(this.spawnNPC);
        break;
      default:
        this.SetNPCOneLinerSetOne(this.spawnNPC);
        break;
    }
  }

  private void SetNPCOneLinerSetOne(NPCAI npc)
  {
    string originalName = npc.OriginalName;
    // ISSUE: reference to a compiler-generated method
    switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(originalName))
    {
      case 66199235:
        if (!(originalName == "Willow"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL1;
        break;
      case 82695728:
        if (!(originalName == "Zaria"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Zaria_OL1;
        break;
      case 240145946:
        if (!(originalName == "Wornhardt"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wornhardt_OL1;
        break;
      case 283191372:
        if (!(originalName == "Town Guard"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_TownGuard_OL1;
        break;
      case 300497388:
        if (!(originalName == "Felicity"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Felicity_OL1;
        break;
      case 375616780:
        if (!(originalName == "Tonya"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tonya_OL1;
        break;
      case 385022491:
        if (!(originalName == "Elizabeth"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Elizabeth_OL1;
        break;
      case 672137015:
        if (!(originalName == "Claude"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Claude_OL1;
        break;
      case 722107267:
        if (!(originalName == "Karish"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Karish_OL1;
        break;
      case 901107324:
        if (!(originalName == "Donovan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Donovan_OL1;
        break;
      case 996055535:
        if (!(originalName == "Dew"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL1;
        break;
      case 1095679858:
        if (!(originalName == "Lynn"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lynn_OL1;
        break;
      case 1148609073:
        if (!(originalName == "Vivi"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Vivi_OL1;
        break;
      case 1187066338:
        if (!(originalName == "Jun"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Jun_OL1;
        break;
      case 1193249308:
        if (!(originalName == "Miyeon"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Miyeon_OL1;
        break;
      case 1203004120:
        if (!(originalName == "Slobert"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Slobert_OL1;
        break;
      case 1349754343:
        if (!(originalName == "Anne"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Anne_OL1;
        break;
      case 1367479143:
        if (!(originalName == "Opal"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Opal_OL1;
        break;
      case 1428718162:
        if (!(originalName == "Luke"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Luke_OL1;
        break;
      case 1595315825:
        if (!(originalName == "Reed"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Reed_OL1;
        break;
      case 1867686460:
        if (!(originalName == "Wyatt"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wyatt_OL1;
        break;
      case 1879472056:
        if (!(originalName == "Liam"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Liam_OL1;
        break;
      case 1900052186:
        if (!(originalName == "Shang"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Shang_OL1;
        break;
      case 2047713598:
        if (!(originalName == "Lucius"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lucius_OL1;
        break;
      case 2113865777:
        if (!(originalName == "Felix"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Felix_OL1;
        break;
      case 2187006880:
        if (!(originalName == "Kitty"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kitty_OL1;
        break;
      case 2214151368:
        if (!(originalName == "Fidget"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Fidget_OL1;
        break;
      case 2346269629:
        if (!(originalName == "Emma"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Emma_OL1;
        break;
      case 2356683305:
        if (!(originalName == "Peter"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Peter_OL1;
        break;
      case 2420441721:
        if (!(originalName == "Xyla"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Xyla_OL1;
        break;
      case 2557071128:
        if (!(originalName == "Doyun"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Doyun_OL1;
        break;
      case 2564005013:
        if (!(originalName == "Tali"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tali_OL1;
        break;
      case 2566288759:
        if (!(originalName == "Darius"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Darius_OL1;
        break;
      case 2770332896:
        if (!(originalName == "Wesley"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wesley_OL1;
        break;
      case 2822112817:
        if (!(originalName == "Morgan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Morgan_OL1;
        break;
      case 2855816588:
        if (!(originalName == "Pod"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Pod_OL1;
        break;
      case 2933351366:
        if (!(originalName == "Iris"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Iris_OL1;
        break;
      case 2967287925:
        if (!(originalName == "Lucia"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lucia_OL1;
        break;
      case 2976771976:
        if (!(originalName == "Kara"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kara_OL1;
        break;
      case 2997951036:
        if (!(originalName == "Catherine"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Catherine_OL1;
        break;
      case 3127190134:
        if (!(originalName == "Sable"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL1;
        break;
      case 3156368639:
        if (!(originalName == "Nathaniel"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Nathaniel_OL1;
        break;
      case 3172964644:
        if (!(originalName == "Beeanca"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Beeanca_OL1;
        break;
      case 3291978954:
        if (!(originalName == "Minji"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Minji_OL1;
        break;
      case 3365867045:
        if (!(originalName == "Tony"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tony_OL1;
        break;
      case 3394327720:
        if (!(originalName == "Clay"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Clay_OL1;
        break;
      case 3463935375:
        if (!(originalName == "Vaan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Vaan_OL1;
        break;
      case 3568772591:
        if (!(originalName == "Topi"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Topi_OL1;
        break;
      case 3574614088:
        if (!(originalName == "Kai"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kai_OL1;
        break;
      case 3600739003:
        if (!(originalName == "Giuseppe"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Giuseppe_OL1;
        break;
      case 4054962404:
        if (!(originalName == "Zeke"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Zeke_OL1;
        break;
    }
  }

  private void SetNPCOneLinerSetTwo(NPCAI npc)
  {
    string originalName = npc.OriginalName;
    // ISSUE: reference to a compiler-generated method
    switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(originalName))
    {
      case 66199235:
        if (!(originalName == "Willow"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL2;
        break;
      case 82695728:
        if (!(originalName == "Zaria"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Zaria_OL2;
        break;
      case 240145946:
        if (!(originalName == "Wornhardt"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wornhardt_OL2;
        break;
      case 283191372:
        if (!(originalName == "Town Guard"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_TownGuard_OL2;
        break;
      case 300497388:
        if (!(originalName == "Felicity"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Felicity_OL2;
        break;
      case 375616780:
        if (!(originalName == "Tonya"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tonya_OL2;
        break;
      case 385022491:
        if (!(originalName == "Elizabeth"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Elizabeth_OL2;
        break;
      case 672137015:
        if (!(originalName == "Claude"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Claude_OL2;
        break;
      case 722107267:
        if (!(originalName == "Karish"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Karish_OL2;
        break;
      case 901107324:
        if (!(originalName == "Donovan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Donovan_OL2;
        break;
      case 996055535:
        if (!(originalName == "Dew"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL2;
        break;
      case 1095679858:
        if (!(originalName == "Lynn"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lynn_OL2;
        break;
      case 1148609073:
        if (!(originalName == "Vivi"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Vivi_OL2;
        break;
      case 1187066338:
        if (!(originalName == "Jun"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Jun_OL2;
        break;
      case 1193249308:
        if (!(originalName == "Miyeon"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Miyeon_OL2;
        break;
      case 1203004120:
        if (!(originalName == "Slobert"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Slobert_OL2;
        break;
      case 1349754343:
        if (!(originalName == "Anne"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Anne_OL2;
        break;
      case 1367479143:
        if (!(originalName == "Opal"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Opal_OL2;
        break;
      case 1428718162:
        if (!(originalName == "Luke"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Luke_OL2;
        break;
      case 1595315825:
        if (!(originalName == "Reed"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Reed_OL2;
        break;
      case 1867686460:
        if (!(originalName == "Wyatt"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wyatt_OL2;
        break;
      case 1879472056:
        if (!(originalName == "Liam"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Liam_OL2;
        break;
      case 1900052186:
        if (!(originalName == "Shang"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Shang_OL2;
        break;
      case 2047713598:
        if (!(originalName == "Lucius"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lucius_OL2;
        break;
      case 2113865777:
        if (!(originalName == "Felix"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Felix_OL2;
        break;
      case 2187006880:
        if (!(originalName == "Kitty"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kitty_OL2;
        break;
      case 2214151368:
        if (!(originalName == "Fidget"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Fidget_OL2;
        break;
      case 2346269629:
        if (!(originalName == "Emma"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Emma_OL2;
        break;
      case 2356683305:
        if (!(originalName == "Peter"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Peter_OL2;
        break;
      case 2420441721:
        if (!(originalName == "Xyla"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Xyla_OL2;
        break;
      case 2557071128:
        if (!(originalName == "Doyun"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Doyun_OL2;
        break;
      case 2564005013:
        if (!(originalName == "Tali"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tali_OL2;
        break;
      case 2566288759:
        if (!(originalName == "Darius"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Darius_OL2;
        break;
      case 2770332896:
        if (!(originalName == "Wesley"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wesley_OL2;
        break;
      case 2822112817:
        if (!(originalName == "Morgan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Morgan_OL2;
        break;
      case 2855816588:
        if (!(originalName == "Pod"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Pod_OL2;
        break;
      case 2933351366:
        if (!(originalName == "Iris"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Iris_OL2;
        break;
      case 2967287925:
        if (!(originalName == "Lucia"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lucia_OL2;
        break;
      case 2976771976:
        if (!(originalName == "Kara"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kara_OL2;
        break;
      case 2997951036:
        if (!(originalName == "Catherine"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Catherine_OL2;
        break;
      case 3127190134:
        if (!(originalName == "Sable"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL2;
        break;
      case 3156368639:
        if (!(originalName == "Nathaniel"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Nathaniel_OL2;
        break;
      case 3172964644:
        if (!(originalName == "Beeanca"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Beeanca_OL2;
        break;
      case 3291978954:
        if (!(originalName == "Minji"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Minji_OL2;
        break;
      case 3365867045:
        if (!(originalName == "Tony"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tony_OL2;
        break;
      case 3394327720:
        if (!(originalName == "Clay"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Clay_OL2;
        break;
      case 3463935375:
        if (!(originalName == "Vaan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Vaan_OL2;
        break;
      case 3568772591:
        if (!(originalName == "Topi"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Topi_OL2;
        break;
      case 3574614088:
        if (!(originalName == "Kai"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kai_OL2;
        break;
      case 3600739003:
        if (!(originalName == "Giuseppe"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Giuseppe_OL2;
        break;
      case 4054962404:
        if (!(originalName == "Zeke"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Zeke_OL2;
        break;
    }
  }

  private void SetNPCOneLinerSetThree(NPCAI npc)
  {
    string originalName = npc.OriginalName;
    // ISSUE: reference to a compiler-generated method
    switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(originalName))
    {
      case 66199235:
        if (!(originalName == "Willow"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL3;
        break;
      case 82695728:
        if (!(originalName == "Zaria"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Zaria_OL3;
        break;
      case 240145946:
        if (!(originalName == "Wornhardt"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wornhardt_OL3;
        break;
      case 283191372:
        if (!(originalName == "Town Guard"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_TownGuard_OL3;
        break;
      case 300497388:
        if (!(originalName == "Felicity"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Felicity_OL3;
        break;
      case 375616780:
        if (!(originalName == "Tonya"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tonya_OL3;
        break;
      case 385022491:
        if (!(originalName == "Elizabeth"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Elizabeth_OL3;
        break;
      case 672137015:
        if (!(originalName == "Claude"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Claude_OL3;
        break;
      case 722107267:
        if (!(originalName == "Karish"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Karish_OL3;
        break;
      case 901107324:
        if (!(originalName == "Donovan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Donovan_OL3;
        break;
      case 996055535:
        if (!(originalName == "Dew"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL3;
        break;
      case 1095679858:
        if (!(originalName == "Lynn"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lynn_OL3;
        break;
      case 1148609073:
        if (!(originalName == "Vivi"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Vivi_OL3;
        break;
      case 1187066338:
        if (!(originalName == "Jun"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Jun_OL3;
        break;
      case 1193249308:
        if (!(originalName == "Miyeon"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Miyeon_OL3;
        break;
      case 1203004120:
        if (!(originalName == "Slobert"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Slobert_OL3;
        break;
      case 1349754343:
        if (!(originalName == "Anne"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Anne_OL3;
        break;
      case 1367479143:
        if (!(originalName == "Opal"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Opal_OL3;
        break;
      case 1428718162:
        if (!(originalName == "Luke"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Luke_OL3;
        break;
      case 1595315825:
        if (!(originalName == "Reed"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Reed_OL3;
        break;
      case 1867686460:
        if (!(originalName == "Wyatt"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wyatt_OL3;
        break;
      case 1879472056:
        if (!(originalName == "Liam"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Liam_OL3;
        break;
      case 1900052186:
        if (!(originalName == "Shang"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Shang_OL3;
        break;
      case 2047713598:
        if (!(originalName == "Lucius"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lucius_OL3;
        break;
      case 2113865777:
        if (!(originalName == "Felix"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Felix_OL3;
        break;
      case 2187006880:
        if (!(originalName == "Kitty"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kitty_OL3;
        break;
      case 2214151368:
        if (!(originalName == "Fidget"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Fidget_OL3;
        break;
      case 2346269629:
        if (!(originalName == "Emma"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Emma_OL3;
        break;
      case 2356683305:
        if (!(originalName == "Peter"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Peter_OL3;
        break;
      case 2420441721:
        if (!(originalName == "Xyla"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Xyla_OL3;
        break;
      case 2557071128:
        if (!(originalName == "Doyun"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Doyun_OL3;
        break;
      case 2564005013:
        if (!(originalName == "Tali"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tali_OL3;
        break;
      case 2566288759:
        if (!(originalName == "Darius"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Darius_OL3;
        break;
      case 2770332896:
        if (!(originalName == "Wesley"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Wesley_OL3;
        break;
      case 2822112817:
        if (!(originalName == "Morgan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Morgan_OL3;
        break;
      case 2855816588:
        if (!(originalName == "Pod"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Pod_OL3;
        break;
      case 2933351366:
        if (!(originalName == "Iris"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Iris_OL3;
        break;
      case 2967287925:
        if (!(originalName == "Lucia"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Lucia_OL3;
        break;
      case 2976771976:
        if (!(originalName == "Kara"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kara_OL3;
        break;
      case 2997951036:
        if (!(originalName == "Catherine"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Catherine_OL3;
        break;
      case 3127190134:
        if (!(originalName == "Sable"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_MothTriplets_OL3;
        break;
      case 3156368639:
        if (!(originalName == "Nathaniel"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Nathaniel_OL3;
        break;
      case 3172964644:
        if (!(originalName == "Beeanca"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Beeanca_OL3;
        break;
      case 3291978954:
        if (!(originalName == "Minji"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Minji_OL3;
        break;
      case 3365867045:
        if (!(originalName == "Tony"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Tony_OL3;
        break;
      case 3394327720:
        if (!(originalName == "Clay"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Clay_OL3;
        break;
      case 3463935375:
        if (!(originalName == "Vaan"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Vaan_OL3;
        break;
      case 3568772591:
        if (!(originalName == "Topi"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Topi_OL3;
        break;
      case 3574614088:
        if (!(originalName == "Kai"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Kai_OL3;
        break;
      case 3600739003:
        if (!(originalName == "Giuseppe"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Giuseppe_OL3;
        break;
      case 4054962404:
        if (!(originalName == "Zeke"))
          break;
        this.npcOneLiner = ScriptLocalization.LootableTrashcans_Zeke_OL3;
        break;
    }
  }
}
