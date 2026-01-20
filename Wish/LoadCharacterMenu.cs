// Decompiled with JetBrains decompiler
// Type: Wish.LoadCharacterMenu
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LoadCharacterMenu : MonoBehaviour
{
  [Header("UI References")]
  [SerializeField]
  private Transform _characterSelectPanel;
  [SerializeField]
  private Transform _backupCharacterSelectPanel;
  [SerializeField]
  private Transform _characterSelectContent;
  [SerializeField]
  private Transform _backupCharacterSelectContent;
  [SerializeField]
  private GameObject _confirmationBox;
  [SerializeField]
  private TextMeshProUGUI _buttonTMP;
  [SerializeField]
  private TextMeshProUGUI _titleTMP;
  [Header("Prefabs")]
  [SerializeField]
  private SavePanel _savePanelPrefab;
  [SerializeField]
  private SavePanel _backupSavePanelPrefab;
  private int deleteIndex;
  private bool backups;
  private SavePanel prevSavePanel;
  [Header("Audio References")]
  [SerializeField]
  private AudioClip clickAudio;
  private static Dictionary<StatType, List<float>> statIncreaseDictionary = new Dictionary<StatType, List<float>>()
  {
    {
      StatType.Mana,
      new List<float>() { 1f, 1.25f, 1.75f, 2.5f, 3f }
    },
    {
      StatType.Health,
      new List<float>() { 1f, 1.25f, 1.75f, 2.5f, 3f }
    },
    {
      StatType.AttackDamage,
      new List<float>() { 0.5f, 1f, 1.5f, 2f, 2.5f }
    },
    {
      StatType.SpellDamage,
      new List<float>() { 1f, 2f, 3f, 4f, 5f }
    },
    {
      StatType.Defense,
      new List<float>() { 0.5f, 1f, 1.25f, 1.5f, 2f }
    },
    {
      StatType.HealthRegen,
      new List<float>() { 0.01f, 0.02f, 0.03f, 0.04f, 0.05f }
    },
    {
      StatType.ManaRegen,
      new List<float>() { 0.01f, 0.02f, 0.03f, 0.04f, 0.5f }
    },
    {
      StatType.Movespeed,
      new List<float>() { 0.005f, 0.01f, 0.015f, 0.02f, 0.025f }
    }
  };
  private string[] quests = new string[139]
  {
    "WelcomeToSunHaven1Quest",
    "WelcomeToSunHaven3Quest",
    "WelcomeToSunHaven4Quest",
    "WelcomeToSunHaven5Quest",
    "QuarryOrderQuest",
    "DealingWithADragon1Quest",
    "DealingWithADragon2Quest",
    "DealingWithADragon3Quest",
    "DealingWithADragon4Quest",
    "DealingWithADragon5Quest",
    "DealingWithADragon6Quest",
    "DealingWithADragon7Quest",
    "DealingWithADragon8Quest",
    "TheSunDragonsProtection0Quest",
    "TheSunDragonsProtection1Quest",
    "TheSunDragonsProtection2Quest",
    "TheSunDragonsProtection3Quest",
    "TheSunDragonsProtection4Quest",
    "TheSunDragonsProtection5Quest",
    "TheSunDragonsProtection6Quest",
    "TheSunDragonsProtection7Quest",
    "TheSunDragonsProtection8Quest",
    "TheSunDragonsProtection9Quest",
    "PathToNelvari1Quest",
    "PathToNelvari2Quest",
    "PathToNelvari3Quest",
    "PathToNelvari4Quest",
    "PathToNelvari5Quest",
    "PathToNelvari6Quest",
    "PathToNelvari7Quest",
    "PathToNelvari8Quest",
    "PathToNelvari9Quest",
    "PathToNelvari10Quest",
    "PathToNelvari11Quest",
    "PathToNelvari12Quest",
    "PathToNelvari13Quest",
    "PathToNelvari14Quest",
    "PathToNelvari15Quest",
    "PathToNelvari16Quest",
    "PathToNelvari17Quest",
    "PathToNelvari18Quest",
    "PathToNelvari19Quest",
    "PathToNelvari20Quest",
    "PathToNelvari21Quest",
    "PathToNelvari22Quest",
    "PathToNelvari23Quest",
    "PathToNelvari24Quest",
    "ANewHome1Quest",
    "ANewHome2Quest",
    "ANewHome3Quest",
    "ANewHome4Quest",
    "ANewHome5Quest",
    "TheWorldDragon1Quest",
    "TheWorldDragon2Quest",
    "TheWorldDragon3Quest",
    "TheWorldDragon4Quest",
    "TheWorldDragon5Quest",
    "TheWorldDragon6Quest",
    "TheWorldDragon7Quest",
    "TheWorldDragon8Quest",
    "NivarasLessonPerspective1Quest",
    "NivarasLessonPerspective2Quest",
    "NivarasLessonPerspective3Quest",
    "NivarasLessonPerspective4Quest",
    "NivarasLessonPerspective5Quest",
    "NivarasLessonPerspective6Quest",
    "NivarasLessonPerspective7Quest",
    "NivarasLessonCommonality1Quest",
    "NivarasLessonCommonality2Quest",
    "NivarasLessonCommonality3Quest",
    "NivarasLessonCommonality4Quest",
    "NivarasLessonCommonality5Quest",
    "NivarasLessonCommonality6Quest",
    "NivarasLessonCommonality7Quest",
    "NivarasLessonCommonality8Quest",
    "NivarasLessonGrowth1Quest",
    "NivarasLessonGrowth2Quest",
    "NivarasLessonGrowth3Quest",
    "NivarasLessonGrowth4Quest",
    "NewJourneyToWithergate1Quest",
    "NewJourneyToWithergate2Quest",
    "NewJourneyToWithergate3Quest",
    "NewJourneyToWithergate4Quest",
    "NewJourneyToWithergate5Quest",
    "NewJourneyToWithergate6Quest",
    "NewJourneyToWithergate7Quest",
    "NewJourneyToWithergate8Quest",
    "NewJourneyToWithergate9Quest",
    "NewJourneyToWithergate10Quest",
    "NewJourneyToWithergate11Quest",
    "NewJourneyToWithergate12Quest",
    "NewJourneyToWithergate13Quest",
    "NewJourneyToWithergate14Quest",
    "NewJourneyToWithergate15Quest",
    "NewJourneyToWithergate16Quest",
    "NewJourneyToWithergate17Quest",
    "NewJourneyToWithergate18Quest",
    "NewJourneyToWithergate19Quest",
    "NewJourneyToWithergate20Quest",
    "NewJourneyToWithergate21Quest",
    "UnwelcomeWelcoming1Quest",
    "UnwelcomeWelcoming2Quest",
    "UnwelcomeWelcoming3Quest",
    "UnwelcomeWelcoming4Quest",
    "TheKingsFavor1Quest",
    "TheKingsFavor2Quest",
    "TheKingsFavor3Quest",
    "TheKingsFavor4Quest",
    "TheKingsFavor5Quest",
    "TheKingsFavor6Quest",
    "TheKingsFavor8Quest",
    "TheKingsFavor9Quest",
    "TheKingsFavor10Quest",
    "TheKingsFavor11Quest",
    "TheKingsFavor12Quest",
    "ConfrontingDynus4Quest",
    "ConfrontingDynus5Quest",
    "ConfrontingDynus6Quest",
    "Daybreak2Quest",
    "PeaceWithWithergate1Quest",
    "PeaceWithWithergate2Quest",
    "PeaceWithWithergate3Quest",
    "PeaceWithWithergate4Quest",
    "PeaceWithWithergate5Quest",
    "PeaceWithWithergate6Quest",
    "PeaceWithWithergate7Quest",
    "PeaceWithWithergate8Quest",
    "FriendsToNelvari0Quest",
    "FriendsToNelvari1Quest",
    "FriendsToNelvari2Quest",
    "FriendsToNelvari3Quest",
    "FriendsToNelvari4Quest",
    "FriendsToNelvari5Quest",
    "FriendsToNelvari6Quest",
    "FriendsToNelvari7Quest",
    "AHerosHarvest2Quest",
    "AHerosHarvest3Quest",
    "AHerosHarvest4Quest",
    "AHerosHarvest5Quest"
  };
  private string[] daybreakQuests = new string[2]
  {
    "Daybreak1AQuest",
    "Daybreak1BQuest"
  };
  private string[] herosHarvest = new string[2]
  {
    "AHerosHarvest1AQuest",
    "AHerosHarvest1BQuest"
  };
  private string[] onYourOwn = new string[2]
  {
    "TheKingsFavor7AQuest",
    "TheKingsFavor7BQuest"
  };

  private void OnEnable() => this.SetupSavePanels();

  public void SwapSavePanels() => this.SetupSavePanels(!this.backups);

  public void SetupSavePanels(bool backUps = false)
  {
    this.backups = backUps;
    this._buttonTMP.text = backUps ? ScriptLocalization.Saves : ScriptLocalization.Backups;
    this._titleTMP.text = backUps ? ScriptLocalization.RestoreBackup : ScriptLocalization.LoadCharacter;
    Transform content = backUps ? this._backupCharacterSelectContent : this._characterSelectContent;
    SavePanel savePrefab = backUps ? this._backupSavePanelPrefab : this._savePanelPrefab;
    this._characterSelectPanel.gameObject.SetActive(!backUps);
    this._backupCharacterSelectPanel.gameObject.SetActive(backUps);
    this._confirmationBox.SetActive(false);
    foreach (Component component in content)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    this.prevSavePanel = (SavePanel) null;
    if (backUps)
      this.SetupBackupPanels(content, savePrefab);
    else
      this.SetupRegularSavePanels(content, savePrefab);
  }

  private void SetupRegularSavePanels(Transform content, SavePanel savePrefab)
  {
    List<GameSaveData> gameSaveDatas = SingletonBehaviour<GameSave>.Instance.Saves;
    for (int index1 = 0; index1 < gameSaveDatas.Count; ++index1)
    {
      int index = index1;
      DOVirtual.DelayedCall((float) ((double) index / 10.0 + 0.0099999997764825821), (TweenCallback) (() =>
      {
        SavePanel savePanel = (SavePanel) null;
        try
        {
          GameSaveData gameSaveData = gameSaveDatas[index];
          SavePanel instantiatedSavePanel = UnityEngine.Object.Instantiate<SavePanel>(savePrefab, content);
          savePanel = instantiatedSavePanel;
          if (index == 0)
            instantiatedSavePanel.selectButton.gameObject.AddComponent<SelectUIOnEnable>();
          instantiatedSavePanel.gameObject.SetActive(false);
          instantiatedSavePanel.SetupAsRegularPanel(gameSaveData, (Action) (() =>
          {
            if (this.gameObject.activeInHierarchy)
            {
              DOVirtual.DelayedCall(0.1f, (TweenCallback) (() =>
              {
                instantiatedSavePanel.gameObject.SetActive(true);
                instantiatedSavePanel.transform.UIPopupEnable(true);
              }));
            }
            else
            {
              instantiatedSavePanel.gameObject.SetActive(true);
              instantiatedSavePanel.transform.UIPopupEnable(true);
            }
          }));
          instantiatedSavePanel.selectButton.onClick.AddListener((UnityAction) (() =>
          {
            AudioManager.Instance.PlayAudio(this.clickAudio, 0.5f);
            DOVirtual.DelayedCall(0.075f, (TweenCallback) (() =>
            {
              SingletonBehaviour<GameSave>.Instance.LoadCharacter(index);
              if (GameManager.Multiplayer)
                MainMenuController.Instance.SelectCharacter();
              else
                MainMenuController.Instance.PlayGame(index);
            }));
          }));
          instantiatedSavePanel.deleteButton.onClick.AddListener((UnityAction) (() =>
          {
            this.deleteIndex = index;
            this._confirmationBox.SetActive(true);
            this._confirmationBox.GetComponentInChildren<TextMeshProUGUI>().text = $"{ScriptLocalization.DeleteSaveConfirmation} {gameSaveData.characterData.characterName}?";
          }));
          this.prevSavePanel = instantiatedSavePanel;
        }
        catch (Exception ex)
        {
          Debug.Log((object) gameSaveDatas[index].fileName);
          Debug.Log((object) ("The index issue:  " + index.ToString()));
          Debug.LogError((object) ex);
          if (!((UnityEngine.Object) savePanel != (UnityEngine.Object) null))
            return;
          DestroyUtilities.DestroyDebug((UnityEngine.Object) savePanel.gameObject);
        }
      }));
    }
  }

  private void SetupBackupPanels(Transform content, SavePanel savePrefab)
  {
    Dictionary<string, List<GameSaveData>> groupedBackupSaves = SingletonBehaviour<GameSave>.Instance.GetGroupedBackupSaves();
    int num = 0;
    foreach (List<GameSaveData> gameSaveDataList in groupedBackupSaves.Values)
    {
      List<GameSaveData> characterBackups = gameSaveDataList;
      int currentPanelIndex = num;
      DOVirtual.DelayedCall((float) ((double) currentPanelIndex / 10.0 + 0.0099999997764825821), (TweenCallback) (() =>
      {
        SavePanel savePanel = (SavePanel) null;
        try
        {
          SavePanel instantiatedSavePanel = UnityEngine.Object.Instantiate<SavePanel>(savePrefab, content);
          savePanel = instantiatedSavePanel;
          if (currentPanelIndex == 0)
            instantiatedSavePanel.selectButton.gameObject.AddComponent<SelectUIOnEnable>();
          instantiatedSavePanel.gameObject.SetActive(false);
          instantiatedSavePanel.SetupAsBackupPanel(characterBackups, (Action) (() =>
          {
            if (this.gameObject.activeInHierarchy)
            {
              DOVirtual.DelayedCall(0.1f, (TweenCallback) (() =>
              {
                instantiatedSavePanel.gameObject.SetActive(true);
                instantiatedSavePanel.transform.UIPopupEnable(true);
              }));
            }
            else
            {
              instantiatedSavePanel.gameObject.SetActive(true);
              instantiatedSavePanel.transform.UIPopupEnable(true);
            }
          }));
          instantiatedSavePanel.restoreButton.onClick.AddListener((UnityAction) (() =>
          {
            GameSaveData currentDisplayedBackup = instantiatedSavePanel.GetCurrentDisplayedBackup();
            if (currentDisplayedBackup == null)
              return;
            SingletonBehaviour<GameSave>.Instance.RestoreFromBackup(currentDisplayedBackup);
            this.SetupSavePanels();
          }));
          instantiatedSavePanel.deleteButton.onClick.AddListener((UnityAction) (() =>
          {
            GameSaveData selectedBackup = instantiatedSavePanel.GetCurrentDisplayedBackup();
            if (selectedBackup == null)
              return;
            int index = SingletonBehaviour<GameSave>.Instance.BackupSaves.FindIndex((Predicate<GameSaveData>) (b => b.fileName == selectedBackup.fileName && b.characterData.characterName == selectedBackup.characterData.characterName));
            if (index < 0)
              return;
            this.deleteIndex = index;
            this._confirmationBox.SetActive(true);
            this._confirmationBox.GetComponentInChildren<TextMeshProUGUI>().text = $"{ScriptLocalization.DeleteSaveConfirmation} {selectedBackup.characterData.characterName} backup?";
          }));
          this.prevSavePanel = instantiatedSavePanel;
        }
        catch (Exception ex)
        {
          Debug.LogError((object) $"Error setting up backup panel: {ex}");
          if (!((UnityEngine.Object) savePanel != (UnityEngine.Object) null))
            return;
          DestroyUtilities.DestroyDebug((UnityEngine.Object) savePanel.gameObject);
        }
      }));
      ++num;
    }
  }

  private void OnDisable()
  {
    foreach (Component component in this._characterSelectContent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    foreach (Component component in this._backupCharacterSelectContent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
  }

  public void ConfirmDeleteCharacter()
  {
    if (this.backups)
      SingletonBehaviour<GameSave>.Instance.DeleteBackupCharacter(this.deleteIndex);
    else
      SingletonBehaviour<GameSave>.Instance.DeleteCharacter(this.deleteIndex);
    this.SetupSavePanels(this.backups);
  }

  public void CancelDeleteCharacter() => this._confirmationBox.SetActive(false);

  public static float GetStatIncreaseByNumEaten(StatType statType, int index)
  {
    return LoadCharacterMenu.statIncreaseDictionary.ContainsKey(statType) && index != 999 ? LoadCharacterMenu.statIncreaseDictionary[statType][index] : 0.0f;
  }

  private double FigureOutGNQProgress(GameSaveData data)
  {
    List<bool> source = new List<bool>();
    bool flag1 = false;
    bool flag2 = false;
    bool flag3 = false;
    foreach (string quest in this.quests)
    {
      bool flag4;
      this.TryCheckQuest(quest, data, out flag4);
      source.Add(flag4);
    }
    foreach (string daybreakQuest in this.daybreakQuests)
    {
      bool flag5;
      this.TryCheckQuest(daybreakQuest, data, out flag5);
      if (flag5)
        flag1 = true;
    }
    foreach (string quest in this.herosHarvest)
    {
      bool flag6;
      this.TryCheckQuest(quest, data, out flag6);
      if (flag6)
        flag2 = true;
    }
    foreach (string quest in this.onYourOwn)
    {
      bool flag7;
      this.TryCheckQuest(quest, data, out flag7);
      if (flag7)
        flag3 = true;
    }
    source.Add(flag1);
    source.Add(flag2);
    source.Add(flag3);
    return Math.Round((double) source.Count<bool>((Func<bool, bool>) (b => b)) / (double) source.Count * 100.0, 0);
  }

  private bool TryCheckQuest(string quest, GameSaveData data, out bool value)
  {
    byte[] numArray;
    if (data.characterData.progress.TryGetValue(quest.GetStableHashCode(), out numArray))
    {
      value = BitConverter.ToBoolean(numArray, 0);
      int num = value ? 1 : 0;
      return true;
    }
    value = false;
    return false;
  }
}
