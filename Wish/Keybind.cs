// Decompiled with JetBrains decompiler
// Type: Wish.Keybind
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Rewired;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class Keybind : MonoBehaviour
{
  public UnityEngine.UI.Button rebindButton;
  public UnityEngine.UI.Button rebindJoystickButton;
  public TextMeshProUGUI keybindTMP;
  public TextMeshProUGUI keybindButtonTMP;
  public TextMeshProUGUI controllerKeybindTMP;
  public ActionElementMap actionElementMap;
  public NavigationElement keybindNavElement;
  public NavigationElement joystickNavElement;

  public void Disable()
  {
    this.rebindButton.interactable = false;
    this.rebindJoystickButton.interactable = false;
  }

  public void Enable()
  {
    this.rebindButton.interactable = true;
    this.rebindJoystickButton.interactable = true;
  }
}
