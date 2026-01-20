// Decompiled with JetBrains decompiler
// Type: Wish.MainMenuPopups
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using Sirenix.Utilities;
using System;
using System.IO;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class MainMenuPopups : MonoBehaviour
{
  [SerializeField]
  private GameObject popupGameObject;
  [SerializeField]
  private TextMeshProUGUI popupTitleTMP;
  [SerializeField]
  private TextMeshProUGUI popupDescriptionTMP;
  private string pluginsFolderPath;

  private void Awake()
  {
    GlobalEvents.OnPlayingNewVersion += new Action<string, string>(this.OnPlayingNewVersion);
    this.pluginsFolderPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "BepInEx/Plugins");
    this.popupGameObject.SetActive(false);
  }

  private void OnDestroy()
  {
    GlobalEvents.OnPlayingNewVersion -= new Action<string, string>(this.OnPlayingNewVersion);
  }

  private void OnPlayingNewVersion(string arg1, string arg2)
  {
    if (!Directory.Exists(this.pluginsFolderPath) || Directory.GetFiles(this.pluginsFolderPath).Length == 0)
      return;
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      if (arg1.IsNullOrWhitespace())
        arg1 = "1.3";
      this.SendPopup("Warning!", $"You are playing on a new version of Sun Haven. Make sure to <b>disable or update your mods</b> before playing!\n\n<align=center>Version Change: {arg1} -> {arg2}");
    }));
  }

  public void SendPopup(string popupTitle, string popupString)
  {
    this.popupTitleTMP.text = popupTitle;
    this.popupDescriptionTMP.text = popupString;
    this.popupGameObject.SetActive(true);
    this.popupGameObject.transform.DOUIFadeIn();
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.popupGameObject.transform);
  }

  public void ClosePopup()
  {
    this.popupGameObject.SetActive(false);
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.popupGameObject.transform);
  }
}
