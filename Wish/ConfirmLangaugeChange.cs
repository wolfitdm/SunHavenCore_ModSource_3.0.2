// Decompiled with JetBrains decompiler
// Type: Wish.ConfirmLangaugeChange
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ConfirmLangaugeChange : MonoBehaviour, IExternalUIHandler
{
  [SerializeField]
  private TMP_Dropdown dropdown;
  [SerializeField]
  private GameObject confirmChangeUI;
  private string _Language;

  private void OnEnable()
  {
    this.dropdown.onValueChanged.RemoveListener(new UnityAction<int>(this.OnValueChanged));
    string currentLanguage = LocalizationManager.CurrentLanguage;
    if (LocalizationManager.Sources.Count == 0)
      LocalizationManager.UpdateSources();
    List<string> allLanguages = LocalizationManager.GetAllLanguages();
    this.dropdown.ClearOptions();
    this.dropdown.AddOptions(allLanguages);
    this.dropdown.value = allLanguages.IndexOf(currentLanguage);
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnValueChanged));
  }

  private void OnValueChanged(int index)
  {
    UIHandler.Instance.CloseInventory();
    UIHandler.Instance.OpenUI(this.confirmChangeUI, this.confirmChangeUI.transform.parent, externalUIHandler: (IExternalUIHandler) this);
    TMP_Dropdown component = this.GetComponent<TMP_Dropdown>();
    if (index < 0)
    {
      index = 0;
      component.value = index;
    }
    this._Language = component.options[index].text;
  }

  public void ConfirmLanguageChange()
  {
    Debug.Log((object) nameof (ConfirmLanguageChange));
    UIHandler.Instance.CloseExternalUI();
    Time.timeScale = 1f;
    this.ApplyLanguage();
  }

  public void ApplyLanguage()
  {
    if (!LocalizationManager.HasLanguage(this._Language))
      return;
    string previousLanguage = LocalizationManager.CurrentLanguage;
    LanguageLoader.LoadLanguageAsync(this._Language, (Action) (() =>
    {
      LocalizationManager.CurrentLanguage = this._Language;
      SetLanguage.LanguageChangedThisFrame = true;
      Action onLanguageChange = SetLanguage.OnLanguageChange;
      if (onLanguageChange != null)
        onLanguageChange();
      UIHandler.Instance.ExitGame();
      if (!string.IsNullOrEmpty(previousLanguage) && this.gameObject.activeInHierarchy)
        this.StartCoroutine(this.UnloadPreviousLanguage(previousLanguage));
      else
        LanguageLoader.UnloadLanguage(previousLanguage);
    }));
  }

  private IEnumerator UnloadPreviousLanguage(string previousLanguage)
  {
    yield return (object) new WaitForEndOfFrame();
    LanguageLoader.UnloadLanguage(previousLanguage);
  }

  public Vector2 UIPosition => Vector2.zero;

  public void OpenUI()
  {
  }

  public void CloseUI()
  {
    UIHandler.Instance.CloseExternalUI();
    this.dropdown.onValueChanged.RemoveListener(new UnityAction<int>(this.OnValueChanged));
  }
}
