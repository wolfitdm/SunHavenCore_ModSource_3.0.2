// Decompiled with JetBrains decompiler
// Type: Wish.LanternFestGroupRun
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LanternFestGroupRun : MonoBehaviour
{
  [SerializeField]
  private NPCAI topi;
  [SerializeField]
  private NPCAI pod;
  [SerializeField]
  private NPCAI donovan;
  [SerializeField]
  private List<PathDescription> donovanRun;
  [SerializeField]
  private List<PathDescription> topiRun;
  [SerializeField]
  private List<PathDescription> podRun;
  protected uint _continue;

  private void Start() => this.StartCoroutine(this.ChaseWalkPaths());

  public IEnumerator ChaseWalkPaths()
  {
    LanternFestGroupRun lanternFestGroupRun = this;
    while (true)
    {
      // ISSUE: reference to a compiler-generated method
      lanternFestGroupRun.donovan.SetFullPath(lanternFestGroupRun.donovanRun, new UnityAction(lanternFestGroupRun.\u003CChaseWalkPaths\u003Eb__8_0), 0.0f, true);
      // ISSUE: reference to a compiler-generated method
      lanternFestGroupRun.pod.SetFullPath(lanternFestGroupRun.podRun, new UnityAction(lanternFestGroupRun.\u003CChaseWalkPaths\u003Eb__8_1), 0.0f, true);
      // ISSUE: reference to a compiler-generated method
      lanternFestGroupRun.topi.SetFullPath(lanternFestGroupRun.topiRun, new UnityAction(lanternFestGroupRun.\u003CChaseWalkPaths\u003Eb__8_2), 0.0f, true);
      yield return (object) lanternFestGroupRun.WaitForContinue();
    }
  }

  protected virtual IEnumerator WaitForContinue()
  {
    while (this._continue <= 0U)
      yield return (object) null;
    --this._continue;
  }

  protected virtual void Continue() => ++this._continue;
}
