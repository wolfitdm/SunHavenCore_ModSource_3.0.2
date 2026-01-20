// Decompiled with JetBrains decompiler
// Type: Wish.FarmSellingCrate
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FarmSellingCrate : Decoration, IInteractable, IExternalUIHandler
{
  [SerializeField]
  protected string interactText = "Seller's Portal";
  [SerializeField]
  protected GameObject ui;
  [SerializeField]
  protected Inventory playerInventory;
  [SerializeField]
  protected Inventory sellingInventory;
  protected bool interacting;
  protected PortalData data;
  protected Animator animator;
  [SerializeField]
  protected TextMeshProUGUI coinsIncomeTMP;
  [SerializeField]
  protected TextMeshProUGUI ticketsIncomeTMP;
  [SerializeField]
  protected TextMeshProUGUI orbsIncomeTMP;
  protected bool needsRefresh;

  public override bool Breakable => this.sellingInventory.Empty();

  public override bool HasLocalMetaUpdate => true;

  protected override void Awake()
  {
    base.Awake();
    this.ui.SetActive(false);
    this.animator = this.GetComponentInChildren<Animator>();
    this.sellingInventory.OnAddedItem += (UnityAction<int>) (x => this.needsRefresh = true);
    this.sellingInventory.OnInventoryUpdated += (UnityAction) (() => this.needsRefresh = true);
    this.playerInventory.OnAddedItem += (UnityAction<int>) (x => this.needsRefresh = true);
    this.playerInventory.OnInventoryUpdated += (UnityAction) (() => this.needsRefresh = true);
  }

  protected virtual void Update()
  {
  }

  public virtual void Interact(int interactType)
  {
    switch (interactType)
    {
      case 0:
        if (!this.interacting && !this.data.inUse)
        {
          this.interacting = true;
          this.data.inUse = true;
          SingletonBehaviour<GameSave>.Instance.SavePlayerInventory();
          this.playerInventory.LoadInventory(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Items);
          this.LoadInventoryOnInteract();
          this.SetupIconEvent();
          UIHandler.Instance.OpenUI(this.ui, this.ui.transform.parent, false, externalUIHandler: (IExternalUIHandler) this);
          ItemIcon.PrimaryInventory = this.playerInventory;
          ItemIcon.ExternalInventory = this.sellingInventory;
          if ((Object) this.animator != (Object) null)
            this.animator.SetTrigger("Open");
          AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.chestOpen, 0.65f);
          this.SaveMeta();
          this.SendNewMeta(this.meta);
        }
        else if (this.data.inUse)
        {
          AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.UI_Notifications_Chest, unique: true);
        }
        if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SellingPortal"))
          break;
        SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_SellingPortal_Title, ScriptLocalization.Tooltips_SellingPortal_Text, new List<(Transform, Vector3, Direction)>(), 13, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SellingPortal", true)));
        break;
      case 1:
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("PlacedHouse") && DayCycle.Day <= 1)
        {
          AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.PlaceHouseFirst);
          break;
        }
        if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GreatVaultCutscene"))
        {
          DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
          {
            Player.Instance.SaveCurrentPosition();
            SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(289.332f, 256.8565f), "GrandCityDLCInterior");
          }));
          break;
        }
        DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
        {
          Player.Instance.SaveCurrentPosition();
          Player.Instance.HideGraphics();
          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(-5f, 30f), "GrandCityDLCInterior");
        }));
        break;
    }
  }

  public virtual void LoadInventoryOnInteract()
  {
  }

  public void AddCoins(int amount)
  {
    this.sellingInventory.AddItem(60000, amount, 0, false, false);
    Player.Instance.AddMoneyAndRegisterSource(-amount, 60101, 1, MoneySource.Exploration, showNotification: true);
  }

  public void AddTickets(int amount)
  {
    this.sellingInventory.AddItem(60002, amount, 0, false, false);
    Player.Instance.AddTicketsAndRegisterSource(-amount, 60002, 1, MoneySource.Exploration, showNotification: true);
  }

  public override void SaveMeta()
  {
    base.SaveMeta();
    Dictionary<ulong, ChestData> chests = this.data.chests;
    Dictionary<short, InventoryItemData> dictionary = new Dictionary<short, InventoryItemData>();
    foreach (SlotItemData slotItemData in this.sellingInventory.Items)
      dictionary[(short) slotItemData.slotNumber] = new InventoryItemData()
      {
        Item = slotItemData.item,
        Amount = slotItemData.amount
      };
    bool inUse = this.data.inUse;
    chests[LobbySettings.MySharedID].items = dictionary;
    this.data = new PortalData()
    {
      inUse = inUse,
      chests = chests
    };
    this.meta = ZeroFormatterSerializer.Serialize<PortalData>(this.data);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    this.meta = decorationData.meta;
    Decoration.DeserializeMeta<PortalData>(decorationData.meta, ref this.data);
    this.data.inUse = false;
    this.sellingInventory.ClearInventory();
    if (!this.data.chests.ContainsKey(LobbySettings.MySharedID))
      this.data.chests[LobbySettings.MySharedID] = new ChestData();
    this.sellingInventory.LoadInventory(this.data.chests[LobbySettings.MySharedID].items);
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    bool inUse = this.data.inUse;
    Decoration.DeserializeMeta<PortalData>(newMeta, ref this.data);
    if (!this.data.chests.ContainsKey(LobbySettings.MySharedID))
      this.data.chests[LobbySettings.MySharedID] = new ChestData();
    this.sellingInventory.LoadInventory(this.data.chests[LobbySettings.MySharedID].items);
    if (this.interacting && this.data.inUse)
      this.CancelInteract();
    if (this.data.inUse && !inUse)
    {
      if (!((Object) this.animator != (Object) null))
        return;
      this.animator.SetTrigger("Open");
    }
    else
    {
      if (!(!this.data.inUse & inUse) || !((Object) this.animator != (Object) null))
        return;
      this.animator.SetTrigger("Close");
    }
  }

  public virtual void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    this.interacting = false;
    UIHandler.Instance.CloseExternalUI(this.ui);
    if ((Object) this.animator != (Object) null)
      this.animator.SetTrigger("Close");
    this.SaveInventory();
  }

  public virtual void SaveInventory()
  {
    SingletonBehaviour<GameSave>.Instance.SavePlayerInventory(this.playerInventory.Items);
    SingletonBehaviour<GameSave>.Instance.LoadPlayerInventory();
    ItemIcon.PrimaryInventory = (Inventory) null;
    ItemIcon.ExternalInventory = (Inventory) null;
    this.data.inUse = false;
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void CancelInteract()
  {
    if (!this.interacting)
      return;
    this.interacting = false;
    UIHandler.Instance.CloseExternalUI(this.ui);
    if ((Object) this.animator != (Object) null)
      this.animator.SetTrigger("Close");
    ItemIcon.PrimaryInventory = (Inventory) null;
    ItemIcon.ExternalInventory = (Inventory) null;
    this.data.inUse = false;
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  protected void LateUpdate()
  {
    if (!this.needsRefresh)
      return;
    this.UpdateIncomeText();
    this.needsRefresh = false;
  }

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          ScriptLocalization.SellItems,
          ScriptLocalization.JumpIn
        }
      };
    }
  }

  public virtual void SetupIconEvent()
  {
    foreach (ItemIcon componentsInChild in this.ui.GetComponentsInChildren<ItemIcon>())
    {
      componentsInChild.Locked = componentsInChild.item == null || componentsInChild.item.ID() == 60000 || componentsInChild.item.ID() == 60002;
      componentsInChild.Contract();
    }
    this.UpdateIncomeText();
  }

  protected void UpdateIncomeText()
  {
    float input1 = 0.0f;
    float input2 = 0.0f;
    float input3 = 0.0f;
    foreach (ItemIcon componentsInChild in this.sellingInventory.GetComponentsInChildren<ItemIcon>())
    {
      input1 += (float) componentsInChild.item.SellPrice(componentsInChild.amount);
      input2 += (float) componentsInChild.item.TicketSellPrice(componentsInChild.amount);
      input3 += (float) componentsInChild.item.OrbSellPrice(componentsInChild.amount);
    }
    this.coinsIncomeTMP.text = " <sprite=\"gold_icon\" index=0> " + ((int) input1).FormatWithCommas();
    this.orbsIncomeTMP.text = " <sprite=\"orb_icon\" index=0> " + ((int) input3).FormatWithCommas();
    this.ticketsIncomeTMP.text = " <sprite=\"ticket_icon\" index=0> " + ((int) input2).FormatWithCommas();
  }

  public Vector2 UIPosition => Vector2.zero;

  public void OpenUI()
  {
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.ui.transform);
  }

  public void CloseUI()
  {
    if (!(bool) (Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.ui.transform);
  }
}
