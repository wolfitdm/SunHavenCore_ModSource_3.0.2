// Decompiled with JetBrains decompiler
// Type: Wish.DynusCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DynusCutscene : Cutscene, IDisableOnSceneUnload
{
  public Dynus dynus;
  public MainMusic fightMusic;
  public MainMusic defaultMusic;
  private bool finishedFromFight;
  [SerializeField]
  private Daybreak1bCutscene daybreak1BCutscene;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    if (this.finishedFromFight)
    {
      Debug.Log((object) "Fought Dynus");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FoughtDynus", true);
    }
    UIHandler.Instance.ShowAllUI();
    this.dynus.GenerateCycle(true);
    this.dynus.GetDialogueTree();
    this.dynus.canInteract = true;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("EpilogueStarted"))
      return;
    Player.Instance.QuestList.StartQuest("Daybreak1BQuest");
    this.daybreak1BCutscene.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    DynusCutscene dynusCutscene = this;
    dynusCutscene.dynus.EndFight();
    dynusCutscene.ChangeMusic(dynusCutscene.defaultMusic);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
    if (dynusCutscene.finishedFromFight)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BeatDynus", true);
      Utilities.UnlockAcheivement(23);
      yield return (object) new WaitForSeconds(0.8f);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("EpilogueStarted"))
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          ScriptLocalization.Dynus_BattleEnd_D1
        };
        UnityAction onComplete = new UnityAction(((Cutscene) dynusCutscene).Continue);
        instance.PushDialogue(dialogue, onComplete);
        yield return (object) dynusCutscene.WaitForContinue();
      }
    }
    else
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AppeasedDynus", true);
      Utilities.UnlockAcheivement(22);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.Dynus_BattleEnd_D2
      };
      UnityAction onComplete = new UnityAction(((Cutscene) dynusCutscene).Continue);
      instance.PushDialogue(dialogue, onComplete);
      yield return (object) dynusCutscene.WaitForContinue();
    }
    QuestRewards instance1 = SingletonBehaviour<QuestRewards>.Instance;
    List<SerializedItemDataAmount> questChoiceRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount1 = new SerializedItemDataAmount();
    serializedItemDataAmount1.amount = 1;
    serializedItemDataAmount1.id = 4005;
    questChoiceRewards.Add(serializedItemDataAmount1);
    SerializedItemDataAmount serializedItemDataAmount2 = new SerializedItemDataAmount();
    serializedItemDataAmount2.amount = 1;
    serializedItemDataAmount2.id = 10492;
    questChoiceRewards.Add(serializedItemDataAmount2);
    SerializedItemDataAmount serializedItemDataAmount3 = new SerializedItemDataAmount();
    serializedItemDataAmount3.amount = 1;
    serializedItemDataAmount3.id = 10493;
    questChoiceRewards.Add(serializedItemDataAmount3);
    SerializedItemDataAmount serializedItemDataAmount4 = new SerializedItemDataAmount();
    serializedItemDataAmount4.amount = 1;
    serializedItemDataAmount4.id = 10494;
    questChoiceRewards.Add(serializedItemDataAmount4);
    List<SerializedItemDataAmount> questGuaranteedRewards = new List<SerializedItemDataAmount>();
    SerializedItemDataAmount serializedItemDataAmount5 = new SerializedItemDataAmount();
    serializedItemDataAmount5.amount = 500;
    serializedItemDataAmount5.id = 60003;
    questGuaranteedRewards.Add(serializedItemDataAmount5);
    SerializedItemDataAmount serializedItemDataAmount6 = new SerializedItemDataAmount();
    serializedItemDataAmount6.amount = 250;
    serializedItemDataAmount6.id = 60005;
    questGuaranteedRewards.Add(serializedItemDataAmount6);
    SerializedItemDataAmount serializedItemDataAmount7 = new SerializedItemDataAmount();
    serializedItemDataAmount7.amount = 200;
    serializedItemDataAmount7.id = 60002;
    questGuaranteedRewards.Add(serializedItemDataAmount7);
    SerializedItemDataAmount serializedItemDataAmount8 = new SerializedItemDataAmount();
    serializedItemDataAmount8.amount = 2000;
    serializedItemDataAmount8.id = 60000;
    questGuaranteedRewards.Add(serializedItemDataAmount8);
    UnityAction onAccept = new UnityAction(((Cutscene) dynusCutscene).Continue);
    instance1.SetRewards(questChoiceRewards, questGuaranteedRewards, onAccept);
    SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
    yield return (object) dynusCutscene.WaitForContinue();
    Player.Instance.QuestList.CompleteQuest("ConfrontingDynus6Quest");
    dynusCutscene.Complete();
  }

  public void Fight()
  {
    this.finishedFromFight = true;
    this.dynus.canInteract = false;
    this.dynus.StartFight();
    this.ChangeMusic(this.fightMusic);
  }

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 2f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      Object.Instantiate<MainMusic>(music);
    }));
  }

  public void CompleteOffering()
  {
    this.finishedFromFight = false;
    this.Begin();
  }

  public void Disable() => DestroyUtilities.DestroyDebug((Object) this.gameObject);
}
