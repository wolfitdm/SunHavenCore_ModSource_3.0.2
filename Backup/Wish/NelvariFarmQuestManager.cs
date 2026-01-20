// Decompiled with JetBrains decompiler
// Type: Wish.NelvariFarmQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using SunHaven.DataSystems;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NelvariFarmQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private DialogueDataType newGorwinOneLiner;
  [SerializeField]
  private DialogueDataType newWesleyOneLiner;
  [SerializeField]
  private DialogueDataType newLilyOneLiner;
  private NPCAI gorwin;
  private NPCAI wesley;
  private NPCAI lily;
  private NPCAI lilySnaccoonFestival;
  [SerializeField]
  private Cutscene SnaccoonFestInviteCutscene;

  public int Order => 80 /*0x50*/;

  public void Initialize()
  {
    this.SpawnLilySnaccoonFestival(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
  }

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnLilySnaccoonFestival);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnLilySnaccoonFestival);
  }

  private void OnDisable()
  {
    if ((bool) (Object) this.gorwin)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gorwin);
    if ((bool) (Object) this.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
    if ((bool) (Object) this.lily)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lily);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnLilySnaccoonFestival);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnLilySnaccoonFestival);
  }

  private void Update()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    if ((bool) (Object) Player.Instance && !GameManager.SceneTransitioning)
      SingletonBehaviour<FoliageManager>.Instance?.SpawnInitialFoliageNelvari();
    if (Player.Instance.QuestList.HasQuest("ANewHome3Quest"))
    {
      if (!(bool) (Object) this.gorwin)
      {
        this.gorwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Gorwin", new Vector3(142.2917f, 100.8806f, 0.0f));
        this.gorwin.FacingDirection = Direction.West;
        this.gorwin.CanTurnInQuests = true;
        this.gorwin._currentCycle = this.newGorwinOneLiner;
        this.gorwin.GetDialogueTree();
      }
      if (!(bool) (Object) this.wesley)
      {
        this.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(142.2917f, 103.0608f, 0.0f));
        this.wesley.FacingDirection = Direction.South;
        this.wesley._currentCycle = this.newWesleyOneLiner;
        this.wesley.GetDialogueTree();
      }
      if (!(bool) (Object) this.lily)
      {
        this.lily = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lily", new Vector3(144.25f, 103.0608f, 0.0f));
        this.lily.FacingDirection = Direction.South;
        this.lily._currentCycle = this.newLilyOneLiner;
        this.lily.GetDialogueTree();
      }
    }
    if (Cutscene.Active || !Player.Instance.QuestList.HasQuest("ANewHome4Quest") || (bool) (Object) this.lily)
      return;
    this.lily = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lily", new Vector3(144.25f, 103.0608f, 0.0f));
    this.lily.CanTurnInQuests = true;
    this.lily.FacingDirection = Direction.South;
    this.lily.canInteract = false;
    this.lily.GetDialogueTree();
  }

  private void SpawnLilySnaccoonFestival(int hour, int minute)
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NelvariFarm") || SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter || DayCycle.MonthDay != 7 || ((bool) (Object) this.lilySnaccoonFestival || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("SnaccoonFestival2Quest")) && ((bool) (Object) this.lilySnaccoonFestival || hour < 12 || hour > 23 || !Player.Instance.QuestList.HasQuest("SnaccoonFestival3Quest")))
      return;
    this.lilySnaccoonFestival = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lily", new Vector3(143.2083f, 103.709f, 0.0f), "NelvariFarm");
    this.lilySnaccoonFestival.QuestReadyToTurnIn("SnaccoonFestival1Quest");
    this.lilySnaccoonFestival.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.SnaccoonFest_Invite_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SnaccoonFest_Invite_R1a),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.CompleteQuest("SnaccoonFestival2Quest");
              this.SnaccoonFestInviteCutscene.Begin();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SnaccoonFest_Invite_R1b),
            action = (UnityAction) (() => this.NPCResponse(this.lilySnaccoonFestival, ScriptLocalization.SnaccoonFest_Invite_D3))
          }
        }
      }
    });
  }

  private void DespawnLilySnaccoonFestival(int hour, int minute)
  {
    if (!(bool) (Object) this.lilySnaccoonFestival || hour >= 12 && hour <= 23)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lilySnaccoonFestival);
  }

  public void NPCResponse(NPCAI npc, string dialogue)
  {
    npc.localizedDialogueTree.ResetTree();
    npc.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { dialogue },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ""),
            action = (UnityAction) (() => npc.EndInteract(0))
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }
}
