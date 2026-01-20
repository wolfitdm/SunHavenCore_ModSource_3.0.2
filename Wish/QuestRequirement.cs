// Decompiled with JetBrains decompiler
// Type: Wish.QuestRequirement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using TMPro;

#nullable disable
namespace Wish;

[Serializable]
public abstract class QuestRequirement
{
  public const string completeColor = "<color=#92FF86>";
  public const string notCompleteColor = "<color=#FFFFFF>";

  public abstract bool CheckForCompletion(Quest quest, TextMeshProUGUI questProgressTMP);
}
