// Decompiled with JetBrains decompiler
// Type: Wish.LanternFestIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LanternFestIntroCutscene : Cutscene
{
  [SerializeField]
  private LanternFestMainCutscene main;
  [SerializeField]
  private GameObject groupedNPCs;
  [SerializeField]
  private GameObject scatteredNPCs;
  [SerializeField]
  private GameObject eventBarrier;
  [SerializeField]
  private GameObject[] stephens;
  [SerializeField]
  private PathDescription playerLocation;
  [SerializeField]
  private List<PathDescription> luciaLeft;
  [SerializeField]
  private List<PathDescription> luciaRight;
  [SerializeField]
  private List<PathDescription> bernardLeft;
  [SerializeField]
  private List<PathDescription> bernardRight;
  [SerializeField]
  private NPCAI lucia;
  [SerializeField]
  private NPCAI bernard;
  [Header("Scattered NPCs")]
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private NPCAI bernard2;
  [SerializeField]
  private NPCAI ronald;
  [Header("Lockable NPCs")]
  [SerializeField]
  private GameObject[] wesleyLock;
  [SerializeField]
  private GameObject[] kaiLock;
  [SerializeField]
  private GameObject[] viviLock;
  [SerializeField]
  private GameObject[] miyeonLock;
  [SerializeField]
  private GameObject[] shangLock;
  [SerializeField]
  private GameObject[] karishLock;
  [SerializeField]
  private GameObject[] zariaLock;
  [SerializeField]
  private GameObject[] thorianLock;
  [SerializeField]
  private GameObject[] elyssiaLock;

  private void OnEnable()
  {
    this.groupedNPCs.SetActive(true);
    this.scatteredNPCs.SetActive(false);
    this.eventBarrier.SetActive(false);
  }

  public void Disable() => DestroyUtilities.DestroyDebug((Object) this.gameObject);

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("LanternFestival5Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EnteredLanternFestival", false);
    DOVirtual.DelayedCall(0.5f, new TweenCallback(this.HideNPCS));
    this.stephens[0].SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AcceptGloriteThug"));
    this.stephens[1].SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AcceptGloriteThug"));
    foreach (NPCAI npc in this.npcs)
      this.SetNPCInitialOneLiners(npc);
    this.SetMerchantInitialOneLiners();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.eventBarrier.SetActive(true);
  }

  protected override IEnumerator SceneRoutine()
  {
    LanternFestIntroCutscene festIntroCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) festIntroCutscene).Continue));
    yield return (object) festIntroCutscene.WaitForContinue();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    Player.Instance.SetPosition((Vector3) festIntroCutscene.playerLocation.location);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Lucia);
    yield return (object) festIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFestIntroCutscene_D1, false);
    // ISSUE: reference to a compiler-generated method
    festIntroCutscene.lucia.SetFullPath(festIntroCutscene.luciaLeft, new UnityAction(festIntroCutscene.\u003CSceneRoutine\u003Eb__29_0), 0.0f, true);
    yield return (object) festIntroCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    festIntroCutscene.bernard.SetFullPath(festIntroCutscene.bernardLeft, new UnityAction(festIntroCutscene.\u003CSceneRoutine\u003Eb__29_1), 0.0f, true);
    yield return (object) festIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) festIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFestIntroCutscene_D2, false);
    // ISSUE: reference to a compiler-generated method
    festIntroCutscene.bernard.SetFullPath(festIntroCutscene.bernardRight, new UnityAction(festIntroCutscene.\u003CSceneRoutine\u003Eb__29_2), 0.0f, true);
    yield return (object) festIntroCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    festIntroCutscene.lucia.SetFullPath(festIntroCutscene.luciaRight, new UnityAction(festIntroCutscene.\u003CSceneRoutine\u003Eb__29_3), 0.0f, true);
    yield return (object) festIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(2.6f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) festIntroCutscene).Continue));
    yield return (object) festIntroCutscene.WaitForContinue();
    festIntroCutscene.groupedNPCs.SetActive(false);
    festIntroCutscene.scatteredNPCs.SetActive(true);
    festIntroCutscene.Complete();
  }

  private void SetNPCInitialOneLiners(NPCAI npc)
  {
    string str = "test";
    switch (npc.OriginalName)
    {
      case "Anne":
        str = ScriptLocalization.LanternFest_Anne_OL;
        break;
      case "Camila":
        str = ScriptLocalization.LanternFest_Camila_OL;
        break;
      case "Catherine":
        str = ScriptLocalization.LanternFest_Catherine_OL;
        break;
      case "Claude":
        str = ScriptLocalization.LanternFest_Claude_OL;
        break;
      case "Darius":
        str = ScriptLocalization.LanternFest_Darius_OL;
        break;
      case "Donovan":
        str = ScriptLocalization.LanternFest_Donovan_OL;
        break;
      case "Elizabeth":
        str = ScriptLocalization.LanternFest_Elizabeth_OL;
        break;
      case "Elyssia":
        str = ScriptLocalization.LanternFest_Elyssia_OL;
        break;
      case "Emma":
        str = ScriptLocalization.LanternFest_Emma_OL;
        break;
      case "Giuseppe":
        str = ScriptLocalization.LanternFest_Giuseppe_OL;
        break;
      case "Iris":
        str = ScriptLocalization.LanternFest_Iris_OL;
        break;
      case "Jun":
        str = ScriptLocalization.LanternFest_Jun_OL;
        break;
      case "Kai":
        str = ScriptLocalization.LanternFest_Kai_OL;
        break;
      case "Kara":
        str = ScriptLocalization.LanternFest_Kara_OL;
        break;
      case "Karish":
        str = ScriptLocalization.LanternFest_Karish_OL;
        break;
      case "Kitty":
        str = ScriptLocalization.LanternFest_Kitty_OL;
        break;
      case "Liam":
        str = ScriptLocalization.LanternFest_Liam_OL;
        break;
      case "Lucia":
        str = ScriptLocalization.LanternFest_Lucia_OL;
        break;
      case "Lucius":
        str = ScriptLocalization.LanternFest_Lucius_OL;
        break;
      case "Lynn":
        str = ScriptLocalization.LanternFest_Lynn_OL;
        break;
      case "Mari":
        str = ScriptLocalization.LanternFest_Mari_OL;
        break;
      case "Miyeon":
        str = ScriptLocalization.LanternFest_Miyeon_OL;
        break;
      case "Nathaniel":
        str = ScriptLocalization.LanternFest_Nathaniel_OL;
        break;
      case "Peter":
        str = ScriptLocalization.LanternFest_Peter_OL;
        break;
      case "Pod":
        str = ScriptLocalization.LanternFest_Pod_OL;
        break;
      case "Roza":
        str = ScriptLocalization.LanternFest_Roza_OL;
        break;
      case "Shang":
        str = ScriptLocalization.LanternFest_Shang_OL;
        break;
      case "Solon":
        str = ScriptLocalization.LanternFest_Solon_OL;
        break;
      case "Stephen":
        str = ScriptLocalization.LanternFest_Stephen_OL;
        break;
      case "Thorian":
        str = ScriptLocalization.LanternFest_Thorian_OL;
        break;
      case "Tonya":
        str = ScriptLocalization.LanternFest_Tonya_OL;
        break;
      case "Topi":
        str = ScriptLocalization.LanternFest_Topi_OL;
        break;
      case "Vaan":
        str = ScriptLocalization.LanternFest_Vaan_OL;
        break;
      case "Vivi":
        str = ScriptLocalization.LanternFest_Vivi_OL;
        break;
      case "Wesley":
        str = ScriptLocalization.LanternFest_Wesley_OL;
        break;
      case "Wornhardt":
        str = ScriptLocalization.LanternFest_Wornhardt_OL;
        break;
      case "Xyla":
        str = ScriptLocalization.LanternFest_Xyla_OL;
        break;
      case "Zaria":
        str = ScriptLocalization.LanternFest_Zaria_OL;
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

  private void SetMerchantInitialOneLiners()
  {
    this.SetBernardInitialOneLiner();
    this.SetEmmettInitialOneLiner();
    this.SetRonaldInitialOneLiner();
  }

  private void SetBernardInitialOneLiner()
  {
    this.bernard2.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.LanternFest_Bernard_OL1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.WhatAreYouSelling),
            action = (UnityAction) (() => this.bernard2.OpenShopUI())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LanternFest_Bernard_O2),
            action = (UnityAction) (() => this.main.Begin())
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NotYet),
            action = (UnityAction) (() => this.StartCoroutine("BernardNotReady"))
          }
        }
      }
    });
  }

  private IEnumerator BernardNotReady()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    LanternFestIntroCutscene festIntroCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) festIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.LanternFest_Bernard_OL2, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void SetEmmettInitialOneLiner()
  {
    this.emmett.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.LanternFest_Emmett_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GoldWhatAreYouSelling),
            action = (UnityAction) (() => this.emmett.OpenShopUI())
          }
        },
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

  private void SetRonaldInitialOneLiner()
  {
    this.ronald.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.LanternFest_Ronald_OL
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GoldWhatAreYouSelling),
            action = (UnityAction) (() => this.ronald.OpenShopUI())
          }
        },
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

  private void HideNPCS()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWesley"))
    {
      foreach (GameObject gameObject in this.wesleyLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKai"))
    {
      foreach (GameObject gameObject in this.kaiLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedVivi"))
    {
      foreach (GameObject gameObject in this.viviLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMiyeon"))
    {
      foreach (GameObject gameObject in this.miyeonLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedShang"))
    {
      foreach (GameObject gameObject in this.shangLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKarish"))
    {
      foreach (GameObject gameObject in this.karishLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CuredZaria"))
    {
      foreach (GameObject gameObject in this.zariaLock)
        gameObject.gameObject.SetActive(false);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedThorian"))
    {
      foreach (GameObject gameObject in this.thorianLock)
        gameObject.gameObject.SetActive(false);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia"))
      return;
    foreach (GameObject gameObject in this.elyssiaLock)
      gameObject.gameObject.SetActive(false);
  }
}
