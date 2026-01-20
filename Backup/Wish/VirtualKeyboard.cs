// Decompiled with JetBrains decompiler
// Type: Wish.VirtualKeyboard
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class VirtualKeyboard : SingletonBehaviour<VirtualKeyboard>
{
  public GameObject keyboardPanel;
  public List<UnityEngine.UI.Button> buttons;
  public TextMeshProUGUI questionTMP;
  public TextMeshProUGUI inputTMP;
  private bool isOpen;
  private SunHavenInputField currentInputField;
  private bool caps;
  private Action onClose;

  private void OnEnable() => this.Capitalize(false);

  private void Start()
  {
    this.keyboardPanel.SetActive(false);
    foreach (UnityEngine.UI.Button button1 in this.buttons)
    {
      UnityEngine.UI.Button button = button1;
      button.onClick.AddListener((UnityAction) (() => this.HandleButtonPress(button.GetComponentInChildren<TextMeshProUGUI>().text)));
    }
  }

  private void Update()
  {
    if (!((UnityEngine.Object) this.currentInputField != (UnityEngine.Object) null))
      return;
    this.inputTMP.text = this.currentInputField.text;
  }

  public void Open(SunHavenInputField inputField, string question, Action onClose)
  {
    if (this.isOpen)
      return;
    this.isOpen = true;
    this.currentInputField = inputField;
    this.questionTMP.text = question;
    this.keyboardPanel.SetActive(true);
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.keyboardPanel.transform);
    this.onClose = onClose;
  }

  public void Close()
  {
    if (!this.isOpen)
      return;
    this.isOpen = false;
    this.currentInputField = (SunHavenInputField) null;
    this.keyboardPanel.SetActive(false);
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.keyboardPanel.transform);
    Action onClose = this.onClose;
    if (onClose != null)
      onClose();
    this.onClose = (Action) null;
  }

  public void OnCaps() => this.Capitalize(!this.caps);

  public void Capitalize(bool caps)
  {
    this.caps = caps;
    foreach (Component button in this.buttons)
    {
      TextMeshProUGUI componentInChildren = button.GetComponentInChildren<TextMeshProUGUI>(true);
      char ch = componentInChildren.text[0];
      if (componentInChildren.text.Length <= 1 && (ch >= 'a' && ch <= 'z' || ch >= 'A' && ch <= 'Z'))
        componentInChildren.text = caps ? componentInChildren.text.ToUpper() : componentInChildren.text.ToLower();
    }
  }

  private void HandleButtonPress(string input)
  {
    switch (input)
    {
      case "Back":
        this.OnBackspaceButtonPress();
        break;
      case "_":
        this.OnSpaceButtonPress();
        break;
      case "Ok":
        this.Close();
        break;
      case "Caps":
        this.OnCaps();
        break;
      case "Clear":
        this.OnClearButtonPress();
        break;
      default:
        this.OnKeyboardButtonPress(input);
        break;
    }
  }

  private void OnKeyboardButtonPress(string input)
  {
    if (!((UnityEngine.Object) this.currentInputField != (UnityEngine.Object) null))
      return;
    this.currentInputField.text += input;
  }

  private void OnBackspaceButtonPress()
  {
    if (!((UnityEngine.Object) this.currentInputField != (UnityEngine.Object) null) || this.currentInputField.text.Length <= 0)
      return;
    this.currentInputField.text = this.currentInputField.text.Substring(0, this.currentInputField.text.Length - 1);
  }

  private void OnSpaceButtonPress()
  {
    if (!((UnityEngine.Object) this.currentInputField != (UnityEngine.Object) null))
      return;
    this.currentInputField.text += " ";
  }

  private void OnClearButtonPress()
  {
    if (!((UnityEngine.Object) this.currentInputField != (UnityEngine.Object) null))
      return;
    this.currentInputField.text = "";
  }
}
