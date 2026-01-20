// Decompiled with JetBrains decompiler
// Type: DialogueBlock
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using Wish;

#nullable disable
[Serializable]
public class DialogueBlock
{
  [Header("Option")]
  public string option;
  [Header("Option Actions")]
  public EmoteType optionEmotion;
  public float optionHearts;
  public QuestAsset optionQuest;
  public bool permanent;
  public bool end;
  public string teleport;
  public string optionItem;
  public int optionItemAmt;
  [Header("Response")]
  public string response;
  [Header("Translation Keys")]
  public string keyOption;
  public string keyResponse;
}
