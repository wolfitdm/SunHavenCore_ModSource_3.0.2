// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonBeanstalkInspect
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class MiyeonBeanstalkInspect : Inspectable
{
  public override void InteractionAction()
  {
  }

  public override void EndInteractionAction()
  {
    if (!Player.Instance.QuestList.HasQuest("MiyeonsBeanstalkQuest"))
      return;
    Player.Instance.QuestList.CompleteQuest("MiyeonsBeanstalkQuest");
    Player.Instance.QuestList.StartQuest("MiyeonsWaterBeanstalkQuest");
    this.gameObject.SetActive(false);
  }
}
