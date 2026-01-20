// Decompiled with JetBrains decompiler
// Type: Wish.QuestList
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class QuestList : SerializedMonoBehaviour
{
  [SerializeField]
  private QuestPanel questPanelPrefab;
  [SerializeField]
  private QuestTrackingDescription questTrackingDescriptionPrefab;
  [SerializeField]
  private QuestNavigation questNavigationPrefab;
  [SerializeField]
  private Transform questListPanel;
  [SerializeField]
  private ScrollRect questScrollRect;
  [SerializeField]
  private Transform questTrackingPanel;
  [SerializeField]
  private Transform questNavPanel;
  [SerializeField]
  private CanvasGroup questStart;
  [SerializeField]
  private TextMeshProUGUI questStartNameTMP;
  public Dictionary<QuestType, Sprite> questSprites = new Dictionary<QuestType, Sprite>();
  public Dictionary<QuestType, Color> questNameColors = new Dictionary<QuestType, Color>();
  public static UnityAction<Quest> OnAcceptQuest;
  public List<QuestBundle> quests;
  private bool needToUpdateQuestList = true;
  private bool needToRefreshTextUI;
  private float yPosition;
  private static readonly QuestType[] QuestPriorityOrder = new QuestType[11]
  {
    QuestType.SunHavenGNQ,
    QuestType.WitherGateGNQ,
    QuestType.NelVariGNQ,
    QuestType.GreatCityGNQ,
    QuestType.BrinestoneGNQ,
    QuestType.SunHavenNorml,
    QuestType.WithergateNormal,
    QuestType.NelvariNormal,
    QuestType.GreatCityNormal,
    QuestType.BrinestoneNormal,
    QuestType.BulletinBoard
  };

  public Dictionary<string, QuestBundle> questLog { get; set; } = new Dictionary<string, QuestBundle>();

  private void Awake()
  {
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.CheckQuestsForComplete(false);
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() => this.CheckQuestsForComplete(false));
    this.questStart.gameObject.SetActive(true);
    this.questStart.alpha = 0.0f;
  }

  private void Update()
  {
    if (Time.frameCount % 30 == 0)
      this.ReloadQuestList();
    this.CheckQuestsForComplete();
  }

  private void CheckQuestsForComplete(bool updateNPCQuestIcons = true)
  {
    this.RefreshQuestList();
    if (!this.needToRefreshTextUI)
      return;
    this.needToRefreshTextUI = false;
    this.SetSiblingIndexesForQuestsPanel();
    this.UpdateQuestVisualsAndText(updateNPCQuestIcons);
  }

  private void RefreshQuestList()
  {
    if (!this.needToUpdateQuestList && this.quests != null)
      return;
    if (this.quests == null)
    {
      this.quests = this.questLog.Values.ToList<QuestBundle>();
    }
    else
    {
      this.quests.Clear();
      this.quests.AddRange((IEnumerable<QuestBundle>) this.questLog.Values);
    }
    this.quests.Sort((Comparison<QuestBundle>) ((a, b) =>
    {
      int questPriority1 = QuestList.GetQuestPriority(a.quest.questAsset.questType);
      int questPriority2 = QuestList.GetQuestPriority(b.quest.questAsset.questType);
      return questPriority1 != questPriority2 ? questPriority1.CompareTo(questPriority2) : ((float) ((int) a.quest.questAsset.questType * 1000 + a.quest.questAsset.importance) + a.quest.questAsset.randomNumber).CompareTo((float) ((int) b.quest.questAsset.questType * 1000 + b.quest.questAsset.importance) + b.quest.questAsset.randomNumber);
    }));
    this.needToUpdateQuestList = false;
    this.needToRefreshTextUI = true;
  }

  private static int GetQuestPriority(QuestType questType)
  {
    int num = Array.IndexOf<QuestType>(QuestList.QuestPriorityOrder, questType);
    return num < 0 ? int.MaxValue : num;
  }

  private void SetSiblingIndexesForQuestsPanel()
  {
    int index1 = 0;
    this.yPosition = 0.0f;
    for (int index2 = 0; index2 < this.quests.Count; ++index2)
    {
      if ((bool) (UnityEngine.Object) this.quests[index2].questPanel)
      {
        this.quests[index2].questPanel.transform.SetSiblingIndex(index1);
        this.quests[index2].questNavigation?.transform.SetSiblingIndex(index1);
        ++index1;
      }
    }
  }

  private void UpdateQuestVisualsAndText(bool updateNPCQuestIcons = true)
  {
    for (int index = 0; index < this.quests.Count; ++index)
    {
      QuestBundle quest = this.quests[index];
      this.UpdateNPCQuestIcons(SingletonBehaviour<NPCManager>.Instance.GetRealNPCForQuest(SingletonBehaviour<QuestManager>.Instance.GetQuest(quest.quest.name).npcToTurnInTo), quest, updateNPCQuestIcons);
      this.UpdateDaysLeftTextForQuest(quest);
    }
    this.yPosition = 0.0f;
    for (int index = this.quests.Count - 1; index >= 0; --index)
      this.UpdateQuestTrackingTransforms(this.quests[index]);
    this.ResizeQuestTrackingPanel();
  }

  private void UpdateNPCQuestIcons(NPCAI npc, QuestBundle questBundle, bool updateNPCQuestIcons = true)
  {
    if (questBundle.quest.CheckForCompletion(questBundle.questPanel))
    {
      questBundle.complete = true;
      if (!((bool) (UnityEngine.Object) npc & updateNPCQuestIcons))
        return;
      npc.QuestReadyToTurnIn(questBundle.quest.name);
    }
    else
    {
      if ((bool) (UnityEngine.Object) npc && !string.IsNullOrEmpty(npc.QuestToTurnIn) && npc.QuestToTurnIn.Equals(questBundle.quest.name) && updateNPCQuestIcons)
        npc.QuestNotReadyToTurnIn();
      questBundle.complete = false;
    }
  }

  private void UpdateDaysLeftTextForQuest(QuestBundle questBundle)
  {
    string str1 = questBundle.quest.questAsset.LocalizedQuestName;
    float progress = questBundle.quest.GetProgress("Days");
    if (questBundle.quest.questAsset.daysToDo > 0)
    {
      int num = questBundle.quest.questAsset.daysToDo - (int) progress;
      switch (num)
      {
        case 0:
          str1 = $"{str1} {ScriptLocalization.QuestLastDay}";
          break;
        case 1:
          string str2 = Regex.Replace(ScriptLocalization.QuestDayLeft, "1111", num.ToString()) ?? "";
          str1 = $"{str1} {str2}";
          break;
        default:
          string str3 = Regex.Replace(ScriptLocalization.QuestDaysLeft, "1111", num.ToString()) ?? "";
          str1 = $"{str1} {str3}";
          break;
      }
    }
    if (!(bool) (UnityEngine.Object) questBundle.questTrackingDescription)
      return;
    questBundle.questTrackingDescription.questName.text = str1;
  }

  private void UpdateQuestTrackingTransforms(QuestBundle questBundle)
  {
    if ((bool) (UnityEngine.Object) questBundle.questTrackingDescription && questBundle.questTrackingDescription.isActiveAndEnabled)
    {
      RectTransform transform = (RectTransform) questBundle.questTrackingDescription.transform;
      questBundle.questTrackingDescription.questDescription.text = questBundle.questPanel.questProgress.text;
      questBundle.questTrackingDescription.questDescription.ForceMeshUpdate(false, false);
      transform.sizeDelta = new Vector2(130f, questBundle.questTrackingDescription.questDescription.GetRenderedValues().y + 20f);
      RectTransform parent = (RectTransform) questBundle.questTrackingDescription.questDescription.transform.parent;
      parent.offsetMax = new Vector2(parent.offsetMax.x, -20f);
      parent.offsetMin = new Vector2(parent.offsetMax.x, 0.0f);
      transform.anchoredPosition = new Vector2(67f, this.yPosition + transform.sizeDelta.y / 2f);
      this.yPosition += transform.sizeDelta.y + 6f;
    }
    if (!(bool) (UnityEngine.Object) questBundle.questNavigation)
      return;
    questBundle.questNavigation.questCompletionCount.text = questBundle.questPanel.questCompleteTMP.text;
  }

  private void ResizeQuestTrackingPanel()
  {
    if (!(bool) (UnityEngine.Object) this.questTrackingPanel)
      return;
    RectTransform questTrackingPanel = (RectTransform) this.questTrackingPanel;
    questTrackingPanel.sizeDelta = new Vector2(questTrackingPanel.sizeDelta.x, this.yPosition);
  }

  public void StartQuest(string questName, bool fromSave = false)
  {
    this.StartQuest(SingletonBehaviour<QuestManager>.Instance.GetQuest(questName), fromSave: fromSave);
  }

  public void StartQuest(QuestAsset questAsset, Dictionary<string, byte[]> meta = null, bool fromSave = false)
  {
    if ((UnityEngine.Object) questAsset == (UnityEngine.Object) null || !fromSave && this.HasQuest(questAsset.name))
      return;
    this.needToUpdateQuestList = true;
    if (!questAsset.hidden)
    {
      QuestPanel questPanel = UnityEngine.Object.Instantiate<QuestPanel>(this.questPanelPrefab, this.questListPanel);
      string str = LocalizeText.TranslateText(questAsset.keyQuestDescription, questAsset.questDescription);
      questPanel.questDescription.text = str;
      if (questAsset.questType != QuestType.SunHavenGNQ && questAsset.questType != QuestType.WitherGateGNQ && questAsset.questType != QuestType.NelVariGNQ && questAsset.questType != QuestType.BrinestoneGNQ && questAsset.questType != QuestType.GreatCityGNQ)
      {
        questPanel.abandonButton.interactable = true;
        questPanel.abandonButton.onClick.AddListener((UnityAction) (() => this.AbandonQuest(questAsset.name)));
      }
      else
        questPanel.abandonButton.interactable = false;
      questPanel.questNameTMP.text = questAsset.LocalizedQuestName;
      questPanel.questImage.sprite = this.questSprites[questAsset.questType];
      questPanel.questImage.SetNativeSize();
      questPanel.questNameTMP.color = this.questNameColors[questAsset.questType];
      Sprite sprite;
      if (SingletonBehaviour<NPCManager>.Instance.npcImages.TryGetValue(questAsset.npcToTurnInTo, out sprite))
      {
        questPanel.npcPortrait.SetActive(true);
        questPanel.npcImage.sprite = sprite;
        this.DelayOneFrame(new Action(((Graphic) questPanel.npcImage).SetNativeSize));
        questPanel.npcName.gameObject.SetActive(true);
        NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(questAsset.npcToTurnInTo);
        if ((bool) (UnityEngine.Object) realNpc)
          questPanel.npcName.text = realNpc.LocalizedActualNPCName;
        else
          questPanel.npcName.text = questAsset.keyNPCToTurnInTo;
        questPanel.SetNPCType(true);
      }
      else
      {
        questPanel.npcName.gameObject.SetActive(false);
        questPanel.npcPortrait.SetActive(false);
        questPanel.SetNPCType(false);
      }
      QuestTrackingDescription trackingDescription = UnityEngine.Object.Instantiate<QuestTrackingDescription>(this.questTrackingDescriptionPrefab, this.questTrackingPanel);
      trackingDescription.SetQuest(questAsset);
      trackingDescription.questImage.sprite = this.questSprites[questAsset.questType];
      trackingDescription.questImage.SetNativeSize();
      QuestNavigation questNavigation = UnityEngine.Object.Instantiate<QuestNavigation>(this.questNavigationPrefab, this.questNavPanel);
      questNavigation.SetQuest(questAsset);
      questNavigation.questImage.sprite = this.questSprites[questAsset.questType];
      questNavigation.questImage.SetNativeSize();
      questNavigation.questName.text = questAsset.LocalizedQuestName;
      this.questLog[questAsset.name] = new QuestBundle()
      {
        quest = questAsset.GenerateQuest(meta == null ? new Dictionary<string, byte[]>() : meta),
        questPanel = questPanel,
        questTrackingDescription = trackingDescription,
        questNavigation = questNavigation,
        complete = false
      };
      if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.ContainsKey(questAsset.name))
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.Add(questAsset.name, this.questLog[questAsset.name].quest.progress);
      if (!fromSave)
      {
        this.questLog[questAsset.name].quest.SetProgress("tracking", 1f);
        this.questStartNameTMP.text = questAsset.LocalizedQuestName;
        this.questStart.alpha = 1f;
        this.questStart.DOFade(0.0f, 2f).SetDelay<TweenerCore<float, float, FloatOptions>>(4f);
      }
      bool tracking = (double) this.questLog[questAsset.name].quest.GetProgress("tracking") > 0.0;
      questPanel.SetTracking(tracking);
      questPanel.trackingButton.onClick.AddListener((UnityAction) (() => this.TrackQuest(questAsset.name)));
      trackingDescription.gameObject.SetActive(tracking);
    }
    else
    {
      this.questLog[questAsset.name] = new QuestBundle()
      {
        quest = questAsset.GenerateQuest(meta == null ? new Dictionary<string, byte[]>() : meta),
        questPanel = (QuestPanel) null,
        questTrackingDescription = (QuestTrackingDescription) null,
        complete = false
      };
      if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.ContainsKey(questAsset.name))
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.Add(questAsset.name, this.questLog[questAsset.name].quest.progress);
    }
    if (!fromSave)
    {
      this.questLog[questAsset.name].quest.StartQuest();
      SingletonBehaviour<QuestManager>.Instance.UpdateQuestItems();
      this.CheckQuestsForComplete();
      this.needToUpdateQuestList = true;
      UnityAction<Quest> onAcceptQuest = QuestList.OnAcceptQuest;
      if (onAcceptQuest == null)
        return;
      onAcceptQuest(this.questLog[questAsset.name].quest);
    }
    else
      this.questLog[questAsset.name].quest.StartQuestFromSave();
  }

  public bool HasQuestInternal(string quest)
  {
    return GameSave.CurrentCharacter.QuestData.ContainsKey(quest);
  }

  public bool HasQuest(string quest) => quest != null && this.questLog.ContainsKey(quest);

  public bool HasQuestOrCompletedQuest(string quest)
  {
    return this.HasQuest(quest) || this.QuestComplete(quest);
  }

  public bool HasQuestAndCompletedQuest(string quest)
  {
    return this.HasQuest(quest) && this.QuestComplete(quest);
  }

  public Quest GetQuest(string quest) => this.questLog[quest].quest;

  public bool QuestComplete(string quest)
  {
    return this.questLog.ContainsKey(quest) ? this.questLog[quest].complete : SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(quest);
  }

  public void CompleteQuest(string quest, UnityAction onAccept = null)
  {
    if (!this.questLog.ContainsKey(quest))
      return;
    onAccept += (UnityAction) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.ContainsKey(quest))
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.Remove(quest);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(quest, true);
      if ((bool) (UnityEngine.Object) this.questLog[quest].questPanel)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) this.questLog[quest].questPanel.gameObject);
      if ((bool) (UnityEngine.Object) this.questLog[quest].questTrackingDescription)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) this.questLog[quest].questTrackingDescription.gameObject);
      if ((bool) (UnityEngine.Object) this.questLog[quest].questNavigation)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) this.questLog[quest].questNavigation.gameObject);
      this.questLog.Remove(quest);
      NPCAI npc = SingletonBehaviour<NPCManager>.Instance.GetNPC(SingletonBehaviour<QuestManager>.Instance.GetQuest(quest).npcToTurnInTo);
      if ((bool) (UnityEngine.Object) npc)
        npc.QuestNotReadyToTurnIn();
      this.needToUpdateQuestList = true;
    });
    this.questLog[quest].quest.CompleteQuest(Player.Instance, onAccept);
  }

  public void CompleteQuest(string quest, string npc, UnityAction onAccept = null)
  {
    onAccept += (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.GetRealNPC(npc)?.localizedDialogueTree.CleanUpFinishedQuest());
    this.CompleteQuest(quest, onAccept);
  }

  public void AbandonQuest(string quest)
  {
    if (!this.questLog.ContainsKey(quest))
      return;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.ContainsKey(quest))
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData.Remove(quest);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(quest, true);
    if ((bool) (UnityEngine.Object) this.questLog[quest].questPanel)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.questLog[quest].questPanel.gameObject);
    if ((bool) (UnityEngine.Object) this.questLog[quest].questTrackingDescription)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.questLog[quest].questTrackingDescription.gameObject);
    if ((bool) (UnityEngine.Object) this.questLog[quest].questNavigation)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.questLog[quest].questNavigation.gameObject);
    NPCAI npc = SingletonBehaviour<NPCManager>.Instance.GetNPC(SingletonBehaviour<QuestManager>.Instance.GetQuest(quest).npcToTurnInTo);
    if ((bool) (UnityEngine.Object) npc)
      npc.QuestNotReadyToTurnIn();
    this.questLog.Remove(quest);
    this.needToUpdateQuestList = true;
  }

  public void TrackQuest(string quest)
  {
    bool tracking = (double) this.questLog[quest].quest.GetProgress("tracking") <= 0.0;
    this.questLog[quest].quest.SetProgress("tracking", tracking ? 1f : 0.0f);
    this.questLog[quest].questTrackingDescription.gameObject.SetActive(tracking);
    this.questLog[quest].questPanel.SetTracking(tracking);
  }

  public void OpenToQuest(QuestAsset quest)
  {
    UIHandler.Instance.OpenInventory(3);
    Canvas.ForceUpdateCanvases();
    QuestPanel questPanel = this.questLog[quest.name].questPanel;
    float num = ((RectTransform) questPanel.transform).sizeDelta.y * (float) this.questListPanel.childCount - this.questScrollRect.GetComponent<RectTransform>().sizeDelta.y;
    VerticalLayoutGroup component1 = this.questListPanel.GetComponent<VerticalLayoutGroup>();
    if ((bool) (UnityEngine.Object) component1)
      num += component1.spacing * (float) (this.questListPanel.childCount - 1) + (float) component1.padding.top + (float) component1.padding.bottom;
    Vector2 vector2 = (Vector2) this.questScrollRect.transform.InverseTransformPoint(this.questListPanel.position) - (Vector2) this.questScrollRect.transform.InverseTransformPoint(questPanel.transform.position);
    vector2.y = Mathf.Min(num + 58.5f, vector2.y);
    RectTransform component2 = this.questListPanel.GetComponent<RectTransform>();
    component2.DOAnchorPos(new Vector2(component2.anchoredPosition.x, vector2.y - 58.5f), 0.65f).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
    DOVirtual.DelayedCall(0.4f, (TweenCallback) (() => questPanel.Highlight()));
  }

  public void ReloadQuestList() => this.needToUpdateQuestList = true;
}
