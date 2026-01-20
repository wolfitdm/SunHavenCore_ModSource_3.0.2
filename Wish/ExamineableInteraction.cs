// Decompiled with JetBrains decompiler
// Type: Wish.ExamineableInteraction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class ExamineableInteraction
{
  public string TextDialogue;
  public string TextDialogueKey;
  [Header("Attack Player")]
  public bool DoDamage;
  public int DamageAmt;
  [Header("SFX")]
  public bool PlaySound;
  public AudioClip SFX;
  [Header("Reward")]
  public bool GiveItem;
  public List<ItemInfo> Reward;
}
