// Decompiled with JetBrains decompiler
// Type: Wish.BarracksIntro4_End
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

public class BarracksIntro4_End : Cutscene
{
  [SerializeField]
  private List<PathDescription> nathanielPath;
  [SerializeField]
  private GameObject barrier;

  private void OnDisable() => Cutscene.WithinMultipartCutscene = false;

  public override void Complete()
  {
    base.Complete();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Roza");
    Object.FindObjectOfType<NewTownNorthEntranceQuestManager>().SpawnRozaForSunDragonsProtection4();
    Object.FindObjectOfType<NewTownNorthEntranceQuestManager>().SpawnRozaForSunDragonsProtection6();
    Object.FindObjectOfType<NewTownNorthEntranceQuestManager>().SpawnRozaForSunDragonsProtection8();
    this.barrier.SetActive(false);
    UIHandler.Instance.ShowAllUI();
    Cutscene.WithinMultipartCutscene = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    BarracksIntro4_End barracksIntro4End = this;
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(5);
    barracksIntro4End.barrier.SetActive(true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) barracksIntro4End).Continue));
    yield return (object) barracksIntro4End.WaitForContinue();
    NPCAI npcai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", (Vector3) barracksIntro4End.nathanielPath[0].location);
    npcai.FacingDirection = Direction.South;
    npcai.canInteract = false;
    Player.Instance.SetPosition((Vector3) (barracksIntro4End.nathanielPath[0].location + new Vector2(0.0f, -2f)));
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.BarracksIntro_4_D1
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(barracksIntro4End.\u003CSceneRoutine\u003Eb__4_0);
    instance1.PushDialogue(dialogue, onComplete);
    Player.Instance.Inventory.RemoveItem(201, 1);
    Player.Instance.Inventory.RemoveItem(4000, 1);
    yield return (object) barracksIntro4End.WaitForContinue();
    QuestRewards instance2 = SingletonBehaviour<QuestRewards>.Instance;
    List<SerializedItemDataAmount> questChoiceRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount1 = new SerializedItemDataAmount();
    serializedItemDataAmount1.id = 4000;
    questChoiceRewards.Add(serializedItemDataAmount1);
    SerializedItemDataAmount serializedItemDataAmount2 = new SerializedItemDataAmount();
    serializedItemDataAmount2.id = 201;
    questChoiceRewards.Add(serializedItemDataAmount2);
    List<SerializedItemDataAmount> questGuaranteedRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount3 = new SerializedItemDataAmount();
    serializedItemDataAmount3.id = 60000;
    serializedItemDataAmount3.amount = 100;
    questGuaranteedRewards.Add(serializedItemDataAmount3);
    SerializedItemDataAmount serializedItemDataAmount4 = new SerializedItemDataAmount();
    serializedItemDataAmount4.id = 60003;
    serializedItemDataAmount4.amount = 15;
    questGuaranteedRewards.Add(serializedItemDataAmount4);
    UnityAction onAccept = new UnityAction(((Cutscene) barracksIntro4End).Continue);
    instance2.SetRewards(questChoiceRewards, questGuaranteedRewards, onAccept);
    SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
    yield return (object) barracksIntro4End.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) barracksIntro4End).Complete));
  }
}
