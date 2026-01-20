// Decompiled with JetBrains decompiler
// Type: Wish.MouseVisualManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Rewired;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(100000)]
public class MouseVisualManager : MonoBehaviour, IInitializeOnSceneLoad
{
  public static MouseVisualManager Instance;
  public static Vector3 controllerMouseOffset = new Vector3(0.0f, 0.0f, 0.0f);
  [SerializeField]
  private Texture2D _defaultMouseVisual;
  [SerializeField]
  private Texture2D _chestVisual;
  [SerializeField]
  private Texture2D _useVisual;
  [SerializeField]
  private RectTransform mouse;
  private Texture2D currentTexture;
  private static float timeLastMovedJoystick;
  private static float timeLastMovedMouse;
  private Vector3 lastMousePosition;
  private bool movedMouseRecently;
  public NavigationElement CurrentNavElement;
  private GameObject prevSelectedGameobject;
  private Vector2 mousePos;

  public static Vector3 mousePosition
  {
    get
    {
      if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null)
        MouseVisualManager.controllerMouseOffset = EventSystem.current.currentSelectedGameObject.transform.position;
      return !MouseVisualManager.UsingController ? Input.mousePosition : MouseVisualManager.controllerMouseOffset;
    }
  }

  public static bool UsingController
  {
    get
    {
      return (double) MouseVisualManager.timeLastMovedJoystick >= (double) MouseVisualManager.timeLastMovedMouse || JoystickGlyphs.ControllerType != SunHavenControllerType.Keyboard || PlatformManager.Instance.currentPlatform == PlatformManager.PlatformsSupported.Switch || PlatformManager.Instance.isSteamDeck;
    }
  }

  public static bool WasUsingController
  {
    get
    {
      return (double) MouseVisualManager.timeLastMovedJoystick >= (double) MouseVisualManager.timeLastMovedMouse || PlatformManager.Instance.currentPlatform == PlatformManager.PlatformsSupported.Switch || PlatformManager.Instance.isSteamDeck;
    }
  }

  public static bool UsingMouseOrTouch
  {
    get
    {
      return (double) MouseVisualManager.timeLastMovedJoystick < (double) MouseVisualManager.timeLastMovedMouse;
    }
  }

  private void Awake()
  {
    MouseVisualManager.Instance = this;
    this.SetDefault();
    Cursor.visible = !MouseVisualManager.UsingController;
    this.Initialize();
    this.currentTexture = this._defaultMouseVisual;
  }

  public void SetMouseToMiddleOfScreen()
  {
    MouseVisualManager.controllerMouseOffset = new Vector3(MouseVisualManager.controllerMouseOffset.x, (float) Screen.height / 5f, 0.0f);
  }

  private void Update()
  {
    if ((double) (Input.mousePosition - this.lastMousePosition).sqrMagnitude > 1.0 / 1000.0)
    {
      MouseVisualManager.timeLastMovedMouse = Time.realtimeSinceStartup;
      if (!this.movedMouseRecently && (UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) null)
        this.mousePos = new Vector2((float) Screen.width / 2f, (float) Screen.height / 2f);
      this.movedMouseRecently = true;
    }
    this.lastMousePosition = Input.mousePosition;
    Vector2 vector2_1 = new Vector2(PlayerInput.GetAxis("UIHorizontal", true), PlayerInput.GetAxis("UIVertical", true));
    Vector2 vector2_2 = new Vector2(PlayerInput.GetAxis("Horizontal", true), PlayerInput.GetAxis("Vertical", true));
    Controller activeController = ReInput.players.GetPlayer(0).controllers.GetLastActiveController();
    double magnitude = (double) vector2_1.magnitude;
    bool flag = (UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) null || (UnityEngine.Object) EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>() == (UnityEngine.Object) null || !EventSystem.current.currentSelectedGameObject.activeInHierarchy;
    if (magnitude > 0.02500000037252903)
    {
      if (flag)
      {
        SelectUIOnEnable objectOfType = UnityEngine.Object.FindObjectOfType<SelectUIOnEnable>();
        if ((UnityEngine.Object) objectOfType != (UnityEngine.Object) null)
        {
          objectOfType.Select();
        }
        else
        {
          foreach (Selectable selectable in (IEnumerable<Selectable>) ((IEnumerable<Selectable>) UnityEngine.Object.FindObjectsOfType<Selectable>()).OrderBy<Selectable, float>((Func<Selectable, float>) (selectable => ((Vector2) selectable.transform.position - this.mousePos).magnitude)))
          {
            if (selectable.IsInteractable())
            {
              EventSystem.current.SetSelectedGameObject((GameObject) null);
              EventSystem.current.SetSelectedGameObject(selectable.gameObject);
              break;
            }
          }
        }
      }
      this.movedMouseRecently = false;
    }
    Selectable component;
    if (((!((UnityEngine.Object) this.prevSelectedGameobject != (UnityEngine.Object) null) ? 0 : (this.prevSelectedGameobject.TryGetComponent<Selectable>(out component) ? 1 : 0)) & (flag ? 1 : 0)) != 0 && !component.interactable)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      Selectable selectableOnLeft = component.FindSelectableOnLeft();
      if ((bool) (UnityEngine.Object) selectableOnLeft)
      {
        EventSystem.current.SetSelectedGameObject(selectableOnLeft.gameObject);
      }
      else
      {
        Selectable selectableOnRight = component.FindSelectableOnRight();
        if ((bool) (UnityEngine.Object) selectableOnRight)
        {
          EventSystem.current.SetSelectedGameObject(selectableOnRight.gameObject);
        }
        else
        {
          Selectable selectableOnUp = component.FindSelectableOnUp();
          if ((bool) (UnityEngine.Object) selectableOnUp)
          {
            EventSystem.current.SetSelectedGameObject(selectableOnUp.gameObject);
          }
          else
          {
            Selectable selectableOnDown = component.FindSelectableOnDown();
            if ((bool) (UnityEngine.Object) selectableOnDown)
              EventSystem.current.SetSelectedGameObject(selectableOnDown.gameObject);
          }
        }
      }
    }
    this.prevSelectedGameobject = EventSystem.current.currentSelectedGameObject;
    if ((double) vector2_2.magnitude > 0.02500000037252903 && activeController != null && activeController.type == ControllerType.Joystick)
      this.movedMouseRecently = false;
    if (!this.movedMouseRecently && activeController != null && activeController.type == ControllerType.Joystick)
      MouseVisualManager.timeLastMovedJoystick = Time.realtimeSinceStartup;
    Cursor.visible = (double) MouseVisualManager.timeLastMovedJoystick < (double) MouseVisualManager.timeLastMovedMouse;
    if (!Cursor.visible)
      MouseVisualManager.SetCursorPos(0, 0);
    this.SetCursorEveryFrame();
  }

  [DllImport("user32.dll")]
  private static extern bool SetCursorPos(int X, int Y);

  public void SetDefault()
  {
    Cursor.SetCursor(this._defaultMouseVisual, new Vector2(0.0f, 1f), CursorMode.ForceSoftware);
    this.currentTexture = this._defaultMouseVisual;
  }

  public void SetChest()
  {
  }

  public void SetUse()
  {
    Cursor.SetCursor(this._useVisual, new Vector2(0.0f, 1f), CursorMode.ForceSoftware);
    this.currentTexture = this._useVisual;
  }

  private void OnGUI_Disabled()
  {
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null && !Cursor.visible && !GameManager.SceneTransitioning)
    {
      RectTransform component1 = EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();
      if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      {
        OffsetSelection component2;
        if (component1.TryGetComponent<OffsetSelection>(out component2))
        {
          this.mousePos = component2.GetOffset();
        }
        else
        {
          Vector3[] fourCornersArray = new Vector3[4];
          component1.GetWorldCorners(fourCornersArray);
          this.mousePos = (Vector2) Vector3.Lerp(fourCornersArray[1], fourCornersArray[3], 0.7f);
        }
      }
      else
        this.mousePos = (Vector2) (EventSystem.current.currentSelectedGameObject.transform.position + new Vector3(20f, 0.0f, 0.0f));
      GUI.DrawTexture(new Rect(this.mousePos.x, (float) Screen.height - this.mousePos.y, 32f, 32f), (Texture) this.currentTexture);
    }
    else
      this.mousePos = Vector2.zero;
  }

  private void SetCursorEveryFrame()
  {
    if (MouseVisualManager.UsingController && (bool) (UnityEngine.Object) UIHandler.Instance && !UIHandler.Instance.InventoryUiActiveInHierarchy && !UIHandler.Instance.IsEndofDayScreenOpen)
      EventSystem.current.SetSelectedGameObject((GameObject) null);
    if ((bool) (UnityEngine.Object) UIHandler.Instance && UIHandler.Instance.IsEndofDayScreenOpen && (UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) null)
      EventSystem.current.SetSelectedGameObject(UIHandler.Instance.endOfDayScreen.gameObject);
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null && !Cursor.visible && !GameManager.SceneTransitioning || (UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) null && (bool) (UnityEngine.Object) UIHandler.Instance && UIHandler.Instance.IsEndofDayScreenOpen && MouseVisualManager.UsingController && !GameManager.SceneTransitioning)
    {
      RectTransform component1 = EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();
      if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      {
        OffsetSelection component2;
        if (component1.TryGetComponent<OffsetSelection>(out component2))
        {
          this.mousePos = component2.GetOffset();
        }
        else
        {
          Vector3[] fourCornersArray = new Vector3[4];
          component1.GetWorldCorners(fourCornersArray);
          this.mousePos = (Vector2) Vector3.Lerp(fourCornersArray[1], fourCornersArray[3], 0.7f);
        }
      }
      else
        this.mousePos = (Vector2) (EventSystem.current.currentSelectedGameObject.transform.position + new Vector3(20f, 0.0f, 0.0f));
      this.mouse.gameObject.SetActiveIfNot(true);
      this.mouse.position = (Vector3) this.mousePos;
    }
    else
    {
      this.mouse.gameObject.SetActiveIfNot(false);
      this.mousePos = Vector2.zero;
    }
  }

  public static bool ControllerMouseVisibleOnScreen
  {
    get
    {
      return (double) Time.realtimeSinceStartup - (double) MouseVisualManager.timeLastMovedJoystick <= 5.0;
    }
  }

  public void Initialize()
  {
    StandaloneInputModule objectOfType = UnityEngine.Object.FindObjectOfType<StandaloneInputModule>();
    if (!(bool) (UnityEngine.Object) objectOfType)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) objectOfType.gameObject);
  }

  public int Order => 100;
}
