// Decompiled with JetBrains decompiler
// Type: ControlGuideData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using TMPro;
using UnityEngine;
using Wish;

#nullable disable
[Serializable]
public class ControlGuideData
{
  public string taskID;
  public GameObject taskGO;
  public Progress progress;
  public TextMeshProUGUI controlText;
  public string controlInfo;
  public string controlInfoKey;
  public GameObject checkMark;

  public void SetControlInfo()
  {
    this.controlText.text = LocalizeText.TranslateText(this.controlInfoKey, this.controlInfo);
  }
}
