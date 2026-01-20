// Decompiled with JetBrains decompiler
// Type: Wish.Animal
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using QFSW.QC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Animal : AI, IInteractable
{
  public const int MaxHunger = 2;
  [Header("Animal Settings")]
  public string animalName;
  public string keyAnimalName;
  public string petInteractText = "Pet";
  public int animalCapacity = 2;
  public int amountToDrop = 1;
  public AnimalItem animalItem;
  public bool canPickup = true;
  public bool dropsRandom;
  [SerializeField]
  protected ItemData itemToDrop;
  [SerializeField]
  protected ItemData goldenDrop;
  protected bool canInteract = true;
  [Header("Sound Settings")]
  [SerializeField]
  protected AudioClip petAudio;
  protected AnimalCanvas animalCanvas;
  protected AnimalNamingCanvas animalNamingCanvas;
  public static UnityAction<AnimalPositionData, AnimalEventType> onAnimalEvent;
  protected float width;
  private Transform offsetPosition;
  private ItemData myItemData;
  private Tween animalCanvasTween;
  private Tween animalFoodTween;

  public static int MaxRelationship => !GameSave.Farming.GetNode("Farming9d") ? 10 : 20;

  public string AnimalName
  {
    get
    {
      return !((UnityEngine.Object) this.myItemData != (UnityEngine.Object) null) ? this.animalName : this.myItemData.UnformattedDisplayName;
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.offsetPosition = new GameObject()
    {
      transform = {
        parent = this.transform,
        localPosition = new Vector3(0.0f, 999f, 0.0f)
      }
    }.transform;
    this.width = (float) (((double) this.graphics.GetComponent<MeshGenerator>().Squares[0].TopRight.x - (double) this.graphics.GetComponent<MeshGenerator>().Squares[0].TopLeft.x) / 24.0);
    if (this.animalItem != null && this.animalItem.animalData != null)
      DayCycle.OnDayStart += (UnityAction) (() =>
      {
        this.animalItem.animalData.droppedItem = false;
        this.animalItem.animalData.hasPetted = false;
      });
    this.animalCanvas = this.GetComponentInChildren<AnimalCanvas>();
    this.animalNamingCanvas = this.GetComponentInChildren<AnimalNamingCanvas>();
    this.animalCanvas.namePlateContainer.transform.localScale = Vector3.zero;
    this.animalCanvas.namePlateContainer.gameObject.SetActive(false);
    this.animalCanvas.hasFoodContainer.transform.localPosition = new Vector3(this.animalCanvas.hasFoodContainer.transform.localPosition.x, 0.0f, this.animalCanvas.hasFoodContainer.transform.localPosition.z);
    this.SetupAnimalCanvas();
    Player.onPassOut += new UnityAction(this.CloseNameCanvas);
  }

  private void Update() => this.FixedUpdateOLD();

  protected override void FixedUpdateOLD()
  {
    base.FixedUpdateOLD();
    if (!(bool) (UnityEngine.Object) Player.Instance || !(bool) (UnityEngine.Object) this.animalCanvas)
      return;
    float magnitude = (Player.Instance.transform.position - this.transform.position).magnitude;
    int num = (double) magnitude < 9.0 || Player.Instance.CurrentItem.ID() == 13201 ? 1 : (!(bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings ? 0 : (SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.House ? 1 : 0));
    if (num != 0 && !this.animalCanvas.namePlateContainer.gameObject.activeSelf)
    {
      this.animalCanvas.namePlateContainer.gameObject.SetActive(true);
      Tween animalCanvasTween = this.animalCanvasTween;
      if (animalCanvasTween != null)
        animalCanvasTween.Kill();
      this.animalCanvasTween = (Tween) this.animalCanvas.namePlateContainer.transform.DOScale(Vector3.one, 0.4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(Mathf.Lerp(0.0f, 1f, (float) (((double) magnitude - 6.0) / 15.0)));
      Tween animalFoodTween = this.animalFoodTween;
      if (animalFoodTween != null)
        animalFoodTween.Kill();
      this.animalFoodTween = (Tween) this.animalCanvas.hasFoodContainer.transform.DOLocalMoveY(0.75f, 0.4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(Mathf.Lerp(0.0f, 1f, (float) (((double) magnitude - 6.0) / 15.0)));
    }
    if (num != 0 || !this.animalCanvas.namePlateContainer.gameObject.activeSelf)
      return;
    Tween animalCanvasTween1 = this.animalCanvasTween;
    if (animalCanvasTween1 != null)
      animalCanvasTween1.Kill();
    this.animalCanvasTween = (Tween) this.animalCanvas.namePlateContainer.transform.DOScale(Vector3.zero * 0.1f, 0.25f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.animalCanvas.namePlateContainer.gameObject.SetActive(false)));
    Tween animalFoodTween1 = this.animalFoodTween;
    if (animalFoodTween1 != null)
      animalFoodTween1.Kill();
    this.animalFoodTween = (Tween) this.animalCanvas.hasFoodContainer.transform.DOLocalMoveY(0.0f, 0.25f);
  }

  protected void OnDestroy() => Player.onPassOut -= new UnityAction(this.CloseNameCanvas);

  public void SetupAnimalCanvas()
  {
    if ((bool) (UnityEngine.Object) this.animalCanvas)
    {
      if (this.animalItem?.animalData != null)
      {
        if (this.animalItem.animalData.temporary)
        {
          this.animalCanvas.gameObject.SetActive(false);
        }
        else
        {
          this.animalCanvas.gameObject.SetActive(true);
          this.animalCanvas.name.text = this.animalItem.animalData.name.IsNullOrWhitespace() ? LocalizeText.TranslateText(this.keyAnimalName, this.AnimalName) : this.animalItem.animalData.name;
          float time = Mathf.Clamp((float) this.animalItem.animalData.hunger / 2f, 0.05f, 1f);
          this.animalCanvas.hungerSlider.value = time;
          this.animalCanvas.hungerSliderFill.color = this.animalCanvas.hungerGradient.Evaluate(time);
          this.animalCanvas.relationshipSlider.value = this.animalItem.animalData.relationship / 10f;
          this.animalCanvas.goldenRelationshipSlider.value = (float) (((double) this.animalItem.animalData.relationship - 10.0) / 10.0);
          this.animalCanvas.fullHungerImage.gameObject.SetActive(!this.animalItem.animalData.Hungry);
          this.animalCanvas.hasFoodImage.gameObject.SetActive(!this.animalItem.animalData.droppedItem);
          this.animalCanvas.wasPetToday.gameObject.SetActive(this.animalItem.animalData.hasPetted);
        }
      }
      else
      {
        this.animalCanvas.name.text = LocalizeText.TranslateText(this.keyAnimalName, this.AnimalName);
        this.animalCanvas.hungerSlider.value = 1f;
        this.animalCanvas.relationshipSlider.value = 1f;
        this.animalCanvas.goldenRelationshipSlider.value = 1f;
        this.animalCanvas.hungerSliderFill.color = this.animalCanvas.hungerGradient.Evaluate(1f);
        this.animalCanvas.fullHungerImage.gameObject.SetActive(true);
        this.animalCanvas.hasFoodImage.gameObject.SetActive(false);
        this.animalCanvas.wasPetToday.gameObject.SetActive(false);
      }
    }
    if (!(bool) (UnityEngine.Object) this.animalNamingCanvas)
      return;
    this.animalNamingCanvas.ExitButton.onClick.RemoveAllListeners();
    this.animalNamingCanvas.ExitButton.onClick.AddListener(new UnityAction(this.CloseNameCanvas));
    this.animalNamingCanvas.RenameButton.onClick.RemoveAllListeners();
    this.animalNamingCanvas.RenameButton.onClick.AddListener(new UnityAction(this.RenameAnimal));
  }

  public void SetAnimalItem(AnimalItem animalItem)
  {
    this.animalItem = animalItem;
    Database.GetData<ItemData>(animalItem.id, (Action<ItemData>) (data => this.myItemData = data));
    this.SetupAnimalCanvas();
  }

  public void SendPetEvent(
    AnimalEventType eventType,
    string name,
    AnimalPositionData animalPositionData)
  {
    switch (eventType)
    {
      case AnimalEventType.Pet:
        this.SetAnimationState(2, 2f);
        this.Emote(true, 0.33f);
        if (!this.animalItem.animalData.droppedItem)
        {
          this.animalItem.animalData.relationship = Mathf.Clamp(this.animalItem.animalData.relationship + 1.8f, 0.0f, (float) Animal.MaxRelationship);
          this.animalItem.animalData.droppedItem = true;
          break;
        }
        this.animalItem.animalData.relationship = Mathf.Clamp(this.animalItem.animalData.relationship + 0.1f, 0.0f, (float) Animal.MaxRelationship);
        break;
      case AnimalEventType.Feed:
        this.SetAnimationState(2, 2f);
        this.Emote(true, 0.33f);
        this.animalItem.animalData.hunger = (byte) 2;
        this.animalItem.animalData.droppedItem = true;
        break;
      case AnimalEventType.Rename:
        this.animalItem.animalData.name = name;
        break;
      case AnimalEventType.Updated:
        Debug.Log((object) $"Animal Updated {name} ,dropped item {animalPositionData.droppedItem.ToString()}");
        this.animalItem.animalData = animalPositionData;
        break;
    }
    this.SetupAnimalCanvas();
  }

  public void Interact(int interactType)
  {
    if (interactType == 0)
    {
      if (this.PlayerHasAnimalTag())
      {
        this.NameAnimal();
      }
      else
      {
        if (this.animation == 2)
          return;
        if (this.AnimalReadyToFeed())
          this.FeedAnimal();
        else
          this.PetAnimal();
        AudioManager.Instance.PlayOneShot(this.petAudio, this.graphics.position, 0.5f, pitchMin: 0.85f, pitchMax: 1.15f);
        float x = Player.Instance.GraphicsPosition.x - this.graphics.position.x;
        float y = Player.Instance.GraphicsPosition.y - this.graphics.position.y;
        if (this.diagonal)
          this.UpdateFacingDirection(new Vector2(x, y));
        else
          this.FacingDirection = (double) x > 0.0 ? Direction.East : Direction.West;
        this.SetupAnimalCanvas();
      }
    }
    else
    {
      if (!this.CanPickup)
        return;
      this.PickupAnimal();
    }
  }

  private void NameAnimal()
  {
    UIHandler.Instance.OpenUI(this.animalNamingCanvas.nameCanvas, this.animalNamingCanvas.nameCanvas.transform.parent);
    this.animalNamingCanvas.inputName.text = this.animalItem.animalData.name.IsNullOrWhitespace() ? this.GetName() : this.animalItem.animalData.name;
    this.animalNamingCanvas.nameCanvas.SetActive(true);
    this.animalNamingCanvas.inputName.ActivateInputField();
    this.animalNamingCanvas.nameCanvas.transform.GetChild(0).DOUIOpen();
    QuantumConsole.Instance.Deactivate();
    this.canInteract = false;
    PlayerInput.AddDisableButton("animal", Button.Use2);
    PlayerInput.DisableInput("animalCanvas");
  }

  public void SetName() => PlayerInput.EnableInput("animalCanvas");

  private void RenameAnimal()
  {
    this.animalItem.animalData.name = this.animalNamingCanvas.inputName.text;
    Player.Instance.Inventory.RemoveItemAt(PlayerInventory.CurrentSlot);
    this.SetupAnimalCanvas();
    this.CloseNameCanvas();
    UnityAction<AnimalPositionData, AnimalEventType> onAnimalEvent = Animal.onAnimalEvent;
    if (onAnimalEvent == null)
      return;
    onAnimalEvent(this.animalItem.animalData, AnimalEventType.Rename);
  }

  public void CloseNameCanvas()
  {
    this.animalNamingCanvas?.nameCanvas?.SetActive(false);
    if ((UnityEngine.Object) this.animalNamingCanvas != (UnityEngine.Object) null)
      UIHandler.Instance.CloseExternalUI(this.animalNamingCanvas.nameCanvas);
    this.canInteract = true;
    PlayerInput.RemoveDisableButton("animal", Button.Use2);
    PlayerInput.EnableInput("animalCanvas");
  }

  private bool AnimalReadyToFeed()
  {
    return Player.Instance.CurrentItem.ID() == 13201 && this.animalItem != null && this.animalItem.animalData != null && this.animalItem.animalData.hunger < (byte) 2 && !this.animalItem.animalData.temporary;
  }

  private bool PlayerHasAnimalTag() => Player.Instance.CurrentItem.ID() == 13202;

  public override void Emote(bool heart, float yOffset = 0.0f)
  {
    if (!heart)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.Heart, this.graphics.transform.position + new Vector3(-0.33f, this.Height / 1.41421354f + yOffset, (float) (-(double) this.Height / 1.4142135381698608 - 0.25) - yOffset), Quaternion.identity, this.graphics), SingletonBehaviour<Prefabs>.Instance.HeartAnimation.length);
  }

  private void FeedAnimal()
  {
    Player.Instance.Pet();
    this.SetAnimationState(2, 2f);
    this.Emote(true, 0.33f);
    Player.Instance.AddEXP(ProfessionType.Farming, 5f);
    this.animalItem.animalData.relationship = Mathf.Clamp(this.animalItem.animalData.relationship + 1f, 0.0f, (float) Animal.MaxRelationship);
    this.animalItem.animalData.hunger = (byte) 2;
    Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
    this.AttemptToDropItem();
    UnityAction<AnimalPositionData, AnimalEventType> onAnimalEvent = Animal.onAnimalEvent;
    if (onAnimalEvent == null)
      return;
    onAnimalEvent(this.animalItem.animalData, AnimalEventType.Feed);
  }

  public void AutoFeedAnimal()
  {
    this.SetAnimationState(2, 2f);
    this.Emote(true, 0.33f);
    this.animalItem.animalData.hunger = (byte) 2;
    UnityAction<AnimalPositionData, AnimalEventType> onAnimalEvent = Animal.onAnimalEvent;
    if (onAnimalEvent != null)
      onAnimalEvent(this.animalItem.animalData, AnimalEventType.Feed);
    this.SetupAnimalCanvas();
  }

  public void AutoCollectAnimal()
  {
    this.SetAnimationState(2, 2f);
    this.Emote(true, 0.33f);
    this.animalItem.animalData.hunger = (byte) 2;
    UnityAction<AnimalPositionData, AnimalEventType> onAnimalEvent = Animal.onAnimalEvent;
    if (onAnimalEvent != null)
      onAnimalEvent(this.animalItem.animalData, AnimalEventType.Feed);
    this.SetupAnimalCanvas();
  }

  private void PetAnimal()
  {
    Player.Instance.Pet();
    this.SetAnimationState(2, 2f);
    if (!this.animalItem.animalData.temporary)
      this.Emote(true, 0.33f);
    this.animalItem.animalData.hasPetted = true;
    this.SetupAnimalCanvas();
    this.AttemptToDropItem();
    UnityAction<AnimalPositionData, AnimalEventType> onAnimalEvent = Animal.onAnimalEvent;
    if (onAnimalEvent == null)
      return;
    onAnimalEvent(this.animalItem.animalData, AnimalEventType.Pet);
  }

  public void UpdateAnimal()
  {
    UnityAction<AnimalPositionData, AnimalEventType> onAnimalEvent = Animal.onAnimalEvent;
    if (onAnimalEvent == null)
      return;
    onAnimalEvent(this.animalItem.animalData, AnimalEventType.Updated);
  }

  private void AttemptToDropItem()
  {
    if (!this.animalItem.animalData.droppedItem)
    {
      Player.Instance.AddEXP(ProfessionType.Farming, 10f);
      List<SerializedItemDataAmount> items;
      this.GetDrops(out items);
      foreach (SerializedItemDataAmount serializedItemDataAmount in items)
        Pickup.Spawn(this.graphics.position.x, this.graphics.position.y, this.graphics.position.z, serializedItemDataAmount.id, serializedItemDataAmount.amount);
      this.animalItem.animalData.relationship = Mathf.Clamp(this.animalItem.animalData.relationship + 1f, 0.0f, (float) Animal.MaxRelationship);
      this.animalItem.animalData.droppedItem = true;
      if (!this.animalItem.animalData.temporary)
        return;
      this.canInteract = false;
      DOVirtual.DelayedCall(2f, (TweenCallback) (() =>
      {
        this._meshGenerator.shader = Resources.Load<Material>("Materials/MainMaterial_Fade");
        this._meshGenerator.GenerateMesh();
        foreach (MeshGenerator componentsInChild in this.GetComponentsInChildren<MeshGenerator>())
        {
          MeshGenerator meshGen = componentsInChild;
          Color color = Color.white;
          DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => meshGen.GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 1f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
        }
      }));
      DOVirtual.DelayedCall(3f, (TweenCallback) (() => SingletonBehaviour<NPCManager>.Instance.DeleteAnimal(this)));
    }
    else
    {
      Player.Instance.AddEXP(ProfessionType.Farming, 1f);
      this.animalItem.animalData.relationship = Mathf.Clamp(this.animalItem.animalData.relationship + 0.25f, 0.0f, (float) Animal.MaxRelationship);
    }
  }

  public void GetDrops(out List<SerializedItemDataAmount> items)
  {
    int num1 = !GameSave.Farming.GetNode("Farming2d") || !Wish.Utilities.Chance((float) GameSave.Farming.GetNodeAmount("Farming2d") * 0.08f) ? 1 : 2;
    switch (this.AnimalName)
    {
      case "Chicken":
        int progressIntWorld1 = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("CoopsPlaced");
        num1 += Wish.Utilities.Chance((float) progressIntWorld1 * 0.25f) ? 1 : 0;
        break;
      case "Silk Moth":
        int progressIntWorld2 = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("GardensPlaced");
        num1 += Wish.Utilities.Chance((float) progressIntWorld2 * 0.25f) ? 1 : 0;
        break;
    }
    if (Wish.Utilities.Chance(Mathf.Min(10f, this.animalItem.animalData.relationship) / 40f))
      ++num1;
    List<SerializedItemDataAmount> serializedItemDataAmountList1 = new List<SerializedItemDataAmount>();
    int num2 = 0;
    if (this.dropsRandom)
    {
      foreach (RandomArray2 randomArray2 in this._drops2)
      {
        if (randomArray2.Length > 0)
        {
          int amount;
          num2 = randomArray2.RandomItem(out amount);
          this.amountToDrop = amount;
        }
      }
    }
    else
      num2 = this.itemToDrop.id;
    for (int index = 0; index < num1; ++index)
    {
      List<SerializedItemDataAmount> serializedItemDataAmountList2 = serializedItemDataAmountList1;
      SerializedItemDataAmount serializedItemDataAmount = new SerializedItemDataAmount();
      serializedItemDataAmount.id = num2;
      serializedItemDataAmount.amount = this.amountToDrop;
      serializedItemDataAmountList2.Add(serializedItemDataAmount);
    }
    if ((UnityEngine.Object) this.goldenDrop != (UnityEngine.Object) null && GameSave.Farming.GetNode("Farming9d") && Wish.Utilities.Chance((float) ((0.039999999105930328 + (double) GameSave.Farming.GetNodeAmount("Farming9d") * 0.039999999105930328) * ((double) this.animalItem.animalData.relationship / 20.0))))
    {
      List<SerializedItemDataAmount> serializedItemDataAmountList3 = serializedItemDataAmountList1;
      SerializedItemDataAmount serializedItemDataAmount = new SerializedItemDataAmount();
      serializedItemDataAmount.id = this.goldenDrop.id;
      serializedItemDataAmount.amount = 1;
      serializedItemDataAmountList3.Add(serializedItemDataAmount);
    }
    items = serializedItemDataAmountList1;
  }

  private void PickupAnimal()
  {
    if (this.animation == 2)
      return;
    Player.Instance.Inventory.AddItem((Item) this.animalItem, 1, 0, true);
    SingletonBehaviour<NPCManager>.Instance.DeleteAnimal(this);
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

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      InteractionInfo interactionPoint = new InteractionInfo();
      interactionPoint.transform = this.offsetPosition;
      interactionPoint.interactionPoint = this.transform.position + new Vector3((float) ((double) this.width / 2.0 + 0.125), -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f);
      List<string> stringList;
      if (!this.canPickup || !this.CanPickup)
      {
        stringList = new List<string>();
        stringList.Add(this.AnimalReadyToFeed() ? $"{ScriptLocalization.Feed} {this.GetName()}" : $"{ScriptLocalization.Pet} {this.GetName()}");
      }
      else
        stringList = new List<string>()
        {
          this.PlayerHasAnimalTag() ? $"{ScriptLocalization.Rename} {this.GetName()}" : (this.AnimalReadyToFeed() ? $"{ScriptLocalization.Feed} {this.GetName()}" : (this.animalItem.animalData.temporary ? $"{ScriptLocalization.Collect} {this.GetName()}" : $"{ScriptLocalization.Pet} {this.GetName()}")),
          ScriptLocalization.Pickup
        };
      interactionPoint.interactionText = stringList;
      interactionPoint.canInteract = this.CanInteract;
      return interactionPoint;
    }
  }

  private bool CanInteract
  {
    get => this.Active && this.Graphics.gameObject.activeInHierarchy && this.canInteract;
  }

  private string GetName()
  {
    if (this.animalItem != null && this.animalItem.animalData != null && !this.animalItem.animalData.name.IsNullOrWhitespace())
      return this.animalItem.animalData.name;
    return !this.AnimalName.IsNullOrWhitespace() ? LocalizeText.TranslateText(this.keyAnimalName, this.AnimalName) : Regex.Replace(this.name, "\\(Clone\\)", "");
  }

  protected virtual void OnMouseOver()
  {
    if (this.CanPickup)
    {
      PlayerInput.AddDisableButton("animal", Button.Use2);
      MouseVisualManager.Instance.SetUse();
      if (!Input.GetMouseButtonDown(1))
        return;
      this.PickupAnimal();
    }
    else
    {
      MouseVisualManager.Instance.SetDefault();
      DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => PlayerInput.RemoveDisableButton("animal", Button.Use2)));
    }
  }

  private bool CanPickup
  {
    get
    {
      return this.CanInteract && (double) Mathf.Abs(Player.Instance.transform.position.x - this.transform.position.x) < 4.0 && (double) Mathf.Abs(Player.Instance.transform.position.y - this.transform.position.y) < 4.0 && !UIHandler.InventoryOpen && this.animalItem?.animalData != null && !this.animalItem.animalData.temporary && PlayerInput.AllowInput;
    }
  }

  protected virtual void OnMouseExit()
  {
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => PlayerInput.RemoveDisableButton("animal", Button.Use2)));
    MouseVisualManager.Instance.SetDefault();
  }

  protected void OnDisable()
  {
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => PlayerInput.RemoveDisableButton("animal", Button.Use2)));
    MouseVisualManager.Instance.SetDefault();
  }
}
