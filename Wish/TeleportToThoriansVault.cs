// Decompiled with JetBrains decompiler
// Type: Wish.TeleportToThoriansVault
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

public class TeleportToThoriansVault : Cutscene
{
  [SerializeField]
  private GCDockDistrictQuestManager dockDistrictQuestManager;
  [SerializeField]
  private GCThoriansVaultQuestManager thoriansVaultQuestManager;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject visionCam;
  private NPCAI elyssia;
  private NPCAI mageCristus;

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    Player.Instance.ShowPetGraphics();
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
    if (!((Object) this.dockDistrictQuestManager != (Object) null))
      return;
    this.dockDistrictQuestManager.UpdateQuestStates();
  }

  protected override IEnumerator SceneRoutine()
  {
    TeleportToThoriansVault teleportToThoriansVault = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.dockDistrictQuestManager.TurnOffMageCristusMyraidQuestMaker();
      Player.Instance.Transform.position = new Vector3(770.15f, 213.04f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) teleportToThoriansVault).Continue));
    yield return (object) teleportToThoriansVault.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MageCristus);
    bool conversationActive = true;
    while (conversationActive)
    {
      response = 0;
      yield return (object) teleportToThoriansVault.DialogueSingle(ScriptLocalization.ThoriansVault_D01, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ThoriansVault_O01a, (UnityAction) (() => response = 1)),
        (ScriptLocalization.ThoriansVault_O01b, (UnityAction) (() => response = 2)),
        (ScriptLocalization.Quest_NotRightNow, (UnityAction) (() => response = 3))
      }, false);
      if (response == 1)
      {
        yield return (object) teleportToThoriansVault.TeleportPlayerToVault();
        conversationActive = false;
      }
      else if (response == 2)
      {
        yield return (object) teleportToThoriansVault.ExplainMyriadConversation();
        conversationActive = false;
      }
      else if (response == 3)
      {
        yield return (object) teleportToThoriansVault.CloseConversation();
        conversationActive = false;
      }
    }
  }

  private IEnumerator TeleportPlayerToVault()
  {
    TeleportToThoriansVault teleportToThoriansVault = this;
    yield return (object) teleportToThoriansVault.DialogueSingleNoResponse(ScriptLocalization.ThoriansVault_D02, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(135.5833f, 110.8979f, 0.0f), "ThorianVault", onFade: new UnityAction(teleportToThoriansVault.\u003CTeleportPlayerToVault\u003Eb__8_0), fadeType: SceneFadeType.Fade);
    yield return (object) teleportToThoriansVault.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ThoriansVaultVisionSeen"))
      yield return (object) teleportToThoriansVault.PlayVisionSequence();
    teleportToThoriansVault.Complete();
  }

  private IEnumerator PlayVisionSequence()
  {
    TeleportToThoriansVault teleportToThoriansVault = this;
    DialogueController.Instance.SetDialogueBustVisuals(teleportToThoriansVault.elyssia.Bust, teleportToThoriansVault.elyssia.NPCName);
    yield return (object) teleportToThoriansVault.DialogueSingle(ScriptLocalization.ThoriansVault_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangIntro_D04, (UnityAction) null),
      (ScriptLocalization.ThoriansVault_O06, (UnityAction) null)
    }, false);
    teleportToThoriansVault.thoriansVaultQuestManager = Object.FindObjectOfType<GCThoriansVaultQuestManager>();
    yield return (object) teleportToThoriansVault.DialogueSingle(ScriptLocalization.ThoriansVault_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThoriansVault_O07, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(teleportToThoriansVault.\u003CPlayVisionSequence\u003Eb__9_0));
    yield return (object) teleportToThoriansVault.WaitForContinue();
    yield return (object) new WaitForSeconds(7f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(teleportToThoriansVault.\u003CPlayVisionSequence\u003Eb__9_1));
    yield return (object) teleportToThoriansVault.WaitForContinue();
    yield return (object) teleportToThoriansVault.DialogueSingleNoResponse(ScriptLocalization.ThoriansVault_D08, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ThoriansVaultVisionSeen", true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(teleportToThoriansVault.\u003CPlayVisionSequence\u003Eb__9_2));
    yield return (object) teleportToThoriansVault.WaitForContinue();
  }

  private IEnumerator ExplainMyriadConversation()
  {
    TeleportToThoriansVault teleportToThoriansVault = this;
    int response = 0;
    yield return (object) teleportToThoriansVault.DialogueSingle(ScriptLocalization.ThoriansVault_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThoriansVault_O04, (UnityAction) null)
    }, false);
    yield return (object) teleportToThoriansVault.DialogueSingle(ScriptLocalization.ThoriansVault_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThoriansVault_O01a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Quest_NotRightNow, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) teleportToThoriansVault.TeleportPlayerToVault();
    else
      yield return (object) teleportToThoriansVault.CloseConversation();
  }

  private IEnumerator CloseConversation()
  {
    TeleportToThoriansVault teleportToThoriansVault = this;
    yield return (object) teleportToThoriansVault.DialogueSingleNoResponse(ScriptLocalization.ThoriansVault_D04, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(teleportToThoriansVault.\u003CCloseConversation\u003Eb__11_0));
    yield return (object) teleportToThoriansVault.WaitForContinue();
    teleportToThoriansVault.Complete();
  }
}
