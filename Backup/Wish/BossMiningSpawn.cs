// Decompiled with JetBrains decompiler
// Type: Wish.BossMiningSpawn
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class BossMiningSpawn : MonoBehaviour, IInitializeOnSceneLoad
{
  public GameObject MiningBoss;
  [SerializeField]
  private bool _dizzyCanSpawn;
  [SerializeField]
  private bool _dizzyDefeated;

  public virtual void Initialize()
  {
    this._dizzyCanSpawn = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DizzyCanSpawn");
    this._dizzyDefeated = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("DizzyDefeated");
    if (this._dizzyCanSpawn && !this._dizzyDefeated)
      this.MiningBoss.SetActive(true);
    else
      this.MiningBoss.SetActive(false);
  }

  public int Order => 1000;
}
