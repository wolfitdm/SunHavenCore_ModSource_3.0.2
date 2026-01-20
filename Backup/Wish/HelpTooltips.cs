// Decompiled with JetBrains decompiler
// Type: Wish.HelpTooltips
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(10000)]
public class HelpTooltips : SingletonBehaviour<HelpTooltips>
{
  public const int EquippedKeepsake = 2;
  public const int SelectedHouse = 3;
  public const int Food = 4;
  public const int Armor = 5;
  public const int Animal = 6;
  public const int SkillReset = 7;
  public const int Movement = 8;
  public const int Jumping = 9;
  public const int FishingNet = 10;
  public const int Pet = 11;
  public const int Treasure = 12;
  public const int SellingPortal = 13;
  public const int HouseUpgrade = 14;
  public const int ManaOrbs = 15;
  public const int Tickets = 16 /*0x10*/;
  public const int Hearts = 17;
  public const int Inventory = 18;
  public const int Map = 19;
  public const int SkillTree = 20;
  public const int Quests = 21;
  public const int Rest = 22;
  public const int Mana = 23;
  public const int Saving = 24;
  public const int Gifting = 25;
  public const int PutInSpell1 = 26;
  public const int PutInSpell2 = 27;
  public const int PickupDecoration = 28;
  public const int GeneralStore = 29;
  public const int Visitor = 30;
  public const int WeedBossHelp = 31 /*0x1F*/;
  public const int RockBossHelp = 32 /*0x20*/;
  public const int RustyKey = 33;
  public const int Hardwood = 34;
  public const int Heavystone = 35;
  public const int Slimed = 36;
  public const int Inked = 36;
  public const int CutWeeds = 37;
  public const int BasicFurnitureTable = 65;
  public const int SHTeleport = 66;
  public const int NVTeleport = 67;
  public const int WGTeleport = 68;
  public const int BSDTeleport = 69;
  public const int UIScaling = 70;
  public const int Auction = 71;
  public const int GCTeleport = 72;
  [SerializeField]
  private Transform tooltip;
  [SerializeField]
  private TextMeshProUGUI tooltipTMP;
  [SerializeField]
  private Transform arrowsContainer;
  [SerializeField]
  private GameObject arrowPrefab;
  [SerializeField]
  private Sprite upArrow;
  [SerializeField]
  private Sprite downArrow;
  [SerializeField]
  private Sprite leftArrow;
  [SerializeField]
  private Sprite rightArrow;
  [SerializeField]
  private UnityEngine.UI.Button closeButton;
  private List<(GameObject, (Transform, Vector3, Direction))> arrows = new List<(GameObject, (Transform, Vector3, Direction))>();
  private int currentNotificationID;
  private UnityAction completeAction;
  private Queue<(string title, string text, List<(Transform, Vector3, Direction)> arrowInstructions, int notificationID, UnityAction onComplete)> notificationQueue = new Queue<(string, string, List<(Transform, Vector3, Direction)>, int, UnityAction)>();
  private Vector3 originalPosition;

  public bool HasNotifications
  {
    get => this.notificationQueue.Count > 0 || this.currentNotificationID != 0;
  }

  private new void Awake()
  {
    this.tooltip.gameObject.SetActive(false);
    this.ResetArrows();
    this.originalPosition = this.tooltip.transform.position;
  }

  private void Start()
  {
    this.transform.GetChild(0).gameObject.AddComponent<HorizontalLayoutGroup>().padding.top = 1;
    ((RectTransform) this.tooltip.transform).anchoredPosition = (Vector2) new Vector3(-135f, 0.0f, 0.0f);
  }

  private void Update()
  {
    foreach ((GameObject, (Transform, Vector3, Direction)) arrow in this.arrows)
    {
      if ((Object) arrow.Item2.Item1 != (Object) null)
      {
        arrow.Item1.SetActive(true);
        arrow.Item1.transform.position = arrow.Item2.Item1.transform.position + arrow.Item2.Item2;
      }
      else
        arrow.Item1.SetActive(false);
    }
    if (!PlayerInput.GetButtonDown(Button.Escape))
      return;
    this.CompleteNotification(this.currentNotificationID);
  }

  public void SendTestNotification(int id)
  {
    this.SendNotification("test", "test" + id.ToString(), (List<(Transform, Vector3, Direction)>) null, id);
  }

  public void DisableTestNotification(int id) => this.CompleteNotification(id);

