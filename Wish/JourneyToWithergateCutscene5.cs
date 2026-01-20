// Decompiled with JetBrains decompiler
// Type: Wish.JourneyToWithergateCutscene5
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

public class JourneyToWithergateCutscene5 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Apartment", true);
    Player.Instance.QuestList.CompleteQuest("JourneyToWithergate5Quest");
    Player.Instance.QuestList.StartQuest("JourneyToWithergate6Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    JourneyToWithergateCutscene5 withergateCutscene5 = this;
    Player.Instance.SetPosition((Vector3) withergateCutscene5.playerPath[0].location);
    Player.Instance.SetFullPath(withergateCutscene5.playerPath, 3f, new UnityAction(((Cutscene) withergateCutscene5).Continue));
    yield return (object) withergateCutscene5.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) withergateCutscene5.DialogueSingle("... Eh? How long you been standin' there?[]Well, whadd'ya want?", new List<(string, UnityAction)>()
    {
      ("I'm looking for an apartment.", (UnityAction) null),
      ("I need a place to live.", (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) withergateCutscene5.DialogueSingle("Is that so? Well I got one apartment available right now, but I can't have just any old monster off the street livin' here, y'know. I need to know you're a real member of our little community, heh.[]That means you're gonna need two recommendations, so you better start makin' friends.[]It ain't cheap either, 'specially to an outsider. The price is <b>500 tickets.</b>[]... Ah sheesh, don't tell me you ain't got any tickets at all?? You really are new in town.[]Listen, I'll let you take the apartment today and pay me over time. But you should know that - LEGALLY - you ain't a citizen until your apartment is completely paid off.", new List<(string, UnityAction)>()
    {
      ("How do I get tickets?", (UnityAction) (() => response = 0)),
      ("How do I get recommendations?", (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) withergateCutscene5.DialogueSingle("Tickets are the currency in Withergate. You gotta work for it, pal. Do jobs, get money. That's how this world works.", new List<(string, UnityAction)>()
        {
          ("How do I get recommendations?", (UnityAction) null)
        }, false);
        yield return (object) withergateCutscene5.DialogueSingleNoResponse("You don't know two people in town? Dynus almighty... Look, you need to meet people. Go talk to some people on the street. Make some friends, maybe help somebody.[]Once you're friendly enough with a couple of people, come back and see me if you wanna keep that apartment.", true);
        break;
      case 1:
        yield return (object) withergateCutscene5.DialogueSingle("You don't know two people in town? Dynus almighty... Look, you need to meet people. Go talk to some people on the street. Make some friends, maybe help somebody.[]Once you're friendly enough with a couple of people, come back and see me if you wanna keep that apartment.", new List<(string, UnityAction)>()
        {
          ("How do I get tickets?", (UnityAction) null)
        }, false);
        yield return (object) withergateCutscene5.DialogueSingleNoResponse("Tickets are the currency in Withergate. You gotta work for it, pal. Do jobs, get money. That's how this world works.", true);
        break;
    }
    withergateCutscene5.Complete();
  }
}
