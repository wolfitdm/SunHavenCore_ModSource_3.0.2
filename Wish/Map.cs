// Decompiled with JetBrains decompiler
// Type: Wish.Map
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Map : SerializedMonoBehaviour, IPlayerOwnerInitialized
{
  public float x1 = 1.2284615f;
  public float x2 = -430f;
  [SerializeField]
  private LocationName locationPrefab;
  [SerializeField]
  private Transform locationNamesPanel;
  [SerializeField]
  private GameObject locationDescriptionPanel;
  [SerializeField]
  private GameObject locationScrollView;
  [SerializeField]
  private GameObject descriptionScrollView;
  [SerializeField]
  private TextMeshProUGUI locationDescriptionTMP;
  [SerializeField]
  private List<MapImage> sunHavenMapImages;
  [SerializeField]
  private List<MapImage> nelvariMapImages;
  [SerializeField]
  private List<MapImage> withergateMapImages;
  [SerializeField]
  private List<MapImage> brinestoneMapImages;
  [SerializeField]
  private List<MapImage> greatCityMapImages;
  [SerializeField]
  private MapImage abandonedApartment;
  [SerializeField]
  private MapImage thorianHouse;
  [SerializeField]
  private List<Image> NPCImages = new List<Image>();
  [SerializeField]
  private List<Image> npcQuestMakers;
  [SerializeField]
  private List<Image> playerImages;
  [SerializeField]
  private List<Popup> playerPopups;
  [SerializeField]
  private Sprite availableQuestSprite;
  [SerializeField]
  private Sprite completeQuestSprite;
  [SerializeField]
  private Image mapBackgroundImage;
  [SerializeField]
  private Image mapExtensionButtonImage;
  [SerializeField]
  private Sprite mapExpandButtonSprite;
  [SerializeField]
  private Sprite mapShrinkButtonSprite;
  [SerializeField]
  private TownTypeAndGameObjectDictionary townNPCs2 = new TownTypeAndGameObjectDictionary();
  [SerializeField]
  private TownTypeAndSpriteDictionary townSprites2 = new TownTypeAndSpriteDictionary();
  [SerializeField]
  private UnityEngine.UI.Button nelvariMapButton;
  [SerializeField]
  private UnityEngine.UI.Button withergateMapButton;
  [SerializeField]
  private UnityEngine.UI.Button brinestoneMapButton;
  [SerializeField]
  private UnityEngine.UI.Button greatCityMapButton;
  [SerializeField]
  private UnityEngine.UI.Button rightButton;
  [SerializeField]
  private UnityEngine.UI.Button closeMapDescriptionButton;
  private TownType townType;
  private Dictionary<Vector2, int> currentLocationCounts = new Dictionary<Vector2, int>();
  private Vector2 originalPosition;
  [SerializeField]
  private Transform mapImage;
  [SerializeField]
  private RectTransform mapContent;
  [SerializeField]
  private RectTransform mapScrollRect;
  [SerializeField]
  private Transform expandedMapHolder;
  private Transform originalParent;
  [SerializeField]
  private UnityEngine.UI.Button expandButton;
  private readonly List<string> atLocationStrings = new List<string>()
  {
    "Roaming around ",
    "Strolling through ",
    "Currently in ",
    "Out and about in ",
    "Relaxing in ",
    "Getting lost in "
  };
  private LocationName prevLocation;

  private void OnEnable()
  {
    UIHandler.OnInventoryClosed += new UnityAction(this.RetractMap);
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.Initialize();
    this.DelayOneFrame(new Action(this.ResetSize));
  }

  private void OnDisable() => UIHandler.OnInventoryClosed -= new UnityAction(this.RetractMap);

  private void Update()
  {
    this.currentLocationCounts.Clear();
    this.UpdateNPCImagePositions(false);
    this.UpdatePlayerImagePosition(false);
    SceneSettings currentSceneSettings = SceneSettingsManager.Instance.GetCurrentSceneSettings;
    if ((UnityEngine.Object) currentSceneSettings != (UnityEngine.Object) null)
    {
      this.playerImages[0].gameObject.SetActive(this.townType == currentSceneSettings.townType);
      this.playerPopups[0].text = GameSave.CurrentCharacter.characterName;
      if (!currentSceneSettings.formalSceneName.IsNullOrWhitespace())
        this.playerPopups[0].description = this.atLocationStrings[(DayCycle.Day + (int) currentSceneSettings.formalSceneName[1]) % this.atLocationStrings.Count] + currentSceneSettings.formalSceneName;
    }
    else
      this.playerImages[0].gameObject.SetActive(false);
    if (GameManager.Multiplayer)
    {
      int num = 0;
      foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in NetworkLobbyManager.Instance.GamePlayers)
      {
        SceneSettings sceneSettings;
        if ((UnityEngine.Object) gamePlayer.Value != (UnityEngine.Object) null && (UnityEngine.Object) gamePlayer.Value.player != (UnityEngine.Object) Player.Instance && SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) gamePlayer.Value.scene, out sceneSettings) && (UnityEngine.Object) sceneSettings != (UnityEngine.Object) null)
        {
          this.playerImages[num + 1].gameObject.SetActive(this.townType == sceneSettings.townType);
          this.playerPopups[num + 1].text = gamePlayer.Value.playerName;
          if (!sceneSettings.formalSceneName.IsNullOrWhitespace())
            this.playerPopups[num + 1].description = this.atLocationStrings[(num + DayCycle.Day + (int) sceneSettings.formalSceneName[1]) % this.atLocationStrings.Count] + sceneSettings.formalSceneName;
        }
        else
          this.playerImages[num + 1].gameObject.SetActive(false);
        ++num;
      }
      for (int index = num; index < this.playerImages.Count; ++index)
        this.playerImages[index].gameObject.SetActive(false);
      for (int index = NetworkLobbyManager.Instance.GamePlayers.Count + 1; index < this.playerImages.Count; ++index)
        this.playerImages[index].gameObject.SetActive(false);
    }
    else
    {
      for (int index = 1; index < this.playerImages.Count; ++index)
        this.playerImages[index].gameObject.SetActive(false);
    }
    this.nelvariMapButton.gameObject.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedNelvari"));
    this.withergateMapButton.gameObject.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedWithergate"));
    this.brinestoneMapButton.gameObject.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedBrinestone"));
    this.greatCityMapButton.gameObject.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGreatCity"));
  }

  private void UpdateNPCImagePositions(bool immediate)
  {
    foreach (Image npcImage in this.NPCImages)
      this.SetImagePosition(npcImage, this.GetNPCPosition(npcImage.name, npcImage), immediate);
    int index1 = 0;
    foreach (KeyValuePair<string, NPCAI> npc in SingletonBehaviour<NPCManager>.Instance._npcs)
    {
      if (!npc.Value.QuestToTurnIn.IsNullOrWhitespace())
      {
        QuestAsset quest = SingletonBehaviour<QuestManager>.Instance.GetQuest(npc.Value.QuestToTurnIn);
        if (!quest.hidden && Map.IsNPCActive(npc.Key))
        {
          Image npcQuestMaker = this.npcQuestMakers[index1];
          npcQuestMaker.gameObject.SetActive(true);
          npcQuestMaker.sprite = this.completeQuestSprite;
          npcQuestMaker.SetNativeSize();
          this.SetImagePosition(npcQuestMaker, this.GetNPCPosition(npc.Key, npcQuestMaker), immediate);
          SceneSettings sceneSettings;
          string str = SceneSettingsManager.Instance.sceneNameDictionary.TryGetValue(npc.Value.Scene, out sceneSettings) ? sceneSettings.formalSceneName : npc.Value.Scene;
          Popup component = npcQuestMaker.GetComponent<Popup>();
          component.text = "Complete Quest";
          component.description = $"Turn in {quest.LocalizedQuestName} to {npc.Value.LocalizedActualNPCName} at {str}";
          ++index1;
          npcQuestMaker.gameObject.SetActive(SceneSettingsManager.Instance.sceneNameDictionary.ContainsKey(npc.Value.Scene) && SceneSettingsManager.Instance.sceneNameDictionary[npc.Value.Scene].townType == this.townType);
        }
      }
      else if (!npc.Value.localizedDialogueTree.CurrentQuest.IsNullOrWhitespace() && Map.IsNPCActive(npc.Key))
      {
        Image npcQuestMaker = this.npcQuestMakers[index1];
        npcQuestMaker.gameObject.SetActive(true);
        npcQuestMaker.sprite = this.availableQuestSprite;
        npcQuestMaker.SetNativeSize();
        this.SetImagePosition(npcQuestMaker, this.GetNPCPosition(npc.Key, npcQuestMaker), immediate);
        SceneSettings sceneSettings;
        string str = SceneSettingsManager.Instance.sceneNameDictionary.TryGetValue(npc.Value.Scene, out sceneSettings) ? sceneSettings.formalSceneName : npc.Value.Scene;
        Popup component = npcQuestMaker.GetComponent<Popup>();
        component.text = "Available Quest";
        component.description = $"{SingletonBehaviour<QuestManager>.Instance.GetQuest(npc.Value.localizedDialogueTree.CurrentQuest).LocalizedQuestName} quest available from {npc.Value.LocalizedActualNPCName} at {str}";
        ++index1;
        npcQuestMaker.gameObject.SetActive(SceneSettingsManager.Instance.sceneNameDictionary.ContainsKey(npc.Value.Scene) && SceneSettingsManager.Instance.sceneNameDictionary[npc.Value.Scene].townType == this.townType);
      }
    }
    if ((bool) (UnityEngine.Object) Player.Instance)
    {
      foreach (KeyValuePair<string, QuestBundle> keyValuePair in Player.Instance.QuestList.questLog)
      {
        QuestAsset questAsset = keyValuePair.Value.quest.questAsset;
        if (questAsset.showTurnInOnMap && Player.Instance.QuestList.HasQuestAndCompletedQuest(questAsset.name))
        {
          Image npcQuestMaker = this.npcQuestMakers[index1];
          npcQuestMaker.gameObject.SetActive(true);
          npcQuestMaker.sprite = this.completeQuestSprite;
          npcQuestMaker.SetNativeSize();
          this.SetImagePosition(npcQuestMaker, this.GetPosition(questAsset.turnInMap, questAsset.turnInLocation, npcQuestMaker), immediate);
          SceneSettings sceneSettings;
          string str = SceneSettingsManager.Instance.sceneNameDictionary.TryGetValue(questAsset.turnInMap, out sceneSettings) ? sceneSettings.formalSceneName : questAsset.turnInMap;
          Popup component = npcQuestMaker.GetComponent<Popup>();
          component.text = "Quest Turn In";
          component.description = $"Turn in {questAsset.LocalizedQuestName} at {str}";
          ++index1;
          npcQuestMaker.gameObject.SetActive(SceneSettingsManager.Instance.sceneNameDictionary.ContainsKey(questAsset.turnInMap) && SceneSettingsManager.Instance.sceneNameDictionary[questAsset.turnInMap].townType == this.townType);
        }
      }
    }
    for (int index2 = index1; index2 < this.npcQuestMakers.Count; ++index2)
      this.npcQuestMakers[index2].gameObject.SetActive(false);
  }

  private static bool IsNPCActive(string npcName)
  {
    NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(npcName);
    bool flag = true;
    if (realNpc.ShopKeeper)
    {
      if ((DayCycle.MonthDay - 1) / 14 == 0)
      {
        if (realNpc.ActualNPCName.Equals("Romana") || realNpc.ActualNPCName.Equals("Kelsey"))
          flag = false;
      }
      else if (realNpc.ActualNPCName.Equals("Scott") || realNpc.ActualNPCName.Equals("Rex"))
        flag = false;
    }
    return flag;
  }

  private void UpdatePlayerImagePosition(bool immediate)
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    this.SetImagePosition(this.playerImages[0], this.GetPlayerPosition(this.playerImages[0], Player.Instance.transform.position, ScenePortalManager.ActiveSceneName), immediate);
    if (!GameManager.Multiplayer)
      return;
    int num = 0;
    foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in NetworkLobbyManager.Instance.GamePlayers)
    {
      SceneSettings sceneSettings;
      if ((UnityEngine.Object) gamePlayer.Value != (UnityEngine.Object) null && (UnityEngine.Object) gamePlayer.Value.player != (UnityEngine.Object) Player.Instance && SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) gamePlayer.Value.scene, out sceneSettings))
        this.SetImagePosition(this.playerImages[num + 1], this.GetPlayerPosition(this.playerImages[num + 1], gamePlayer.Value.player.transform.position, sceneSettings.sceneName), immediate);
      ++num;
    }
  }

  public void Initialize()
  {
    this.originalPosition = (Vector2) this.mapImage.localPosition;
    this.originalParent = this.mapImage.parent;
    this.InitializeMap();
    this.RetractMap();
    this.locationDescriptionPanel.SetActive(false);
    this.locationNamesPanel.gameObject.SetActive(true);
    this.locationScrollView.SetActive(true);
    this.descriptionScrollView.SetActive(false);
  }

  public void SetToSunHaven() => this.SetTownType(TownType.SunHaven);

  public void SetToNelvari() => this.SetTownType(TownType.Nelvari);

  public void SetToWithergate() => this.SetTownType(TownType.Withergate);

  public void SetToBrinestone() => this.SetTownType(TownType.BrinestoneDeeps);

  public void SetToGreatCity() => this.SetTownType(TownType.GreatCity);

  public void SetTownType(TownType townType)
  {
    this.townType = townType;
    this.mapBackgroundImage.sprite = this.townSprites2[townType];
    this.ResetSize();
    foreach (KeyValuePair<TownType, GameObject> keyValuePair in (Dictionary<TownType, GameObject>) this.townNPCs2)
      keyValuePair.Value.SetActive(keyValuePair.Key == townType);
    foreach (Component playerImage in this.playerImages)
      playerImage.transform.SetParent(this.townNPCs2[townType].transform);
    this.locationNamesPanel.DestroyChildren();
    List<MapImage> mapImageList;
    switch (townType)
    {
      case TownType.Withergate:
        mapImageList = this.withergateMapImages;
        break;
      case TownType.Nelvari:
        mapImageList = this.nelvariMapImages;
        break;
      case TownType.BrinestoneDeeps:
        mapImageList = this.brinestoneMapImages;
        break;
      case TownType.GreatCity:
        mapImageList = new List<MapImage>((IEnumerable<MapImage>) this.greatCityMapImages);
        bool progressBoolCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedThorian");
        if (progressBoolCharacter && (UnityEngine.Object) this.thorianHouse != (UnityEngine.Object) null)
        {
          mapImageList.Add(this.thorianHouse);
          break;
        }
        if (!progressBoolCharacter && (UnityEngine.Object) this.abandonedApartment != (UnityEngine.Object) null)
        {
          mapImageList.Add(this.abandonedApartment);
          break;
        }
        break;
      default:
        mapImageList = this.sunHavenMapImages;
        break;
    }
    for (int index = 0; index < mapImageList.Count; ++index)
    {
      MapImage mapImage = mapImageList[index];
      LocationName locationName = UnityEngine.Object.Instantiate<LocationName>(this.locationPrefab, this.locationNamesPanel);
      locationName.Initialize(mapImage);
      if (index == 9)
        this.rightButton.navigation = this.rightButton.navigation with
        {
          selectOnRight = locationName.GetComponent<Selectable>()
        };
    }
    ZoomInOutOnScroll componentInChildren = this.GetComponentInChildren<ZoomInOutOnScroll>();
    switch (townType)
    {
      case TownType.SunHaven:
        componentInChildren.SetZoomLevels(new float[8]
        {
          0.4f,
          0.5f,
          0.6666667f,
          0.75f,
          1f,
          1.25f,
          1.5f,
          1.75f
        }, 4);
        break;
      case TownType.Withergate:
        componentInChildren.SetZoomLevels(new float[5]
        {
          0.75f,
          1f,
          1.25f,
          1.5f,
          1.75f
        }, 1);
        break;
      case TownType.Nelvari:
        componentInChildren.SetZoomLevels(new float[5]
        {
          0.75f,
          1f,
          1.25f,
          1.5f,
          1.75f
        }, 1);
        break;
      case TownType.BrinestoneDeeps:
        componentInChildren.SetZoomLevels(new float[8]
        {
          0.4f,
          0.5f,
          0.6666667f,
          0.75f,
          1f,
          1.25f,
          1.5f,
          1.75f
        }, 4);
        break;
      case TownType.GreatCity:
        componentInChildren.SetZoomLevels(new float[8]
        {
          0.4f,
          0.5f,
          0.6666667f,
          0.75f,
          1f,
          1.25f,
          1.5f,
          1.75f
        }, 4);
        break;
    }
  }

  private void ResetSize()
  {
    if (!(bool) (UnityEngine.Object) this.originalParent)
      return;
    this.mapBackgroundImage.SetNativeSize();
    ((RectTransform) this.originalParent).sizeDelta = this.mapBackgroundImage.GetComponent<RectTransform>().sizeDelta;
    this.mapImage.localPosition = Vector3.zero;
  }

  public void ExpandMap()
  {
    this.mapImage.localPosition = Vector3.zero;
    this.mapImage.parent = this.expandedMapHolder;
    this.expandButton.onClick.RemoveAllListeners();
    this.expandButton.onClick.AddListener(new UnityAction(this.RetractMap));
    this.mapExtensionButtonImage.sprite = this.mapShrinkButtonSprite;
  }

  public void RetractMap()
  {
    this.mapImage.parent = this.originalParent;
    this.mapImage.localPosition = Vector3.zero;
    this.expandButton.onClick.RemoveAllListeners();
    this.expandButton.onClick.AddListener(new UnityAction(this.ExpandMap));
    this.mapExtensionButtonImage.sprite = this.mapExpandButtonSprite;
  }

  public void OpenLocation(string text, LocationName location)
  {
    this.locationDescriptionTMP.text = text;
    this.locationDescriptionPanel.SetActive(true);
    this.locationNamesPanel.gameObject.SetActive(false);
    this.locationScrollView.SetActive(false);
    this.descriptionScrollView.SetActive(true);
    this.rightButton.navigation = this.rightButton.navigation with
    {
      selectOnRight = (Selectable) this.closeMapDescriptionButton
    };
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    EventSystem.current.SetSelectedGameObject(this.closeMapDescriptionButton.gameObject);
    this.prevLocation = location;
  }

  public void CloseLocation()
  {
    this.locationDescriptionPanel.SetActive(false);
    this.locationNamesPanel.gameObject.SetActive(true);
    this.locationScrollView.SetActive(true);
    this.descriptionScrollView.SetActive(false);
    this.rightButton.navigation = this.rightButton.navigation with
    {
      selectOnRight = this.locationNamesPanel.GetChild(9).GetComponent<Selectable>()
    };
    if ((UnityEngine.Object) this.prevLocation != (UnityEngine.Object) null)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.prevLocation.gameObject);
    }
    this.prevLocation = (LocationName) null;
  }

  private void InitializeMap()
  {
    this.currentLocationCounts.Clear();
    this.SetTownType((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null ? SceneSettingsManager.Instance.GetCurrentSceneSettings.townType : this.townType);
    this.UpdateNPCImagePositions(true);
    this.UpdatePlayerImagePosition(true);
    this.OpenToMapImage((RectTransform) this.playerImages[0].transform);
  }

  private void SetImagePosition(Image image, Vector2 position, bool immediate)
  {
    image.gameObject.SetActive((double) position.x > -1000.0);
    Vector2 key = new Vector2((float) (int) position.x, (float) (int) position.y);
    int num;
    Vector3 b = (Vector3) (this.currentLocationCounts.TryGetValue(key, out num) ? position + new Vector2(0.0f, (float) (8 * num)) : position);
    if (immediate || (double) (image.transform.localPosition - b).magnitude > 30.0)
      image.transform.localPosition = b;
    else
      image.transform.localPosition = Vector3.Lerp(image.transform.localPosition, b, Time.unscaledDeltaTime * 5f);
    if (this.currentLocationCounts.ContainsKey(key))
      this.currentLocationCounts[key]++;
    else
      this.currentLocationCounts[key] = 1;
  }

  private Vector2 GetNPCPosition(string npcName, Image npcImage)
  {
    NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(npcName);
    if ((bool) (UnityEngine.Object) realNpc)
      return this.GetPosition(realNpc.Scene, (Vector2) realNpc.transform.position, npcImage);
    npcImage.enabled = false;
    return -Vector2.one * 10000f;
  }

  private Vector2 GetPlayerPosition(Image playerImage, Vector3 position, string sceneName)
  {
    return GameManager.SceneTransitioning ? (Vector2) playerImage.transform.localPosition : this.GetPosition(sceneName, (Vector2) position, playerImage);
  }

  private Vector2 GetPosition(string scene, Vector2 position, Image npcImage)
  {
    npcImage.enabled = true;
    if ((double) position.x <= -1000.0)
      return new Vector2(-1001f, 0.0f);
    switch (scene)
    {
      case "2playerfarm":
        return new Vector2((float) ((double) position.x * 1.5840978622436523 - 764.8626708984375), (float) ((double) position.y * 1.7493184804916382 - 290.5657958984375));
      case "Anne":
        return new Vector2(131.2f, 77.9f);
      case "ApartmentSewer":
        return new Vector2(-12.1f, -87f);
      case "Aquarium":
      case "CulturalMuseum":
      case "MiningMuseum":
      case "MuseumEntrance":
        return new Vector2(28.1f, 40.1f);
      case "Bakery":
        return new Vector2(-239.6f, 70f);
      case "Barracks":
        return new Vector2(-84.76f, 143.8f);
      case "BeachHuntingGround1":
        return new Vector2(-107.8f, -228.3f);
      case "BeachHuntingGround2":
        return new Vector2(167.9f, -248.1f);
      case "BeachHuntingGround3":
        return new Vector2(255.4f, -215.2f);
      case "BeachRevamp":
        return new Vector2((float) ((double) position.x * 1.9171600341796875 - 236.97990417480469), (float) ((double) position.y * 1.5755000114440918 - 348.026611328125));
      case "BeachTransition":
        return new Vector2((float) ((double) position.x * 1.9892460107803345 - 270.29888916015625), (float) ((double) position.y * 1.6735579967498779 - 340.31890869140625));
      case "BigBridge":
        return new Vector2(130.9f, 4.9f);
      case "Blacksmith":
        return new Vector2(123.4f, -35f);
      case "Cafe":
        return new Vector2(34.46f, 155.63f);
      case "Catherine":
        return new Vector2(-92.4f, -96.1f);
      case "Claude":
        return new Vector2(-166f, 184.9f);
      case "ClaudeBackyard":
        return new Vector2((float) ((double) position.x * 1.849882960319519 - 326.09539794921875), (float) ((double) position.y * 1.1034389734268188 - -121.12539672851563));
      case "Clothingstore":
        return new Vector2(-68.1f, 47.2f);
      case "Darius":
        return new Vector2(82.4f, 161.8f);
      case "Donovan":
        return new Vector2(-102.1f, -75.9f);
      case "DonovanFrontEntrance":
        return new Vector2(-102.1f, -75.9f);
      case "Dynus":
        return new Vector2(100.4f, 242.8f);
      case "DynusAltar":
        return new Vector2((float) ((double) position.x * 1.9246300458908081 - 282.43350219726563), (float) ((double) position.y * 0.86271941661834717 - -114.49109649658203));
      case "Elyssia":
        return new Vector2(85.4f, 414.8f);
      case "Fishingstore":
        return new Vector2(-13.98f, -264.03f);
      case "ForestA":
        return new Vector2((float) ((double) position.x * 1.9545669555664063 - 873.76202392578125), (float) ((double) position.y * 1.3315689563751221 - 515.13751220703125));
      case "GCDockDistrict":
        return new Vector2((float) ((double) position.x * 2.2691600322723389 - 1760.154052734375), (float) ((double) position.y * 1.7415659427642822 - 806.023681640625));
      case "GCInteriorBookStore":
        return new Vector2(179.9f, -31.7f);
      case "GCInteriorCafe":
        return new Vector2(-68.2f, -27f);
      case "GCInteriorClothingStore":
        return new Vector2(-19.6f, 52.9f);
      case "GCInteriorFlorist":
        return new Vector2(122.1f, 71.1f);
      case "GCInteriorGeneralStore":
        return new Vector2(78.1f, 59.8f);
      case "GCInteriorGrandMetro":
        return new Vector2(-296.1f, -157.3f);
      case "GCInteriorInnLobby":
        return new Vector2(-6.2f, -251.7f);
      case "GCInteriorMageInnLobby":
        return new Vector2(86.2f, 391.7f);
      case "GCInteriorPotionStore":
        return new Vector2(227.2f, 75.2f);
      case "GCInteriorToyStore":
        return new Vector2(-92.9f, -187.4f);
      case "GCInteriorWeaponShop":
        return new Vector2(148.6f, 396.5f);
      case "GCMageDistrict":
        return new Vector2((float) ((double) position.x * 2.2957849502563477 - 1602.123046875), (float) ((double) position.y * 1.5993169546127319 - 874.7144775390625));
      case "GCMainDistrict":
        return new Vector2((float) ((double) position.x * 2.28151798248291 - 1244.449951171875), (float) ((double) position.y * 1.7167890071868896 - 898.822021484375));
      case "GCMainDistrictApartmentExterior":
        return new Vector2((float) ((double) position.x * 2.2583169937133789 - 1064.1920166015625), (float) ((double) position.y * 1.6198099851608276 - 679.65972900390625));
      case "GCMainDistrictEasternMarket":
        return new Vector2((float) ((double) position.x * 2.366887092590332 - 1469.85302734375), (float) ((double) position.y * 1.6126630306243896 - 808.35711669921875));
      case "GCMainDistrictNorth":
        return new Vector2((float) ((double) position.x * 2.3107130527496338 - 1109.489013671875), (float) ((double) position.y * 1.7705080509185791 - 1166.5810546875));
      case "GCMainDistrictPlayerApartment":
        return new Vector2(-2.2f, -202.5f);
      case "GCMainElevator":
        return new Vector2(-337.4f, -182.7f);
      case "GCMainElevatorEntrance":
        return new Vector2(-337.4f, -182.7f);
      case "GCMainTrainStation":
        return new Vector2(-337.4f, -182.7f);
      case "GCMainTrainStationTransition":
        return new Vector2(-337.4f, -182.7f);
      case "GCTrainInteriorEntrance":
        return new Vector2((float) ((double) position.x * 2.2629930973052979 - 1263.6920166015625), (float) ((double) position.y * 1.5339460372924805 - 810.026611328125));
      case "GeneralStore":
        return new Vector2(-67.02f, -34.56f);
      case "GrandTreeEntrance1":
        return new Vector2((float) ((double) position.x * 1.8695709705352783 - 559.8624267578125), (float) ((double) position.y * 1.0434050559997559 - 236.87649536132813));
      case "GrandTreeInteriorLevel1":
        return new Vector2(-27.3f, 40.8f);
      case "GrandTreeInteriorLevel2":
        return new Vector2(-27.3f, 40.8f);
      case "GrandTreeInteriorTopLevel":
        return new Vector2(-27.3f, 40.8f);
      case "Greenhouse_Fall":
      case "Greenhouse_Spring":
      case "Greenhouse_Summer":
      case "Greenhouse_Winter":
      case "Tier1Barn0":
      case "Tier1Barn1":
      case "Tier1Barn2":
      case "Tier1Barn3":
      case "Tier1Coop0":
      case "Tier1Coop1":
      case "Tier1Coop2":
      case "Tier1Coop3":
      case "Tier1Garden0":
      case "Tier1Garden1":
      case "Tier1Garden2":
      case "Tier1Garden3":
      case "Tier1House0":
      case "Tier1House1":
      case "Tier1House2":
      case "Tier1House3":
      case "Tier1House4":
      case "Tier1House5":
      case "Tier1House6":
      case "Tier1House7":
      case "Tier1NelvariWorkshop0":
      case "Tier1NelvariWorkshop1":
      case "Tier1NelvariWorkshop2":
      case "Tier1NelvariWorkshop3":
      case "Tier1Shed0":
      case "Tier1Shed1":
      case "Tier1Shed10":
      case "Tier1Shed11":
      case "Tier1Shed2":
      case "Tier1Shed3":
      case "Tier1Shed4":
      case "Tier1Shed5":
      case "Tier1Shed6":
      case "Tier1Shed7":
      case "Tier1Shed8":
      case "Tier1Shed9":
      case "Tier1WithergateWorkshop0":
      case "Tier1WithergateWorkshop1":
      case "Tier1WithergateWorkshop2":
      case "Tier1WithergateWorkshop3":
      case "Tier1Workshop0":
      case "Tier1Workshop1":
      case "Tier1Workshop2":
      case "Tier1Workshop3":
      case "Tier2House0":
      case "Tier2House1":
      case "Tier2House2":
      case "Tier2House3":
      case "Tier2House4":
      case "Tier2House5":
      case "Tier2House6":
      case "Tier2House7":
      case "Tier3House0":
      case "Tier3House1":
      case "Tier3House2":
      case "Tier3House3":
      case "Tier3House4":
      case "Tier3House5":
      case "Tier3House6":
      case "Tier3House7":
        return new Vector2(-225f, -54.7f);
      case "HerbStore":
        return new Vector2(-39.4f, -35.04f);
      case "Hospital":
        return new Vector2(-80.67f, -4.95f);
      case "HouseCustomizationStore":
        return new Vector2(-5.4f, 153.7f);
      case "Iris":
        return new Vector2(-47f, -1.6f);
      case "Jun":
        return new Vector2(-234.3f, 136.6f);
      case "Kai":
        return new Vector2(128.5f, -245.7f);
      case "Karish":
        return new Vector2(-90.5f, 238.2f);
      case "KarishExterior":
        return new Vector2((float) ((double) position.x * 1.8336440324783325 - 450.67550659179688), (float) ((double) position.y * 1.4317699670791626 - 37.007869720458984));
      case "KarishHideout":
        return new Vector2(25.3f, -8.8f);
      case "KarishHideoutExterior":
        return new Vector2((float) ((double) position.x * 1.9465800523757935 - 187.38900756835938), (float) ((double) position.y * 1.2941950559616089 - 434.1051025390625));
      case "Kitty":
        return new Vector2(-179.1f, 42.2f);
      case "KittyAnimalFoodStoreInterior":
        return new Vector2(-154.94f, 40.32f);
      case "Leftoffarm":
        return new Vector2(-330.14f, -99.95f);
      case "Liam":
        return new Vector2(-239.6f, 70f);
      case "Library":
        return new Vector2(34.62f, -3.46f);
      case "Lucia":
        return new Vector2(-149.3f, 76.9f);
      case "Lucius":
        return new Vector2(51.1f, 140.6f);
      case "LuciusExterior":
        return new Vector2(55.7f, 119.8f);
      case "Lynn":
        return new Vector2(-30.55f, -63.39f);
      case "Miyeon":
        return new Vector2(65.6f, 239.9f);
      case "MiyeonEntrance":
        return new Vector2(66.3f, 193f);
      case "MiyeonExterior":
        return new Vector2(61f, 223.3f);
      case "MiyeonTransition":
        return new Vector2(30.3f, 177.2f);
      case "Nathaniel":
        return new Vector2(-84.76f, 145.8f);
      case "NelVari6":
        return new Vector2((float) ((double) position.x * 2.0703670978546143 - 708.40582275390625), (float) ((double) position.y * 1.7071880102157593 - 401.61639404296875));
      case "NelvariCapeStore":
        return new Vector2(3.8f, -97.3f);
      case "NelvariClothingStore":
        return new Vector2(-1f, -134.6f);
      case "NelvariCrossbowStore":
        return new Vector2(-24.3f, -145.3f);
      case "NelvariFarm":
        return new Vector2(-180.5f, -207.9f);
      case "NelvariFarmTransition":
        return new Vector2(-131.2f, -192.4f);
      case "NelvariGeneralStore":
        return new Vector2(-76f, -142.2f);
      case "NelvariMineHub":
        return new Vector2((float) ((double) position.x * 2.5309638977050781 - 100.23149871826172), (float) ((double) position.y * 1.4321939945220947 - 370.53720092773438));
      case "NelvariMinesEntrance":
        return new Vector2(76.9f, -97.8f);
      case "NelvariMinesTransition":
        return new Vector2((float) ((double) position.x * 3.4038031101226807 - 368.52780151367188), (float) ((double) position.y * 2.2413959503173828 - 475.18499755859375));
      case "NelvariMountStore":
        return new Vector2(-70.6f, -75.3f);
      case "NelvariPetStore":
        return new Vector2(-13.7f, -65.5f);
      case "NelvariPlayerHouse":
        return new Vector2(-197.06f, -188.18f);
      case "Nivara":
        return new Vector2((float) ((double) position.x * 2.4227221012115479 - 304.53579711914063), (float) ((double) position.y * 1.0588469505310059 - 145.50759887695313));
      case "NivaraTransition":
        return new Vector2((float) ((double) position.x * 2.2148990631103516 - 282.8319091796875), (float) ((double) position.y * 1.2787519693374634 - 222.5758056640625));
      case "NorthTownCenter":
        return new Vector2((float) ((double) position.x * 1.966202974319458 - 278.45651245117188), (float) ((double) position.y * 1.5399609804153442 - 73.626747131347656));
      case "Orchard":
        return new Vector2((float) ((double) position.x * 2.1295239925384521 - 203.10519409179688), (float) ((double) position.y * 1.7038439512252808 - 415.19601440429688));
      case "PetStore":
        return new Vector2(19.73f, 124.97f);
      case "PlayerApartmentHall":
        return new Vector2(-12.1f, -87f);
      case "Pod":
        return new Vector2(-64.8f, -72.77f);
      case "Quarry":
        return new Vector2((float) ((double) position.x * 1.7368769645690918 - 48.177761077880859), (float) ((double) position.y * 1.4437639713287354 - 222.02679443359375));
      case "QuarryTransition":
        return new Vector2(56.5f, -77f);
      case "Recordstore":
        return new Vector2(-9f, 124.7f);
      case "RightOfTownCenter1":
        return new Vector2((float) ((double) position.x * 2.2668240070343018 - 228.085693359375), (float) ((double) position.y * 1.5848000049591064 - 236.45530700683594));
      case "RightOutskirts":
        return new Vector2((float) ((double) position.x * 1.7921789884567261 - 32.569881439208984), (float) ((double) position.y * 1.590831995010376 - 69.5964126586914));
      case "Salon":
        return new Vector2(-88.19f, 48.15f);
      case "Sewer":
        return new Vector2(-29.7f, -325.9f);
      case "Shang":
      case "ShangBrig":
      case "ShangGalley":
        return new Vector2(10.2f, -301.8f);
      case "SunHavenSewer":
        return new Vector2(130f, 154.7f);
      case "Tavern":
        return new Vector2(164.51f, 76.28f);
      case "Thorian":
        return new Vector2(-86.9f, -399.7f);
      case "ThorianVault":
        return new Vector2(-20.1f, -419.4f);
      case "ThroneRoom":
        return new Vector2(100.3f, 163.4f);
      case "Topi":
        return new Vector2(-83.7f, -66f);
      case "Town10":
        return new Vector2((float) ((double) position.x * 2.1274240016937256 - 594.31427001953125), (float) ((double) position.y * 1.542078971862793 - 426.23721313476563));
      case "Town10NorthEntrance":
        return new Vector2((float) ((double) position.x * 1.7434600591659546 - 250.06320190429688), (float) ((double) position.y * 1.3181940317153931 - 22.174570083618164));
      case "Town10NorthEntrance1":
        return new Vector2((float) ((double) position.x * 1.8622260093688965 - 316.08221435546875), (float) ((double) position.y * 1.6901350021362305 - 106.93119812011719));
      case "Town9northentrance":
        return new Vector2(46.3f, 41.6f);
      case "Townhall":
        return new Vector2(-23.54f, 76.39f);
      case "UnderwaterArmorShop":
        return new Vector2(190f, 33.3f);
      case "UnderwaterBossArena":
        return new Vector2(479.9f, 193.5f);
      case "UnderwaterCity":
        return new Vector2((float) ((double) position.x * 2.1174581050872803 - 386.18881225585938), (float) ((double) position.y * 1.4488979578018188 - 508.69039916992188));
      case "UnderwaterClamArea":
        return new Vector2((float) ((double) position.x * 2.4325780868530273 - 1410.5660400390625), (float) ((double) position.y * 1.7107150554656982 - 510.20098876953125));
      case "UnderwaterFactoryExterior":
        return new Vector2((float) ((double) position.x * 2.0026850700378418 - 873.60382080078125), (float) ((double) position.y * 1.5173059701919556 - 100.31369781494141));
      case "UnderwaterFactoryInteriorBottomFloor":
        return new Vector2(-42.2f, 132.9f);
      case "UnderwaterFactoryInteriorTopFloor":
        return new Vector2(-42.2f, 132.9f);
      case "UnderwaterForest1":
        return new Vector2((float) ((double) position.x * 2.7249770164489746 - 1334.654052734375), (float) ((double) position.y * 1.8421800136566162 - 620.8126220703125));
      case "UnderwaterForest2":
        return new Vector2((float) ((double) position.x * 2.4508259296417236 - 139.10629272460938), (float) ((double) position.y * 1.7841869592666626 - 854.38677978515625));
      case "UnderwaterGeneralStore":
        return new Vector2(96.6f, 30.4f);
      case "UnderwaterGrotto":
        return new Vector2((float) ((double) position.x * 2.2050778865814209 - 476.73699951171875), (float) ((double) position.y * 1.4951690435409546 - 532.846923828125));
      case "UnderwaterGrottoEntrance":
        return new Vector2((float) ((double) position.x * 2.2120480537414551 - 461.04031372070313), (float) ((double) position.y * 1.5385409593582153 - 554.83831787109375));
      case "UnderwaterGrottoTransition":
        return new Vector2((float) ((double) position.x * 2.1764609813690186 - 606.15618896484375), (float) ((double) position.y * 1.5287419557571411 - 484.67379760742188));
      case "UnderwaterPalaceExterior":
        return new Vector2((float) ((double) position.x * 1.9694219827651978 - 320.6588134765625), (float) ((double) position.y * 1.4675710201263428 - 504.63290405273438));
      case "UnderwaterPalaceInterior":
        return new Vector2(201.4f, 234.4f);
      case "UnderwaterPalaceJail":
        return new Vector2(215.7f, 232.2f);
      case "UnderwaterStaffShop":
        return new Vector2(119.6f, 30.4f);
      case "UnderwaterTavern":
        return new Vector2(98.1f, 119.9f);
      case "UnderwaterWhirlpool":
        return new Vector2((float) ((double) position.x * 2.5777649879455566 - 1237.6109619140625), (float) ((double) position.y * 1.7971769571304321 - 604.22900390625));
      case "VaanInterior":
        return new Vector2(28.9f, 13.1f);
      case "Vivi":
        return new Vector2(220.9f, 96.2f);
      case "Wesley":
        return new Vector2(-54.1f, 22.1f);
      case "WheatFieldRevamp":
        return new Vector2((float) ((double) position.x * 2.2014379501342773 - 670.6630859375), (float) ((double) position.y * 1.622642993927002 - 376.0906982421875));
      case "WithergateCarnival6":
        return new Vector2((float) ((double) position.x * 1.6987830400466919 - 385.65478515625), (float) ((double) position.y * 0.96958917379379272 - 142.33810424804688));
      case "WithergateCarnivalTent":
        return new Vector2(-23.5f, -16.4f);
      case "WithergateCastleFoyer":
        return new Vector2(100.3f, 153.6f);
      case "WithergateCastleHallway":
        return new Vector2(100.3f, 163.4f);
      case "WithergateDowntown":
        return new Vector2((float) ((double) position.x * 2.5171210765838623 - 372.3179931640625), (float) ((double) position.y * 2.0210239887237549 - 369.71279907226563));
      case "WithergateGeneralStore":
        return new Vector2(-16.4f, -194.6f);
      case "WithergateHatStore":
        return new Vector2(2.3f, -162.8f);
      case "WithergateMidtown":
        return new Vector2((float) ((double) position.x * 1.9746880531311035 - 176.55470275878906), (float) ((double) position.y * 1.7547160387039185 - 412.89389038085938));
      case "WithergateOutskirts":
        return new Vector2((float) ((double) position.x * 1.711732029914856 - 239.47129821777344), (float) ((double) position.y * 1.3382500410079956 - 442.085205078125));
      case "WithergatePetStore":
        return new Vector2(35.5f, -161.1f);
      case "WithergatePlayerApartment":
        return new Vector2(-12.1f, -87f);
      case "WithergatePlayerApartmentFoyer":
        return new Vector2(-12.1f, -87f);
      case "WithergateRooftopExploration":
        return new Vector2(-12.1f, -87f);
      case "WithergateRooftopFarm":
        return new Vector2(-12.1f, -87f);
      case "WithergateRooftopTreasure":
        return new Vector2(-12.1f, -87f);
      case "WithergateSideEntrance1":
        return new Vector2((float) ((double) position.x * 2.1942000389099121 - 722.4541015625), (float) ((double) position.y * 2.1252119541168213 - 364.43850708007813));
      case "WithergateStorage1":
        return new Vector2(113.4f, 176.7f);
      case "WithergateStorage2":
        return new Vector2(87.4f, 176.4f);
      case "WithergateSubway":
        return new Vector2(26f, -103.1f);
      case "WithergateTailorStore":
        return new Vector2(-40.8f, -161.1f);
      case "Withergatecastleentrance":
        return new Vector2((float) ((double) position.x * 1.9784209728240967 - 165.12030029296875), (float) ((double) position.y * 1.2064379453659058 - 128.78680419921875));
      case "Withergatecastletransition":
        return new Vector2((float) ((double) position.x * 2.8454940319061279 - 453.96438598632813), (float) ((double) position.y * 1.0723340511322021 - 114.56849670410156));
      case "Wornhardt":
        return new Vector2(19.8f, -151.7f);
      case "Xyla":
        return new Vector2(-12.1f, -87f);
      case "Zaria":
        return new Vector2(295f, 63.5f);
      default:
        npcImage.enabled = false;
        return -Vector2.one * 10000f;
    }
  }

  public void OpenToMapImage(RectTransform mapImage)
  {
    Canvas.ForceUpdateCanvases();
    Vector2 vector2 = (Vector2) this.mapScrollRect.transform.InverseTransformPoint(this.mapContent.position) - (Vector2) this.mapScrollRect.transform.InverseTransformPoint(mapImage.transform.position);
    this.mapContent.DOAnchorPos(new Vector2(vector2.x, vector2.y), 0.8f).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
  }

  public void Sort()
  {
    this.sunHavenMapImages.Sort((Comparison<MapImage>) ((image, image1) => image.name.CompareTo(image1.name)));
    this.withergateMapImages.Sort((Comparison<MapImage>) ((image, image1) => image.name.CompareTo(image1.name)));
    this.nelvariMapImages.Sort((Comparison<MapImage>) ((image, image1) => image.name.CompareTo(image1.name)));
    this.brinestoneMapImages.Sort((Comparison<MapImage>) ((image, image1) => image.name.CompareTo(image1.name)));
    this.greatCityMapImages.Sort((Comparison<MapImage>) ((image, image1) => image.name.CompareTo(image1.name)));
  }
}
