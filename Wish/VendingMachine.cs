// Decompiled with JetBrains decompiler
// Type: Wish.VendingMachine
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class VendingMachine : Cutscene, IInteractable
{
  [Header("Vending Machine Stuff")]
  public TextAsset[] GameText;
  public ItemData[] Rewards;
  private ItemData curReward;
  public int[] ItemPrice;
  private bool isInteractable;
  [HideInInspector]
  public string openLine;
  [HideInInspector]
  public List<string> options;
  [HideInInspector]
  public List<string> responses;
  [HideInInspector]
  public List<string> leadIns;
  private bool[] isChoiceRight;
  private string[] actions;
  private bool[] hasEnoughTickets;

  public void Start()
  {
    this.isInteractable = true;
    this.isChoiceRight = new bool[9];
    this.actions = new string[9];
    this.hasEnoughTickets = new bool[4];
    this.hasEnoughTickets[3] = true;
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.StartCoroutine(this.IntroDialogue());
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(0.75f, -1f, -1f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.isInteractable ? "Use Vending Machine" : ""
        },
        canInteract = this.isInteractable
      };
    }
  }

  private IEnumerator IntroDialogue()
  {
    VendingMachine vendingMachine = this;
    vendingMachine.isInteractable = false;
    DialogueController.Instance.SetDefaultBox();
    string option1 = vendingMachine.CheckPrice(vendingMachine.ItemPrice[0], $"I'll take the {vendingMachine.Rewards[0].name}.", 0);
    string option2 = vendingMachine.CheckPrice(vendingMachine.ItemPrice[1], $"I'll take the {vendingMachine.Rewards[1].name}.", 1);
    string option3 = vendingMachine.CheckPrice(vendingMachine.ItemPrice[2], $"I'll take the {vendingMachine.Rewards[2].name}.", 2);
    bool getPotion = false;
    bool use = false;
    int pick = 0;
    yield return (object) vendingMachine.DialogueSingle("<i>Colored lights flash and buzz across the front of the strange machine. It looks like you feed it tickets and then use a series of buttons to purchase one of the bubbling potions inside.</i>[]<i>Want anything?</i>", new List<(string, UnityAction)>()
    {
      ("Choose a potion.", (UnityAction) (() => getPotion = true)),
      ("See ya!", (UnityAction) (() => this.EnablePlayer()))
    }, false);
    if (getPotion)
      yield return (object) vendingMachine.DialogueSingle("<i>Which potion would you like?</i>", new List<(string, UnityAction)>()
      {
        (option1, (UnityAction) (() =>
        {
          if (this.hasEnoughTickets[0])
          {
            use = true;
            this.curReward = this.Rewards[0];
            pick = 0;
          }
          else
            this.StartCoroutine(this.NotEnoughTickets());
        })),
        (option2, (UnityAction) (() =>
        {
          if (this.hasEnoughTickets[1])
          {
            use = true;
            this.curReward = this.Rewards[1];
            pick = 1;
          }
          else
            this.StartCoroutine(this.NotEnoughTickets());
        })),
        (option3, (UnityAction) (() =>
        {
          if (this.hasEnoughTickets[2])
          {
            use = true;
            this.curReward = this.Rewards[2];
            pick = 2;
          }
          else
            this.StartCoroutine(this.NotEnoughTickets());
        })),
        ("See ya!", (UnityAction) (() => this.EnablePlayer()))
      }, false);
    if (use)
    {
      int index = Random.Range(1, vendingMachine.GameText.Length);
      vendingMachine.ParseTextAsset(vendingMachine.GameText[index]);
      Player.Instance.AddTicketsAndRegisterSource(-vendingMachine.ItemPrice[pick], 60002, 1, MoneySource.Exploration, showNotification: true);
      vendingMachine.StartCoroutine(vendingMachine.RoundOne());
    }
  }

  private string CheckPrice(int cost, string optionText, int optionNumb)
  {
    if (GameSave.Tickets < cost)
    {
      optionText = $"<color=\"red\"><b>(-{cost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {optionText}";
      this.hasEnoughTickets[optionNumb] = false;
    }
    else
    {
      optionText = $"<b>(-{cost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {optionText}";
      this.hasEnoughTickets[optionNumb] = true;
    }
    return optionText;
  }

  private IEnumerator NotEnoughTickets()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    VendingMachine vendingMachine = this;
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
    DialogueController.Instance.SetDefaultBox();
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) vendingMachine.DialogueSingle("Sorry, you do not have enough tickets.", new List<(string, UnityAction)>()
    {
      ("See ya!", new UnityAction(vendingMachine.\u003CNotEnoughTickets\u003Eb__21_0))
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator RoundOne()
  {
    VendingMachine vendingMachine = this;
    DialogueController.Instance.SetDefaultBox();
    bool wrongAnswer = false;
    bool quit = false;
    int pick = 0;
    yield return (object) vendingMachine.DialogueSingle(vendingMachine.openLine, new List<(string, UnityAction)>()
    {
      (vendingMachine.options[0], (UnityAction) (() =>
      {
        this.CheckAction(0);
        pick = 0;
        if (this.isChoiceRight[0])
          return;
        wrongAnswer = true;
      })),
      (vendingMachine.options[1], (UnityAction) (() =>
      {
        this.CheckAction(1);
        pick = 1;
        if (this.isChoiceRight[1])
          return;
        wrongAnswer = true;
      })),
      (vendingMachine.options[2], (UnityAction) (() =>
      {
        this.CheckAction(2);
        pick = 2;
        if (this.isChoiceRight[2])
          return;
        wrongAnswer = true;
      })),
      ("Give up.", (UnityAction) (() => quit = true))
    }, false);
    if (quit)
    {
      yield return (object) vendingMachine.DialogueSingleNoResponse("<i>You leave both without a potion and with a disdain for automated dispensary technology.</i>", true);
      vendingMachine.EnablePlayer();
    }
    else if (vendingMachine.hasEnoughTickets[3])
    {
      yield return (object) vendingMachine.DialogueSingleNoResponse(vendingMachine.responses[pick], false);
      if (wrongAnswer)
        vendingMachine.StartCoroutine(vendingMachine.RoundOne());
      else
        vendingMachine.StartCoroutine(vendingMachine.RoundTwo());
    }
    else
      vendingMachine.StartCoroutine(vendingMachine.NotEnoughTickets());
  }

  private IEnumerator RoundTwo()
  {
    VendingMachine vendingMachine = this;
    DialogueController.Instance.SetDefaultBox();
    bool wrongAnswer = false;
    bool quit = false;
    int pick = 0;
    yield return (object) vendingMachine.DialogueSingle(vendingMachine.leadIns[0], new List<(string, UnityAction)>()
    {
      (vendingMachine.options[3], (UnityAction) (() =>
      {
        this.CheckAction(3);
        pick = 3;
        if (this.isChoiceRight[3])
          return;
        wrongAnswer = true;
      })),
      (vendingMachine.options[4], (UnityAction) (() =>
      {
        this.CheckAction(4);
        pick = 4;
        if (this.isChoiceRight[4])
          return;
        wrongAnswer = true;
      })),
      (vendingMachine.options[5], (UnityAction) (() =>
      {
        this.CheckAction(5);
        pick = 5;
        if (this.isChoiceRight[5])
          return;
        wrongAnswer = true;
      })),
      ("Give up.", (UnityAction) (() => quit = true))
    }, false);
    if (quit)
    {
      yield return (object) vendingMachine.DialogueSingleNoResponse("<i>You leave both without a potion and with a disdain for automated dispensary technology.</i>", false);
      vendingMachine.EnablePlayer();
    }
    else if (vendingMachine.hasEnoughTickets[3])
    {
      yield return (object) vendingMachine.DialogueSingleNoResponse(vendingMachine.responses[pick], false);
      if (wrongAnswer)
        vendingMachine.StartCoroutine(vendingMachine.RoundTwo());
      else
        vendingMachine.StartCoroutine(vendingMachine.RoundThree());
    }
    else
      vendingMachine.StartCoroutine(vendingMachine.NotEnoughTickets());
  }

  private IEnumerator RoundThree()
  {
    VendingMachine vendingMachine = this;
    DialogueController.Instance.SetDefaultBox();
    bool wrongAnswer = false;
    bool quit = false;
    int pick = 0;
    yield return (object) vendingMachine.DialogueSingle(vendingMachine.leadIns[1], new List<(string, UnityAction)>()
    {
      (vendingMachine.options[6], (UnityAction) (() =>
      {
        this.CheckAction(6);
        pick = 6;
        if (this.isChoiceRight[6])
          return;
        wrongAnswer = true;
      })),
      (vendingMachine.options[7], (UnityAction) (() =>
      {
        this.CheckAction(7);
        pick = 7;
        if (this.isChoiceRight[7])
          return;
        wrongAnswer = true;
      })),
      (vendingMachine.options[8], (UnityAction) (() =>
      {
        this.CheckAction(8);
        pick = 8;
        if (this.isChoiceRight[8])
          return;
        wrongAnswer = true;
      })),
      ("Give up.", (UnityAction) (() => quit = true))
    }, false);
    if (quit)
    {
      yield return (object) vendingMachine.DialogueSingleNoResponse("<i>You leave both without a potion and with a disdain for automated dispensary technology.</i>", false);
      vendingMachine.EnablePlayer();
    }
    else if (vendingMachine.hasEnoughTickets[3])
    {
      yield return (object) vendingMachine.DialogueSingleNoResponse(vendingMachine.responses[pick], false);
      if (wrongAnswer)
      {
        vendingMachine.StartCoroutine(vendingMachine.RoundThree());
      }
      else
      {
        Vector3 vector3 = new Vector3(vendingMachine.transform.position.x + 0.5f, vendingMachine.transform.position.y + 0.707106769f, vendingMachine.transform.position.z);
        Pickup.Spawn(vector3.x, vector3.y, vector3.z, vendingMachine.curReward.id);
        vendingMachine.EnablePlayer();
      }
    }
    else
      vendingMachine.StartCoroutine(vendingMachine.NotEnoughTickets());
  }

  private void CheckAction(int numb)
  {
    switch (this.actions[numb])
    {
      case "HEALTH1":
        this.DoPlayerDmg(1f);
        break;
      case "HEALTH2":
        this.DoPlayerDmg(2f);
        break;
      case "TICKETS1":
        if (GameSave.Tickets < 1)
        {
          this.hasEnoughTickets[3] = false;
          break;
        }
        Player.Instance.AddTicketsAndRegisterSource(-1, 60002, 1, MoneySource.Exploration, showNotification: true);
        this.hasEnoughTickets[3] = true;
        break;
      case "TICKETS5":
        if (GameSave.Tickets < 5)
        {
          this.hasEnoughTickets[3] = false;
          break;
        }
        Player.Instance.AddTicketsAndRegisterSource(-5, 60002, 1, MoneySource.Exploration, showNotification: true);
        this.hasEnoughTickets[3] = true;
        break;
    }
  }

  private void DoPlayerDmg(float amt)
  {
    Player.Instance.ReceiveDamage(new DamageInfo()
    {
      damage = amt,
      crit = false,
      damageType = DamageType.Enemy,
      dodge = false,
      hitPoint = Player.Instance.transform.position,
      hitType = HitType.Normal,
      knockBack = 0.0f,
      sender = this.transform,
      trueDamage = true
    });
  }

  private void ParseTextAsset(TextAsset text)
  {
    string[] strArray = Regex.Split(text.text, "\n|\r|\r\n");
    this.openLine = "";
    this.options.Clear();
    this.responses.Clear();
    this.leadIns.Clear();
    for (int index = 0; index < strArray.Length; ++index)
    {
      string input = strArray[index];
      if (!(input == ""))
      {
        if (input.Contains("Dialogue"))
        {
          input = Regex.Replace(input, "Dialogue|::", "");
          this.openLine = input;
        }
        if (input.Contains("Option"))
        {
          input = Regex.Replace(input, "Option|::", "");
          this.options.Add(input);
        }
        if (input.Contains("Response"))
        {
          input = Regex.Replace(input, "Response|::", "");
          this.responses.Add(input);
        }
        if (input.Contains("LeadIn"))
          this.leadIns.Add(Regex.Replace(input, "LeadIn|::", ""));
      }
    }
    for (int index = 0; index < this.isChoiceRight.Length; ++index)
    {
      this.isChoiceRight[index] = false;
      this.actions[index] = "";
    }
    for (int index = 0; index < this.options.Count; ++index)
    {
      if (this.options[index].Contains("//RIGHTANSWER"))
      {
        this.isChoiceRight[index] = true;
        string str = Regex.Replace(this.options[index], "//RIGHTANSWER", "");
        this.options[index] = str;
      }
      if (this.options[index].Contains("//HEALTH1"))
      {
        this.actions[index] = "HEALTH1";
        string str = Regex.Replace(this.options[index], "//HEALTH1", "<b>(-1 <sprite=\"max_health_icon\" index=0> )</b>");
        this.options[index] = str;
      }
      else if (this.options[index].Contains("//HEALTH2"))
      {
        this.actions[index] = "HEALTH2";
        string str = Regex.Replace(this.options[index], "//HEALTH2", "<b>(-2 <sprite=\"max_health_icon\" index=0> )</b>");
        this.options[index] = str;
      }
      else if (this.options[index].Contains("//TICKETS1"))
      {
        this.actions[index] = "TICKETS1";
        string str = Regex.Replace(this.options[index], "//TICKETS1", "<b>(-1 <sprite=\"ticket_icon\" index=0>)</b>");
        this.options[index] = str;
      }
      else if (this.options[index].Contains("//TICKETS5"))
      {
        this.actions[index] = "TICKETS5";
        string str = Regex.Replace(this.options[index], "//TICKETS5", "<b>(-5 <sprite=\"ticket_icon\" index=0>)</b>");
        this.options[index] = str;
      }
    }
  }

  private void EnablePlayer()
  {
    this.isInteractable = true;
    this.hasEnoughTickets[3] = true;
    UIHandler.Instance.ShowAllUI();
  }
}
