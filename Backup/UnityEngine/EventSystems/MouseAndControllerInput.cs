// Decompiled with JetBrains decompiler
// Type: UnityEngine.EventSystems.MouseAndControllerInput
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Wish;

#nullable disable
namespace UnityEngine.EventSystems;

public class MouseAndControllerInput : UIBehaviour
{
  public virtual string compositionString => Input.compositionString;

  public virtual IMECompositionMode imeCompositionMode
  {
    get => Input.imeCompositionMode;
    set => Input.imeCompositionMode = value;
  }

  public virtual Vector2 compositionCursorPos
  {
    get => Input.compositionCursorPos;
    set => Input.compositionCursorPos = value;
  }

  public virtual bool mousePresent => Input.mousePresent;

  public virtual bool GetMouseButtonDown(int button) => PlayerInput.GetMouseButtonDown(button);

  public virtual bool GetMouseButtonUp(int button) => PlayerInput.GetMouseButtonUp(button);

  public virtual bool GetMouseButton(int button) => PlayerInput.GetMouseButton(button);

  public virtual Vector2 mousePosition
  {
    get => MouseAndControllerInput.GetMousePositionRelativeToMainDisplayResolution();
  }

  public virtual Vector2 mouseScrollDelta => Input.mouseScrollDelta;

  public virtual bool touchSupported => Input.touchSupported;

  public virtual int touchCount => Input.touchCount;

  public virtual Touch GetTouch(int index) => Input.GetTouch(index);

  public virtual float GetAxisRaw(string axisName) => Input.GetAxisRaw(axisName);

  public virtual bool GetButtonDown(string buttonName) => Input.GetButtonDown(buttonName);

  public static Vector2 GetMousePositionRelativeToMainDisplayResolution()
  {
    Vector3 mousePosition = MouseVisualManager.mousePosition;
    if (Display.main.renderingHeight != Display.main.systemHeight && ((double) mousePosition.y < 0.0 || (double) mousePosition.y > (double) Display.main.renderingHeight || (double) mousePosition.x < 0.0 || (double) mousePosition.x > (double) Display.main.renderingWidth))
      mousePosition.y += (float) (Display.main.systemHeight - Display.main.renderingHeight);
    return (Vector2) mousePosition;
  }
}
