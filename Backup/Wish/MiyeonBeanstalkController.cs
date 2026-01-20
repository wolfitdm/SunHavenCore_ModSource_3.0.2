// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonBeanstalkController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class MiyeonBeanstalkController : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject beanstalk;
  [SerializeField]
  private GameObject miyeonPortal;
  [SerializeField]
  private GameObject inspectBeanstalk;
  [SerializeField]
  private GameObject wateredGO;
  [SerializeField]
  private GameObject seedsGO;

  public int Order => 1020;

  public virtual void Initialize()
  {
    this.beanstalk.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MiyeonsBeanStalkCutscene"));
    this.miyeonPortal.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MiyeonsBeanStalkCutscene"));
    if (Player.Instance.QuestList.HasQuest("MiyeonsBeanstalkQuest"))
      this.inspectBeanstalk.SetActive(true);
    if (!Player.Instance.QuestList.HasQuest("MiyeonsGrowBeanstalkQuest"))
      return;
    this.wateredGO.SetActive(true);
    this.seedsGO.SetActive(false);
  }
}
