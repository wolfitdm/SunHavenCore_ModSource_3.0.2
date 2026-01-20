// Decompiled with JetBrains decompiler
// Type: Wish.GuardForestCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GuardForestCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _luciaPath;
  private NPCAI luciaAI;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DestroyUtilities.DestroyDebug((Object) this.luciaAI.gameObject);
  }

  protected override IEnumerator SceneRoutine()
  {
    GuardForestCutscene guardForestCutscene = this;
    UIHandler.Instance.HideAllUI(true);
    guardForestCutscene.luciaAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia");
    guardForestCutscene.luciaAI.transform.position = (Vector3) guardForestCutscene._luciaPath[0].location;
    // ISSUE: reference to a compiler-generated method
    guardForestCutscene.luciaAI.SetFullPath(guardForestCutscene._luciaPath, new UnityAction(guardForestCutscene.\u003CSceneRoutine\u003Eb__4_0), 0.0f, true);
    Player.Instance.SetPosition((Vector3) guardForestCutscene._playerPath[0].location);
    Player.Instance.SetFullPath(guardForestCutscene._playerPath, 2.5f);
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(guardForestCutscene.luciaAI.Bust, guardForestCutscene.luciaAI.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "Hey, there you are! I was beginning to worry. I'm the Archmage of Sun Haven, but I don't care too much for that title - just call me Lucia. Let me be the first to welcome you to Sun Haven! Wait, did the Wagon Driver already do that? Darn him, he always gets the first welcome... Anyway, follow me to your new home!",
      "We've been trying to find someone to take care of this farm for a while now, so I was really excited to get your letter. I've got everything prepared for you, XX. Your land is a little rough, but that doesn't make it any less yours. It takes a lot of courage to spend your life savings on a big piece of land like this. Right off the bat, I'm impressed with you, XX!"
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) guardForestCutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) guardForestCutscene.WaitForContinue();
    yield return (object) guardForestCutscene.WaitForContinue();
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      "Here we are, home sweet home! Now we just need to set up your cabin. Go ahead, choose a spot! And don't worry about the weeds and rocks, I can get those out of the way for you. Let me give you a little light to work by."
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(guardForestCutscene.\u003CSceneRoutine\u003Eb__4_1);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) guardForestCutscene.WaitForContinue();
    SingletonBehaviour<HelpNotification>.Instance.SendNotification("Place your house anywhere!", 2);
    guardForestCutscene.Complete();
  }
}
