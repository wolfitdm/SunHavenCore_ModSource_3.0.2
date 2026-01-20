// Decompiled with JetBrains decompiler
// Type: Wish.JourneyToWithergateCutscene4
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class JourneyToWithergateCutscene4 : Cutscene
{
  [SerializeField]
  private List<PathDescription> cordeliaPath1;
  [SerializeField]
  private List<PathDescription> cordeliaPath2;
  [SerializeField]
  private List<PathDescription> cordeliaPath3;
  [SerializeField]
  private List<PathDescription> playerPath1;
  [SerializeField]
  private List<PathDescription> playerPath2;
  [SerializeField]
  private List<PathDescription> dariusPath1;
  [SerializeField]
  private List<PathDescription> xylaPath1;
  private NPCAI cordelia;
  private NPCAI darius;
  private NPCAI xyla;

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cordelia);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.darius);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.xyla);
    Player.Instance.QuestList.CompleteQuest("JourneyToWithergate4Quest");
    Player.Instance.QuestList.StartQuest("JourneyToWithergate5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToCordelia", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToXyla", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToDarius", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    JourneyToWithergateCutscene4 withergateCutscene4 = this;
    withergateCutscene4.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", (Vector3) withergateCutscene4.cordeliaPath1[0].location);
    Player.Instance.SetFullPath(withergateCutscene4.playerPath1, 4f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.North;
    }));
    yield return (object) withergateCutscene4.WaitForContinue();
    withergateCutscene4.cordelia.SetFullPath(withergateCutscene4.cordeliaPath1, new UnityAction(((Cutscene) withergateCutscene4).Continue), 0.0f, true);
    yield return (object) withergateCutscene4.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.cordelia.Bust, withergateCutscene4.cordelia.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("Ew, an outsider coming in through the sewer. How vulgar.[]It's your unlucky day. My name is Cordelia, and I hold a seat on the Demon King Minos's royal council. As it happens, I'm on my way to see the prince right this moment. I'm sure he'll be thrilled to meet you.", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(withergateCutscene4.playerPath2[0].location, "Withergatecastletransition", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.cordelia.transform.position = (Vector3) this.cordeliaPath2[0].location;
      this.cordelia.Scene = "Withergatecastletransition";
    }));
    yield return (object) withergateCutscene4.WaitForContinue();
    withergateCutscene4.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", (Vector3) withergateCutscene4.dariusPath1[0].location);
    withergateCutscene4.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", (Vector3) withergateCutscene4.xylaPath1[0].location);
    Player.Instance.SetFullPath(withergateCutscene4.playerPath2, withergateCutscene4.cordelia._pathMoveSpeed);
    withergateCutscene4.cordelia.SetFullPath(withergateCutscene4.cordeliaPath2, (UnityAction) (() => this.cordelia.FacingDirection = Direction.West), 0.0f, true);
    withergateCutscene4.darius.SetFullPath(withergateCutscene4.dariusPath1, new UnityAction(((Cutscene) withergateCutscene4).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    withergateCutscene4.xyla.SetFullPath(withergateCutscene4.xylaPath1);
    yield return (object) withergateCutscene4.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.darius.Bust, withergateCutscene4.darius._bustOffset, withergateCutscene4.darius.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("What's this? Did you catch something for dinner?", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.cordelia.Bust, withergateCutscene4.cordelia.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("I found this intruder sneaking in through the sewer system.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.darius.Bust, withergateCutscene4.darius._bustOffset, withergateCutscene4.darius.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("The sewer, you said? So old Charon is still repaying his debt. Good to know.[]Cordelia, I believe there's a matter at the pet shop that requires your attention. You go ahead. Xyla and I will handle this.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.cordelia.Bust, withergateCutscene4.cordelia.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("Yes, Prince Darius.", true);
    withergateCutscene4.cordelia.SetFullPath(withergateCutscene4.cordeliaPath3);
    yield return (object) new WaitForSeconds(1.75f);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.darius.Bust, withergateCutscene4.darius._bustOffset, withergateCutscene4.darius.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("Don't think yourself too clever just because you found your way through the sewers like a rat.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.xyla.Bust, withergateCutscene4.xyla._bustOffset, withergateCutscene4.xyla.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("Didn't Cordelia block that entrance off with a fog spell?", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.darius.Bust, withergateCutscene4.darius._bustOffset, withergateCutscene4.darius.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("The intruder seems to have gotten past it. The problem with confusion spells is that they rely on the subject having brains.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.xyla.Bust, withergateCutscene4.xyla._bustOffset, withergateCutscene4.xyla.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("I told King Minos the sewer was a weak spot... You should talk to your daddy, Darius.", false);
    int option = 0;
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.darius.Bust, withergateCutscene4.darius._bustOffset, withergateCutscene4.darius.NPCName);
    yield return (object) withergateCutscene4.DialogueSingle("It's irrelevant now.[]What are you here for, outsider?", new List<(string, UnityAction)>()
    {
      ("I need to speak with Dynus.", (UnityAction) (() => option = 0)),
      ("It's none of your business.", (UnityAction) (() => option = 1))
    }, false);
    if (option == 1)
      yield return (object) withergateCutscene4.DialogueSingle("You don't seem to understand the situation here. You're in MY custody. If you don't answer my question, you'll spend the next 5 years locked in my dungeon before I decide to ask again.", new List<(string, UnityAction)>()
      {
        ("I need to speak with Dynus.", (UnityAction) (() => option = 0))
      }, false);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("The Moon Dragon? You think you can break into our city and waltz right up to Dynus, just like that? You've got some nerve for a little rat!", false);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("Anyone seeking audience with the Moon Dragon must be granted permission by King Minos.[]Unfortunately for you, he won't waste time with worthless tourists. King Minos only speaks to his citizens.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.xyla.Bust, withergateCutscene4.xyla._bustOffset, withergateCutscene4.xyla.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("That's right, outsider. You want to talk to King Minos? You better start looking for a home here![]Actually, I think the apartment building down the road has vacancies.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.darius.Bust, withergateCutscene4.darius._bustOffset, withergateCutscene4.darius.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("I wasn't going to tell that to the outsider, Xyla, but since you seem to want a sewer rat for a neighbor... yes, I believe the apartment building does have one room available.", true);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.xyla.Bust, withergateCutscene4.xyla._bustOffset, withergateCutscene4.xyla.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("It's not like they can get an apartment there anyway. Mine cost me a whole 500 tickets! And I'm guessing the outsider isn't <i>exactly</i> rich in Withergate tickets.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.darius.Bust, withergateCutscene4.darius._bustOffset, withergateCutscene4.darius.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("That's enough Xyla. Let's leave our unwelcome guest. They're no threat to us. Guards, escort them back to the sewer they crawled out of.", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergateCutscene4.xyla.Bust, withergateCutscene4.xyla._bustOffset, withergateCutscene4.xyla.NPCName);
    yield return (object) withergateCutscene4.DialogueSingleNoResponse("Catch you later, sewer rat!", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(withergateCutscene4.playerPath1[0].location, "WithergateOutskirts", new UnityAction(((Cutscene) withergateCutscene4).Continue));
    yield return (object) withergateCutscene4.WaitForContinue();
    withergateCutscene4.Complete();
  }
}
