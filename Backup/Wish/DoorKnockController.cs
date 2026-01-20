// Decompiled with JetBrains decompiler
// Type: Wish.DoorKnockController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DoorKnockController : Cutscene
{
  private NPCAI npc;
  private string text_Enter;
  private string text_HangOut;
  [Header("Door Knock")]
  [SerializeField]
  private ScenePortalSpot portal;
  [SerializeField]
  private int waitTime;
  [SerializeField]
  private string greeting;
  [SerializeField]
  private string keyGreeting;
  [SerializeField]
  private bool hasDoubleDoor;
  private static bool atDoubleDoor;
  [Header("Hang Out")]
  [SerializeField]
  private bool hasHangOutCutscene = true;
  [SerializeField]
  private string hangOutMsg;
  [SerializeField]
  private string keyHangOutMsg;
  [SerializeField]
  private Cutscene hangoutCutscene;
  [Header("Relationship Requirements")]
  [SerializeField]
  private NPCRelationship npcRelationshipToEnter;
  [SerializeField]
  private NPCRelationship npcRelationshipToHangOut;
  [Header("Door Knock Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPathFromDoor;
  [SerializeField]
  private List<PathDescription> npcPathToDoor;
  private Vector3 npcPreviousPos;
  private string npcPreviousScene;

  public void KnockOnDoor()
  {
    this.SetTextColor();
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    dictionary.Add(0, new Response()
    {
      responseText = (StringFunction) (() => this.text_Enter),
      action = (UnityAction) (() => this.Enter())
    });
    dictionary.Add(1, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.Portals_Knock),
      action = (UnityAction) (() => this.SummonNPC())
    });
    if ((Object) this.hangoutCutscene != (Object) null && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.hangoutCutscene.Progress.progressID) && this.hasHangOutCutscene)
      dictionary.Add(2, new Response()
      {
        responseText = (StringFunction) (() => this.text_HangOut),
        action = (UnityAction) (() => this.HangoutWithNPC())
      });
    dictionary.Add(3, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
      action = (UnityAction) (() => { })
    });
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Portals_AcceptingVisitors
      },
      responses = dictionary
    });
  }

  private void Enter()
  {
    if (!this.CheckRelationshipToEnter())
      return;
    this.portal.EnterHouse((UnityAction) (() => Player.Instance.facingDirection = Direction.North));
  }

  private void SummonNPC()
  {
    this.npc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(this.npcRelationshipToEnter.NPCname);
    if (!this.hasDoubleDoor)
    {
      this.npcPreviousPos = this.npc.transform.position;
      this.npcPreviousScene = this.npc.Scene;
    }
    else if (!DoorKnockController.atDoubleDoor)
    {
      this.npcPreviousPos = this.npc.transform.position;
      this.npcPreviousScene = this.npc.Scene;
      DoorKnockController.atDoubleDoor = true;
    }
    this.StartCoroutine(this.SceneRoutine());
  }

  private void HangoutWithNPC()
  {
    if (!this.CheckRelationshipToHangOut())
      return;
    this.hangoutCutscene.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    DoorKnockController doorKnockController = this;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(doorKnockController.playerPath, 2.1f, new UnityAction(doorKnockController.\u003CSceneRoutine\u003Eb__24_0));
    yield return (object) doorKnockController.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    // ISSUE: reference to a compiler-generated method
    doorKnockController.npc.SetFullPath(doorKnockController.npcPathFromDoor, new UnityAction(doorKnockController.\u003CSceneRoutine\u003Eb__24_1), 0.0f, true);
    yield return (object) doorKnockController.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(doorKnockController.npc.Bust, doorKnockController.npc.NPCName);
    yield return (object) doorKnockController.DialogueSingleNoResponse(LocalizeText.TranslateText(doorKnockController.keyGreeting, doorKnockController.greeting), true);
    doorKnockController.WaitToLeave();
  }

  private void WaitToLeave()
  {
    DOVirtual.DelayedCall((float) this.waitTime, (TweenCallback) (() => this.Complete()));
  }

  public override void Complete()
  {
    if (this.npc._talking)
    {
      this.WaitToLeave();
    }
    else
    {
      this.npc.transform.position = this.npcPreviousPos;
      this.npc.Scene = this.npcPreviousScene;
      DoorKnockController.atDoubleDoor = false;
      this.ExitCutscene();
    }
  }

  private void SetTextColor()
  {
    string localizedActualNpcName = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(this.npcRelationshipToEnter.NPCname).LocalizedActualNPCName;
    this.text_Enter = this.CheckRelationshipToEnter() ? ScriptLocalization.Portals_EnterAnyways : Regex.Replace(ScriptLocalization.Portals_EnterRequireHearts, "1111", localizedActualNpcName) ?? "";
    if (!this.CheckRelationshipToHangOut())
    {
      string str = Regex.Replace(ScriptLocalization.Portals_HangoutRequireHearts, "1111", localizedActualNpcName) ?? "";
      this.text_HangOut = $"<color=\"red\">{LocalizeText.TranslateText(this.keyHangOutMsg, this.hangOutMsg)}. {str}";
    }
    else
      this.text_HangOut = LocalizeText.TranslateText(this.keyHangOutMsg, this.hangOutMsg);
  }

  private bool CheckRelationshipToEnter()
  {
    return SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(this.npcRelationshipToEnter.NPCname) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.npcRelationshipToEnter.NPCname] >= (double) this.npcRelationshipToEnter.relationship;
  }

  private bool CheckRelationshipToHangOut()
  {
    return SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(this.npcRelationshipToHangOut.NPCname) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.npcRelationshipToHangOut.NPCname] >= (double) this.npcRelationshipToHangOut.relationship;
  }
}
