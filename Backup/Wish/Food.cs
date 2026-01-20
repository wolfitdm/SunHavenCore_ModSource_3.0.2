// Decompiled with JetBrains decompiler
// Type: Wish.Food
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Food : UseItem
{
  private FoodData _foodItem;
  private bool _eating;
  private bool canEat = true;
  [SerializeField]
  private Transform _itemGraphics;
  [SerializeField]
  private SpriteRenderer _itemSpriteRenderer;
  private FloatRef moveSpeedFloatRef = new FloatRef()
  {
    value = 0.0f
  };
  private FloatRef jumpFloatRef = new FloatRef()
  {
    value = 0.3f
  };
  private static StatBuff wellFedBuff;
  private static HourlyBuff expBuff;
  private const float speedMulti = 0.52f;

  public override bool HasConsumeInActionBar => true;

  public bool Eating => this._eating;

  public override void SetItemData(ItemData itemData)
  {
    base.SetItemData(itemData);
    this._foodItem = (FoodData) itemData;
    this._itemSpriteRenderer.sprite = this._foodItem.icon;
  }

  public override void UseDown1()
  {
    if (this.player.CurrentItem is FoodItem currentItem1 && currentItem1.Leftovers)
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("You can't eat leftovers!");
    }
    else
    {
      if (this.player.CurrentItem is FoodItem currentItem && (currentItem.id == 3762 || currentItem.id == 3765 || currentItem.id == 3764 || currentItem.id == 3763))
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GloriteEaten", true);
      if (this._eating || !this.canEat)
        return;
      this.StartCoroutine(this.EatFoodRoutine());
      UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
      if (useEvent == null)
        return;
      useEvent(this.GetOffset(), (byte[]) null);
    }
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    this.StartCoroutine(this.EatFoodRoutine(false));
  }

  protected virtual void Start()
  {
    if (!(bool) (Object) this.player)
      return;
    switch (this.player.facingDirection)
    {
      case Direction.North:
        this.transform.localPosition = new Vector3(0.0f, 0.0f, 0.01f);
        break;
      case Direction.South:
        this.transform.localPosition = new Vector3(0.0f, 0.0f, -0.01f);
        break;
      case Direction.East:
        this.transform.localPosition = new Vector3(0.5f, 0.0f, 0.0f);
        break;
      case Direction.West:
        this.transform.localPosition = new Vector3(-0.5f, 0.0f, 0.0f);
        break;
    }
    this._itemGraphics.transform.DOScale(Vector3.one, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From<Vector3, Vector3, VectorOptions>(new Vector3(0.1f, 0.1f, 0.1f));
  }

  protected virtual void Update()
  {
    if (!(bool) (Object) this.player)
      return;
    if (this._eating)
    {
      this.transform.localPosition = new Vector3(0.0f, -0.1f, -0.01f);
    }
    else
    {
      switch (this.player.facingDirection)
      {
        case Direction.North:
          this.transform.localPosition = new Vector3(0.0f, 0.0f, 0.01f);
          break;
        case Direction.South:
          this.transform.localPosition = new Vector3(0.0f, 0.0f, -0.01f);
          break;
        case Direction.East:
          this.transform.localPosition = new Vector3(0.5416667f, 0.0f, 0.0f);
          break;
        case Direction.West:
          this.transform.localPosition = new Vector3(-0.5416667f, 0.0f, 0.0f);
          break;
      }
    }
  }

  protected void OnDisable()
  {
    this.player.moveSpeedMultipliers.Remove(this.moveSpeedFloatRef);
    this.player.jumpMultipliers.Remove(this.jumpFloatRef);
    this.player.CancelEmote();
    PlayerInput.AllowChangeActionBarItem = true;
  }

  private IEnumerator EatFoodRoutine(bool fromLocal = true)
  {
    Food food = this;
    if (fromLocal)
    {
      PlayerInput.AllowChangeActionBarItem = false;
      food.player.moveSpeedMultipliers.Add(food.moveSpeedFloatRef);
      food.player.jumpMultipliers.Add(food.jumpFloatRef);
      // ISSUE: reference to a compiler-generated method
      DOVirtual.Float(1f, 0.0f, 0.45f, new TweenCallback<float>(food.\u003CEatFoodRoutine\u003Eb__20_0));
      // ISSUE: reference to a compiler-generated method
      DOVirtual.Float(1f, 0.0f, 0.7f, new TweenCallback<float>(food.\u003CEatFoodRoutine\u003Eb__20_1));
    }
    food.Player.Emote((byte) 2);
    food._eating = true;
    food.canEat = false;
    float z = food._itemGraphics.transform.localPosition.z;
    food._itemGraphics.transform.localPosition = new Vector3(food._itemGraphics.transform.localPosition.x, food._itemGraphics.transform.localPosition.y, -0.35f);
    food._itemGraphics.DOLocalMoveY(0.75f, 0.415999979f).From<TweenerCore<Vector3, Vector3, VectorOptions>>();
    food._itemGraphics.DOLocalMoveZ(-2.2f, 0.1664f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutQuad);
    yield return (object) new WaitForSeconds(0.1664f);
    // ISSUE: reference to a compiler-generated method
    food._itemGraphics.DOLocalMoveZ(z - 0.6f, 0.18719998f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(food.\u003CEatFoodRoutine\u003Eb__20_2));
    food._itemGraphics.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.18719998f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InQuad);
    yield return (object) new WaitForSeconds(0.18719998f);
    food._itemGraphics.gameObject.SetActive(false);
    if (fromLocal)
    {
      float multiplier = 1f;
      float num1 = 0.0f;
      if (food._foodItem.isFruit)
        num1 = food.player.GetStat(StatType.FruitManaRestore);
      if (food._foodItem.isMeal && GameSave.Farming.GetNode("Farming7b"))
        num1 += (float) (GameSave.Farming.GetNodeAmount("Farming7b") * 5);
      food.player.Heal(multiplier * (float) food._foodItem.health);
      food.player.AddMana(multiplier * (float) food._foodItem.mana + num1);
      food.HandleEXP(multiplier);
      food.HandleStats();
      if (food._foodItem.isPotion && food._foodItem.statBuff.stats != null && food._foodItem.statBuff.stats.Count > 0)
      {
        Player player = food.player;
        int buffType = (int) food._foodItem.statBuff.buffType;
        StatBuff statBuff = new StatBuff();
        statBuff.buffType = food._foodItem.statBuff.buffType;
        statBuff.buffDescription = food._foodItem.statBuff.description;
        statBuff.buffName = food._foodItem.statBuff.buffName;
        statBuff.duration = food._foodItem.statBuff.duration;
        statBuff.entity = (Entity) food.player;
        statBuff.stats = food._foodItem.statBuff.stats;
        player.ReceiveBuff((BuffType) buffType, (Buff) statBuff);
      }
      if (food._foodItem is FishData foodItem && GameSave.Fishing.GetNode("Fishing8a"))
      {
        Food.wellFedBuff.entity = (Entity) food.player;
        food.player.FinishBuff(BuffType.WellFed);
        float num2 = (float) (0.5 + 0.5 * (double) GameSave.Fishing.GetNodeAmount("FishinFishing8ag7a"));
        switch (foodItem.rarity)
        {
          case ItemRarity.Common:
          case ItemRarity.Uncommon:
            Food.wellFedBuff.stats = new List<Stat>()
            {
              new Stat(StatType.ManaRegen, 0.075f * num2),
              new Stat(StatType.Movespeed, 0.02f * num2)
            };
            break;
          case ItemRarity.Rare:
          case ItemRarity.Epic:
            Food.wellFedBuff.stats = new List<Stat>()
            {
              new Stat(StatType.ManaRegen, 0.125f * num2),
              new Stat(StatType.Movespeed, 0.0275f * num2)
            };
            break;
          case ItemRarity.Legendary:
            Food.wellFedBuff.stats = new List<Stat>()
            {
              new Stat(StatType.ManaRegen, 0.175f * num2),
              new Stat(StatType.Movespeed, 0.035f * num2)
            };
            break;
        }
        food.player.ReceiveBuff(BuffType.WellFed, (Buff) Food.wellFedBuff);
      }
      Dictionary<int, int> foodStats = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats;
      if (!foodStats.ContainsKey(food._foodItem.id))
        foodStats[food._foodItem.id] = 1;
      else
        foodStats[food._foodItem.id] = foodStats[food._foodItem.id] + 1;
      if (GameSave.Exploration.GetNode("Exploration6c") && food._foodItem.isFruit && SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Exploration6c") < 40 * GameSave.Exploration.GetNodeAmount("Exploration6c"))
      {
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, 0.25f);
        SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Exploration6c", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Exploration6c") + 1);
      }
      food._foodItem.GetStatAdditionByNumEaten();
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (Food)))
        SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Food_Title, ScriptLocalization.Tooltips_Food_Text, new List<(Transform, Vector3, Direction)>(), 4, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (Food), true)));
      if (GameSave.Farming.GetNode("Farming3b") && food._foodItem.isMeal && SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Farming3b") < GameSave.Farming.GetNodeAmount("Farming3b") * 20)
      {
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, 0.5f);
        SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Farming3b", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Farming3b") + 1);
      }
      PlayerInput.AllowChangeActionBarItem = true;
      food.player.Inventory.RemoveItemAt(food.player.ItemIndex, 1);
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.eatSound, food._itemGraphics.transform.position, 1.3f, 1.2f, 1.3f);
      food.OnConsumeFood();
    }
    yield return (object) new WaitForSeconds(0.207999989f);
    food._eating = false;
    food.player.moveSpeedMultipliers.Remove(food.moveSpeedFloatRef);
    food.player.jumpMultipliers.Remove(food.jumpFloatRef);
    food._itemGraphics.gameObject.SetActive(true);
    if (!food._foodItem.hasReaction)
      food.player.CancelEmote();
    food._itemGraphics.transform.DOScale(Vector3.one, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
    food._itemGraphics.transform.localPosition = new Vector3(food._itemGraphics.transform.localPosition.x, food._itemGraphics.transform.localPosition.y, z);
    yield return (object) new WaitForSeconds(0.13f);
    food.canEat = true;
  }

  protected virtual void OnConsumeFood()
  {
    if (!this._foodItem.hasReaction)
      return;
    this.Player.Emote(this._foodItem.emote);
  }

  private void HandleEXP(float multiplier)
  {
    if (this._foodItem.exps == null || this._foodItem.exps.Count <= 0)
      return;
    for (int index = 0; index < this._foodItem.exps.Count; ++index)
    {
      ProfessionEXP profExp = this._foodItem.exps[index];
      this.AddProfessionEXP(multiplier, profExp.profession, profExp.amount);
      if (index == 0 && GameSave.Farming.GetNode("Farming8c"))
      {
        Food.expBuff.entity = (Entity) this.player;
        this.player.FinishBuff(BuffType.Aftertaste);
        float expAmount = (float) GameSave.Farming.GetNodeAmount("Farming8c") * 5f;
        Food.expBuff.onHourChange = (UnityAction<int, int>) ((hour, minute) =>
        {
          if (minute != 0)
            return;
          this.player.AddEXP(profExp.profession, expAmount);
        });
        Food.expBuff.buffDescription = $"Receive <color=#B7FFA3>{expAmount.ToString()} {profExp.profession.ToString()} experience</color> every hour.";
        this.player.ReceiveBuff(BuffType.Aftertaste, (Buff) Food.expBuff);
      }
    }
  }

  private void HandleStats()
  {
    if (this._foodItem.maxStats == null || this._foodItem.maxStats.Count <= 0)
      return;
    foreach (Stat maxStat in this._foodItem.maxStats)
      GameSave.CurrentCharacter.AddStatBonus(maxStat.statType, maxStat.value);
  }

  private void AddProfessionEXP(float multiplier, ProfessionType type, float exp)
  {
    if ((double) exp <= 0.0)
      return;
    int nodeAmount = GameSave.Farming.GetNodeAmount("Farming4c");
    float num = (float) (1.0 + (nodeAmount == 0 ? 0.0 : 0.10000000149011612 + (double) nodeAmount * 0.10000000149011612));
    this.player.AddEXP(type, multiplier * exp * num);
  }

  static Food()
  {
    StatBuff statBuff = new StatBuff();
    statBuff.stats = new List<Stat>()
    {
      new Stat(StatType.ManaRegen, 0.3f),
      new Stat(StatType.Movespeed, 0.05f)
    };
    statBuff.entity = (Entity) Player.Instance;
    statBuff.duration = 600f;
    statBuff.buffType = BuffType.WellFed;
    statBuff.buffName = "Well Fed";
    statBuff.buffDescription = "Increases mana regen and movement speed";
    Food.wellFedBuff = statBuff;
    HourlyBuff hourlyBuff = new HourlyBuff();
    hourlyBuff.entity = (Entity) Player.Instance;
    hourlyBuff.duration = 6000000f;
    hourlyBuff.buffType = BuffType.Aftertaste;
    hourlyBuff.buffName = "Aftertaste";
    hourlyBuff.buffDescription = "Gives exp over time";
    Food.expBuff = hourlyBuff;
  }
}
