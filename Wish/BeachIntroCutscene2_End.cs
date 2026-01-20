// Decompiled with JetBrains decompiler
// Type: Wish.BeachIntroCutscene2_End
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

public class BeachIntroCutscene2_End : Cutscene
{
  [SerializeField]
  private PathDescription peterLocation;
  [SerializeField]
  private GameObject barrier;
  private NPCAI peterAI;
  public Fish[] fishSetDeactive;

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC("Peter");
    FishSpawnManager.CanSpawnFish = true;
    Cutscene.WithinMultipartCutscene = false;
  }

  public override void Complete()
  {
    base.Complete();
    this.barrier.SetActive(false);
    FishSpawnManager.CanSpawnFish = true;
    UIHandler.Instance.ShowAllUI();
    Cutscene.WithinMultipartCutscene = false;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.peterAI);
    foreach (Fish fish in this.fishSetDeactive)
      fish?.gameObject.SetActive(true);
  }

  protected override IEnumerator SceneRoutine()
  {
    BeachIntroCutscene2_End introCutscene2End = this;
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(8);
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(9);
    introCutscene2End.barrier.SetActive(true);
    introCutscene2End.peterAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Peter", (Vector3) introCutscene2End.peterLocation.location);
    introCutscene2End.peterAI.FacingDirection = Direction.West;
    introCutscene2End.peterAI.canInteract = false;
    introCutscene2End.peterAI.watchingPlayer = true;
    DialogueController.Instance.SetDialogueBustVisuals(introCutscene2End.peterAI.Bust, introCutscene2End.peterAI.NPCName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.BeachIntroEnd_D1
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(introCutscene2End.\u003CSceneRoutine\u003Eb__6_0);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) introCutscene2End.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) introCutscene2End).Continue));
    yield return (object) introCutscene2End.WaitForContinue();
    introCutscene2End.Complete();
  }
}
