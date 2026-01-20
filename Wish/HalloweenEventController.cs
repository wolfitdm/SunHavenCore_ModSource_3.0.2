// Decompiled with JetBrains decompiler
// Type: Wish.HalloweenEventController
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

public class HalloweenEventController : MonoBehaviour, IInitializeOnSceneLoad
{
  [Header("NPCs")]
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI liam;
  [SerializeField]
  private NPCAI jun;
  [SerializeField]
  private NPCAI claude;
  [SerializeField]
  private NPCAI kitty;
  [Header("Lockable NPCs")]
  [SerializeField]
  private GameObject[] wesley;
  [SerializeField]
  private GameObject[] kai;
  [SerializeField]
  private GameObject[] vivi;
  [SerializeField]
  private GameObject[] shang;
  [SerializeField]
  private GameObject[] miyeon;
  [SerializeField]
  private GameObject[] karish;
  [SerializeField]
  private GameObject[] zaria;
  [SerializeField]
  private GameObject[] elyssia;
  [SerializeField]
  private GameObject[] thorian;
  [SerializeField]
  private int maxCandyAmt;
  [SerializeField]
  private List<RandomArray> _drops;
  private int luciaCandyCount;
  private int liamCandyCount;
  private int junCandyCount;
  private int claudeCandyCount;
  private int kittyCandyCount;

  public int Order => 1000;

