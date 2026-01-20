// Decompiled with JetBrains decompiler
// Type: WitherballInvitation
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using Wish;

#nullable disable
public class WitherballInvitation : Inspectable
{
  private void OnEnable()
  {
    if (!this.HasAnyWitherballQuest())
      return;
    Object.Destroy((Object) this.gameObject);
  }

  public override void InteractionAction() => base.InteractionAction();

  public override void EndInteractionAction()
  {
    base.EndInteractionAction();
    Player.Instance.QuestList.StartQuest("Witherball0Quest");
    Object.Destroy((Object) this.gameObject);
  }

  private bool HasAnyWitherballQuest()
  {
    return Player.Instance.QuestList.HasQuest("Witherball0Quest") || Player.Instance.QuestList.HasQuest("Witherball1Quest") || Player.Instance.QuestList.HasQuest("Witherball2Quest") || Player.Instance.QuestList.HasQuest("Witherball3Quest");
  }
}
