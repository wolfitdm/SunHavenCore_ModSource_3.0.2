// Decompiled with JetBrains decompiler
// Type: Wish.WitherballController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using SunHaven.DataSystems;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WitherballController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static WitherballController Instance;
  public bool MarriedToDarius;
  public bool MarriedToXyla;
  public bool SkippedMiniGame;
  [Header("NPCs")]
  [SerializeField]
  private NPCAI[] npcs;
  [SerializeField]
  private Inspectable[] tnpcs;
  [SerializeField]
  private NPCAI foodVendor;
  [Header("NPC Dialogue")]
  [SerializeField]
  private DialogueDataType[] preEventMarriedToDariusOLs;
  [SerializeField]
  private DialogueDataType[] preEventUnMarriedToDariusOLs;
  [SerializeField]
  private DialogueDataType[] postEventStoleCrownOLs;
  [SerializeField]
  private DialogueDataType[] postEventMarriedToDariusOLs;
  [SerializeField]
  private DialogueDataType[] postEventUnMarriedToDariusOLs;
  [Header("TNPC Dialogue")]
  [SerializeField]
  private DialogueDataType[] preEventMarriedToDariusTNPCOLs;
  [SerializeField]
  private DialogueDataType[] preEventUnMarriedToDariusTNPCOLs;
  [SerializeField]
  private DialogueDataType[] postEventStoleCrownTNPCOLs;
  [SerializeField]
  private DialogueDataType[] postEventMarriedToDariusTNPCOLs;
  [SerializeField]
  private DialogueDataType[] postEventUnMarriedToDariusTNPCOLs;
  [SerializeField]
  private GameObject danceCutsceneGO;
  [SerializeField]
  private BoxCollider2D danceCutsceneCollider;

  public int Order => 1000;

  public void Initialize()
  {
    WitherballController.Instance = this;
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
    this.CheckSpouse();
    this.SetPreEventOLs();
  }

  public void SetUpDanceCutscene()
  {
    this.danceCutsceneGO.SetActive(true);
    this.danceCutsceneCollider.enabled = true;
  }

  public void ReturnToPlayerFarm()
  {
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(63.5f, 56.32764f), "WithergatePlayerApartment", (UnityAction) (() => Player.Instance.QuestList.CompleteQuest("Witherball3Quest")), (UnityAction) (() =>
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
      Player.Instance.facingDirection = Direction.North;
    }));
  }

  private void SetPreEventOLs()
  {
    foreach (Inspectable tnpc in this.tnpcs)
      this.SetTNPCPreEventOLs(tnpc);
    foreach (NPCAI npc in this.npcs)
      this.SetNPCPreEventOLs(npc);
    WitherballKingMinos.Instance.SetMinosPreEventDialogue(this.MarriedToDarius);
    this.FoodVendorDialogue();
  }

  public void SetPostEventOLs()
  {
    foreach (Inspectable tnpc in this.tnpcs)
      this.SetTNPCPostEventOLs(tnpc);
    foreach (NPCAI npc in this.npcs)
      this.SetNPCPostEventOLs(npc);
    WitherballKingMinos.Instance.SetMinosPostEventDialogue(this.MarriedToDarius, WitherballStealCrownController.Instance.StoleCrown);
  }

  private void SetNPCPreEventOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    if (this.MarriedToDarius)
    {
      foreach (DialogueDataType marriedToDariusOl in this.preEventMarriedToDariusOLs)
      {
        if (marriedToDariusOl.nameDialogue.Contains(npc.OriginalName))
        {
          str = LocalizeText.TranslateText(marriedToDariusOl.keyOpening, marriedToDariusOl.opening);
          break;
        }
      }
    }
    else
    {
      foreach (DialogueDataType marriedToDariusOl in this.preEventUnMarriedToDariusOLs)
      {
        if (marriedToDariusOl.nameDialogue.Contains(npc.OriginalName))
        {
          str = !(npc.OriginalName == "Xyla") ? LocalizeText.TranslateText(marriedToDariusOl.keyOpening, marriedToDariusOl.opening) : (!this.MarriedToXyla ? LocalizeText.TranslateText(marriedToDariusOl.keyOpening, marriedToDariusOl.opening) : ScriptLocalization.Witherball_PreEvt_Married_To_Xyla);
          break;
        }
      }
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

  private void SetNPCPostEventOLs(NPCAI npc)
  {
    string str = "Oops - Missing";
    if (WitherballStealCrownController.Instance.StoleCrown)
    {
      foreach (DialogueDataType eventStoleCrownOl in this.postEventStoleCrownOLs)
      {
        if (eventStoleCrownOl.nameDialogue.Contains(npc.OriginalName))
        {
          str = LocalizeText.TranslateText(eventStoleCrownOl.keyOpening, eventStoleCrownOl.opening);
          break;
        }
      }
    }
    else if (this.MarriedToDarius)
    {
      foreach (DialogueDataType marriedToDariusOl in this.postEventMarriedToDariusOLs)
      {
        if (marriedToDariusOl.nameDialogue.Contains(npc.OriginalName))
        {
          str = LocalizeText.TranslateText(marriedToDariusOl.keyOpening, marriedToDariusOl.opening);
          break;
        }
      }
    }
    else
    {
      foreach (DialogueDataType marriedToDariusOl in this.postEventUnMarriedToDariusOLs)
      {
        if (marriedToDariusOl.nameDialogue.Contains(npc.OriginalName))
        {
          str = LocalizeText.TranslateText(marriedToDariusOl.keyOpening, marriedToDariusOl.opening);
          break;
        }
      }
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

  private void FoodVendorDialogue()
  {
    this.foodVendor.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_Food_Vendor
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.Witherball_Food_Vender_R1),
            action = (UnityAction) (() => this.foodVendor.OpenShopUI())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.foodVendor.EndInteract(0))
          }
        }
      }
    });
  }

  private void SetTNPCPreEventOLs(Inspectable tnpc)
  {
    if (this.MarriedToDarius)
    {
      foreach (DialogueDataType marriedToDariusTnpcoL in this.preEventMarriedToDariusTNPCOLs)
      {
        if (marriedToDariusTnpcoL.nameDialogue.Contains(tnpc.interactionText))
        {
          tnpc.inspectionText = marriedToDariusTnpcoL.opening;
          tnpc.keyInspectionText = marriedToDariusTnpcoL.keyOpening;
          break;
        }
      }
    }
    else
    {
      foreach (DialogueDataType marriedToDariusTnpcoL in this.preEventUnMarriedToDariusTNPCOLs)
      {
        if (marriedToDariusTnpcoL.nameDialogue.Contains(tnpc.interactionText))
        {
          tnpc.inspectionText = marriedToDariusTnpcoL.opening;
          tnpc.keyInspectionText = marriedToDariusTnpcoL.keyOpening;
          break;
        }
      }
    }
  }

  private void SetTNPCPostEventOLs(Inspectable tnpc)
  {
    if (WitherballStealCrownController.Instance.StoleCrown)
    {
      foreach (DialogueDataType stoleCrownTnpcoL in this.postEventStoleCrownTNPCOLs)
      {
        if (stoleCrownTnpcoL.nameDialogue.Contains(tnpc.interactionText))
        {
          tnpc.inspectionText = stoleCrownTnpcoL.opening;
          tnpc.keyInspectionText = stoleCrownTnpcoL.keyOpening;
          break;
        }
      }
    }
    else if (this.MarriedToDarius)
    {
      foreach (DialogueDataType marriedToDariusTnpcoL in this.postEventMarriedToDariusTNPCOLs)
      {
        if (marriedToDariusTnpcoL.nameDialogue.Contains(tnpc.interactionText))
        {
          tnpc.inspectionText = marriedToDariusTnpcoL.opening;
          tnpc.keyInspectionText = marriedToDariusTnpcoL.keyOpening;
          break;
        }
      }
    }
    else
    {
      foreach (DialogueDataType marriedToDariusTnpcoL in this.postEventUnMarriedToDariusTNPCOLs)
      {
        if (marriedToDariusTnpcoL.nameDialogue.Contains(tnpc.interactionText))
        {
          tnpc.inspectionText = marriedToDariusTnpcoL.opening;
          tnpc.keyInspectionText = marriedToDariusTnpcoL.keyOpening;
          break;
        }
      }
    }
  }

  private void CheckSpouse()
  {
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Married"))
      return;
    switch (progressStringCharacter)
    {
      case "Xyla":
        this.MarriedToXyla = true;
        break;
      case "Darius":
        this.MarriedToDarius = true;
        break;
    }
  }
}