  public void SendNotification(
    string title,
    string text,
    List<(Transform, Vector3, Direction)> arrowInstructions,
    int notificationID,
    UnityAction onComplete = null)
  {
    if (Settings.SkipTutorials || this.currentNotificationID == notificationID)
      return;
    foreach ((string title, string text, List<(Transform, Vector3, Direction)> arrowInstructions, int notificationID, UnityAction onComplete) notification in this.notificationQueue)
    {
      if (notification.notificationID == notificationID)
        return;
    }
    if (this.currentNotificationID > 0)
    {
      this.QueueNotification(title, text, arrowInstructions, notificationID, onComplete);
    }
    else
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.openTutorialPopup, 0.5f);
      this.ResetArrows();
      this.tooltipTMP.text = $"<line-height=100%><size=150%><color=#FFEC81>{title}</size></color></line-height>\n\n{text}";
      this.tooltip.gameObject.SetActive(true);
      ((RectTransform) this.tooltip.transform).DOAnchorPos((Vector2) new Vector3(10f, 0.0f, 0.0f), 0.5f).From<Vector2, Vector2, VectorOptions>((Vector2) new Vector3(-115f, 0.0f, 0.0f)).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.OutBack).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
      if (arrowInstructions != null)
      {
        foreach ((Transform, Vector3, Direction) arrowInstruction in arrowInstructions)
        {
          GameObject gameObject = Object.Instantiate<GameObject>(this.arrowPrefab, this.arrowsContainer);
          gameObject.GetComponentInChildren<Image>().sprite = this.downArrow;
          if ((Object) arrowInstruction.Item1 != (Object) null)
          {
            gameObject.SetActive(true);
            gameObject.transform.position = arrowInstruction.Item1.transform.position + arrowInstruction.Item2;
          }
          else
            gameObject.SetActive(false);
          this.arrows.Add((gameObject, arrowInstruction));
        }
      }
      this.closeButton.onClick.RemoveAllListeners();
      this.closeButton.onClick.AddListener((UnityAction) (() => this.CompleteNotification(notificationID)));
      this.currentNotificationID = notificationID;
      this.completeAction = onComplete;
    }
  }

  private bool DoesQueueContainID(IEnumerable myCollection, int notificationID)
  {
    bool flag = false;
    foreach ((string, string, List<(Transform, Vector3, Direction)>, int, UnityAction) my in myCollection)
    {
      if (my.Item4 == notificationID)
      {
        flag = true;
        return flag;
      }
    }
    return flag;
  }

  public void CompleteCurrentNotification()
  {
    this.CompleteNotification(this.currentNotificationID);
  }

  public void CompleteNotification(int notificationID)
  {
    if (notificationID == this.currentNotificationID)
    {
      this.currentNotificationID = 0;
      UnityAction completeAction = this.completeAction;
      if (completeAction != null)
        completeAction();
      if (this.notificationQueue.Count > 0)
      {
        (string title, string text, List<(Transform, Vector3, Direction)> arrowInstructions, int notificationID, UnityAction onComplete) tuple = this.notificationQueue.Dequeue();
        this.SendNotification(tuple.title, tuple.text, tuple.arrowInstructions, tuple.notificationID, tuple.onComplete);
      }
      else
      {
        this.tooltip.gameObject.SetActive(false);
        this.ResetArrows();
      }
    }
    else
    {
      if (this.notificationQueue.Count <= 0 || !this.DoesQueueContainID((IEnumerable) this.notificationQueue, notificationID))
        return;
      List<(string title, string text, List<(Transform, Vector3, Direction)> arrowInstructions, int notificationID, UnityAction onComplete)> list = this.notificationQueue.ToList<(string, string, List<(Transform, Vector3, Direction)>, int, UnityAction)>();
      for (int index = 0; index < list.ToArray().Length; ++index)
      {
        (string title, string text, List<(Transform, Vector3, Direction)> arrowInstructions, int notificationID, UnityAction onComplete) tuple = list.ToArray()[index];
        if (tuple.notificationID == notificationID)
        {
          UnityAction onComplete = tuple.onComplete;
          if (onComplete != null)
            onComplete();
          list.RemoveAt(index);
        }
      }
      this.notificationQueue = new Queue<(string, string, List<(Transform, Vector3, Direction)>, int, UnityAction)>();
      foreach ((string title, string text, List<(Transform, Vector3, Direction)> arrowInstructions, int notificationID, UnityAction onComplete) tuple in list)
        this.notificationQueue.Enqueue(tuple);
    }
  }

  public void ResetArrows()
  {
    foreach ((GameObject, (Transform, Vector3, Direction)) arrow in this.arrows)
      DestroyUtilities.DestroyDebug((Object) arrow.Item1);
    this.arrows.Clear();
  }

  private void QueueNotification(
    string title,
    string text,
    List<(Transform, Vector3, Direction)> arrowInstructions,
    int notificationID,
    UnityAction onComplete)
  {
    this.notificationQueue.Enqueue((title, text, arrowInstructions, notificationID, onComplete));
  }
}
