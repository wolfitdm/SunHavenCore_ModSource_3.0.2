// Decompiled with JetBrains decompiler
// Type: Wish.QuarryCutscene2_End
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class QuarryCutscene2_End : Cutscene
{
  [SerializeField]
  private PathDescription solonLocation;
  [SerializeField]
  private GameObject barrier;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.barrier.SetActive(false);
    Cutscene.WithinMultipartCutscene = false;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Solon");
  }

  private void OnDisable()
  {
    Cutscene.WithinMultipartCutscene = false;
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(7);
  }

  protected override IEnumerator SceneRoutine()
  {
    QuarryCutscene2_End quarryCutscene2End = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) quarryCutscene2End).Continue));
    quarryCutscene2End.barrier.SetActive(true);
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(7);
    yield return (object) quarryCutscene2End.WaitForContinue();
    NPCAI solonAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Solon", (Vector3) quarryCutscene2End.solonLocation.location);
    solonAI.FacingDirection = Direction.South;
    solonAI.canInteract = false;
    solonAI.watchingPlayer = true;
    Player.Instance.SetPosition((Vector3) (quarryCutscene2End.solonLocation.location + new Vector2(0.0f, -2f)));
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(solonAI.Bust, solonAI.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "That will do it! Thanks for the help, farmer.[]Name's Solon. I run the blacksmith here, so swing by if you need any tools or armor."
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(quarryCutscene2End.\u003CSceneRoutine\u003Eb__4_0);
    instance1.PushDialogue(dialogue, onComplete, false);
    yield return (object) quarryCutscene2End.WaitForContinue();
    QuestRewards instance2 = SingletonBehaviour<QuestRewards>.Instance;
    List<SerializedItemDataAmount> questChoiceRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount1 = new SerializedItemDataAmount();
    serializedItemDataAmount1.id = 3101;
    questChoiceRewards.Add(serializedItemDataAmount1);
    SerializedItemDataAmount serializedItemDataAmount2 = new SerializedItemDataAmount();
    serializedItemDataAmount2.id = 3301;
    questChoiceRewards.Add(serializedItemDataAmount2);
    SerializedItemDataAmount serializedItemDataAmount3 = new SerializedItemDataAmount();
    serializedItemDataAmount3.id = 3201;
    questChoiceRewards.Add(serializedItemDataAmount3);
    SerializedItemDataAmount serializedItemDataAmount4 = new SerializedItemDataAmount();
    serializedItemDataAmount4.id = 3501;
    questChoiceRewards.Add(serializedItemDataAmount4);
    List<SerializedItemDataAmount> questGuaranteedRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount5 = new SerializedItemDataAmount();
    serializedItemDataAmount5.id = 60000;
    serializedItemDataAmount5.amount = 100;
    questGuaranteedRewards.Add(serializedItemDataAmount5);
    SerializedItemDataAmount serializedItemDataAmount6 = new SerializedItemDataAmount();
    serializedItemDataAmount6.id = 60006;
    serializedItemDataAmount6.amount = 15;
    questGuaranteedRewards.Add(serializedItemDataAmount6);
    UnityAction onAccept = new UnityAction(((Cutscene) quarryCutscene2End).Continue);
    instance2.SetRewards(questChoiceRewards, questGuaranteedRewards, onAccept);
    SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
    yield return (object) quarryCutscene2End.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) quarryCutscene2End).Continue));
    yield return (object) quarryCutscene2End.WaitForContinue();
    quarryCutscene2End.Complete();
  }
}
