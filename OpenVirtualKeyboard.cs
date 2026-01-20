// Decompiled with JetBrains decompiler
// Type: OpenVirtualKeyboard
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Steamworks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Wish;

#nullable disable
public class OpenVirtualKeyboard : MonoBehaviour
{
  public string question = "Please enter your name:";
  public SunHavenInputField inputField;
  protected Callback<GamepadTextInputDismissed_t> m_SteamInputDeviceConnected;
  private bool gamepadOpen;

  private void Start()
  {
    if (SteamManager.Initialized && PlatformManager.Instance.isSteamDeck)
    {
      this.m_SteamInputDeviceConnected = Callback<GamepadTextInputDismissed_t>.Create(new Callback<GamepadTextInputDismissed_t>.DispatchDelegate(this.OnSteamInputDeviceConnected));
      this.inputField.onSubmit.AddListener(new UnityAction<string>(this.OpenSteamKeyboard));
      this.inputField.onSelect.AddListener(new UnityAction<string>(this.OpenSteamKeyboardFromTouch));
    }
    else
      this.inputField.onSubmit.AddListener(new UnityAction<string>(this.Open));
  }

  private void OnSteamInputDeviceConnected(GamepadTextInputDismissed_t param)
  {
    if (param.m_bSubmitted)
    {
      uint gamepadTextLength = SteamUtils.GetEnteredGamepadTextLength();
      if (gamepadTextLength > 0U)
      {
        string pchText;
        SteamUtils.GetEnteredGamepadTextInput(out pchText, gamepadTextLength);
        this.inputField.text = pchText;
      }
    }
    this.OnClose();
  }

  private void Open(string arg0)
  {
    if (!MouseVisualManager.UsingController || PlatformManager.Instance.currentPlatform == PlatformManager.PlatformsSupported.Switch)
      return;
    SingletonBehaviour<VirtualKeyboard>.Instance.Open(this.inputField, this.question, new Action(this.OnClose));
  }

  private void OnClose()
  {
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    EventSystem.current.SetSelectedGameObject(this.inputField.gameObject);
    this.gamepadOpen = false;
  }

  private void Open()
  {
    SingletonBehaviour<VirtualKeyboard>.Instance.Open(this.inputField, this.question, new Action(this.OnClose));
  }

  private void OpenSteamKeyboard(string arg0)
  {
    if (!SteamManager.Initialized || this.gamepadOpen)
      return;
    SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeSingleLine, this.question, (uint) this.inputField.characterLimit, arg0);
    SteamUtils.ShowFloatingGamepadTextInput(EFloatingGamepadTextInputMode.k_EFloatingGamepadTextInputModeModeSingleLine, 0, 0, 500, 200);
    this.gamepadOpen = true;
  }

  private void OpenSteamKeyboardFromTouch(string arg0)
  {
    if (!MouseVisualManager.UsingMouseOrTouch)
      return;
    this.OpenSteamKeyboard(arg0);
  }
}
