// Decompiled with JetBrains decompiler
// Type: Wish.BossWeedEndCutscene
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

public class BossWeedEndCutscene : Cutscene
{
  [Header("Cutscene References")]
  [SerializeField]
  private BossWeedStartJumpCutscene startJumpCutscene;
  private NPCAI emmaAi;
  private NPCAI elizabethAi;
  public NPCAI liamAi;
  [SerializeField]
  private List<PathDescription> _emmaPathToWeedil;
  [SerializeField]
  private List<PathDescription> _elizabethPathToWeedil;
  [SerializeField]
  private List<PathDescription> _emmaPathToExit;
  [SerializeField]
  private List<PathDescription> _elizabethPathToExit;
  [SerializeField]
  private List<PathDescription> _liamPathToExit;
  [SerializeField]
  private RandomArray _foliage;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!JumpRopeGameController.Instance.hasHelp)
      return;
    if ((Object) this.liamAi != (Object) null)
    {
      this.liamAi.canInteract = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Liam");
    }
    if ((Object) this.emmaAi != (Object) null)
    {
      this.emmaAi.canInteract = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Emma");
    }
    if (!((Object) this.elizabethAi != (Object) null))
      return;
    this.elizabethAi.canInteract = false;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Elizabeth");
  }

  protected override IEnumerator SceneRoutine()
  {
    BossWeedEndCutscene bossWeedEndCutscene = this;
    bossWeedEndCutscene.liamAi = bossWeedEndCutscene.startJumpCutscene.liamAi;
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    if (JumpRopeGameController.Instance.gameLost)
    {
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D01, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O01, (UnityAction) (() => { }))
      }, false);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O02, (UnityAction) (() => { }))
      }, false);
      yield return (object) new WaitForSeconds(2f);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(367.75f, 128.9881f, 0.0f), "2playerfarm", onFade: (UnityAction) (() =>
      {
        Player.Instance.playerGraphics.SetActive(false);
        Player.Instance.facingDirection = Direction.North;
      }), onLoad: new UnityAction(bossWeedEndCutscene.\u003CSceneRoutine\u003Eb__11_1));
      yield return (object) bossWeedEndCutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(5f);
      BossWeedController.Instance.TeleportToWeedBoss();
      yield return (object) new WaitForSeconds(1f);
      bossWeedEndCutscene.Complete();
    }
    else if (!JumpRopeGameController.Instance.hasHelp)
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O03A, (UnityAction) (() => { })),
        (ScriptLocalization.BossWeedEnd_O03B, (UnityAction) (() => { }))
      }, false);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.What, (UnityAction) (() => { })),
        (ScriptLocalization.BossWeedEnd_O04B, (UnityAction) (() => { }))
      }, false);
      if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race != (byte) 3)
        yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D05, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossWeedEnd_O05A, (UnityAction) (() => { })),
          (ScriptLocalization.BossWeedEnd_O05C, (UnityAction) (() => { }))
        }, false);
      else
        yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D05, new List<(string, UnityAction)>()
        {
          (" <sprite=\"race_dialogue_naga_icon\" index=0>   " + ScriptLocalization.BossWeedEnd_O05B, (UnityAction) (() => { })),
          (ScriptLocalization.BossWeedEnd_O05C, (UnityAction) (() => { }))
        }, false);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O06A, (UnityAction) (() => { })),
        (ScriptLocalization.BossWeedEnd_O06B, (UnityAction) (() => { }))
      }, false);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D07, false);
      yield return (object) new WaitForSeconds(1f);
      JumpRopeGameController.Instance.bossAnim.Play("boss_weed_leave");
      JumpRopeGameController.Instance.Rewards();
      JumpRopeGameController.Instance.Weedil.canInteract = false;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilDefeated", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHasHelp", false);
      Utilities.UnlockAcheivement(3);
      Player.Instance.QuestList.AbandonQuest("ANeighborsAid1Quest");
      Player.Instance.QuestList.AbandonQuest("ANeighborsAid2Quest");
      bossWeedEndCutscene.Complete();
    }
    else
    {
      bossWeedEndCutscene.emmaAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Emma");
      bossWeedEndCutscene.emmaAi.transform.position = (Vector3) bossWeedEndCutscene._emmaPathToWeedil[0].location;
      bossWeedEndCutscene.emmaAi.FacingDirection = Direction.North;
      bossWeedEndCutscene.emmaAi.canInteract = false;
      bossWeedEndCutscene.elizabethAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elizabeth");
      bossWeedEndCutscene.elizabethAi.transform.position = (Vector3) bossWeedEndCutscene._elizabethPathToWeedil[0].location;
      bossWeedEndCutscene.elizabethAi.FacingDirection = Direction.North;
      bossWeedEndCutscene.elizabethAi.canInteract = false;
      bossWeedEndCutscene.liamAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam");
      bossWeedEndCutscene.liamAi.transform.position = (Vector3) bossWeedEndCutscene._liamPathToExit[0].location;
      bossWeedEndCutscene.liamAi.FacingDirection = Direction.North;
      bossWeedEndCutscene.liamAi.canInteract = false;
      JumpRopeGameController.Instance.EmmaGO.SetActive(false);
      JumpRopeGameController.Instance.ElizabethGO.SetActive(false);
      JumpRopeGameController.Instance.LiamGO.SetActive(false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O08, (UnityAction) (() => { }))
      }, false);
      // ISSUE: reference to a compiler-generated method
      bossWeedEndCutscene.emmaAi.SetFullPath(bossWeedEndCutscene._emmaPathToWeedil, new UnityAction(bossWeedEndCutscene.\u003CSceneRoutine\u003Eb__11_2), 0.0f, true);
      yield return (object) bossWeedEndCutscene.WaitForContinue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D09, false);
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D10, false);
      // ISSUE: reference to a compiler-generated method
      bossWeedEndCutscene.elizabethAi.SetFullPath(bossWeedEndCutscene._elizabethPathToWeedil, new UnityAction(bossWeedEndCutscene.\u003CSceneRoutine\u003Eb__11_3), 0.0f, true);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D11, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D12, false);
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D13, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D14, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O14, (UnityAction) (() => { }))
      }, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Liam);
      DialogueController.Instance.SetDialogueBustVisuals(bossWeedEndCutscene.liamAi.Bust, bossWeedEndCutscene.liamAi.NPCName);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D15, false);
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D16, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D17, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O17, (UnityAction) (() => { }))
      }, false);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D18, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D19, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D20, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O20A, (UnityAction) (() => { })),
        (ScriptLocalization.BossWeedEnd_O20B, (UnityAction) (() => { }))
      }, false);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D07, false);
      yield return (object) new WaitForSeconds(1f);
      JumpRopeGameController.Instance.bossAnim.Play("boss_weed_leave");
      JumpRopeGameController.Instance.Rewards();
      yield return (object) new WaitForSeconds(1f);
      bossWeedEndCutscene.emmaAi.FacingDirection = Direction.South;
      bossWeedEndCutscene.elizabethAi.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      JumpRopeGameController.Instance.Weedil.canInteract = false;
      yield return (object) new WaitForSeconds(1f);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Liam);
      DialogueController.Instance.SetDialogueBustVisuals(bossWeedEndCutscene.liamAi.Bust, bossWeedEndCutscene.liamAi.NPCName);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D22, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O22, (UnityAction) (() => { }))
      }, false);
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
      yield return (object) bossWeedEndCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedEnd_D23, false);
      DialogueController.Instance.SetDialogueBustVisuals(bossWeedEndCutscene.liamAi.Bust, bossWeedEndCutscene.liamAi.NPCName);
      yield return (object) bossWeedEndCutscene.DialogueSingle(ScriptLocalization.BossWeedEnd_D24, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossWeedEnd_O24A, (UnityAction) (() => { })),
        (ScriptLocalization.SeeYouAround, (UnityAction) (() => { }))
      }, false);
      // ISSUE: reference to a compiler-generated method
      bossWeedEndCutscene.elizabethAi.SetFullPath(bossWeedEndCutscene._elizabethPathToExit, new UnityAction(bossWeedEndCutscene.\u003CSceneRoutine\u003Eb__11_4), 0.0f, true);
      // ISSUE: reference to a compiler-generated method
      bossWeedEndCutscene.emmaAi.SetFullPath(bossWeedEndCutscene._emmaPathToExit, new UnityAction(bossWeedEndCutscene.\u003CSceneRoutine\u003Eb__11_5), 0.0f, true);
      // ISSUE: reference to a compiler-generated method
      bossWeedEndCutscene.liamAi.SetFullPath(bossWeedEndCutscene._liamPathToExit, new UnityAction(bossWeedEndCutscene.\u003CSceneRoutine\u003Eb__11_6), 0.0f, true);
      yield return (object) bossWeedEndCutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(1.5f);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilDefeated", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHasHelp", false);
      Utilities.UnlockAcheivement(4);
      Player.Instance.QuestList.AbandonQuest("ANeighborsAid1Quest");
      Player.Instance.QuestList.AbandonQuest("ANeighborsAid2Quest");
      bossWeedEndCutscene.Complete();
    }
  }

  public void SpawnWeeds()
  {
    SceneSettings sceneSettings;
    if (!SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings) || sceneSettings.mapType != MapType.Farm)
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
}
