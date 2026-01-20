// Decompiled with JetBrains decompiler
// Type: Wish.SavePanel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SavePanel : MonoBehaviour
{
  public List<Image> playerImage;
  public TextMeshProUGUI playerNameText;
  public TextMeshProUGUI dayYearText;
  public TextMeshProUGUI miningLevelText;
  public TextMeshProUGUI farmingLevelText;
  public TextMeshProUGUI combatLevelText;
  public TextMeshProUGUI fishingLevelText;
  public TextMeshProUGUI explorationLevelText;
  public TextMeshProUGUI slotTMP;
  public TextMeshProUGUI timeTMP;
  public Image seasonImage;
  public Sprite springSprite;
  public Sprite summerSprite;
  public Sprite fallSprite;
  public Sprite winterSprite;
  public Image healthBar;
  public Image manaBar;
  public UnityEngine.UI.Button deleteButton;
  public UnityEngine.UI.Button selectButton;
  public UnityEngine.UI.Button restoreButton;
  public NavigationElement navElement;
  public NavigationElement exitNavElement;
  public TextMeshProUGUI coinText;
  public TextMeshProUGUI orbText;
  public TextMeshProUGUI ticketText;
  public TextMeshProUGUI questTMP;
  [Header("Backup Dropdown")]
  public TMP_Dropdown backupDropdown;
  public GameObject dropdownContainer;
  private Sprite hatHair;
  private List<GameSaveData> characterBackups = new List<GameSaveData>();
  private GameSaveData currentDisplayedBackup;
  private bool isBackupPanel;
  [Header("Character Sprites")]
  [SerializeField]
  private Sprite anneSprite;
  [SerializeField]
  private Sprite lynnSprite;
  [SerializeField]
  private Sprite luciaSprite;
  [SerializeField]
  private Sprite nathanielSprite;
  [SerializeField]
  private Sprite claudeSprite;
  [SerializeField]
  private Sprite dariusSprite;
  [SerializeField]
  private Sprite xylaSprite;
  [SerializeField]
  private Sprite junSprite;
  [SerializeField]
  private Sprite vaanSprite;
  [SerializeField]
  private Sprite catherineSprite;
  [SerializeField]
  private Sprite donovanSprite;
  [SerializeField]
  private Sprite kittySprite;
  [SerializeField]
  private Sprite liamSprite;
  [SerializeField]
  private Sprite wornhardtSprite;
  [SerializeField]
  private Sprite irisSprite;
  [SerializeField]
  private Sprite viviSprite;
  [SerializeField]
  private Sprite wesleySprite;
  [SerializeField]
  private Sprite kaiSprite;
  [SerializeField]
  private Sprite luciusSprite;
  [SerializeField]
  private Sprite shangSprite;
  [SerializeField]
  private Sprite miyeonSprite;
  [SerializeField]
  private Sprite lonelySprite;
  [SerializeField]
  private Image romanceImage;

  private void Awake()
  {
    if (!((UnityEngine.Object) this.backupDropdown != (UnityEngine.Object) null))
      return;
    this.backupDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnBackupDropdownChanged));
  }

  public void SetupAsBackupPanel(List<GameSaveData> backups, Action onLoadComplete = null)
  {
    this.isBackupPanel = true;
    this.characterBackups = backups.OrderByDescending<GameSaveData, int>((Func<GameSaveData, int>) (b => DayCycle.DayFromTime(b.worldData.time))).ThenByDescending<GameSaveData, long>((Func<GameSaveData, long>) (b => b.worldData.time.Ticks)).ToList<GameSaveData>();
    if ((UnityEngine.Object) this.dropdownContainer != (UnityEngine.Object) null)
      this.dropdownContainer.SetActive(true);
    this.SetupBackupDropdown();
    if (this.characterBackups.Count <= 0)
      return;
    this.DisplayBackup(this.characterBackups[0]);
    List<bool> loads = new List<bool>();
    this.SetPlayerImage(this.characterBackups[0].characterData, ref loads);
    if (onLoadComplete != null && this.gameObject.activeInHierarchy)
    {
      this.StartCoroutine(Utilities.WaitForAllToComplete(loads, (UnityAction) (() =>
      {
        Action action = onLoadComplete;
        if (action == null)
          return;
        action();
      })));
    }
    else
    {
      if (onLoadComplete == null)
        return;
      Action action = onLoadComplete;
      if (action == null)
        return;
      action();
    }
  }

  public void SetupAsRegularPanel(GameSaveData saveData, Action onLoadComplete = null)
  {
    this.isBackupPanel = false;
    this.currentDisplayedBackup = saveData;
    if ((UnityEngine.Object) this.dropdownContainer != (UnityEngine.Object) null)
      this.dropdownContainer.SetActive(false);
    this.DisplaySaveData(saveData);
    List<bool> loads = new List<bool>();
    this.SetPlayerImage(saveData.characterData, ref loads);
    if (onLoadComplete != null && this.gameObject.activeInHierarchy)
    {
      this.StartCoroutine(Utilities.WaitForAllToComplete(loads, (UnityAction) (() =>
      {
        Action action = onLoadComplete;
        if (action == null)
          return;
        action();
      })));
    }
    else
    {
      if (onLoadComplete == null)
        return;
      Action action = onLoadComplete;
      if (action == null)
        return;
      action();
    }
  }

  private void SetupBackupDropdown()
  {
    if ((UnityEngine.Object) this.backupDropdown == (UnityEngine.Object) null)
      return;
    this.backupDropdown.ClearOptions();
    List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
    foreach (GameSaveData characterBackup in this.characterBackups)
    {
      string backupDisplayText = this.GetBackupDisplayText(characterBackup);
      options.Add(new TMP_Dropdown.OptionData(backupDisplayText));
    }
    this.backupDropdown.AddOptions(options);
    this.backupDropdown.value = 0;
  }

  private string GetBackupDisplayText(GameSaveData backup)
  {
    int num = (this.characterBackups.Count > 0 ? DayCycle.DayFromTime(this.characterBackups[0].worldData.time) : DayCycle.DayFromTime(backup.worldData.time)) - DayCycle.DayFromTime(backup.worldData.time);
    switch (num)
    {
      case 0:
        return "Current";
      case 1:
        return "1 day ago";
      default:
        return $"{num} days ago";
    }
  }

  private void OnBackupDropdownChanged(int selectedIndex)
  {
    if (selectedIndex < 0 || selectedIndex >= this.characterBackups.Count)
      return;
    this.DisplayBackup(this.characterBackups[selectedIndex]);
  }

  private void DisplayBackup(GameSaveData backup)
  {
    this.currentDisplayedBackup = backup;
    this.DisplaySaveData(backup);
  }

  private void DisplaySaveData(GameSaveData saveData)
  {
    if ((UnityEngine.Object) this.playerNameText != (UnityEngine.Object) null)
      this.playerNameText.text = saveData.characterData.characterName;
    int num1 = DayCycle.DayFromTime(saveData.worldData.time);
    int num2 = (num1 - 1) / 112 /*0x70*/ + 1;
    Season season = (Season) ((saveData.worldData.time.Year - 1) % 4);
    if ((UnityEngine.Object) this.dayYearText != (UnityEngine.Object) null)
    {
      int num3 = (num1 - 1) % 28 + 1;
      this.dayYearText.text = $"{season} {num3}, Year {num2}";
    }
    if ((UnityEngine.Object) this.timeTMP != (UnityEngine.Object) null)
      this.timeTMP.text = saveData.worldData.time.ToString("HH:mm");
    int num4;
    if ((UnityEngine.Object) this.coinText != (UnityEngine.Object) null)
    {
      TextMeshProUGUI coinText = this.coinText;
      num4 = saveData.worldData.coins;
      string str = num4.ToString();
      coinText.text = str;
    }
    if ((UnityEngine.Object) this.orbText != (UnityEngine.Object) null)
    {
      TextMeshProUGUI orbText = this.orbText;
      num4 = saveData.worldData.orbs;
      string str = num4.ToString();
      orbText.text = str;
    }
    if ((UnityEngine.Object) this.ticketText != (UnityEngine.Object) null)
    {
      TextMeshProUGUI ticketText = this.ticketText;
      num4 = saveData.worldData.tickets;
      string str = num4.ToString();
      ticketText.text = str;
    }
    this.UpdateProfessionLevels(saveData.characterData);
    this.SetSeasonSprite(season);
    this.SetHeathAndManaBars(saveData.characterData.health, 100f, saveData.characterData.mana, 100f);
  }

  private void UpdateProfessionLevels(CharacterData character)
  {
    int levelFromExp;
    if ((UnityEngine.Object) this.miningLevelText != (UnityEngine.Object) null && character.professions.ContainsKey(ProfessionType.Mining))
    {
      TextMeshProUGUI miningLevelText = this.miningLevelText;
      levelFromExp = Profession.GetLevelFromExp(character.professions[ProfessionType.Mining].experience);
      string str = levelFromExp.ToString();
      miningLevelText.text = str;
    }
    if ((UnityEngine.Object) this.farmingLevelText != (UnityEngine.Object) null && character.professions.ContainsKey(ProfessionType.Farming))
    {
      TextMeshProUGUI farmingLevelText = this.farmingLevelText;
      levelFromExp = Profession.GetLevelFromExp(character.professions[ProfessionType.Farming].experience);
      string str = levelFromExp.ToString();
      farmingLevelText.text = str;
    }
    if ((UnityEngine.Object) this.combatLevelText != (UnityEngine.Object) null && character.professions.ContainsKey(ProfessionType.Combat))
    {
      TextMeshProUGUI combatLevelText = this.combatLevelText;
      levelFromExp = Profession.GetLevelFromExp(character.professions[ProfessionType.Combat].experience);
      string str = levelFromExp.ToString();
      combatLevelText.text = str;
    }
    if ((UnityEngine.Object) this.fishingLevelText != (UnityEngine.Object) null && character.professions.ContainsKey(ProfessionType.Fishing))
    {
      TextMeshProUGUI fishingLevelText = this.fishingLevelText;
      levelFromExp = Profession.GetLevelFromExp(character.professions[ProfessionType.Fishing].experience);
      string str = levelFromExp.ToString();
      fishingLevelText.text = str;
    }
    if (!((UnityEngine.Object) this.explorationLevelText != (UnityEngine.Object) null) || !character.professions.ContainsKey(ProfessionType.Exploration))
      return;
    TextMeshProUGUI explorationLevelText = this.explorationLevelText;
    levelFromExp = Profession.GetLevelFromExp(character.professions[ProfessionType.Exploration].experience);
    string str1 = levelFromExp.ToString();
    explorationLevelText.text = str1;
  }

  public GameSaveData GetCurrentDisplayedBackup() => this.currentDisplayedBackup;

  public bool IsBackupPanel() => this.isBackupPanel;

  public void SetPlayerImage(CharacterData character, ref List<bool> loads)
  {
    foreach (Behaviour behaviour in this.playerImage)
      behaviour.enabled = false;
    loads = new List<bool>();
    int num = 0;
    foreach (KeyValuePair<byte, string> keyValuePair1 in character.styleData.ToList<KeyValuePair<byte, string>>())
    {
      KeyValuePair<byte, string> keyValuePair = keyValuePair1;
      loads.Add(false);
      int index = num;
      List<bool> list = loads;
      string style = keyValuePair.Value;
      ClothingLayerData currentClothingLayerData = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle((ClothingLayer) keyValuePair.Key, style);
      if ((UnityEngine.Object) currentClothingLayerData == (UnityEngine.Object) null)
      {
        character.styleData[keyValuePair.Key] = CharacterClothingStyles.OrderedIDs[(ClothingLayer) keyValuePair.Key][0];
        style = CharacterClothingStyles.OrderedIDs[(ClothingLayer) keyValuePair.Key][0];
        currentClothingLayerData = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle((ClothingLayer) keyValuePair.Key, style);
      }
      if ((UnityEngine.Object) currentClothingLayerData == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"currentClothingLayerData is null with style: {style} and keyValuePair: {keyValuePair.Key.ToString()}");
      }
      else
      {
        currentClothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (clothingLayerSprites =>
        {
          foreach (ClothingLayerInfo clothingLayerInfo in clothingLayerSprites._clothingLayerInfo)
          {
            if (clothingLayerInfo.clothingLayer == (ClothingLayer) keyValuePair.Key && (character.race != (byte) 3 || clothingLayerInfo.clothingLayer != ClothingLayer.Pants) && clothingLayerInfo.clothingLayer != ClothingLayer.BackSleeves && clothingLayerInfo.sprites.Length != 0)
            {
              Image image1 = this.playerImage[(int) clothingLayerInfo.clothingLayer];
              if (!(bool) (UnityEngine.Object) image1)
              {
                list[index] = true;
                return;
              }
              if ((UnityEngine.Object) image1.sprite != (UnityEngine.Object) null)
              {
                list[index] = true;
                return;
              }
              image1.sprite = clothingLayerInfo.sprites[0];
              image1.enabled = true;
              image1.SetNativeSize();
              if (clothingLayerInfo.clothingLayer == ClothingLayer.Face && currentClothingLayerData.faceOnTopOfHair)
              {
                Image image2 = this.playerImage[8];
                if ((UnityEngine.Object) image2 != (UnityEngine.Object) null)
                  image1.transform.SetSiblingIndex(image2.transform.GetSiblingIndex() + 1);
              }
              if (character.race == (byte) 3 && clothingLayerInfo.clothingLayer == ClothingLayer.Legs)
                image1.transform.localPosition = new Vector3(0.0f, -14f);
              else
                image1.transform.localPosition = new Vector3(0.0f, 0.0f);
            }
          }
          list[index] = true;
        }));
        ++num;
      }
    }
    this.SetArmorItem(character, 50, 51, 0);
    this.SetArmorItem(character, 52, 53, 1);
    this.SetArmorItem(character, 54, 55, 2);
    if (character.race != (byte) 3)
      this.SetArmorItem(character, 56, 57, 3);
    this.SetArmorItem(character, 58, 59, 4);
  }

  private void SetArmorItem(
    CharacterData character,
    int index,
    int vanityIndex,
    int visibilityIndex)
  {
    try
    {
      if (!character.Items.ContainsKey((short) index))
        return;
      Item obj1 = character.Items[(short) index].Item;
      byte[] numArray;
      if (character.progress.TryGetValue(("Visible" + visibilityIndex.ToString()).GetStableHashCode(), out numArray) && !BitConverter.ToBoolean(numArray, 0))
        obj1 = (Item) null;
      Item obj2 = character.items[(short) vanityIndex].Item;
      if (obj2 != null && obj2.ID() != 0)
        obj1 = obj2;
      if (obj1 == null || !Database.ValidID(obj1.ID()))
        return;
      Database.GetData<ArmorData>(obj1.ID(), (Action<ArmorData>) (armorData =>
      {
        if (!(bool) (UnityEngine.Object) armorData || !(bool) (UnityEngine.Object) armorData.clothingLayerData)
          return;
        armorData.clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (clothingLayerSprites =>
        {
          foreach (ClothingLayerInfo clothingLayerInfo in clothingLayerSprites._clothingLayerInfo)
          {
            if (clothingLayerInfo.sprites.Length != 0)
            {
              if (!(bool) (UnityEngine.Object) this.playerImage[(int) clothingLayerInfo.clothingLayer])
                return;
              this.playerImage[(int) clothingLayerInfo.clothingLayer].sprite = clothingLayerInfo.sprites[0];
              this.playerImage[(int) clothingLayerInfo.clothingLayer].enabled = true;
              this.playerImage[(int) clothingLayerInfo.clothingLayer].SetNativeSize();
            }
          }
          if (armorData.clothingLayerData.isHelmet && armorData.clothingLayerData.HatHair == HatType.Helmet && armorData.clothingLayerData.HatHair == HatType.Helmet)
          {
            this.playerImage[8].enabled = false;
            this.playerImage[11].enabled = false;
          }
          if (!armorData.clothingLayerData.isHelmet || armorData.clothingLayerData.HatHair != HatType.Wig || armorData.clothingLayerData.HatHair != HatType.Wig)
            return;
          this.playerImage[8].enabled = false;
        }));
      }));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Error setting armor item {index} {vanityIndex} {visibilityIndex}: {ex.Message}");
    }
  }

  public void SetRelationshipSprite(string character)
  {
    switch (character)
    {
      case "Anne":
        this.romanceImage.sprite = this.anneSprite;
        break;
      case "Catherine":
        this.romanceImage.sprite = this.catherineSprite;
        break;
      case "Claude":
        this.romanceImage.sprite = this.claudeSprite;
        break;
      case "Darius":
        this.romanceImage.sprite = this.dariusSprite;
        break;
      case "Default":
        this.romanceImage.sprite = this.lonelySprite;
        break;
      case "Donovan":
        this.romanceImage.sprite = this.donovanSprite;
        break;
      case "Iris":
        this.romanceImage.sprite = this.irisSprite;
        break;
      case "Jun":
        this.romanceImage.sprite = this.junSprite;
        break;
      case "Kai":
        this.romanceImage.sprite = this.kaiSprite;
        break;
      case "Kitty":
        this.romanceImage.sprite = this.kittySprite;
        break;
      case "Liam":
        this.romanceImage.sprite = this.liamSprite;
        break;
      case "Lucia":
        this.romanceImage.sprite = this.luciaSprite;
        break;
      case "Lucius":
        this.romanceImage.sprite = this.luciusSprite;
        break;
      case "Lynn":
        this.romanceImage.sprite = this.lynnSprite;
        break;
      case "Miyeon":
        this.romanceImage.sprite = this.miyeonSprite;
        break;
      case "Nathaniel":
        this.romanceImage.sprite = this.nathanielSprite;
        break;
      case "Shang":
        this.romanceImage.sprite = this.shangSprite;
        break;
      case "Vaan":
        this.romanceImage.sprite = this.vaanSprite;
        break;
      case "Vivi":
        this.romanceImage.sprite = this.viviSprite;
        break;
      case "Wesley":
        this.romanceImage.sprite = this.wesleySprite;
        break;
      case "Wornhardt":
        this.romanceImage.sprite = this.wornhardtSprite;
        break;
      case "Xyla":
        this.romanceImage.sprite = this.xylaSprite;
        break;
      default:
        this.romanceImage.sprite = this.lonelySprite;
        break;
    }
  }

  public void SetSeasonSprite(Season season)
  {
    switch (season)
    {
      case Season.Spring:
        this.seasonImage.sprite = this.springSprite;
        break;
      case Season.Summer:
        this.seasonImage.sprite = this.summerSprite;
        break;
      case Season.Fall:
        this.seasonImage.sprite = this.fallSprite;
        break;
      case Season.Winter:
        this.seasonImage.sprite = this.winterSprite;
        break;
    }
  }

  public void SetHeathAndManaBars(float health, float totalHealth, float mana, float totalMana)
  {
    if ((double) totalHealth == 0.0 || (double) totalMana == 0.0)
      return;
    Debug.Log((object) (health.ToString() + nameof (health)));
    Debug.Log((object) (totalHealth.ToString() + "total health"));
    Debug.Log((object) (mana.ToString() + nameof (mana)));
    Debug.Log((object) (totalMana.ToString() + "total mana"));
    float num1 = Mathf.Clamp(health / totalHealth, 0.0f, 1f);
    float num2 = Mathf.Clamp(mana / totalMana, 0.0f, 1f);
    Debug.Log((object) (num1.ToString() + "normalized health"));
    Debug.Log((object) (num2.ToString() + nameof (mana)));
    this.healthBar.fillAmount = num1;
    this.manaBar.fillAmount = num2;
  }
}
