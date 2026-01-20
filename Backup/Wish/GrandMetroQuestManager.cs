// Decompiled with JetBrains decompiler
// Type: Wish.GrandMetroQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class GrandMetroQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject anomalyGameObjects;
  [SerializeField]
  private GameObject guardsGroup;

  public void Initialize()
  {
    this.anomalyGameObjects.SetActive((!Player.Instance.QuestList.HasQuest("DebriefingQuest") || !Cutscene.Active) && (!Player.Instance.QuestList.HasQuest("WhatAnAnomalyQuest") || !Cutscene.Active));
    if (!Cutscene.Active)
      return;
    this.guardsGroup.SetActive(false);
  }

  public int Order => 1000;
}
