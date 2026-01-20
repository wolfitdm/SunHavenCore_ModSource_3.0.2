// Decompiled with JetBrains decompiler
// Type: Wish.DialogueCycle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SunHaven.DataSystems;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class DialogueCycle
{
  public TextAsset text;
  public DialogueDataType dialogueDataType;
  public int relationshipRequirement;
  public List<Progress> characterProgressTokens;
  public List<Progress> worldProgressTokens;
  public List<DialogueSelection> oneLiners;
  public bool hasBeenUsed;
}
