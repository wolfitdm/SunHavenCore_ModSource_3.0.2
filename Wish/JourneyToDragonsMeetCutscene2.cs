// Decompiled with JetBrains decompiler
// Type: Wish.JourneyToDragonsMeetCutscene2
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

public class JourneyToDragonsMeetCutscene2 : Cutscene
{
  private NPCAI luciaAI;
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPath;

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.luciaAI);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.StartQuest("TheSunDragonsProtection3Quest");
    this.luciaAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(116f, 87.85802f, 0.0f));
    this.luciaAI.FacingDirection = Direction.West;
    this.luciaAI.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "XX, Elios gave you his <color=#39CCFF>blessing</color>! That means you're <color=#39CCFF>Blessed</color>, like me![]I had suspected there might be some magical energy in you when we first met, but now Elios has <i>awakened</i>  that energy - it's simply <i>bursting</i>  from you![]Elios gave me his blessing when I was much younger, so I know it can be a lot to take in... I'm always available if you feel the need to talk, is what I'm saying.[]For now, however, shall we head back home?"
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "I'm ready to go."),
            action = (UnityAction) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(267.5417f, 299.76f, 0.0f), "Town10", onFade: (UnityAction) (() =>
            {
              Player.Instance.facingDirection = Direction.South;
              SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.luciaAI);
            })))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => "I'd rather stay."),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
          }
        }
      }
    });
  }

  protected override IEnumerator SceneRoutine()
  {
    JourneyToDragonsMeetCutscene2 dragonsMeetCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(dragonsMeetCutscene2._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    dragonsMeetCutscene2.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    dragonsMeetCutscene2.cinCamera.cameraSpots[0].zoom = 11.25f;
    dragonsMeetCutscene2.cinCamera.gameObject.SetActive(true);
    dragonsMeetCutscene2.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    int response = 0;
    string opener = "";
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        opener = $"I have been waiting for you, XX. Step forward, let me see who you are.[] <sprite=\"race_dialogue_human_icon\" index=0>   ...I see, a Human. Sun Haven owes much of its history and prosperity to Humankind. Take pride in your lineage, XX. But know that it will be up to you to prove that Sun Haven can be a home to <i>all</i>  people.";
        break;
      case 1:
        opener = $"I have been waiting for you, XX. Step forward, let me see who you are.[] <sprite=\"race_dialogue_elf_icon\" index=0>   ...I see, An Elf. I remember a time when all Elves lived in seclusion. Your presence in Sun Haven is proof that the world is changing. With your efforts, it may continue to change ever more.";
        break;
      case 2:
        opener = $"I have been waiting for you, XX. Step forward, let me see who you are.[] <sprite=\"race_dialogue_amari_icon\" index=0>   ...I see, an Amari. Yours is a wild heart, guided by the clarity of your instinct. There are already some Amari who call Sun Haven their home. Just as they do, you can help build a better future for us all.";
        break;
      case 3:
        opener = $"I have been waiting for you, XX. Step forward, let me see who you are.[] <sprite=\"race_dialogue_naga_icon\" index=0>   ...I see, a Naga. The world has been missing your race. Sun Haven is honored with your presence. You prove to all that anyone can find a home in Sun Haven.";
        break;
      case 4:
        opener = $"I have been waiting for you, XX. Step forward, let me see who you are.[] <sprite=\"race_dialogue_elemental_icon\" index=0>   ...I see, An Elemental. A race as old as dragons, born of primordial elements. Always remember where you came from, XX. But never forget where you can yet go.";
        break;
      case 5:
        opener = $"I have been waiting for you, XX. Step forward, let me see who you are.[] <sprite=\"race_dialogue_angel_icon\" index=0>   ...I see, an Angel. Sun Haven grows brighter in your presence. That radiance can light a path to a new future for all, if you choose.";
        break;
      case 6:
        opener = $"I have been waiting for you, XX. Step forward, let me see who you are.[] <sprite=\"race_dialogue_demon_icon\" index=0>   ...I see, a Demon. Demons are a powerful people, though often mistrusted by others. It falls on you to champion Demonkind and prove that all races can live not just in harmony, but in friendship.";
        break;
    }
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) dragonsMeetCutscene2.DialogueSingleNoResponse(opener, false);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "It is fortunate that Lucia brought you here unharmed.[]I am Elios, the Sun Dragon and guardian of Sun Haven.[]Sun Haven is an enduring community with a bountiful future. I carry the responsibility of preserving the commonwealth here. It is not a duty I take lightly.[]As guardian, I prefer to see each new arrival myself. XX, I require a glimpse of your innermost self.[]Clear your mind. Respond only with the purest truth.",
      "XX, for whom do you live your life?"
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => "Myself."),
          action = (UnityAction) (() => response = 0)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "My friends."),
          action = (UnityAction) (() => response = 1)
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => "My family."),
          action = (UnityAction) (() => response = 2)
        }
      },
      {
        4,
        new Response()
        {
          responseText = (StringFunction) (() => "My ancestors."),
          action = (UnityAction) (() => response = 3)
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) dragonsMeetCutscene2).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) dragonsMeetCutscene2.WaitForContinue();
    string str = "";
    switch (response)
    {
      case 0:
        str = "Yourself, I see. Indeed, every tree in the forest must lift itself out of the dirt.[]XX, where do you feel the strongest natural connection?";
        break;
      case 1:
        str = "Your friends, I see. Indeed, no one tree can make a forest.[]XX, where do you feel the strongest natural connection?";
        break;
      case 2:
        str = "Your family, I see. Indeed, the tree can not grow without the seed.[]XX, where do you feel the strongest natural connection?";
        break;
      case 3:
        str = "Your ancestors, I see. Indeed, the fires of the past fertilize today's soil.[]XX, where do you feel the strongest natural connection?";
        break;
    }
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>() { str };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => "A blazing fire.")
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "A soaring cloud.")
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => "A flowing river.")
        }
      },
      {
        4,
        new Response()
        {
          responseText = (StringFunction) (() => "A standing tree.")
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) dragonsMeetCutscene2).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) dragonsMeetCutscene2.WaitForContinue();
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      "XX, what sets your heart alight?"
    };
    dialogue3.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => "Fulfilling my destiny.")
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "Living in the moment.")
        }
      }
    };
    UnityAction onComplete3 = new UnityAction(((Cutscene) dragonsMeetCutscene2).Continue);
    instance3.PushDialogue(dialogue3, onComplete3, false);
    yield return (object) dragonsMeetCutscene2.WaitForContinue();
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>()
    {
      "Hm... How curious. XX, there is power within you. Your energy is almost familiar. Were I blind, I would surely think a young dragon stood before me.[]I cannot say what this means for your fate, but this power will only grow. Mind your ways. Explore your connection with this magic. Nurture yourself.[]And XX, your powers will undoubtedly have consequences on our world. Though this responsibility falls only on you, remember that you are not alone.[]Do not alienate yourself from your neighbors. They will support you when you falter.[]I grant you my blessing, XX.[]You now have access to the great power that resides within you, but you must hone your skills before continuing on your journey. When the time is right, I will reach out to guide you.[]As you leave this place, you enter your new life. Walk confidently toward your fortune, XX."
    };
    UnityAction onComplete4 = new UnityAction(((Cutscene) dragonsMeetCutscene2).Continue);
    instance4.PushDialogue(dialogue4, onComplete4);
    yield return (object) dragonsMeetCutscene2.WaitForContinue();
    Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection2Quest", new UnityAction(((Cutscene) dragonsMeetCutscene2).Continue));
    yield return (object) dragonsMeetCutscene2.WaitForContinue();
    dragonsMeetCutscene2.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(dragonsMeetCutscene2.cinCamera.transform.position);
    dragonsMeetCutscene2.Complete();
  }
}
