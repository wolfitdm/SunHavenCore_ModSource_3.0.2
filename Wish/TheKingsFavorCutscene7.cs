// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene7
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TheKingsFavorCutscene7 : MonoBehaviour, IInitializeOnSceneLoad
{
  public virtual void Initialize()
  {
    if (!Player.Instance.QuestList.HasQuest("TheKingsFavor7AQuest"))
      return;
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor7AQuest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor7BQuest");
  }

  public int Order => 1000;
}
