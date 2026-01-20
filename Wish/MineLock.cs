// Decompiled with JetBrains decompiler
// Type: Wish.MineLock
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MineLock : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private int requiredKey;
  [SerializeField]
  private MineGate mineGate;
  [SerializeField]
  private bool kingsLostKey;
  [SerializeField]
  private int requiredKeys = 1;
  private bool interacting;

  private void OnEnable()
  {
    GameSave.onSetProgressBoolWorld += new UnityAction<string, bool>(this.OnSetProgressBoolWorld);
  }

  private void OnDisable()
  {
    GameSave.onSetProgressBoolWorld -= new UnityAction<string, bool>(this.OnSetProgressBoolWorld);
  }

  private void OnSetProgressBoolWorld(string progress, bool value)
  {
    if (!(bool) (Object) MineGenerator2.Instance)
      return;
    if (progress.Equals("minesUnlockTemp" + MineGenerator2.Instance.Tier) && value)
      this.mineGate.Open();
    if (!progress.Equals("minesUnlock" + MineGenerator2.Instance.Tier) || !value)
      return;
    this.mineGate.Open();
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    string str1 = $"<color=#39CCFF>{SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.requiredKey].name}</color>";
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    if (this.GetProgress())
    {
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          "It looks like this lock already has a key in it."
        }
      });
    }
    else
    {
      Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
      if (Player.Instance.Inventory.HasEnough(this.requiredKey, this.requiredKeys))
      {
        string response;
        if (this.requiredKeys > 1)
          response = $"Use {this.requiredKeys.ToString()} {str1}s.";
        else
          response = $"Use {str1}.";
        if (!this.kingsLostKey)
        {
          bool flag = MineGenerator2.Instance.tier == 1 || MineGenerator2.Instance.tier == 51;
          if (!flag)
          {
            if (!MineGenerator2.Instance.room.IsNullOrWhitespace())
            {
              if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + MineGenerator2.Instance.tier.ToString()))
                flag = true;
            }
            else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + (MineGenerator2.Instance.tier - 1).ToString()))
              flag = true;
          }
          if (!flag)
            response += " (requires previous mines to be unlocked)";
          dictionary.Add(1, new Response()
          {
            responseText = (StringFunction) (() => response),
            action = new UnityAction(this.UnlockWithActualKey),
            enabled = flag
          });
        }
        else
          dictionary.Add(1, new Response()
          {
            responseText = (StringFunction) (() => response),
            action = new UnityAction(this.UnlockWithActualKey),
            enabled = true
          });
      }
      bool flag1 = (bool) (Object) MineGenerator2.Instance && MineGenerator2.Instance.canDropRustyKey;
      string rustyKeyName = "<color=#39CCFF>Rusty Key</color>";
      if (flag1 && !this.kingsLostKey && Player.Instance.Inventory.HasEnough(1250, 1))
        dictionary.Add(2, new Response()
        {
          responseText = (StringFunction) (() => $"Use {rustyKeyName}."),
          action = new UnityAction(this.UnlockWithRustyKey)
        });
      dictionary.Add(3, new Response()
      {
        responseText = (StringFunction) (() => "Close")
      });
      if (this.kingsLostKey)
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            $"Insert the {str1} to unlock permanently."
          },
          responses = dictionary.Count > 0 ? dictionary : (Dictionary<int, Response>) null
        });
      else if (!flag1)
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogueNode1 = new DialogueNode();
        DialogueNode dialogueNode2 = dialogueNode1;
        List<string> stringList1 = new List<string>();
        List<string> stringList2 = stringList1;
        string str2;
        if (this.requiredKeys <= 1)
          str2 = $"Insert a {str1} to unlock permanently.";
        else
          str2 = $"Insert {this.requiredKeys.ToString()} {str1}s to unlock permanently.";
        stringList2.Add(str2);
        List<string> stringList3 = stringList1;
        dialogueNode2.dialogueText = stringList3;
        dialogueNode1.responses = dictionary.Count > 0 ? dictionary : (Dictionary<int, Response>) null;
        DialogueNode dialogue = dialogueNode1;
        instance.PushDialogue(dialogue);
      }
      else
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            $"Insert a {rustyKeyName} to unlock for this day only. Insert a {str1} to unlock permanently."
          },
          responses = dictionary.Count > 0 ? dictionary : (Dictionary<int, Response>) null
        });
    }
  }

  private bool GetProgress()
  {
    if (this.kingsLostKey)
      return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("KingsLostKeyLock");
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + MineGenerator2.Instance.Tier) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlockTemp" + MineGenerator2.Instance.Tier);
  }

  public void EndInteract(int interactType)
  {
    DialogueController.Instance.CancelDialogue();
    this.interacting = false;
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(4f, -0.005f, -0.005f) + new Vector3(0.0f, 1.06066024f, -1.06066024f),
        interactionText = new List<string>() { "Unlock" }
      };
    }
  }

  private void UnlockWithRustyKey()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlockTemp" + MineGenerator2.Instance.Tier))
    {
      this.mineGate.Open();
      Player.Instance.AddEXP(ProfessionType.Mining, 10f);
      Player.Instance.Inventory.RemoveItem(1250, 1);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("minesUnlockTemp" + MineGenerator2.Instance.Tier, true);
    }
    this.EndInteract(0);
  }

  private void UnlockWithActualKey()
  {
    if (this.kingsLostKey || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + MineGenerator2.Instance.Tier))
    {
      this.mineGate.Open();
      if (this.requiredKey != 1257)
        Player.Instance.Inventory.RemoveItem(this.requiredKey, this.requiredKeys);
      if (!this.kingsLostKey)
      {
        Player.Instance.AddEXP(ProfessionType.Mining, 20f);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("minesUnlock" + MineGenerator2.Instance.Tier, true);
        SingletonBehaviour<GameSave>.Instance.SaveGame();
      }
      else
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KingsLostKeyLock", true);
    }
    this.EndInteract(0);
  }

  public void Initialize()
  {
    if (this.kingsLostKey)
    {
      this.requiredKey = 1257;
    }
    else
    {
      if (!(bool) (Object) MineGenerator2.Instance)
        return;
      switch (MineGenerator2.Instance.tier)
      {
        case 1:
        case 2:
        case 3:
        case 4:
        case 5:
        case 6:
        case 7:
        case 8:
        case 9:
        case 10:
          this.requiredKey = 1251;
          break;
        case 11:
        case 12:
        case 13:
        case 14:
        case 15:
        case 16 /*0x10*/:
        case 17:
        case 18:
        case 19:
        case 20:
          this.requiredKey = 1252;
          break;
        case 21:
        case 22:
        case 23:
        case 24:
        case 25:
        case 26:
        case 27:
        case 28:
        case 29:
        case 30:
          this.requiredKey = 1253;
          break;
        case 31 /*0x1F*/:
        case 32 /*0x20*/:
        case 33:
        case 34:
        case 35:
        case 36:
        case 37:
        case 38:
        case 39:
        case 40:
          this.requiredKey = 1254;
          break;
        case 41:
        case 42:
        case 43:
        case 44:
        case 45:
        case 46:
        case 47:
        case 48 /*0x30*/:
        case 49:
        case 50:
          this.requiredKey = 1255;
          break;
        case 51:
        case 52:
        case 53:
        case 54:
        case 55:
          this.requiredKey = 1256;
          break;
      }
    }
  }

  public int Order => 10000;
}
