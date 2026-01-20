// Decompiled with JetBrains decompiler
// Type: Wish.Chest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using QFSW.QC;
using Sirenix.Utilities;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Chest : Decoration, IInteractable, IExternalUIHandler
{
  [SerializeField]
  protected string interactText = nameof (Chest);
  [SerializeField]
  protected string interactTextKey = "";
  [SerializeField]
  protected bool hasColors;
  [SerializeField]
  protected RuntimeAnimatorController[] colorAnimators;
  [SerializeField]
  protected Image chestIcon;
  [SerializeField]
  protected Sprite[] chestIcons;
  [SerializeField]
  protected SunHavenInputField chestName;
  [SerializeField]
  protected GameObject ui;
  [SerializeField]
  public Inventory playerInventory;
  [SerializeField]
  public Inventory sellingInventory;
  protected bool interacting;
  protected ChestData data;
  protected Animator animator;
  public UnityAction onSaveInventory;

  public override bool Breakable => this.sellingInventory.Empty();

  protected override void Awake()
  {
    base.Awake();
    this.ui.SetActive(false);
    this.animator = this.GetComponentInChildren<Animator>();
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.AddInventoryToChestManager();
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    ChestManager.RemoveInventory(this.sellingInventory, this);
  }

  protected virtual void UpdateUpdate()
  {
  }

  public virtual void Interact(int interactType)
  {
    if (interactType != 0)
      return;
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
      Time.timeScale = GameManager.Multiplayer ? 1f : 0.0f;
      ChestManager.RemoveInventory(this.sellingInventory, this);
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }
    else
    {
      if (!this.data.inUse)
        return;
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("Someone is already using this.", unique: true);
    }
  }

  public virtual void LoadInventoryOnInteract()
  {
  }

  public virtual void SetupIconEvent()
  {
    foreach (ItemIcon componentsInChild in this.ui.GetComponentsInChildren<ItemIcon>())
    {
      componentsInChild.Locked = componentsInChild.item == null || componentsInChild.item.ID() == 60000 || componentsInChild.item.ID() == 60002;
      componentsInChild.Contract();
    }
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

  public void AddOrbs(int amount)
  {
    this.sellingInventory.AddItem(60001, amount, 0, false, false);
    Player.Instance.AddOrbsAndRegisterSource(-amount, 60100, 1, MoneySource.Exploration, showNotification: true);
  }

  public override void SaveMeta()
  {
    base.SaveMeta();
    Dictionary<short, InventoryItemData> dictionary = new Dictionary<short, InventoryItemData>();
    foreach (SlotItemData slotItemData in this.sellingInventory.Items)
      dictionary[(short) slotItemData.slotNumber] = new InventoryItemData()
      {
        Item = slotItemData.item,
        Amount = slotItemData.amount
      };
    bool inUse = this.data.inUse;
    int color = this.data.color;
    string name = this.data.name;
    this.data = new ChestData()
    {
      x = 0,
      y = 0,
      items = dictionary,
      inUse = inUse,
      color = color,
      name = name
    };
    this.meta = ZeroFormatterSerializer.Serialize<ChestData>(this.data);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    Decoration.DeserializeMeta<ChestData>(decorationData.meta, ref this.data);
    this.data.inUse = false;
    this.LoadInventory();
    this.SetChestColor(this.data.color);
    this.SetChestName(this.data.name);
    UnityAction onSaveInventory = this.onSaveInventory;
    if (onSaveInventory == null)
      return;
    onSaveInventory();
  }

  public virtual void LoadInventory() => this.sellingInventory.LoadInventory(this.data.items);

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
    Decoration.DeserializeMeta<ChestData>(newMeta, ref this.data);
    this.sellingInventory.LoadInventory(this.data.items);
    if (this.interacting && this.data.inUse)
      this.CancelInteract();
    if (this.data.inUse && !inUse)
    {
      if ((Object) this.animator != (Object) null)
        this.animator.SetTrigger("Open");
      ChestManager.RemoveInventory(this.sellingInventory, this);
    }
    else if (!this.data.inUse & inUse)
    {
      if ((Object) this.animator != (Object) null)
        this.animator.SetTrigger("Close");
      this.AddInventoryToChestManager();
    }
    this.SetChestColor(this.data.color);
    this.SetChestName(this.data.name);
    UnityAction onSaveInventory = this.onSaveInventory;
    if (onSaveInventory == null)
      return;
    onSaveInventory();
  }

  public void UpdateChestForMultiplayer()
  {
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void SetChestColor(int colorIndex)
  {
    if (!this.hasColors)
      return;
    this.data.color = colorIndex;
    this.animator.runtimeAnimatorController = this.colorAnimators[colorIndex];
    this.chestIcon.sprite = this.chestIcons[colorIndex];
  }

  public void SetChestColorAndUpdate(int colorIndex)
  {
    if (!this.hasColors)
      return;
    this.SetChestColor(colorIndex);
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void SetChestName(string newName)
  {
    this.data.name = newName;
    this.chestName?.SetTextWithoutNotify(newName);
  }

  public void SetChestNameAndUpdate(string newName)
  {
    this.SetChestName(newName);
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void StartSettingChestName() => QuantumConsole.Instance.Deactivate();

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
    this.AddInventoryToChestManager();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
    UnityAction onSaveInventory = this.onSaveInventory;
    if (onSaveInventory == null)
      return;
    onSaveInventory();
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

  public new virtual InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.data == null || this.data.name.IsNullOrWhitespace() ? LocalizeText.TranslateText(this.interactTextKey, this.interactText) : this.data.name
        },
        canInteract = this.data != null
      };
    }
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
    Time.timeScale = GameManager.Multiplayer ? 1f : 1f;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.ui.transform);
  }

  protected virtual void AddInventoryToChestManager()
  {
    ChestManager.AddInventory(this.sellingInventory, this);
  }
}
