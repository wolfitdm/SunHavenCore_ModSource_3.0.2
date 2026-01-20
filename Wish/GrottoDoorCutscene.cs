// Decompiled with JetBrains decompiler
// Type: Wish.GrottoDoorCutscene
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

public class GrottoDoorCutscene : Cutscene
{
  private NPCAI zaria;
  private NPCAI karish;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToBoss;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToSpawn;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToSpawn;
  private int response;

  public override void Initialize()
  {
    base.Initialize();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated"))
      return;
    this.InitializeNPCs();
  }

  private void InitializeNPCs()
  {
    this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToSpawn[0].location);
    this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToSpawn[0].location);
    this.zaria.FacingDirection = Direction.South;
    this.karish.FacingDirection = Direction.South;
    this.zaria.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.GrottoDoor_D01
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImReady),
            action = (UnityAction) (() => this.zaria.EndInteract(0))
          }
        }
      }
    });
    this.karish.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.GrottoDoor_D02
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ImReady),
            action = (UnityAction) (() => this.karish.EndInteract(0))
          }
        }
      }
    });
  }

  public override void Complete()
  {
    Player.Instance.ShowPetGraphics();
    this.ExitCutscene();
    UIHandler.Instance.ShowAllUI();
    if (this.response != 1)
      return;
    DestroyUtilities.DestroyDebug((Object) this.gameObject);
  }

  protected override IEnumerator SceneRoutine()
  {
    GrottoDoorCutscene grottoDoorCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDefaultBox((string) null);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated"))
    {
      // ISSUE: reference to a compiler-generated method
      // ISSUE: reference to a compiler-generated method
      yield return (object) grottoDoorCutscene.DialogueSingle(ScriptLocalization.GrottoDoor_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GrottoDoor_O03A, new UnityAction(grottoDoorCutscene.\u003CSceneRoutine\u003Eb__9_2)),
        (ScriptLocalization.ImNotReadyYet, new UnityAction(grottoDoorCutscene.\u003CSceneRoutine\u003Eb__9_3))
      }, false);
      if (grottoDoorCutscene.response == 1)
      {
        // ISSUE: reference to a compiler-generated method
        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(grottoDoorCutscene.playerPathToBoss[0].location, "UnderwaterBossArena", onLoad: new UnityAction(grottoDoorCutscene.\u003CSceneRoutine\u003Eb__9_0));
        yield return (object) grottoDoorCutscene.WaitForContinue();
      }
    }
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated") && Player.Instance.QuestList.HasQuest("TheCallOf1Quest"))
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(grottoDoorCutscene.playerPathToBoss[0].location, "UnderwaterBossArena", onLoad: new UnityAction(grottoDoorCutscene.\u003CSceneRoutine\u003Eb__9_1));
      yield return (object) grottoDoorCutscene.WaitForContinue();
    }
    else
      yield return (object) grottoDoorCutscene.DialogueSingleNoResponse("The door is sealed tightly shut, the weight of the fathoms is... unfathomable! Hopefully tentacle-face and his overgrown pet stay stuck for a good, long time.", false);
    grottoDoorCutscene.Complete();
  }
}
