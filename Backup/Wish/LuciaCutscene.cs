// Decompiled with JetBrains decompiler
// Type: Wish.LuciaCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LuciaCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _luciaPath;
  [SerializeField]
  private List<PathDescription> _nathanielPath;
  private NPCAI luciaAI;
  private NPCAI nathanielAI;

  public override void Complete()
  {
    base.Complete();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    UIHandler.Instance.ShowAllUI();
    this.luciaAI.watchingPlayer = true;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.nathanielAI);
  }

  protected override void Skip()
  {
    base.Skip();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.luciaAI);
  }

  protected override IEnumerator SceneRoutine()
  {
    LuciaCutscene luciaCutscene = this;
    SingletonBehaviour<DayCycle>.Instance.Time = new DateTime(1, 2, 1, 21, 0, 0, DateTimeKind.Utc).ToUniversalTime();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    UIHandler.Instance.HideAllUI(true);
    luciaCutscene.luciaAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia");
    luciaCutscene.nathanielAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel");
    luciaCutscene.nathanielAI.transform.position = (Vector3) luciaCutscene._nathanielPath[0].location;
    luciaCutscene.luciaAI.transform.position = (Vector3) luciaCutscene._luciaPath[0].location;
    luciaCutscene.nathanielAI.FacingDirection = Direction.East;
    luciaCutscene.luciaAI.FacingDirection = Direction.East;
    Player.Instance.SetPosition((Vector3) luciaCutscene._playerPath[0].location);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.luciaAI.Bust, luciaCutscene.luciaAI.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "There you are! I was beginning to worry. I'm the Archmage of Sun Haven, but I don't care too much for that title - just call me Lucia. Let me be the first to welcome you to Sun Haven![]Wait, the wagon driver already said that? Dang it, that man always gets the first greetings... Well, whatever. Here, meet the captain in charge of the soldier in Sun Haven."
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) luciaCutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) luciaCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.nathanielAI.Bust, luciaCutscene.nathanielAI.NPCName);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      "It's Nathaniel, and I'm glad to meet you. You came at a good time, traveler. Sun Haven's never been safer.[]I mean time of year. It's pretty late in the evening, actually."
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) luciaCutscene).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) luciaCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.luciaAI.Bust, luciaCutscene.luciaAI.NPCName);
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      "XX, I want you to come to us if you have any trouble settling in. Just think of us as your North Stars."
    };
    UnityAction onComplete3 = new UnityAction(((Cutscene) luciaCutscene).Continue);
    instance3.PushDialogue(dialogue3, onComplete3);
    yield return (object) luciaCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.nathanielAI.Bust, luciaCutscene.nathanielAI.NPCName);
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>()
    {
      "Wait, can there be two North Stars?"
    };
    UnityAction onComplete4 = new UnityAction(((Cutscene) luciaCutscene).Continue);
    instance4.PushDialogue(dialogue4, onComplete4);
    yield return (object) luciaCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.luciaAI.Bust, luciaCutscene.luciaAI.NPCName);
    DialogueController instance5 = DialogueController.Instance;
    DialogueNode dialogue5 = new DialogueNode();
    dialogue5.dialogueText = new List<string>()
    {
      "In this case, yes. Anyway, XX, follow me to your new home!"
    };
    UnityAction onComplete5 = new UnityAction(((Cutscene) luciaCutscene).Continue);
    instance5.PushDialogue(dialogue5, onComplete5);
    yield return (object) luciaCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.nathanielAI.Bust, luciaCutscene.nathanielAI.NPCName);
    DialogueController instance6 = DialogueController.Instance;
    DialogueNode dialogue6 = new DialogueNode();
    dialogue6.dialogueText = new List<string>()
    {
      "You can take it from here, Lucia. Nice meeting you, and I'll see you around town, neighbor!"
    };
    UnityAction onComplete6 = new UnityAction(((Cutscene) luciaCutscene).Continue);
    instance6.PushDialogue(dialogue6, onComplete6);
    yield return (object) luciaCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    luciaCutscene.nathanielAI.SetFullPath(luciaCutscene._nathanielPath, new UnityAction(luciaCutscene.\u003CSceneRoutine\u003Eb__7_0), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.luciaAI.Bust, luciaCutscene.luciaAI.NPCName);
    DialogueController instance7 = DialogueController.Instance;
    DialogueNode dialogue7 = new DialogueNode();
    dialogue7.dialogueText = new List<string>()
    {
      "Shall we?"
    };
    UnityAction onComplete7 = new UnityAction(((Cutscene) luciaCutscene).Continue);
    instance7.PushDialogue(dialogue7, onComplete7);
    yield return (object) luciaCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    DOVirtual.DelayedCall(2.75f, new TweenCallback(luciaCutscene.\u003CSceneRoutine\u003Eb__7_1), false);
    // ISSUE: reference to a compiler-generated method
    luciaCutscene.luciaAI.SetFullPath(luciaCutscene._luciaPath, new UnityAction(luciaCutscene.\u003CSceneRoutine\u003Eb__7_2), 0.0f, true);
    yield return (object) luciaCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(355.9167f, 124.1562f), "2playerfarm", new UnityAction(luciaCutscene.\u003CSceneRoutine\u003Eb__7_3), onLoad: new UnityAction(luciaCutscene.\u003CSceneRoutine\u003Eb__7_4));
    yield return (object) luciaCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(luciaCutscene.luciaAI.Bust, luciaCutscene.luciaAI.NPCName);
    DialogueController instance8 = DialogueController.Instance;
    DialogueNode dialogue8 = new DialogueNode();
    dialogue8.dialogueText = new List<string>()
    {
      "Here we are, home sweet home! Now we just need to set up your cabin. Go ahead, choose a spot! And don't worry about the weeds, I can get those out of the way for you.[]Here, let me give you a little light to work by."
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete8 = new UnityAction(luciaCutscene.\u003CSceneRoutine\u003Eb__7_5);
    instance8.PushDialogue(dialogue8, onComplete8);
    yield return (object) luciaCutscene.WaitForContinue();
    luciaCutscene.luciaAI.SetAnimationStateFromTester(10, Direction.South);
    yield return (object) new WaitForSeconds(1f);
    Transform transform = Player.Instance.transform.Find("Point Light");
    transform.gameObject.SetActive(true);
    transform.GetComponent<LightFlicker>().SetIntensity(0.1f);
    transform.GetComponent<LightFlicker>().SetIntensityOverTime(0.9f);
    SingletonBehaviour<HelpNotification>.Instance.SendNotification("Place your house anywhere!", 2);
    luciaCutscene.Complete();
  }
}
