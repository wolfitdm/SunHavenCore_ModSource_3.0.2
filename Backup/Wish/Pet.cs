// Decompiled with JetBrains decompiler
// Type: Wish.Pet
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using PSS;
using QFSW.QC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Pet : AI, IInteractable, IInitializeOnSceneLoad
{
  [Header("Pet Settings")]
  public PetItem petItem;
  public ItemData petItemData;
  public bool flyer;
  public bool followPlayer = true;
  protected float time;
  protected Player owner;
  public AnimalNamingCanvas animalNamingCanvas;
  private Transform offsetPosition;
  public static UnityAction<PetPositionData, AnimalEventType> onPetEvent;
  [SerializeField]
  private AudioClip petSound;
  [SerializeField]
  private float petSoundVol = 0.65f;
  private Tween pettingTween;
  private bool canPet = true;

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
    this.transform.Find("Graphics").Find("AnimalNamingCanvas").gameObject.SetActive(true);
    this.animalNamingCanvas = this.GetComponentInChildren<AnimalNamingCanvas>();
    if (!(bool) (UnityEngine.Object) this.animalNamingCanvas)
      return;
    this.animalNamingCanvas.ExitButton.onClick.AddListener(new UnityAction(this.CloseNameCanvas));
    this.animalNamingCanvas.RenameButton.onClick.AddListener(new UnityAction(this.RenameAnimal));
  }

  public void SetPetItem(PetItem petItem)
  {
    this.petItem = petItem;
    Database.GetData<ItemData>(petItem.id, (Action<ItemData>) (data => this.petItemData = data));
  }

  public void SendPetEvent(AnimalEventType eventType, string name)
  {
    switch (eventType)
    {
      case AnimalEventType.Pet:
        this.SetAnimationState(2, 2f);
        this.Emote(true);
        if (!((UnityEngine.Object) this.petSound != (UnityEngine.Object) null))
          break;
        AudioManager.Instance.PlayOneShot(this.petSound, this.transform.position, this.petSoundVol);
        break;
      case AnimalEventType.Rename:
        this.petItem.petData.name = name;
        break;
    }
  }

  public void Initialize()
  {
    this.followPlayer = (UnityEngine.Object) this.owner != (UnityEngine.Object) null;
    if (this.followPlayer)
    {
      this.ResetPetPosition();
      this._followTarget = this.owner.transform;
      this.SetAIState(AIState.Follow);
      this.Scene = ScenePortalManager.ActiveSceneName;
    }
    else
      this.SetAIState(AIState.Wander);
  }

  public void Initialize(Player player, Vector2? position)
  {
    this.followPlayer = (UnityEngine.Object) player != (UnityEngine.Object) null;
    if ((UnityEngine.Object) player == (UnityEngine.Object) null)
      return;
    this.owner = player;
    if (this.followPlayer)
    {
      this.ResetPetPosition();
      this._followTarget = this.owner.transform;
      this.SetAIState(AIState.Follow);
      this.Scene = ScenePortalManager.ActiveSceneName;
    }
    else
      this.SetAIState(AIState.Wander);
  }

  private void ResetPetPosition(Vector2? position = null)
  {
    if (position.HasValue)
    {
      this.transform.position = (Vector3) position.Value;
    }
    else
    {
      Vector3 vector3 = this.owner.transform.position + new Vector3(0.0f, -0.75f);
      if ((double) (this.transform.position - vector3).magnitude <= 5.0)
        return;
      this.transform.position = vector3;
    }
  }

  public int Order => 100;

  public override void Follow()
  {
    if (this.animation != 2 && (bool) (UnityEngine.Object) this._followTarget)
    {
      this.animation = 0;
      Vector2 vector2 = (Vector2) (this._followTarget.position - this.transform.position);
      float magnitude = vector2.magnitude;
      if ((double) magnitude > 14.0)
      {
        this.ResetPetPosition();
      }
      else
      {
        float num = Mathf.Lerp(0.75f, (float) Mathf.Max(1, 20), (float) (((double) magnitude - 2.25) / 4.0));
        if ((double) magnitude > 2.25)
        {
          this.targetVelocity = vector2.normalized * num;
        }
        else
        {
          this.time = Time.time;
          this.SetAIState(AIState.Wander);
        }
      }
    }
    else
      this.Still();
  }

  protected override void Wander()
  {
    if (this.followPlayer)
    {
      if (this.animation != 2)
        this.animation = !this.flyer || (double) Time.time - (double) this.time <= 1.75 ? 0 : 1;
      if ((bool) (UnityEngine.Object) this._followTarget && (double) ((Vector2) (this._followTarget.position - this.transform.position)).magnitude > 3.0)
        this.SetAIState(AIState.Follow);
      else
        this.targetVelocity = Vector2.zero;
    }
    else
    {
      if (this.animation == 2)
        return;
      this._canMove = true;
      if (this.animation == 1)
      {
        this._rigidBody.velocity = Vector2.zero;
        this.targetVelocity = Vector2.zero;
      }
      if (this.animation == 0 && (bool) (UnityEngine.Object) this._extraAnimation && (double) UnityEngine.Random.value < 0.10000000149011612 * (double) Time.deltaTime)
      {
        this.SetAnimationState(1);
        this._rigidBody.velocity = Vector2.zero;
        this.targetVelocity = Vector2.zero;
      }
      else
      {
        if ((double) Time.time <= (double) this._startTime + 1.0)
          return;
        Vector2 vector2 = (Vector2) new Vector3(this._rigidBody.position.x, this._rigidBody.position.y);
        if (this.flyer && (double) Noise.GetNoise((double) Time.timeSinceLevelLoad / (double) this._wanderSmoothness / 6.0, (double) this._randomID / 2.3299999237060547, 0.0) < 0.44999998807907104)
        {
          this.targetVelocity = Vector2.zero;
          this.animation = 1;
        }
        else
        {
          if (this.flyer)
            this.animation = 0;
          float f1 = (float) ((double) Noise.GetNoise((double) Time.timeSinceLevelLoad / (double) this._wanderSmoothness, (double) this._randomID, 0.0) * 2.0 - 1.0);
          if (Player.Instance.IsFishing)
            f1 += (Player.Instance.transform.position - this.transform.position).x / 5f;
          int num = this._avoidCollisionOnWander ? 1 : 0;
          if ((double) f1 > 0.0 && ((double) this._rigidBody.position.x - (double) this._homePosition.x > (double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset + new Vector2((float) ((double) this._collider.size.x * 0.5 + 1.0 / 16.0), 0.0f), new Vector2(0.0833333358f, this._collider.size.y), 0.0f, Vector2.right, 0.166666672f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
            f1 = 0.0f;
          if ((double) f1 < 0.0 && ((double) this._rigidBody.position.x - (double) this._homePosition.x < -(double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset - new Vector2((float) ((double) this._collider.size.x * 0.5 + 1.0 / 16.0), 0.0f), new Vector2(0.0833333358f, this._collider.size.y), 0.0f, Vector2.left, 0.166666672f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
            f1 = 0.0f;
          float f2 = (float) ((double) Noise.GetNoise((double) Time.timeSinceLevelLoad / (double) this._wanderSmoothness, (double) this._randomID, 15.350000381469727) * 2.0 - 1.0);
          if (Player.Instance.IsFishing)
            f2 += (Player.Instance.transform.position - this.transform.position).y / 5f;
          if ((double) f2 > 0.0 && ((double) this._rigidBody.position.y - (double) this._homePosition.y > (double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset + new Vector2(0.0f, (float) ((double) this._collider.size.y * 0.5 + 1.0 / 16.0)), new Vector2(this._collider.size.x, 0.0833333358f), 0.0f, Vector2.up, 0.166666672f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
            f2 = 0.0f;
          if ((double) f2 < 0.0 && ((double) this._rigidBody.position.y - (double) this._homePosition.y < -(double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset - new Vector2(0.0f, (float) ((double) this._collider.size.y * 0.5 + 1.0 / 16.0)), new Vector2(this._collider.size.x, 0.0833333358f), 0.0f, Vector2.down, 1f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
            f2 = 0.0f;
          if (!this.diagonal)
          {
            if ((double) Mathf.Abs(f2) > (double) Mathf.Abs(f1))
            {
              this.targetVelocity.x = 0.0f;
              if ((double) Mathf.Abs(f2) > 1.0 - (double) this._wanderAmount)
                this.targetVelocity.y = this._wanderMovementSpeed * Mathf.Sign(f2);
              else
                this.targetVelocity.y = 0.0f;
            }
            else
            {
              this.targetVelocity.y = 0.0f;
              if ((double) Mathf.Abs(f1) > 1.0 - (double) this._wanderAmount)
                this.targetVelocity.x = this._wanderMovementSpeed * Mathf.Sign(f1);
              else
                this.targetVelocity.x = 0.0f;
            }
          }
          else
          {
            if ((double) Mathf.Abs(f2) > 1.0 - (double) this._wanderAmount)
              this.targetVelocity.y = this._wanderMovementSpeed * Mathf.Sign(f2);
            else
              this.targetVelocity.y = 0.0f;
            if ((double) Mathf.Abs(f1) > 1.0 - (double) this._wanderAmount)
              this.targetVelocity.x = this._wanderMovementSpeed * Mathf.Sign(f1);
            else
              this.targetVelocity.x = 0.0f;
          }
        }
        if (!this._targetInRange || (double) Time.time <= (double) this._startTime + 1.0)
          return;
        DOVirtual.Float(0.0f, 1f, 1f, (TweenCallback<float>) (value => this._moveSpeedMultiplier = value)).SetEase<Tweener>(Ease.InCubic);
        AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.aggroSound, this.transform.position);
        this.SetAIState(AIState.Chase);
      }
    }
  }

  public void Interact(int interactType)
  {
    switch (interactType)
    {
      case 0:
        if (this.PlayerHasPetTag())
        {
          this.NamePet();
          break;
        }
        if (this.PlayerHasLeash())
        {
          Wish.Utilities.UnlockAcheivement(99);
          if (this.followPlayer)
          {
            if (Wish.Pet.PetInCorrectScene)
            {
              SingletonBehaviour<PetManager>.Instance.SpawnPet("none", Player.Instance, this.petItem);
              this.petItem.petData.x = this.transform.position.x;
              this.petItem.petData.y = this.transform.position.y;
              Vector2 position = (Vector2) this.transform.position;
              bool flip = this.GetComponentInChildren<MeshGenerator>().flip;
              Wish.Pet pet = ((PetSpawnItem) this.petItemData.useItem).SpawnPet(this.petItem.petData, false);
              pet.transform.position = (Vector3) position;
              pet.Scene = ScenePortalManager.ActiveSceneName;
              pet.petItem.petData.scene = ScenePortalManager.ActiveSceneIndex;
              pet.GetComponentInChildren<MeshGenerator>().flip = flip;
              pet.GetComponentInChildren<MeshGenerator>().GenerateMesh();
            }
          }
          else
          {
            if (this.petItem == null)
              break;
            this.petItem.petData.x = this.transform.position.x;
            this.petItem.petData.y = this.transform.position.y;
            Vector2 position = (Vector2) this.transform.position;
            bool flip = this.GetComponentInChildren<MeshGenerator>().flip;
            SingletonBehaviour<PetManager>.Instance.SpawnPet(Player.Instance, this.petItem, (Action<Wish.Pet>) (newPet =>
            {
              SingletonBehaviour<NPCManager>.Instance.DeletePet(this);
              newPet.transform.position = (Vector3) position;
              newPet.Scene = ScenePortalManager.ActiveSceneName;
              newPet.petItem.petData.scene = ScenePortalManager.ActiveSceneIndex;
              newPet.GetComponentInChildren<MeshGenerator>().flip = flip;
              newPet.GetComponentInChildren<MeshGenerator>().GenerateMesh();
            }));
          }
          AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.petLeashSound);
          break;
        }
        if (Player.Instance.Petting || this.animation == 2)
          break;
        this.PlayerPet();
        break;
      case 1:
        this.PickupPet();
        break;
    }
  }

  private void NamePet()
  {
    UIHandler.Instance.OpenUI(this.animalNamingCanvas.nameCanvas, this.animalNamingCanvas.nameCanvas.transform.parent);
    this.animalNamingCanvas.inputName.text = this.petItem.petData.name.IsNullOrWhitespace() ? this.GetName() : this.petItem.petData.name;
    this.animalNamingCanvas.nameCanvas.SetActive(true);
    this.animalNamingCanvas.inputName.ActivateInputField();
    this.animalNamingCanvas.nameCanvas.transform.GetChild(0).DOUIOpen();
    QuantumConsole.Instance.Deactivate();
    PlayerInput.RemoveDisableButton("pet", Button.Use2);
    PlayerInput.DisableInput("petCanvas");
  }

  public void SetName() => PlayerInput.EnableInput("petCanvas");

  public void RenameAnimal()
  {
    this.petItem.petData.name = this.animalNamingCanvas.inputName.text;
    Player.Instance.Inventory.RemoveItemAt(PlayerInventory.CurrentSlot);
    this.CloseNameCanvas();
    UnityAction<PetPositionData, AnimalEventType> onPetEvent = Wish.Pet.onPetEvent;
    if (onPetEvent == null)
      return;
    onPetEvent(this.petItem.petData, AnimalEventType.Rename);
  }

  public void CloseNameCanvas()
  {
    this.animalNamingCanvas.nameCanvas.SetActive(false);
    UIHandler.Instance.CloseExternalUI(this.animalNamingCanvas.nameCanvas);
    PlayerInput.RemoveDisableButton("pet", Button.Use2);
    PlayerInput.EnableInput("petCanvas");
  }

  private bool PlayerHasPetTag() => Player.Instance.CurrentItem.ID() == 13202;

  private void PlayerPet()
  {
    Player.Instance.Pet();
    this.SetAnimationState(2, 2f);
    this.Emote(true);
    if ((UnityEngine.Object) this.petSound != (UnityEngine.Object) null)
      AudioManager.Instance.PlayOneShot(this.petSound, this.transform.position, this.petSoundVol);
    this.canPet = false;
    this.pettingTween = DOVirtual.DelayedCall(120f, (TweenCallback) (() => this.canPet = true), false);
    float x = Player.Instance.GraphicsPosition.x - this.graphics.position.x;
    float y = Player.Instance.GraphicsPosition.y - this.graphics.position.y;
    if (this.diagonal)
      this.UpdateFacingDirection(new Vector2(x, y));
    else
      this.FacingDirection = (double) x > 0.0 ? Direction.East : Direction.West;
  }

  private static bool PetInCorrectScene
  {
    get
    {
      SceneSettings currentSceneSettings1 = SceneSettingsManager.Instance.GetCurrentSceneSettings;
      if ((currentSceneSettings1 != null ? (currentSceneSettings1.mapType == MapType.Farm ? 1 : 0) : 0) != 0)
        return true;
      SceneSettings currentSceneSettings2 = SceneSettingsManager.Instance.GetCurrentSceneSettings;
      return currentSceneSettings2 != null && currentSceneSettings2.mapType == MapType.House;
    }
  }

  public bool IsPetInCorrectScene => this.SameScene;

  public void PickupPet()
  {
    if (this.petItem == null || (bool) (UnityEngine.Object) this.owner && (UnityEngine.Object) this.owner != (UnityEngine.Object) Player.Instance)
      return;
    Player.Instance.Inventory.AddItem((Item) this.petItem, 1, 0, true);
    SingletonBehaviour<NPCManager>.Instance.DeletePet(this);
    if (!((UnityEngine.Object) Player.Instance.PlayerPet == (UnityEngine.Object) this))
      return;
    SingletonBehaviour<PetManager>.Instance.SpawnPet("none", Player.Instance, new PetItem(-1));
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
      return new InteractionInfo()
      {
        transform = this.offsetPosition,
        interactionPoint = this.graphics.position + new Vector3(9f / 16f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.PetInteractionText(),
          ScriptLocalization.Pickup
        },
        canInteract = this.CanInteract
      };
    }
  }

  private bool CanInteract
  {
    get
    {
      return this.Active && this.petItem != null && Wish.Pet.PetInCorrectScene && this.Graphics.gameObject.activeInHierarchy;
    }
  }

  private string PetInteractionText()
  {
    if (this.PlayerHasPetTag())
      return $"{ScriptLocalization.Rename} {this.GetName()}";
    return this.PlayerHasLeash() ? (this.followPlayer && (UnityEngine.Object) this.owner == (UnityEngine.Object) Player.Instance ? $"{ScriptLocalization.Unleash} {this.GetName()}" : ScriptLocalization.Leash + this.GetName()) : (this.AnimalReadyToFeed(out FoodItem _) ? $"{ScriptLocalization.Feed} {this.GetName()}" : $"{ScriptLocalization.Pet} {this.GetName()}");
  }

  private bool PlayerHasLeash()
  {
    return Player.Instance.CurrentItem.ID() == 13200 && this.petItem?.petData != null && ((UnityEngine.Object) Player.Instance.PlayerPet == (UnityEngine.Object) null || (UnityEngine.Object) Player.Instance.PlayerPet == (UnityEngine.Object) this);
  }

  private string GetName()
  {
    return this.petItem != null && this.petItem.petData != null && !this.petItem.petData.name.IsNullOrWhitespace() ? this.petItem.petData.name : this.petItemData.UnformattedDisplayName;
  }

  private bool AnimalReadyToFeed(out FoodItem foodItem)
  {
    if (Player.Instance.CurrentItem is FoodItem currentItem && this.petItem != null && this.petItem.petData != null && this.petItem.petData.hunger < (byte) 5)
    {
      foodItem = currentItem;
      return true;
    }
    foodItem = (FoodItem) null;
    return false;
  }

  protected virtual void OnMouseOver()
  {
    if (this.CanInteract && (double) Mathf.Abs(Player.Instance.transform.position.x - this.transform.position.x) < 4.0 && (double) Mathf.Abs(Player.Instance.transform.position.y - this.transform.position.y) < 4.0 && !UIHandler.InventoryOpen)
    {
      PlayerInput.AddDisableButton("pet", Button.Use2);
      MouseVisualManager.Instance.SetUse();
      if (!Input.GetMouseButtonDown(1))
        return;
      this.PickupPet();
    }
    else
    {
      MouseVisualManager.Instance.SetDefault();
      DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => PlayerInput.RemoveDisableButton("pet", Button.Use2)));
    }
  }

  protected virtual void OnMouseExit()
  {
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => PlayerInput.RemoveDisableButton("pet", Button.Use2)));
    MouseVisualManager.Instance.SetDefault();
  }

  protected void OnDisable()
  {
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => PlayerInput.RemoveDisableButton("pet", Button.Use2)));
    MouseVisualManager.Instance.SetDefault();
  }
}
