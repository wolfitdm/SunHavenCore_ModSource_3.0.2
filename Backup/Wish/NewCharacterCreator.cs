// Decompiled with JetBrains decompiler
// Type: Wish.NewCharacterCreator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class NewCharacterCreator : SingletonBehaviour<NewCharacterCreator>
{
  [SerializeField]
  private SunHavenInputField nameInputField;
  [SerializeField]
  private PlayerAnimationLayers _layers;
  [SerializeField]
  private PresetSO _defaultPreset;
  [SerializeField]
  private ClothingImageButton clothingImageButtonPrefab;
  [SerializeField]
  private Sprite activeClothingLayerImageSprite;
  [SerializeField]
  private Sprite unactiveClothingLayerImageSprite;
  [Header("Buttons")]
  [SerializeField]
  private SelectionPanelController selectionPanelController;
  [SerializeField]
  private UnityEngine.UI.Button startGameButton;
  [SerializeField]
  private UnityEngine.UI.Button backButton;
  [SerializeField]
  private UnityEngine.UI.Button bodyButton;
  [SerializeField]
  private UnityEngine.UI.Button hairButton;
  [SerializeField]
  private UnityEngine.UI.Button eyesButton;
  [SerializeField]
  private UnityEngine.UI.Button faceButton;
  [SerializeField]
  private UnityEngine.UI.Button chestButton;
  [SerializeField]
  private UnityEngine.UI.Button pantsButton;
  [SerializeField]
  private UnityEngine.UI.Button headButton;
  [SerializeField]
  private UnityEngine.UI.Button wingsButton;
  [SerializeField]
  private UnityEngine.UI.Button tailButton;
  public Dictionary<ClothingColor, Color> ClothingColors = new Dictionary<ClothingColor, Color>();
  public Dictionary<ClothingLayer, ClothingLayerData> defaultLayers = new Dictionary<ClothingLayer, ClothingLayerData>();
  public Dictionary<Race, RaceInfo> raceInfo = new Dictionary<Race, RaceInfo>();
  public StartingProfessionInfo[] professionInfos;
  [SerializeField]
  private ItemImage[] startingItemIcons;
  [SerializeField]
  public ItemImage raceItemIcon;
  [SerializeField]
  private GameObject raceDescription;
  [SerializeField]
  private TextMeshProUGUI raceDescriptionText;
  [SerializeField]
  private TextMeshProUGUI raceAbilityText;
  [SerializeField]
  private Transform clothingImagesParent;
  [SerializeField]
  private Transform clothingColorsParent;
  public Dictionary<ClothingColor, Sprite> ClothingColorImages = new Dictionary<ClothingColor, Sprite>();
  [SerializeField]
  private ClothingColorButton clothingColorButtonPrefab;
  [SerializeField]
  private GameObject settingsMenu;
  [SerializeField]
  private RacePreview raceIcon;
  [SerializeField]
  private ColorButtonController colorButtonController;
  private Dictionary<ClothingLayer, Image> currentClothingImageButtons = new Dictionary<ClothingLayer, Image>();
  private Dictionary<ClothingLayerData, ClothingImageButton> clothingImageDictionary = new Dictionary<ClothingLayerData, ClothingImageButton>();
  private static List<KeyValuePair<byte, string>> savedStyleData;
  private static Race savedRace;
  private SubRace currentSubRace;
  public UnityAction onCompleteCharacter;
  public Toggle skipIntroToggle;
  public GameObject tooltipStartGame;
  public GameObject tooltipStartGameBirthday;
  private bool inSalon;
  public bool isBirthdaySet;
  public int lastSelectedRace;
  public int lastSelectedProfession;
  public int lastSelectedPreset;
  public Season lastSelectedMonth;
  public int lastSelectedDay;
  [SerializeField]
  private PlayerBirthdayUI birthdayUI;
  [SerializeField]
  private InventoryBirthday birthdayIcon;
  private Dictionary<ClothingLayer, List<ClothingImageButton>> clothingImageButtonDictionary = new Dictionary<ClothingLayer, List<ClothingImageButton>>();
  private Dictionary<ClothingLayer, ClothingLayerData> currentClothingDictionary = new Dictionary<ClothingLayer, ClothingLayerData>();
  private Dictionary<ClothingLayer, ClothingColor> currentClothingColorDictionary = new Dictionary<ClothingLayer, ClothingColor>();
  private ClothingColorButton prevClothingColorButton;
  private List<ClothingColorButton> prevClothingColorButtons;

  private PlayerAnimationLayers playerAnimationLayers
  {
    get
    {
      if ((UnityEngine.Object) this._layers == (UnityEngine.Object) null && (bool) (UnityEngine.Object) Player.Instance)
        this._layers = Player.Instance.AnimationLayers;
      return this._layers;
    }
  }

  public CharacterData CurrentCharacter { get; private set; }

  private Player CurrentPlayer
  {
    get
    {
      return !(bool) (UnityEngine.Object) Player.Instance ? MainMenuController.Instance.mainMenuPlayerController : Player.Instance;
    }
  }

  private void Start()
  {
  }

  private void OnEnable()
  {
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
      this.CurrentCharacter = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData;
    this.nameInputField.characterLimit = 18;
    this.nameInputField.onSelect.AddListener((UnityAction<string>) (x => this.CurrentPlayer.AddPauseObject("Name")));
    this.nameInputField.onDeselect.AddListener((UnityAction<string>) (x => this.CurrentPlayer.RemovePauseObject("Name")));
    this.tooltipStartGame.SetActive(false);
    this.tooltipStartGameBirthday.SetActive(false);
    this.inSalon = false;
    if ((bool) (UnityEngine.Object) this.skipIntroToggle)
      this.skipIntroToggle.isOn = false;
    Debug.Log((object) "[CharacterCreation]: Enabling");
  }

  public static void SaveCharacter()
  {
    NewCharacterCreator.savedRace = (Race) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race;
    NewCharacterCreator.savedStyleData = new List<KeyValuePair<byte, string>>();
    foreach (KeyValuePair<byte, string> keyValuePair in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.styleData)
    {
      switch ((ClothingLayer) keyValuePair.Key)
      {
        case ClothingLayer.FrontGloves:
        case ClothingLayer.BackGloves:
        case ClothingLayer.FrontSleeves:
        case ClothingLayer.Chest:
        case ClothingLayer.Pants:
          continue;
        default:
          NewCharacterCreator.savedStyleData.Add(keyValuePair);
          continue;
      }
    }
  }

  public void ResetCharacter()
  {
    this.SetRace(NewCharacterCreator.savedRace);
    foreach (KeyValuePair<byte, string> keyValuePair in NewCharacterCreator.savedStyleData)
      this.SetClothingLayerData(SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle((ClothingLayer) keyValuePair.Key, keyValuePair.Value), (ClothingLayer) keyValuePair.Key, false);
  }

  private void OnDisable()
  {
    Debug.Log((object) "Closing customization");
    if (GameManager.ApplicationQuitting)
      return;
    UnityAction completeCharacter = this.onCompleteCharacter;
    if (completeCharacter != null)
      completeCharacter();
    this.onCompleteCharacter = (UnityAction) null;
  }

  private void Update()
  {
    bool flag1 = !this.nameInputField.isActiveAndEnabled || !this.nameInputField.text.IsNullOrWhitespace();
    bool flag2 = this.isBirthdaySet;
    if (this.inSalon)
    {
      flag1 = true;
      flag2 = true;
    }
    this.startGameButton.interactable = flag1 & flag2;
    if (this.inSalon)
      return;
    this.tooltipStartGame.SetActive(!flag1);
    this.tooltipStartGameBirthday.SetActive(!flag2);
  }

  public void CloseCustomization() => this.inSalon = false;

  public void OpenCustomization() => this.inSalon = true;

  public void GenerateNewCharacter()
  {
    this.CurrentCharacter = new CharacterData()
    {
      characterName = "Player",
      male = true,
      position = new SerializedVector2(10f, 10f),
      sceneID = 1,
      foodStats = new Dictionary<int, int>(),
      progress = new Dictionary<int, byte[]>(),
      race = (byte) 0
    };
    foreach (byte key in (ClothingLayer[]) Enum.GetValues(typeof (ClothingLayer)))
      this.CurrentCharacter.StyleData[key] = (string) null;
    this.CurrentCharacter.characterName = this.nameInputField.text != string.Empty ? this.nameInputField.text : "Player";
    foreach (ProfessionType key in (ProfessionType[]) Enum.GetValues(typeof (ProfessionType)))
      this.CurrentCharacter.Professions.Add(key, new Profession()
      {
        experience = 0.0f
      });
    foreach (ClothingLayer clothingLayer in (ClothingLayer[]) Enum.GetValues(typeof (ClothingLayer)))
    {
      this.CurrentCharacter.styleData[(byte) clothingLayer] = CharacterClothingStyles.OrderedIDs[clothingLayer][0];
      this.CurrentCharacter.StyleData[(byte) 8] = CharacterClothingStyles.OrderedIDs[ClothingLayer.Hair][1];
      ClothingLayerData style = SingletonBehaviour<CharacterClothingStyles>.Instance.GetStyle(clothingLayer, this.CurrentCharacter.styleData[(byte) clothingLayer]);
      if ((bool) (UnityEngine.Object) style)
        this.currentClothingDictionary[clothingLayer] = style;
    }
    SingletonBehaviour<CharacterClothingStyles>.Instance.SetCharacterStyles(this.playerAnimationLayers, this.CurrentCharacter);
    this.SetMale();
    this.UpdateStartingItems();
    this.PresetCharacter(this._defaultPreset);
    MainMenuController.Instance.mainMenuPlayerController.InitializeAsMainMenuPlayer(this.CurrentCharacter);
  }

  public void SetClothingImages(ClothingLayer layer)
  {
    Debug.Log((object) "[CharacterCreation]: SetClothingImages");
    this.raceDescription.SetActive(false);
    foreach (Component component in this.clothingImagesParent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    this.clothingImageDictionary.Clear();
    if (this.CurrentCharacter.race == (byte) 3 && layer == ClothingLayer.Tail)
      layer = ClothingLayer.Legs;
    this.clothingImageButtonDictionary[layer] = new List<ClothingImageButton>();
    int num = 0;
    foreach (string key in CharacterClothingStyles.OrderedIDs[layer])
    {
      ClothingLayerData clothingLayerData = CharacterClothingStyles.ClothingStyles[layer][key];
      if (clothingLayerData.availableAtCharacterSelect && !this.IncompatibleLayer(clothingLayerData) && (clothingLayerData.clothingLayers[0] != ClothingLayer.Body || layer == ClothingLayer.Body))
      {
        ClothingColor color;
        if (this.currentClothingDictionary.TryGetValue(layer, out ClothingLayerData _) && this.currentClothingColorDictionary.TryGetValue(layer, out color))
        {
          ClothingLayerData clothingColor = clothingLayerData.GetClothingColor(color);
          if ((UnityEngine.Object) clothingColor != (UnityEngine.Object) null)
            clothingLayerData = clothingColor;
        }
        ClothingImageButton clothingImageButton = UnityEngine.Object.Instantiate<ClothingImageButton>(this.clothingImageButtonPrefab, this.clothingImagesParent);
        clothingImageButton.SetClothingImage(clothingLayerData, layer);
        this.clothingImageDictionary[clothingLayerData] = clothingImageButton;
        this.clothingImageButtonDictionary[layer].Add(clothingImageButton);
        ++num;
      }
    }
    if (this.currentClothingDictionary.ContainsKey(layer) && !this.IncompatibleLayer(this.currentClothingDictionary[layer]))
      this.SetClothingLayerData(this.currentClothingDictionary[layer], layer);
    else if (!(bool) (UnityEngine.Object) Player.Instance)
    {
      this.SetClothingLayerData(CharacterClothingStyles.ClothingStyles[layer][CharacterClothingStyles.OrderedIDs[layer][0]], layer);
    }
    else
    {
      ClothingLayerData playerStyle = SingletonBehaviour<CharacterClothingStyles>.Instance.GetPlayerStyle(layer);
      if (this.IncompatibleLayer(playerStyle))
        return;
      this.SetClothingColor(layer, playerStyle.GetColor());
      this.SetClothingLayerData(playerStyle, layer);
    }
  }

  public void SetCharacterName()
  {
    this.CurrentCharacter.characterName = this.nameInputField.text != string.Empty ? this.nameInputField.text : "Bob";
  }

  public void SetMale()
  {
    this.CurrentCharacter.male = true;
    this.playerAnimationLayers.male = true;
    this.SetRace((Race) this.CurrentCharacter.race);
  }

  public void SetFemale()
  {
    this.CurrentCharacter.male = false;
    this.playerAnimationLayers.male = false;
    this.SetRace((Race) this.CurrentCharacter.race);
  }

  public void SetRace(string race) => this.SetRace((Race) Enum.Parse(typeof (Race), race, true));

  public void SetSubRace(SubRace subRace)
  {
  }

  public void SetRace(Race race, int index = -1)
  {
    this.CurrentCharacter.race = (byte) race;
    this.playerAnimationLayers.race = (byte) race;
    this.FindCompatibleClothing(ClothingLayer.Body, true);
    this.FindBestClothingFit();
    if (this.CurrentCharacter.race != (byte) 3 && !this.inSalon)
    {
      this.CurrentCharacter.styleData[(byte) 15] = "pants_underwear";
      this.playerAnimationLayers.SetClothingLayer(CharacterClothingStyles.ClothingStyles[ClothingLayer.Pants][this.CurrentCharacter.StyleData[(byte) 15]]);
    }
    else
      this.CurrentCharacter.styleData[(byte) 15] = "";
    switch (race)
    {
      case Race.Human:
        this.UpdateCustomization("Human");
        break;
      case Race.Elf:
        this.UpdateCustomization("Elf");
        break;
      case Race.Amari:
        this.UpdateCustomization("Amari");
        break;
      case Race.Naga:
        this.UpdateCustomization("Naga");
        break;
      case Race.Elemental:
        this.UpdateCustomization("Elemental");
        break;
      case Race.Angel:
        this.UpdateCustomization("Angel");
        break;
      case Race.Demon:
        this.UpdateCustomization("Demon");
        break;
    }
    this.raceDescriptionText.text = LocalizeText.TranslateText(this.raceInfo[race].keyDescription, this.raceInfo[race].description);
    this.raceDescription.SetActive(true);
    this.raceItemIcon.Initialize(this.raceInfo[race].startingPerk.GetItem());
    this.raceAbilityText.text = LocalizeText.TranslateText(this.raceInfo[race].keyPerkDescription, this.raceInfo[race].perkDescription);
  }

  public void SetClothingColors(
    ClothingLayerData clothingLayerData,
    ClothingLayer layer,
    int index = -1)
  {
    foreach (Component component in this.clothingColorsParent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    int num = 0;
    this.prevClothingColorButton = (ClothingColorButton) null;
    this.prevClothingColorButtons = new List<ClothingColorButton>();
    ClothingColorButton buttonToPressAfter = (ClothingColorButton) null;
    if (clothingLayerData.clothingColors != null && clothingLayerData.clothingColors.Count > 0)
    {
      if (!clothingLayerData.hasColors)
      {
        this.colorButtonController.SetupColors();
        return;
      }
      foreach (ClothingColorData clothingColorData in (IEnumerable<ClothingColorData>) clothingLayerData.clothingColors.OrderBy<ClothingColorData, ClothingColor>((Func<ClothingColorData, ClothingColor>) (data => data.clothingColor)))
      {
        ClothingColorButton clothingColorButton = UnityEngine.Object.Instantiate<ClothingColorButton>(this.clothingColorButtonPrefab, this.clothingColorsParent);
        clothingColorButton.SetClothingColor(layer, clothingColorData.clothingColor);
        clothingColorButton.index = num;
        ClothingColor clothingColor;
        if (this.currentClothingColorDictionary.TryGetValue(layer, out clothingColor) && clothingColor == clothingColorData.clothingColor)
          buttonToPressAfter = clothingColorButton;
      }
    }
    this.DelayOneFrame((Action) (() =>
    {
      this.colorButtonController.SetupColors();
      this.DelayOneFrame((Action) (() =>
      {
        if (!((UnityEngine.Object) buttonToPressAfter != (UnityEngine.Object) null))
          return;
        buttonToPressAfter.GetComponent<ColorButtonHandler>().OnPress();
      }));
    }));
  }

  public void SetClothingColor(ClothingLayer layer, ClothingColor color, int index = -1)
  {
    string key = this.CurrentCharacter.StyleData[(byte) layer];
    ClothingLayerData clothingColor1 = CharacterClothingStyles.ClothingStyles[layer][key];
    if (clothingColor1.hasColors)
    {
      clothingColor1 = clothingColor1.GetClothingColor(color);
      if ((UnityEngine.Object) clothingColor1 != (UnityEngine.Object) null)
        this.SetClothingLayerData(clothingColor1, layer);
    }
    Debug.Log((object) $"[CharacterCreation]: SetClothingColor {layer}");
    foreach (ClothingImageButton clothingImageButton in this.clothingImageButtonDictionary[layer])
    {
      ClothingLayerData clothingColor2 = clothingImageButton.clothingLayerData.GetClothingColor(color);
      if ((bool) (UnityEngine.Object) clothingColor2)
      {
        this.clothingImageDictionary[clothingColor2] = clothingImageButton;
        clothingImageButton.SetClothingImage(clothingColor2, layer);
      }
    }
    ClothingImageButton clothingImageButton1;
    if ((UnityEngine.Object) clothingColor1 != (UnityEngine.Object) null && this.clothingImageDictionary.TryGetValue(clothingColor1, out clothingImageButton1))
      clothingImageButton1.SetActive();
    this.currentClothingColorDictionary[layer] = color;
  }

  public void SetClothingLayerData(
    ClothingLayerData clothingLayerData,
    ClothingLayer layer,
    bool getCompatibleClothesForBody = true,
    bool setColors = true)
  {
    Debug.Log((object) "[CharacterCreation]: SetClothingLayerData");
    foreach (byte clothingLayer in clothingLayerData.clothingLayers)
      this.CurrentCharacter.StyleData[clothingLayer] = clothingLayerData.name;
    if ((bool) (UnityEngine.Object) this.playerAnimationLayers)
    {
      if ((UnityEngine.Object) CharacterClothingStyles.ClothingStyles[layer][this.CurrentCharacter.StyleData[(byte) layer]] == (UnityEngine.Object) null)
        this.playerAnimationLayers.SetClothingLayer(layer, (Sprite[]) null, (Material) null, (GameObject) null);
      else
        this.playerAnimationLayers.SetClothingLayer(CharacterClothingStyles.ClothingStyles[layer][this.CurrentCharacter.StyleData[(byte) layer]]);
    }
    this.currentClothingDictionary[layer] = clothingLayerData;
    if (clothingLayerData.hasColors)
    {
      foreach (ClothingColorData clothingColor in clothingLayerData.clothingColors)
      {
        if ((UnityEngine.Object) clothingColor.clothingLayerData == (UnityEngine.Object) clothingLayerData)
        {
          this.currentClothingColorDictionary[layer] = clothingColor.clothingColor;
          if (setColors)
            this.SetClothingColors(clothingLayerData, layer);
        }
      }
    }
    ClothingImageButton clothingImageButton;
    if (this.clothingImageDictionary.TryGetValue(clothingLayerData, out clothingImageButton))
      clothingImageButton.SetActive();
    int num = getCompatibleClothesForBody ? 1 : 0;
    if (getCompatibleClothesForBody && layer == ClothingLayer.Body)
      this.FindBestClothingFit();
    if (layer != ClothingLayer.Body)
      return;
    this.SetSubRace(clothingLayerData.subRace);
  }

  public void AddNewCharacter()
  {
    foreach (KeyValuePair<ClothingLayer, ClothingLayerData> keyValuePair in this.currentClothingDictionary.ToList<KeyValuePair<ClothingLayer, ClothingLayerData>>())
    {
      KeyValuePair<ClothingLayer, ClothingLayerData> clothingLayerData = keyValuePair;
      if (clothingLayerData.Value.armorDataID > 0)
        Database.GetData<ArmorData>(clothingLayerData.Value.armorDataID, (Action<ArmorData>) (data =>
        {
          if (!((UnityEngine.Object) data != (UnityEngine.Object) null))
            return;
          switch (clothingLayerData.Key)
          {
            case ClothingLayer.FrontGloves:
            case ClothingLayer.Back:
            case ClothingLayer.Hat:
            case ClothingLayer.Chest:
            case ClothingLayer.Pants:
              this.CurrentCharacter.Items[(short) PlayerInventory.GetVanityIndexByArmorType(data.armorType)] = new InventoryItemData()
              {
                Amount = 1,
                Item = (Item) data.GenerateArmorItem()
              };
              ClothingLayer clothingLayer = clothingLayerData.Value.clothingLayers[0];
              this.SetClothingLayerData(this.defaultLayers[clothingLayer], clothingLayer, false);
              break;
          }
        }));
    }
    for (int index = 0; index < this.professionInfos[this.CurrentCharacter.profession].startingItems.Count; ++index)
    {
      ItemInfo startingItem = this.professionInfos[this.CurrentCharacter.profession].startingItems[index];
      switch (startingItem.item.id)
      {
        case 60000:
          continue;
        case 60007:
          this.CurrentCharacter.AddStatBonus(StatType.Mana, (float) startingItem.amount);
          continue;
        case 60009:
          this.CurrentCharacter.AddStatBonus(StatType.Health, (float) startingItem.amount);
          continue;
        case 60010:
          this.CurrentCharacter.AddStatBonus(StatType.AttackDamage, (float) startingItem.amount);
          continue;
        case 60011:
          this.CurrentCharacter.AddStatBonus(StatType.SpellDamage, (float) startingItem.amount);
          continue;
        case 60012:
          this.CurrentCharacter.AddStatBonus(StatType.Movespeed, (float) startingItem.amount / 100f);
          continue;
        default:
          this.CurrentCharacter.Items[(short) (index + 5)] = new InventoryItemData()
          {
            Amount = startingItem.amount,
            Item = startingItem.item.GetItem()
          };
          continue;
      }
    }
    switch (this.CurrentCharacter.race)
    {
      case 0:
        Wish.Utilities.UnlockAcheivement(13);
        break;
      case 1:
        Wish.Utilities.UnlockAcheivement(14);
        break;
      case 2:
        Wish.Utilities.UnlockAcheivement(18);
        break;
      case 3:
        Wish.Utilities.UnlockAcheivement(12);
        break;
      case 4:
        Wish.Utilities.UnlockAcheivement(16 /*0x10*/);
        break;
      case 5:
        Wish.Utilities.UnlockAcheivement(17);
        break;
      case 6:
        Wish.Utilities.UnlockAcheivement(15);
        break;
    }
    Wish.Utilities.UnlockAcheivement(this.currentClothingDictionary[ClothingLayer.Hair].male ? 10 : 11);
    SingletonBehaviour<GameSave>.Instance.AddNewCharacter(this.CurrentCharacter);
  }

  public void PresetCharacter(PresetSO preset)
  {
    this.SetRace(preset.Race);
    if (preset.professionType != -1)
      this.UpdateProfession(preset.professionType);
    foreach (KeyValuePair<ClothingLayer, Tuple<ClothingLayerData, ClothingColor>> cloathingLayer in preset.cloathingLayers)
    {
      ClothingLayer key = cloathingLayer.Key;
      ClothingLayerData clothingLayerData = cloathingLayer.Value.Item1;
      ClothingColor color = cloathingLayer.Value.Item2;
      this.SetClothingLayerData(clothingLayerData, key, false);
      this.TrySetColor(key, color);
    }
  }

  public void RandomCharacter()
  {
    this.RandomRace();
    this.RandomProfession();
    this.RandomClothing();
    Debug.LogWarning((object) this.CurrentCharacter.race.ToString());
    this.UpdateCustomization(this.CurrentCharacter.race.ToString());
  }

  public void RandomRace()
  {
    switch (UnityEngine.Random.Range(0, 7))
    {
      case 0:
        this.SetRace("Human");
        this.raceIcon.SetImage(0);
        break;
      case 1:
        this.SetRace("Elf");
        this.raceIcon.SetImage(1);
        break;
      case 2:
        this.SetRace("Demon");
        this.raceIcon.SetImage(2);
        break;
      case 3:
        this.SetRace("Angel");
        this.raceIcon.SetImage(3);
        break;
      case 4:
        this.SetRace("Amari");
        this.raceIcon.SetImage(4);
        break;
      case 5:
        this.SetRace("Elemental");
        this.raceIcon.SetImage(5);
        break;
      case 6:
        this.SetRace("Naga");
        this.raceIcon.SetImage(6);
        break;
      default:
        Debug.Log((object) "Selected non existant race");
        this.SetRace("Human");
        this.raceIcon.SetImage(0);
        break;
    }
  }

  public void RandomProfession()
  {
    switch (UnityEngine.Random.Range(0, 10))
    {
      case 0:
        this.UpdateProfession(0);
        break;
      case 1:
        this.UpdateProfession(1);
        break;
      case 2:
        this.UpdateProfession(2);
        break;
      case 3:
        this.UpdateProfession(3);
        break;
      case 4:
        this.UpdateProfession(4);
        break;
      case 5:
        this.UpdateProfession(5);
        break;
      case 6:
        this.UpdateProfession(6);
        break;
      case 7:
        this.UpdateProfession(7);
        break;
      case 8:
        this.UpdateProfession(8);
        break;
      case 9:
        this.UpdateProfession(9);
        break;
      default:
        this.UpdateProfession(0);
        break;
    }
  }

  public void RandomClothing()
  {
    this.RandomClothingLayer(ClothingLayer.Body);
    this.RandomClothingLayer(ClothingLayer.Hair);
    this.RandomClothingLayer(ClothingLayer.Eyes);
    if (!(bool) (UnityEngine.Object) Player.Instance)
    {
      this.RandomClothingLayer(ClothingLayer.Chest);
      this.RandomClothingLayer(ClothingLayer.Pants);
    }
    this.RandomClothingLayer(ClothingLayer.Back);
    this.RandomClothingLayer(ClothingLayer.Hat);
    this.RandomClothingLayer(ClothingLayer.Tail);
    if (this.playerAnimationLayers.race == (byte) 3)
      this.RandomClothingLayer(ClothingLayer.Legs);
    this.RandomColor(ClothingLayer.Body);
    this.RandomColor(ClothingLayer.Hair);
    this.RandomColor(ClothingLayer.Eyes);
    if (!(bool) (UnityEngine.Object) Player.Instance)
    {
      this.RandomColor(ClothingLayer.Chest);
      this.RandomColor(ClothingLayer.Pants);
    }
    this.RandomColor(ClothingLayer.Back);
    this.RandomColor(ClothingLayer.Hat);
    if (this.playerAnimationLayers.race == (byte) 3)
      this.RandomColor(ClothingLayer.Legs);
    foreach (KeyValuePair<byte, string> keyValuePair in this.CurrentCharacter.styleData.ToList<KeyValuePair<byte, string>>())
    {
      int key = (int) keyValuePair.Key;
    }
  }

  public void RandomClothingLayer(ClothingLayer layer)
  {
    if (!CharacterClothingStyles.ClothingStyles.ContainsKey(layer))
      return;
    List<string> orderedId = CharacterClothingStyles.OrderedIDs[layer];
    int num = 0;
    ClothingLayerData clothingLayerData;
    do
    {
      int index = UnityEngine.Random.Range(0, CharacterClothingStyles.OrderedIDs[layer].Count - 1);
      clothingLayerData = CharacterClothingStyles.ClothingStyles[layer][orderedId[index]];
      ++num;
      if (num >= 100)
        return;
    }
    while (!clothingLayerData.availableRaces.Contains((Race) this.CurrentCharacter.race) || clothingLayerData.requiresCompatibleBody && !clothingLayerData.compatibleBodies.Any<ClothingLayerData>((Func<ClothingLayerData, bool>) (x => x.name.Equals(this.CurrentCharacter.StyleData[(byte) 14]))));
    this.SetClothingLayerData(clothingLayerData, layer);
  }

  public void RandomColor(ClothingLayer layer)
  {
    ClothingLayerData currentClothing = this.currentClothingDictionary[layer];
    if (!(bool) (UnityEngine.Object) currentClothing || !currentClothing.hasColors)
      return;
    ClothingColorData clothingColor = currentClothing.clothingColors[UnityEngine.Random.Range(0, currentClothing.clothingColors.Count - 1)];
    this.SetClothingLayerData(clothingColor.clothingLayerData, layer);
    this.currentClothingColorDictionary[layer] = clothingColor.clothingColor;
  }

  public void UpdateProfession(int profession)
  {
    this.CurrentCharacter.profession = profession;
    this.UpdateStartingItems();
  }

  private void UpdateStartingItems()
  {
    for (int index = 0; index < this.startingItemIcons.Length; ++index)
    {
      ItemImage startingItemIcon = this.startingItemIcons[index];
      if (index < this.professionInfos[this.CurrentCharacter.profession].startingItems.Count)
      {
        startingItemIcon.gameObject.SetActive(true);
        startingItemIcon.Initialize(this.professionInfos[this.CurrentCharacter.profession].startingItems[index].item.GetItem());
        startingItemIcon.SetAmount(this.professionInfos[this.CurrentCharacter.profession].startingItems[index].amount.ToString(), this.professionInfos[this.CurrentCharacter.profession].startingItems[index].amount);
      }
      else
      {
        startingItemIcon.gameObject.SetActive(false);
        startingItemIcon.Initialize((Item) null);
      }
    }
  }

  private bool IncompatibleLayer(ClothingLayerData clothingLayerData)
  {
    Race race = (Race) this.CurrentCharacter.race;
    ClothingLayerData clothingLayerData1;
    if (this.currentClothingDictionary.TryGetValue(ClothingLayer.Body, out clothingLayerData1) && clothingLayerData1.canUseHumanHair && clothingLayerData.clothingLayers[0] == ClothingLayer.Hair)
      race = Race.Human;
    if (!clothingLayerData.availableRaces.Contains(race))
      return true;
    return clothingLayerData.requiresCompatibleBody && !clothingLayerData.compatibleBodies.Any<ClothingLayerData>((Func<ClothingLayerData, bool>) (x => (UnityEngine.Object) x != (UnityEngine.Object) null && x.name.Equals(this.CurrentCharacter.StyleData[(byte) 14])));
  }

  private void FindBestClothingFit()
  {
    foreach (ClothingLayer layer in (ClothingLayer[]) Enum.GetValues(typeof (ClothingLayer)))
    {
      if (layer != ClothingLayer.Body && (!(bool) (UnityEngine.Object) Player.Instance || layer != ClothingLayer.Chest && layer != ClothingLayer.Pants && layer != ClothingLayer.FrontGloves && layer != ClothingLayer.FrontSleeves && layer != ClothingLayer.BackGloves && layer != ClothingLayer.BackSleeves))
        this.FindCompatibleClothing(layer);
    }
  }

  private void FindCompatibleClothing(ClothingLayer layer, bool cycleBody = false)
  {
    Dictionary<string, ClothingLayerData> dictionary;
    string key;
    if (!CharacterClothingStyles.ClothingStyles.TryGetValue(layer, out dictionary) || !this.CurrentCharacter.StyleData.TryGetValue((byte) layer, out key))
      return;
    ClothingLayerData clothingLayerData;
    if (!dictionary.TryGetValue(key, out clothingLayerData) || this.IncompatibleLayer(clothingLayerData))
    {
      this.CurrentCharacter.styleData[(byte) layer] = CharacterClothingStyles.OrderedIDs[layer][0];
      clothingLayerData = CharacterClothingStyles.ClothingStyles[layer][CharacterClothingStyles.OrderedIDs[layer][0]];
      ClothingColor color;
      if (this.currentClothingDictionary.TryGetValue(layer, out ClothingLayerData _) && this.currentClothingColorDictionary.TryGetValue(layer, out color))
      {
        ClothingLayerData clothingColor = clothingLayerData.GetClothingColor(color);
        if ((UnityEngine.Object) clothingColor != (UnityEngine.Object) null)
          clothingLayerData = clothingColor;
      }
    }
    if (this.IncompatibleLayer(clothingLayerData))
      this.CycleLayer(1, layer, cycleBody);
    else
      this.SetClothingLayerData(clothingLayerData, layer, false, false);
  }

  private void EquipLayers(List<ClothingLayerData> layers)
  {
    foreach (ClothingLayerData layer in layers)
    {
      this.CurrentCharacter.StyleData[(byte) layer.clothingLayers[0]] = layer.name;
      this.playerAnimationLayers.SetClothingLayer(layer);
    }
  }

  public void CycleLayer(int amount, ClothingLayer layer, bool cycleBody = false)
  {
    if (!cycleBody && layer == ClothingLayer.Body || !CharacterClothingStyles.ClothingStyles.ContainsKey(layer))
      return;
    string str = this.CurrentCharacter.StyleData[(byte) layer];
    int num = 0;
    List<string> orderedId = CharacterClothingStyles.OrderedIDs[layer];
    int index = orderedId.IndexOf(str);
    ClothingLayerData clothingLayerData;
    do
    {
      index = Wish.Utilities.Mod(index + amount, orderedId.Count);
      clothingLayerData = CharacterClothingStyles.ClothingStyles[layer][orderedId[index]];
      ++num;
    }
    while (num < 10000 && this.IncompatibleLayer(clothingLayerData));
    this.SetClothingLayerData(clothingLayerData, layer, false, false);
  }

  public void SetClothingImages(string layer)
  {
    this.SetClothingImages((ClothingLayer) Enum.Parse(typeof (ClothingLayer), layer, true));
  }

  public void SetInitalColors()
  {
    this.DelayMultipleFrames((Action) (() =>
    {
      ClothingImageButton component = this.clothingImagesParent.GetChild(0).GetComponent<ClothingImageButton>();
      ClothingLayerData clothingLayerData;
      if (this.currentClothingDictionary.TryGetValue(component.GetLayer, out clothingLayerData) && clothingLayerData.hasColors)
        this.SetClothingColors(clothingLayerData, component.GetLayer);
      else
        this.SetClothingColors(component.clothingLayerData, component.GetLayer);
      this.GetComponentInChildren<ColorButtonController>().SetupColors();
    }), 2);
  }

  public void SetActiveClothingImage(ClothingLayer layer, Image image, ClothingLayerData data)
  {
    if (this.currentClothingImageButtons.ContainsKey(layer) && (UnityEngine.Object) this.currentClothingImageButtons[layer] != (UnityEngine.Object) null && (bool) (UnityEngine.Object) this.currentClothingImageButtons[layer])
      this.currentClothingImageButtons[layer].sprite = this.unactiveClothingLayerImageSprite;
    this.currentClothingImageButtons[layer] = image;
    if (!(bool) (UnityEngine.Object) this.currentClothingImageButtons[layer])
      return;
    this.currentClothingImageButtons[layer].sprite = this.activeClothingLayerImageSprite;
  }

  public void SetActiveRaceImage(Image image)
  {
  }

  public void TrySetColor(ClothingLayer layer, ClothingColor color)
  {
    Debug.Log((object) "attempting to set color");
    ClothingLayerData currentClothing = this.currentClothingDictionary[layer];
    ClothingColorData data;
    if ((bool) (UnityEngine.Object) currentClothing && currentClothing.hasColors && currentClothing.ClothingHasColor(color, out data))
    {
      Debug.Log((object) "attempting to set purple hair");
      this.SetClothingLayerData(data.clothingLayerData, layer);
      this.currentClothingColorDictionary[layer] = color;
    }
    else
      Debug.LogWarning((object) (currentClothing.menuName + " :Color not found or not compatible with current clothing"));
  }

  public void UpdateCustomization(string race)
  {
    this.EnableAllButtons();
    switch (race)
    {
      case "Amari":
        break;
      case "Angel":
        this.tailButton.interactable = false;
        this.selectionPanelController.SetButtonState(10, false);
        break;
      case "Demon":
        break;
      case "Elemental":
        this.headButton.interactable = false;
        this.tailButton.interactable = false;
        this.wingsButton.interactable = false;
        this.selectionPanelController.SetButtonState(9, false);
        this.selectionPanelController.SetButtonState(8, false);
        this.selectionPanelController.SetButtonState(10, false);
        break;
      case "Elf":
        this.tailButton.interactable = false;
        this.selectionPanelController.SetButtonState(10, false);
        break;
      case "Human":
        this.wingsButton.interactable = false;
        this.headButton.interactable = false;
        this.tailButton.interactable = false;
        this.selectionPanelController.SetButtonState(9, false);
        this.selectionPanelController.SetButtonState(8, false);
        this.selectionPanelController.SetButtonState(10, false);
        break;
      case "Naga":
        this.pantsButton.interactable = false;
        this.wingsButton.interactable = false;
        this.headButton.interactable = false;
        this.selectionPanelController.SetButtonState(7, false);
        this.selectionPanelController.SetButtonState(9, false);
        this.selectionPanelController.SetButtonState(8, false);
        break;
      default:
        Debug.LogWarning((object) ("Unexpected race: " + race));
        break;
    }
  }

  private void EnableAllButtons()
  {
    this.headButton.interactable = true;
    this.tailButton.interactable = true;
    this.pantsButton.interactable = true;
    this.wingsButton.interactable = true;
    this.selectionPanelController.SetButtonState(7, true);
    this.selectionPanelController.SetButtonState(9, true);
    this.selectionPanelController.SetButtonState(8, true);
    this.selectionPanelController.SetButtonState(10, true);
  }

  public void SetBirthdayConfirmed() => this.isBirthdaySet = true;

  public void SetBirthdayMonthDay(Season month, int day)
  {
    if (this.inSalon)
      return;
    this.lastSelectedMonth = month;
    this.lastSelectedDay = day;
    this.CurrentCharacter.BirthdayDay = day;
    this.CurrentCharacter.BirthdaySeason = month.ToString();
    this.birthdayIcon.UpdateBirthdayUI();
  }
}
