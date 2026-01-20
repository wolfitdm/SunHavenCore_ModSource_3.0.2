// Decompiled with JetBrains decompiler
// Type: Wish.MusicFestivalController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MusicFestivalController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static MusicFestivalController Instance;
  [SerializeField]
  private KittyConcertCutscene kittyConcertCutscene;
  [SerializeField]
  private GameObject guiseppeFixing;
  [SerializeField]
  private GameObject guiseppeDancing;
  [SerializeField]
  private NPCAI recordMerch00;
  [SerializeField]
  private NPCAI recordMerch01;
  [SerializeField]
  private NPCAI recordMerch02;
  [Header("Lockable NPCs")]
  [SerializeField]
  private GameObject[] wesley;
  [SerializeField]
  private GameObject[] kai;
  [SerializeField]
  private GameObject[] vivi;
  [SerializeField]
  private GameObject[] miyeon;
  [SerializeField]
  private GameObject[] shang;
  [SerializeField]
  private GameObject[] karish;
  [SerializeField]
  private GameObject[] zaria;
  [SerializeField]
  private GameObject[] elyssia;
  [SerializeField]
  private GameObject[] thorian;

  private void Awake() => MusicFestivalController.Instance = this;

  public int Order => 1000;

  public void Initialize()
  {
    MusicFestivalController.Instance = this;
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCS));
  }

  public void ResponseDialogue(NPCAI npc, string response)
  {
    npc.localizedDialogueTree.ResetTree();
    npc.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }

  public void KittyResponseDialogue(NPCAI npc, string response)
  {
    npc.localizedDialogueTree.ResetTree();
    npc.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Kitty_O2a),
            action = (UnityAction) (() => { })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Kitty_O2b),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }

  public void GuiseppeResponseDialogue(NPCAI npc, string response)
  {
    npc.localizedDialogueTree.ResetTree();
    npc.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { response }
    });
    npc.localizedDialogueTree.Talk("Answer");
    this.kittyConcertCutscene.Begin();
  }

  public void ClaudeResponseDialogue(NPCAI npc, string response)
  {
    npc.localizedDialogueTree.ResetTree();
    npc.localizedDialogueTree.AddNode("Answer", new DialogueNode()
    {
      dialogueText = new List<string>() { response },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Claude_O2A),
            action = (UnityAction) (() => { })
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MusicFest_Claude_O2B),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }

  public void ReturnToPlayerFarm()
  {
    this.ResetMusicFest();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("MusicFestival3Quest")), (UnityAction) (() =>
    {
      DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
      DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
      int year = time.Year;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int month = time.Month;
      time = SingletonBehaviour<DayCycle>.Instance.Time;
      int day = time.Day;
      int hour = Mathf.Clamp(23, 6, 23);
      DateTime dateTime = new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc);
      instance.Time = dateTime;
      Player.Instance.facingDirection = Direction.South;
    }));
  }

  public void ResetMusicFest()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MusicFestivalIntroCutscene", false);
  }

  public void PlaceBernardAtEntry(NPCAI bernard)
  {
    bernard.transform.position = (Vector3) new Vector2(207.25f, 161.515f);
    bernard.FacingDirection = Direction.South;
  }

  public void PlaceBernardOnStage(NPCAI bernard)
  {
    bernard.transform.position = (Vector3) new Vector2(207.25f, 193.2758f);
    bernard.FacingDirection = Direction.South;
  }

  public void PlaceBernardInCrowd(NPCAI bernard)
  {
    bernard.transform.position = (Vector3) new Vector2(208.7917f, 188.9154f);
    bernard.FacingDirection = Direction.North;
  }

  public void SwapGuiseppe()
  {
    this.guiseppeFixing.SetActive(false);
    this.guiseppeDancing.SetActive(true);
  }

  public void PlaceClaudeInCrowd(NPCAI claude)
  {
    claude.transform.position = (Vector3) new Vector2(214.7917f, 184.5549f);
    claude.FacingDirection = Direction.North;
  }

  public void PlaceClaudeOnStage(NPCAI claude)
  {
    claude.transform.position = (Vector3) new Vector2(208.92f, 194.7f);
    claude.FacingDirection = Direction.South;
  }

  public void PlaceClaudeInScattered(NPCAI claude)
  {
    claude.transform.position = (Vector3) new Vector2(190.5f, 177.7195f);
    claude.FacingDirection = Direction.North;
  }

  public void PlaceKittyInCrowd(NPCAI kitty)
  {
    kitty.transform.position = (Vector3) new Vector2(204.2083f, 188.8564f);
    kitty.FacingDirection = Direction.North;
  }

  public void PlaceKittyInScattered(NPCAI kitty)
  {
    kitty.transform.position = (Vector3) new Vector2(212.25f, 180.8426f);
    kitty.FacingDirection = Direction.North;
  }

  public void PlaceFirstRecordMerch()
  {
    this.recordMerch00.transform.position = (Vector3) new Vector2(203.25f, 161.0436f);
    this.recordMerch01.transform.position = (Vector3) new Vector2(0.0f, 0.0f);
    this.recordMerch02.transform.position = (Vector3) new Vector2(0.0f, 0.0f);
  }

  public void PlaceSecondRecordMerch()
  {
    this.recordMerch00.transform.position = (Vector3) new Vector2(0.0f, 0.0f);
    this.recordMerch01.transform.position = (Vector3) new Vector2(203.25f, 161.0436f);
    this.recordMerch02.transform.position = (Vector3) new Vector2(0.0f, 0.0f);
  }

  public void PlaceThirdRecordMerch()
  {
    this.recordMerch00.transform.position = (Vector3) new Vector2(0.0f, 0.0f);
    this.recordMerch01.transform.position = (Vector3) new Vector2(0.0f, 0.0f);
    this.recordMerch02.transform.position = (Vector3) new Vector2(203.25f, 161.0436f);
  }

  private void HideNPCS()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
    {
      foreach (GameObject gameObject in this.wesley)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKai"))
    {
      foreach (GameObject gameObject in this.kai)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedVivi"))
    {
      foreach (GameObject gameObject in this.vivi)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMiyeon"))
    {
      foreach (GameObject gameObject in this.miyeon)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedShang"))
    {
      foreach (GameObject gameObject in this.shang)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKarish"))
    {
      foreach (GameObject gameObject in this.karish)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CuredZaria"))
    {
      foreach (GameObject gameObject in this.zaria)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia"))
    {
      foreach (GameObject gameObject in this.elyssia)
        gameObject.gameObject.SetActive(false);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedThorian"))
      return;
    foreach (GameObject gameObject in this.thorian)
      gameObject.gameObject.SetActive(false);
  }
}
