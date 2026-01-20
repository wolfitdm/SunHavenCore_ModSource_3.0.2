// Decompiled with JetBrains decompiler
// Type: Wish.UpdateCurrentLanguage
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class UpdateCurrentLanguage : MonoBehaviour
{
  private void Start() => SetLanguage.OnLanguageChange += new Action(this.UpdateLanguage);

  private void OnDestroy() => SetLanguage.OnLanguageChange -= new Action(this.UpdateLanguage);

  private void UpdateLanguage()
  {
  }
}
