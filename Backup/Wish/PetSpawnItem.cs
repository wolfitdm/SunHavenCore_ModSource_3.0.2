// Decompiled with JetBrains decompiler
// Type: Wish.PetSpawnItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(10000)]
public class PetSpawnItem : UseItem
{
  [SerializeField]
  public Decoration _decoration;
  [SerializeField]
  public Sprite _previewSprite;
  [SerializeField]
  public float range = 4f;
  private SpriteRenderer _decorationPreview;
  private Vector2Int roundedMousePos;
  private bool canBePlaced;
  private float placeTimer;
  [SerializeField]
  public Pet petToSpawn;
  [SerializeField]
  private PetData itemData;
  public static UnityAction<PetPositionData> onCreatePet;

  public Decoration Decoration => this._decoration;

  protected virtual void Start() => this.MakeDecorationPreview();

  protected virtual void LateUpdate()
  {
    if (!this.player.IsOwner || !(bool) (Object) SingletonBehaviour<GameManager>.Instance)
      return;
    if (!(bool) (Object) this._decorationPreview)
      this.MakeDecorationPreview();
    Vector2 vector2 = Utilities.MousePositionFloat() * 6f;
    vector2.x = Mathf.Clamp(vector2.x, (float) (((double) this.player.ExactPosition.x - (double) this.range) * 6.0), (float) (((double) this.player.ExactPosition.x + (double) this.range) * 6.0));
    vector2.y = Mathf.Clamp(vector2.y, (float) (((double) this.player.ExactPosition.y - (double) this.range) * 6.0), (float) (((double) this.player.ExactPosition.y + (double) this.range) * 6.0));
    this.roundedMousePos = new Vector2Int((int) vector2.x, (int) vector2.y);
    this._decorationPreview.transform.position = new Vector3((float) this.roundedMousePos.x / 6f, (float) ((double) this.roundedMousePos.y / 6.0 * 1.4142135381698608 - 6.0), -6f);
    Vector3Int position = new Vector3Int(this.roundedMousePos.x - 5, this.roundedMousePos.y, 0);
    this.canBePlaced = false;
    double num = (double) SingletonBehaviour<GameManager>.Instance.InvalidDecorationPlacement(ref position, this._decoration, (byte) 0, false, false, ref this.canBePlaced);
    if (this.InvalidPlaceable())
      this.canBePlaced = false;
    this._decorationPreview.color = !this.canBePlaced ? new Color(1f, 0.33f, 0.33f, 0.6f) : new Color(1f, 1f, 1f, 0.6f);
    this.placeTimer -= Time.deltaTime;
  }

  private bool InvalidPlaceable()
  {
    SceneSettings currentSceneSettings1 = SceneSettingsManager.Instance.GetCurrentSceneSettings;
    if ((currentSceneSettings1 != null ? (currentSceneSettings1.mapType == MapType.Farm ? 1 : 0) : 0) == 0)
    {
      SceneSettings currentSceneSettings2 = SceneSettingsManager.Instance.GetCurrentSceneSettings;
      if ((currentSceneSettings2 != null ? (currentSceneSettings2.mapType == MapType.House ? 1 : 0) : 0) == 0)
        return true;
    }
    return false;
  }

  protected virtual void OnDisable()
  {
    if ((bool) (Object) this._decorationPreview)
      DestroyUtilities.DestroyDebug((Object) this._decorationPreview);
    if (!this.player.IsOwner)
      return;
    Player.Instance.RemovePauseObject("placeable");
  }

  public override void Use1()
  {
    if ((double) this.placeTimer > 0.0 || this.InvalidPlaceable() || !this.canBePlaced)
      return;
    this.PlaceDecoration();
  }

