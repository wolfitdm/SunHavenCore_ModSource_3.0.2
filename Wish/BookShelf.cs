// Decompiled with JetBrains decompiler
// Type: Wish.BookShelf
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BookShelf : Decoration, IInteractable
{
  [Header("Book Contents")]
  public string bookName;
  public string bookNameKey;
  [TextArea(50, 100)]
  public string text;
  public Page[] page;
  [Header("Quest Stuff")]
  public QuestAsset questAsset;
  public string questProgress;
  public QuestAsset nextQuestAsset;
  public bool requireDelicateGloves;
  public bool requireSecretStone;
  [TextArea(50, 100)]
  public string unreadableText;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this.requireDelicateGloves && !Player.Instance.Inventory.HasEnough(5702, 1) && Player.Instance.PlayerInventory.Items[54].item.ID() != 5702 && Player.Instance.PlayerInventory.Items[55].item.ID() != 5702)
    {
      Player.Instance.PausePlayerWithDialogue("book", "This book is too fragile to even pick up.");
    }
    else
    {
      if (this.page.Length != 0)
      {
        this.text = "";
        for (int index = 0; index < this.page.Length; ++index)
        {
          string str = new string('\n', this.page[index].emptyLineCount);
          this.text = this.text + LocalizeText.TranslateText(this.page[index].keyText, this.page[index].text) + str;
        }
      }
      SingletonBehaviour<BookHandler>.Instance.ReadBook(!this.requireSecretStone || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SecretStone") ? this.text : this.unreadableText);
      if (!(bool) (Object) this.questAsset)
        return;
      if (Player.Instance.QuestList.HasQuest(this.questAsset.name))
        Player.Instance.QuestList.GetQuest(this.questAsset.name).SetProgress(this.questProgress, 1f);
      if (!Player.Instance.QuestList.HasQuest("PathToNelvari9Quest"))
        return;
      Player.Instance.QuestList.GetQuest("PathToNelvari9Quest").SetProgress(this.questProgress, 1f);
    }
  }

  public void EndInteract(int interactType)
  {
    SingletonBehaviour<BookHandler>.Instance.CloseBook();
    int num = (bool) (Object) this.questAsset ? 1 : 0;
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          $"{ScriptLocalization.Read} {LocalizeText.TranslateText(this.bookNameKey, this.bookName)}"
        }
      };
    }
  }
}
