// Decompiled with JetBrains decompiler
// Type: Wish.AnimalSpawnItem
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
public class AnimalSpawnItem : UseItem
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
  public Animal animalToSpawnAi;
  [SerializeField]
  private AnimalData itemData;
  public static UnityAction<AnimalPositionData> onCreateAnimal;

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
    SingletonBehaviour<FarmAnimalHandler>.Instance.SetupAnimalCapacity();
    return !SingletonBehaviour<FarmAnimalHandler>.Instance.CanPlaceNewFarmAnimal(this.animalToSpawnAi.animalCapacity) || (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings == (Object) null || !SceneSettingsManager.Instance.GetCurrentSceneSettings.playerMap;
  }

  protected virtual void OnDisable()
  {
    if ((bool) (Object) this._decorationPreview)
      DestroyUtilities.DestroyDebug((Object) this._decorationPreview);
    if (!this.player.IsOwner)
      return;
    Player.Instance.RemovePauseObject("placeable");
  }

  public override void UseDown1()
  {
    if ((double) this.placeTimer > 0.0)
      return;
    SingletonBehaviour<FarmAnimalHandler>.Instance.SetupAnimalCapacity();
    if (!SingletonBehaviour<FarmAnimalHandler>.Instance.CanPlaceNewFarmAnimal(this.animalToSpawnAi.animalCapacity))
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("Your farm needs more room for that animal!");
    }
    else if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings == (Object) null || !SceneSettingsManager.Instance.GetCurrentSceneSettings.playerMap)
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("You can't place a barn animal here!");
    }
    else if (!this.canBePlaced)
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("You can't place a barn animal here!");
    }
    else
      this.PlaceDecoration();
  }

  private void PlaceDecoration()
  {
    AnimalItem currentItem = (AnimalItem) Player.Instance.CurrentItem;
    this.CreateNewAnimal(currentItem);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BarnAnimals"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_BarnAnimals_Title, ScriptLocalization.Tooltips_BarnAnimals_Text, new List<(Transform, Vector3, Direction)>(), 6, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BarnAnimals", true)));
    switch (currentItem.id)
    {
      case 13050:
        Utilities.UnlockAcheivement(2);
        break;
      case 13051:
        Utilities.UnlockAcheivement(1);
        break;
    }
  }

  private void MakeDecorationPreview()
  {
    if ((bool) (Object) this._decorationPreview)
      DestroyUtilities.DestroyDebug((Object) this._decorationPreview);
    this._decorationPreview = new GameObject("Decoration Preview").AddComponent<SpriteRenderer>();
    this._decorationPreview.sprite = this._previewSprite;
    this._decorationPreview.transform.localScale = new Vector3(1f, 1f, 1f);
    this._decorationPreview.transform.eulerAngles = new Vector3(-45f, 0.0f, 0.0f);
    this._decorationPreview.transform.SetParent(this.transform);
  }

  private void CreateNewAnimal(AnimalItem animalItem, bool fromLocal = true)
  {
    Vector2 vector2 = (Vector2) new Vector3((float) this.roundedMousePos.x / 6f, (float) ((double) this.roundedMousePos.y / 6.0 * 1.4142135381698608));
    if (animalItem.animalData == null)
    {
      AnimalPositionData animalPositionData = new AnimalPositionData()
      {
        x = vector2.x,
        y = vector2.y,
        id = (ushort) this.itemData.id,
        scene = ScenePortalManager.ActiveSceneIndex,
        uniqueID = Random.Range(0, int.MaxValue),
        hunger = 2,
        relationship = 2f
      };
      Debug.Log((object) ("New pet animal unique id " + animalPositionData.uniqueID.ToString()));
      animalItem.animalData = animalPositionData;
      animalItem.animalData.hunger = (byte) 2;
      animalItem.animalData.scene = ScenePortalManager.ActiveSceneIndex;
    }
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.animals.Contains(animalItem.animalData))
    {
      AnimalPositionData animalPositionData = new AnimalPositionData()
      {
        x = animalItem.animalData.x,
        y = animalItem.animalData.y,
        id = animalItem.animalData.id,
        scene = animalItem.animalData.scene,
        uniqueID = Random.Range(0, int.MaxValue),
        hunger = animalItem.animalData.hunger,
        relationship = animalItem.animalData.relationship,
        name = animalItem.animalData.name
      };
      animalItem.animalData = animalPositionData;
      animalItem.animalData.scene = ScenePortalManager.ActiveSceneIndex;
    }
    if (fromLocal)
      animalItem.animalData.scene = ScenePortalManager.ActiveSceneIndex;
    animalItem.animalData.x = vector2.x;
    animalItem.animalData.y = vector2.y;
    this.SpawnAnimal(animalItem.animalData);
    Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.animals.Add(animalItem.animalData);
    if (!fromLocal)
      return;
    UnityAction<AnimalPositionData> onCreateAnimal = AnimalSpawnItem.onCreateAnimal;
    if (onCreateAnimal == null)
      return;
    onCreateAnimal(animalItem.animalData);
  }

  public Animal SpawnAnimal(AnimalPositionData animalPositionData, bool animate = true)
  {
    if (animalPositionData == null)
      return (Animal) null;
    Vector3 position = new Vector3(animalPositionData.x, animalPositionData.y);
    Animal animal = Object.Instantiate<Animal>(this.animalToSpawnAi, position, Quaternion.identity);
    SingletonBehaviour<NPCManager>.Instance.RegisterAnimal(animalPositionData, animal);
    if (animate)
    {
      animal.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
      animal.transform.DOScale(Vector3.one, 0.4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
      ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.spawnParticles, position);
    }
    AnimalItem animalItem = (AnimalItem) this.itemData.GenerateItem();
    animalItem.animalData = animalPositionData;
    animal.SetAnimalItem(animalItem);
    SingletonBehaviour<FarmAnimalHandler>.Instance.SetupAnimalCapacity();
    return animal;
  }

  public void SpawnAnimalWithEvent(AnimalPositionData animalPositionData)
  {
    this.SpawnAnimal(animalPositionData);
    UnityAction<AnimalPositionData> onCreateAnimal = AnimalSpawnItem.onCreateAnimal;
    if (onCreateAnimal == null)
      return;
    onCreateAnimal(animalPositionData);
  }
}
