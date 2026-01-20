// Decompiled with JetBrains decompiler
// Type: Wish.BulletinBoard
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class BulletinBoard : Entity, IInteractable, IInitializeOnSceneLoad, IExternalUIHandler
{
  [SerializeField]
  private BulletinBoardType bulletinBoardType;
  [SerializeField]
  private GameObject ui;
  [SerializeField]
  private TaskPostit task1;
  [SerializeField]
  private TaskPostit task2;
  [SerializeField]
  private TaskPopup taskPopup;
  [SerializeField]
  private GameObject exitButton;
  [SerializeField]
  private bool inOrder;
  private NPCQuestIcons questIcons;
  private bool uiOpen;

  protected override void Awake()
  {
    this.questIcons = this.GetComponentInChildren<NPCQuestIcons>();
    this.ui.SetActive(false);
    this.uiOpen = false;
    this.CloseTaskPopup();
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.OpenBulletinBoardUI();
  }

  public void EndInteract(int interactType) => this.CloseBulletinBoardUI();

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(4.66666651f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Open
        }
      };
    }
  }

  protected void OpenBulletinBoardUI()
  {
    if (this.inOrder)
    {
      if (this.uiOpen)
        return;
      this.Initialize();
      this.ui.SetActive(true);
      this.uiOpen = true;
      UIHandler.Instance.OpenUI(this.ui, this.ui.transform.parent, externalUIHandler: (IExternalUIHandler) this);
      this.CloseTaskPopup();
    }
    else
    {
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        "Coming Soon"
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  public virtual void CloseBulletinBoardUI()
  {
    if (!this.uiOpen)
      return;
    this.ui.SetActive(false);
    this.CloseTaskPopup();
    UIHandler.Instance?.CloseExternalUI(this.ui);
    this.uiOpen = false;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter($"Accepted{this.bulletinBoardType.ToString()}Task{0.ToString()}") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter($"Accepted{this.bulletinBoardType.ToString()}Task{1.ToString()}"))
    {
      SingletonBehaviour<HelpNotification>.Instance.DisableNotification(6);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("OpenedBulletinBoard", true);
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("OpenedBulletinBoard", true);
  }

  private void UIScaleToolTip()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BulletinBoardUIScale"))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Settings_Video_UIScale, ScriptLocalization.Tooltips_Single_UIScale, new List<(Transform, Vector3, Direction)>(), 70, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BulletinBoardUIScale", true)));
  }

  public void Initialize()
  {
    switch (this.bulletinBoardType)
    {
      case BulletinBoardType.SunHaven:
      case BulletinBoardType.Withergate:
      case BulletinBoardType.Nelvari:
      case BulletinBoardType.Brinestone:
      case BulletinBoardType.GreatCity:
        bool progressBoolCharacter1 = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter($"Accepted{this.bulletinBoardType.ToString()}Task{0.ToString()}");
        bool progressBoolCharacter2 = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter($"Accepted{this.bulletinBoardType.ToString()}Task{1.ToString()}");
        if ((bool) (Object) this.task1)
          this.task1.SetupPostit(SingletonBehaviour<BulletinBoardManager>.Instance.GetTask(0, this.bulletinBoardType), this, !progressBoolCharacter1, 0);
        if ((bool) (Object) this.task2)
          this.task2.SetupPostit(SingletonBehaviour<BulletinBoardManager>.Instance.GetTask(1, this.bulletinBoardType), this, !progressBoolCharacter2, 1);
        if (Cutscene.Active)
        {
          this.questIcons.NoQuest();
          break;
        }
        if (!progressBoolCharacter1 || !progressBoolCharacter2)
        {
          this.questIcons.QuestReady();
          break;
        }
        this.questIcons.NoQuest();
        break;
      case BulletinBoardType.Barracks:
        bool progressBoolCharacter3 = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BarracksCommission" + 0.ToString());
        if ((bool) (Object) this.task1)
          this.task1.SetupPostit(SingletonBehaviour<BulletinBoardManager>.Instance.GetBarracksTask(), this, !progressBoolCharacter3, 0);
        if (!progressBoolCharacter3)
        {
          this.questIcons.QuestReady();
          break;
        }
        this.questIcons.NoQuest();
        break;
    }
  }

  public void OpenTaskPopup(QuestAsset quest, int index)
  {
    this.taskPopup.gameObject.SetActive(true);
    this.taskPopup.transform.DOUIFadeIn(60f);
    this.taskPopup.SetupPostit(quest, this, index, this.bulletinBoardType);
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.taskPopup.transform);
  }

  public void CloseTaskPopup()
  {
    this.taskPopup.gameObject.SetActive(false);
    if ((Object) SingletonBehaviour<MainUIManager>.Instance != (Object) null)
      SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.ui.transform);
    if (!MouseVisualManager.UsingController)
      return;
    if (this.task1.canvasGroup.interactable)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.task1.gameObject);
    }
    else if (this.task2.canvasGroup.interactable)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.task2.gameObject);
    }
    else
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.exitButton);
    }
  }

  public int Order => 3;

  public Vector2 UIPosition => new Vector2(0.0f, 24f);

  public void OpenUI()
  {
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.ui.transform);
  }

  public void CloseUI()
  {
    if (!(bool) (Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    this.CloseTaskPopup();
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.ui.transform);
  }
}
