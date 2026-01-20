// Decompiled with JetBrains decompiler
// Type: Wish.GameStats
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class GameStats : SerializedMonoBehaviour
{
  public Image[] buttons;
  public Sprite enabledSprite;
  public Sprite disabledSprite;
  [Header("Player Stats")]
  public PlayerStats playerStatPrefab;
  public Transform playerStatPanel;
  private StatType[] playerDisplayStats;
  [Header("Food Stats")]
  public FoodStats foodStatPrefab;
  public Transform foodStatPanel;
  public Transform foodStatsContent;
  [Header("Key Items")]
  public KeyItems keyItemsPrefab;
  public Transform keyItemsPanel;
  private Dictionary<string, (int, bool)> keyItemProgress;
  [SerializeField]
  private List<PlayerStats> stats;

  private void OnEnable()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    this.InitializePlayerStats();
    this.InitializeKeyItems();
    this.InitializeFoodStats();
  }

  public void SwapButtonAction(int index)
  {
    for (int index1 = 0; index1 < this.buttons.Length; ++index1)
      this.buttons[index1].sprite = index1 == index ? this.enabledSprite : this.disabledSprite;
  }

  public void InitializePlayerStats()
  {
    this.stats[0].statValueTMP.text = Mathf.RoundToInt(Player.Instance.GetStat(StatType.Health)).FormatWithCommas();
    this.stats[1].statValueTMP.text = Mathf.RoundToInt(Player.Instance.GetStat(StatType.Mana)).FormatWithCommas();
    this.stats[2].statValueTMP.text = Player.Instance.GetStat(StatType.HealthRegen).FormatToTwoDecimal().ToString();
    this.stats[3].statValueTMP.text = Player.Instance.GetStat(StatType.ManaRegen).FormatToTwoDecimal().ToString();
    this.stats[4].statValueTMP.text = Player.Instance.GetStat(StatType.Movespeed).FormatToPercentage();
    this.stats[5].statValueTMP.text = Player.Instance.GetStat(StatType.Jump).FormatToPercentage();
    this.stats[6].statValueTMP.text = (GameSave.Exploration.level + GameSave.Farming.level + GameSave.Mining.level + GameSave.Combat.level + GameSave.Fishing.level).ToString();
    this.stats[7].statValueTMP.text = GameSave.Exploration.level.ToString();
    this.stats[8].statValueTMP.text = GameSave.Farming.level.ToString();
    this.stats[9].statValueTMP.text = GameSave.Mining.level.ToString();
    this.stats[10].statValueTMP.text = GameSave.Combat.level.ToString();
    this.stats[11].statValueTMP.text = GameSave.Fishing.level.ToString();
    this.stats[12].statValueTMP.text = Mathf.RoundToInt(Player.Instance.GetStat(StatType.AttackDamage)).FormatWithCommas();
    this.stats[13].statValueTMP.text = Mathf.RoundToInt(Player.Instance.GetStat(StatType.SpellDamage)).FormatWithCommas();
    this.stats[14].statValueTMP.text = Mathf.RoundToInt(Player.Instance.GetStat(StatType.Defense)).FormatWithCommas();
    this.stats[15].statValueTMP.text = Player.Instance.GetStat(StatType.Crit).FormatToPercentage();
    this.stats[16 /*0x10*/].statValueTMP.text = Player.Instance.GetStat(StatType.Accuracy).FormatToPercentage();
    this.stats[17].statValueTMP.text = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("QuestsComplete").FormatWithCommas();
    this.stats[18].statValueTMP.text = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TimesJumped").FormatWithCommas();
    this.stats[19].statValueTMP.text = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("GoldCollected").FormatWithCommas();
    this.stats[20].statValueTMP.text = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("OrbsCollected").FormatWithCommas();
    this.stats[21].statValueTMP.text = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("TicketsCollected").FormatWithCommas();
  }

  public void InitializeFoodStats()
  {
    this.foodStatsContent.DestroyChildren();
    foreach (KeyValuePair<int, int> foodStat1 in GameSave.CurrentCharacter.foodStats)
    {
      KeyValuePair<int, int> foodStat = foodStat1;
      FoodStats foodPrefab = UnityEngine.Object.Instantiate<FoodStats>(this.foodStatPrefab, this.foodStatsContent);
      Database.GetData<FoodData>(foodStat.Key, (Action<FoodData>) (foodData =>
      {
        if (foodData.foodStat.increase == StatIncrease.None)
        {
          DestroyUtilities.DestroyDebug((UnityEngine.Object) foodPrefab.gameObject);
        }
        else
        {
          foodPrefab.foodImage.sprite = foodData.icon;
          foodPrefab.foodAmountTMP.text = foodStat.Value.ToString();
          foodPrefab.foodPopup.text = foodData.UnformattedDisplayName;
          float statByNumberEaten = foodData.GetStatByNumberEaten();
          StatType stat = foodData.foodStat.stat;
          foodPrefab.foodPopup.description = Utilities.ReplaceTextUsingDictionary(ScriptLocalization.FoodStats, new Dictionary<string, string>()
          {
            {
              "1111",
              foodStat.Value.ToString()
            },
            {
              "2222",
              foodData.UnformattedDisplayName
            },
            {
              "3333",
              statByNumberEaten.ToString()
            },
            {
              "4444",
              Utilities.TranslateStat(stat)
            }
          });
        }
      }));
    }
  }

  public void InitializeKeyItems()
  {
    this.keyItemsPanel.DestroyChildren();
    this.keyItemProgress = new Dictionary<string, (int, bool)>()
    {
      {
        "SealOfSunHaven",
        (21022, false)
      },
      {
        "ManaInfusion",
        (11033, false)
      },
      {
        "FishingPermit1",
        (11201, true)
      },
      {
        "FishingPermit2",
        (11202, true)
      },
      {
        "FishingPermit3",
        (11203, true)
      },
      {
        "Married",
        (6106, false)
      },
      {
        "MiningLevel1",
        (1251, false)
      },
      {
        "DynusAltarMining",
        (1256, false)
      },
      {
        "ClaudesConcerto",
        (25015, false)
      },
      {
        "LetterFromLucia",
        (25014, false)
      }
    };
    foreach (KeyValuePair<string, (int, bool)> keyValuePair in this.keyItemProgress)
    {
      if ((keyValuePair.Value.Item2 ? (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(keyValuePair.Key) ? 1 : 0) : (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(keyValuePair.Key) ? 1 : 0)) != 0)
      {
        KeyItems itemPrefab = UnityEngine.Object.Instantiate<KeyItems>(this.keyItemsPrefab, this.keyItemsPanel);
        Database.GetData<ItemData>(keyValuePair.Value.Item1, (Action<ItemData>) (data =>
        {
          itemPrefab.keyItemImage.sprite = data.icon;
          itemPrefab.keyItemPopup.text = data.UnformattedDisplayName;
          itemPrefab.keyItemPopup.description = data.description;
        }));
      }
    }
  }
}