  private void PlaceDecoration()
  {
    this.CreateNewPet((PetItem) Player.Instance.CurrentItem);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PetLeash"))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.PetLeash_Name, ScriptLocalization.Tooltips_PetLeash_Text, new List<(Transform, Vector3, Direction)>(), 11, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PetLeash", true)));
  }

  private void MakeDecorationPreview()
  {
    if ((bool) (Object) this._decorationPreview)
      DestroyUtilities.DestroyDebug((Object) this._decorationPreview);
    this._decorationPreview = new GameObject("Decoration Preview").AddComponent<SpriteRenderer>();
    this._decorationPreview.sprite = this._previewSprite;
    this._decorationPreview.flipX = true;
    this._decorationPreview.transform.localScale = new Vector3(1f, 1f, 1f);
    this._decorationPreview.transform.eulerAngles = new Vector3(-45f, 0.0f, 0.0f);
    this._decorationPreview.transform.SetParent(this.transform);
  }

  public override void UseDown1()
  {
    SceneSettings currentSceneSettings1 = SceneSettingsManager.Instance.GetCurrentSceneSettings;
    if ((currentSceneSettings1 != null ? (currentSceneSettings1.mapType == MapType.Farm ? 1 : 0) : 0) != 0)
      return;
    SceneSettings currentSceneSettings2 = SceneSettingsManager.Instance.GetCurrentSceneSettings;
    int num = currentSceneSettings2 != null ? (currentSceneSettings2.mapType == MapType.House ? 1 : 0) : 0;
  }

  public void CreateNewPet(PetItem animalItem, bool fromLocal = true)
  {
    Vector2 vector2 = (Vector2) new Vector3((float) this.roundedMousePos.x / 6f, (float) ((double) this.roundedMousePos.y / 6.0 * 1.4142135381698608));
    if (animalItem.petData == null)
    {
      PetPositionData petPositionData = new PetPositionData()
      {
        x = vector2.x,
        y = vector2.y,
        id = (ushort) this.itemData.id,
        scene = ScenePortalManager.ActiveSceneIndex,
        uniqueID = Random.Range(0, int.MaxValue)
      };
      Debug.Log((object) ("New pet with unique id " + petPositionData.uniqueID.ToString()));
      animalItem.petData = petPositionData;
      animalItem.petData.scene = ScenePortalManager.ActiveSceneIndex;
    }
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.pets.Contains(animalItem.petData))
    {
      PetPositionData petPositionData = new PetPositionData()
      {
        x = animalItem.petData.x,
        y = animalItem.petData.y,
        id = animalItem.petData.id,
        scene = animalItem.petData.scene,
        uniqueID = Random.Range(0, int.MaxValue),
        hunger = animalItem.petData.hunger,
        relationship = animalItem.petData.relationship,
        name = animalItem.petData.name
      };
      animalItem.petData = petPositionData;
      animalItem.petData.scene = ScenePortalManager.ActiveSceneIndex;
    }
    if (fromLocal)
      animalItem.petData.scene = ScenePortalManager.ActiveSceneIndex;
    animalItem.petData.x = vector2.x;
    animalItem.petData.y = vector2.y;
    this.SpawnPet(animalItem.petData, fromLocal: fromLocal);
    Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.pets.Add(animalItem.petData);
  }

  public Pet SpawnPet(PetPositionData petPositionData, bool animation = true, bool fromLocal = true)
  {
    if (petPositionData == null)
      return (Pet) null;
    Vector3 position = new Vector3(petPositionData.x, petPositionData.y);
    Pet pet = Object.Instantiate<Pet>(this.petToSpawn, position + new Vector3(0.0f, SingletonBehaviour<GameManager>.Instance.Depth((Vector2) position), 0.0f), Quaternion.identity);
    SingletonBehaviour<NPCManager>.Instance.RegisterPet(petPositionData, pet);
    if (animation)
    {
      pet.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
      pet.transform.DOScale(Vector3.one, 0.4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
      ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.spawnParticles, position);
    }
    PetItem petItem = (PetItem) this.itemData.GenerateItem();
    petItem.petData = petPositionData;
    pet.SetPetItem(petItem);
    pet.followPlayer = false;
    if (fromLocal)
    {
      UnityAction<PetPositionData> onCreatePet = PetSpawnItem.onCreatePet;
      if (onCreatePet != null)
        onCreatePet(petItem.petData);
    }
    return pet;
  }
}
