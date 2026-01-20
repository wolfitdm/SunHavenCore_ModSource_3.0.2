// Decompiled with JetBrains decompiler
// Type: Wish.Mailbox
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class Mailbox : Decoration, IInteractable, IExternalUIHandler
{
  [SerializeField]
  private GameObject ui;
  [SerializeField]
  private MailUI mailUI;
  private bool interacting;
  private bool hasMail;
  private MailData currentMail;
  private string currentMailName;
  private int totalPages;

  protected override void Awake()
  {
    base.Awake();
    this.ui.SetActive(false);
    this.mailUI.mailBubble.SetActive(false);
    this.mailUI.acceptButton.onClick.RemoveAllListeners();
    this.mailUI.acceptButton.onClick.AddListener(new UnityAction(this.OpenNextMail));
    this.mailUI.acceptItemsButton.onClick.RemoveAllListeners();
    this.mailUI.acceptItemsButton.onClick.AddListener(new UnityAction(this.OpenNextMail));
    this.mailUI.nextButton.onClick.RemoveAllListeners();
    this.mailUI.nextButton.onClick.AddListener(new UnityAction(this.OpenNextMail));
    this.mailUI.nextPageButton.onClick.RemoveAllListeners();
    this.mailUI.nextPageButton.onClick.AddListener(new UnityAction(this.NextPage));
    this.mailUI.prevPageButton.onClick.RemoveAllListeners();
    this.mailUI.prevPageButton.onClick.AddListener(new UnityAction(this.PrevPage));
    this.mailUI.exitButton.onClick.RemoveAllListeners();
    this.mailUI.exitButton.onClick.AddListener((UnityAction) (() => this.EndInteract(0)));
  }

  protected void Update()
  {
    if (Time.frameCount % 20 != 6)
      return;
    this.hasMail = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.Count > 0;
    this.mailUI.mailBubble.SetActive(this.hasMail);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.RemoveAll<string, MailData>((Func<string, bool>) (s => (UnityEngine.Object) SingletonBehaviour<MailManager>.Instance.GetMail(s) == (UnityEngine.Object) null));
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.Count > 0)
      this.OpenMail();
    else
      Player.Instance.PausePlayerWithDialogue("mailbox", ScriptLocalization.Warning_MailBox);
  }

  private void OpenMail()
  {
    if (!this.interacting)
      SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.mailUI.envolopeImage.transform);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.mailBoxOpenSound, this.transform.position);
    KeyValuePair<string, MailData> keyValuePair = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.First<KeyValuePair<string, MailData>>();
    this.currentMail = keyValuePair.Value;
    this.currentMailName = keyValuePair.Key;
    string input = LocalizeText.TranslateText(SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName).keyMessage, SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName).message);
    string str1 = LocalizeText.TranslateText(SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName).keyPostScript, SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName).postScript);
    string str2 = LocalizeText.TranslateText(SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName).keySenderName, SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName).senderName);
    this.mailUI.messageTMP.text = $"{Regex.Replace(input, "XX", SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.characterName)}\n\n{SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName).signOff}{str2}\n\n{str1}";
    this.mailUI.messageTMP.pageToDisplay = 1;
    this.DelayOneFrame(new Action(this.UpdatePageButtons));
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.Remove(this.currentMailName);
    UIHandler.Instance.OpenUI(this.ui, this.ui.transform.parent, externalUIHandler: (IExternalUIHandler) this);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.currentMailName, true);
    foreach (Component itemImage in this.mailUI.itemImages)
      itemImage.gameObject.SetActive(false);
    if (this.currentMail.items != null)
    {
      for (int index = 0; index < this.currentMail.items.Count; ++index)
      {
        ItemAmount itemAmount = this.currentMail.items[index];
        ItemImage itemImage = this.mailUI.itemImages[index];
        itemImage.gameObject.SetActive(true);
        itemImage.Initialize(itemAmount.item);
        itemImage.SetAmount(itemAmount.amount > 0 ? itemAmount.amount.ToString() : "", itemAmount.amount);
      }
    }
    else
      this.mailUI.items.SetActive(false);
    this.interacting = true;
  }

  public void OpenNextMail()
  {
    this.FinishOpeningMail();
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.Count > 0)
      this.OpenMail();
    else
      this.EndInteract(0);
  }

  public void NextPage()
  {
    this.mailUI.messageTMP.pageToDisplay = Utilities.Mod(this.mailUI.messageTMP.pageToDisplay, this.totalPages) + 1;
    this.UpdatePageButtons();
  }

  public void PrevPage()
  {
    this.mailUI.messageTMP.pageToDisplay = Utilities.Mod(this.mailUI.messageTMP.pageToDisplay - 2, this.totalPages) + 1;
    this.UpdatePageButtons();
  }

  private void UpdatePageButtons()
  {
    this.totalPages = this.mailUI.messageTMP.textInfo.pageCount;
    if (this.currentMail.items != null)
      ++this.totalPages;
    this.mailUI.nextPageButton.gameObject.SetActive(this.mailUI.messageTMP.pageToDisplay < this.totalPages);
    this.mailUI.prevPageButton.gameObject.SetActive(this.mailUI.messageTMP.pageToDisplay > 1);
    this.mailUI.pageTMP.text = $"{this.mailUI.messageTMP.pageToDisplay.ToString()}/{this.totalPages.ToString()}";
    if (this.currentMail.items != null)
      this.UpdateAcceptButton(this.mailUI.acceptItemsButton);
    else
      this.UpdateAcceptButton(this.mailUI.acceptButton);
  }

  private void UpdateAcceptButton(UnityEngine.UI.Button activeButton)
  {
    if (!this.mailUI.nextPageButton.gameObject.activeSelf)
    {
      if (this.currentMail.items != null)
        this.mailUI.items.SetActive(this.currentMail.items.Count > 0);
      activeButton.transform.DOKill();
      activeButton.gameObject.SetActive(true);
      activeButton.transform.DOLocalMoveY(-102f, 0.5f).From(-78f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(activeButton.gameObject);
    }
    else
    {
      this.mailUI.items.SetActive(false);
      activeButton.transform.DOKill();
      activeButton.transform.DOLocalMoveY(-78f, 0.5f).From(-102f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => activeButton.gameObject.SetActive(false))).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    }
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    UIHandler.Instance.CloseExternalUI(this.ui);
    this.interacting = false;
    this.CloseUI();
  }

  private void FinishOpeningMail()
  {
    if (this.mailUI.acceptItemsButton.gameObject.activeSelf)
      this.mailUI.acceptItemsButton.transform.DOLocalMoveY(-78f, 0.5f).From(-102f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.mailUI.acceptItemsButton.gameObject.SetActive(false))).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    if (this.mailUI.acceptButton.gameObject.activeSelf)
      this.mailUI.acceptButton.transform.DOLocalMoveY(-78f, 0.5f).From(-102f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.mailUI.acceptButton.gameObject.SetActive(false))).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    if (this.currentMail != null)
    {
      if (this.currentMail.items != null)
      {
        foreach (ItemAmount itemAmount in (IEnumerable<ItemAmount>) this.currentMail.items)
          Player.Instance.Inventory.AddItem(itemAmount.item, itemAmount.amount, true);
      }
      MailAsset mail = SingletonBehaviour<MailManager>.Instance.GetMail(this.currentMailName);
      if ((UnityEngine.Object) mail.questToStart != (UnityEngine.Object) null)
        Player.Instance.QuestList.StartQuest(mail.questToStart);
      if ((UnityEngine.Object) mail.characterProgress != (UnityEngine.Object) null)
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(mail.characterProgress.progressID, true);
      if ((UnityEngine.Object) mail.worldProgress != (UnityEngine.Object) null)
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(mail.worldProgress.progressID, true);
    }
    this.currentMail = (MailData) null;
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
          ScriptLocalization.Mailbox
        }
      };
    }
  }

  public Vector2 UIPosition => Vector2.zero;

  public void OpenUI()
  {
  }

  public void CloseUI()
  {
    this.FinishOpeningMail();
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.mailUI.envolopeImage.transform);
  }
}