  public void Initialize()
  {
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    foreach (NPCAI npc in this.npcs)
      this.SetNPCInitialOneLiners(npc);
    this.SetBernardInitialOneLiner();
    this.SetUpTrickOrTreating();
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCS));
  }

  private void SetUpTrickOrTreating()
  {
    if (this.luciaCandyCount <= this.maxCandyAmt - 1)
      this.TrickOrTreat(this.lucia, ScriptLocalization.Halloween_Lucia_OL00);
    else
      this.NoTrickOrTreat(this.lucia, ScriptLocalization.Halloween_Lucia_OL01);
    if (this.liamCandyCount <= this.maxCandyAmt - 1)
      this.TrickOrTreat(this.liam, ScriptLocalization.Halloween_Liam_OL00);
    else
      this.NoTrickOrTreat(this.liam, ScriptLocalization.Halloween_Liam_OL01);
    if (this.junCandyCount <= this.maxCandyAmt - 1)
      this.TrickOrTreat(this.jun, ScriptLocalization.Halloween_Jun_OL00);
    else
      this.NoTrickOrTreat(this.jun, ScriptLocalization.Halloween_Jun_OL01);
    if (this.claudeCandyCount <= this.maxCandyAmt - 1)
      this.TrickOrTreat(this.claude, ScriptLocalization.Halloween_Claude_OL00);
    else
      this.NoTrickOrTreat(this.claude, ScriptLocalization.Halloween_Claude_OL01);
    if (this.kittyCandyCount <= this.maxCandyAmt - 1)
      this.TrickOrTreat(this.kitty, ScriptLocalization.Halloween_Kitty_OL00);
    else
      this.NoTrickOrTreat(this.kitty, ScriptLocalization.Halloween_Kitty_OL01);
  }

  private void TrickOrTreat(NPCAI npc, string oneLiner)
  {
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { "  " },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Halloween_TrickOrTreat),
            action = (UnityAction) (() => this.TrickOrTreatResponseDialogue(npc, oneLiner))
          }
        }
      }
    });
  }

  private void TrickOrTreatResponseDialogue(NPCAI npc, string response)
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
            responseText = (StringFunction) (() => ScriptLocalization.ThanksExcited),
            action = (UnityAction) (() =>
            {
              npc.EndInteract(0);
              this.GiveCandy(npc);
            })
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }

  private void GiveCandy(NPCAI npc)
  {
    foreach (RandomArray drop in this._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((UnityEngine.Object) itemData != (UnityEngine.Object) null)
          Player.Instance.Inventory.AddItem(itemData.id, amount, 0, true);
      }
    }
    switch (npc.OriginalName)
    {
      case "Lucia":
        ++this.luciaCandyCount;
        break;
      case "Liam":
        ++this.liamCandyCount;
        break;
      case "Jun":
        ++this.junCandyCount;
        break;
      case "Claude":
        ++this.claudeCandyCount;
        break;
      case "Kitty":
        ++this.kittyCandyCount;
        break;
    }
    this.SetUpTrickOrTreating();
  }

  private void NoTrickOrTreat(NPCAI npc, string oneLiner)
  {
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { "  " },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Halloween_TrickOrTreat),
            action = (UnityAction) (() => this.NoTrickOrTreatResponseDialogue(npc, oneLiner))
          }
        }
      }
    });
  }

  private void NoTrickOrTreatResponseDialogue(NPCAI npc, string response)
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
            responseText = (StringFunction) (() => ScriptLocalization.ThanksExcited),
            action = (UnityAction) (() => npc.EndInteract(0))
          }
        }
      }
    });
    npc.localizedDialogueTree.Talk("Answer");
  }

  private void SetNPCInitialOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.Halloween_Anne_OL;
        break;
      case "Catherine":
        str = ScriptLocalization.Halloween_Catherine_OL;
        break;
      case "Darius":
        str = ScriptLocalization.Halloween_Darius_OL;
        break;
      case "Donovan":
        str = ScriptLocalization.Halloween_Donovan_OL;
        break;
      case "Elizabeth":
        str = ScriptLocalization.Halloween_Elizabeth_OL;
        break;
      case "Elyssia":
        str = ScriptLocalization.Halloween_Elyssia_OL;
        break;
      case "Emma":
        str = ScriptLocalization.Halloween_Emma_OL;
        break;
      case "Giuseppe":
        str = ScriptLocalization.Halloween_Giuseppe_OL;
        break;
      case "Iris":
        str = ScriptLocalization.Halloween_Iris_OL;
        break;
      case "Kai":
        str = ScriptLocalization.Halloween_Kai_OL;
        break;
      case "Kara":
        str = ScriptLocalization.Halloween_Kara_OL;
        break;
      case "Karish":
        str = ScriptLocalization.Halloween_Karish_OL;
        break;
      case "Lucius":
        str = ScriptLocalization.Halloween_Lucius_OL;
        break;
      case "Lynn":
        str = ScriptLocalization.Halloween_Lynn_OL;
        break;
      case "Miyeon":
        str = ScriptLocalization.Halloween_Miyeon_OL;
        break;
      case "Nathaniel":
        str = ScriptLocalization.Halloween_Nathaniel_OL;
        break;
      case "Pod":
        str = ScriptLocalization.Halloween_Pod_OL;
        break;
      case "Raimi":
        str = ScriptLocalization.Halloween_Raimi_OL;
        break;
      case "Shang":
        str = ScriptLocalization.Halloween_Shang_OL;
        break;
      case "Thorian":
        str = ScriptLocalization.Halloween_Thorian_OL;
        break;
      case "Tonya":
        str = ScriptLocalization.Halloween_Tonya_OL;
        break;
      case "Topi":
        str = ScriptLocalization.Halloween_Topi_OL;
        break;
      case "Vaan":
        str = ScriptLocalization.Halloween_Vaan_OL;
        break;
      case "Vivi":
        str = ScriptLocalization.Halloween_Vivi_OL;
        break;
      case "Wesley":
        str = ScriptLocalization.Halloween_Wesley_OL;
        break;
      case "Wornhardt":
        str = ScriptLocalization.Halloween_Wornhardt_OL;
        break;
      case "Xyla":
        str = ScriptLocalization.Halloween_Xyla_OL;
        break;
      case "Zaria":
        str = ScriptLocalization.Halloween_Zaria_OL;
        break;
    }
    npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited)
          }
        }
      }
    });
  }

  private void SetBernardInitialOneLiner()
  {
    this.bernard.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Halloween_Bernard_LeaveEvent
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LikeToLeave),
            action = (UnityAction) (() => this.ReturnToPlayerFarm())
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.IWantToStayLonger),
            action = (UnityAction) (() => this.bernard.EndInteract(0))
          }
        }
      }
    });
  }

  private void ReturnToPlayerFarm()
  {
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("Halloween3Quest")), (UnityAction) (() =>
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
