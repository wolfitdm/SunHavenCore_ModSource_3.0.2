// Decompiled with JetBrains decompiler
// Type: Wish.SnowFestivalEventNPCSnowball
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class SnowFestivalEventNPCSnowball : MonoBehaviour
{
  [SerializeField]
  private int distance;
  [SerializeField]
  private bool IsOnDariusTeam;
  [SerializeField]
  private bool IsOnLuciaTeam;
  [SerializeField]
  private bool IsOnPlayersTeam;

  private void OnEnable()
  {
    this.IsOnPlayersTeam = this.CheckTeam();
    this.transform.DOMoveY((float) this.distance, 2f);
  }

  private bool CheckTeam()
  {
    return this.IsOnDariusTeam && SnowFestivalController.Instance.IsOnDariusTeam || this.IsOnLuciaTeam && SnowFestivalController.Instance.IsOnLuciaTeam;
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.name == "FortBarrier")
      Object.Destroy((Object) this.gameObject);
    if (!(other.tag == "Player"))
      return;
    if (!this.IsOnPlayersTeam)
    {
      SnowFestivalSnowballFight.Instance.UpdateScore(-1, true);
      FloatingTextManager.Instance.SpawnFloatingDamageText(1, this.transform.position + Vector3.up * 2.3f, DamageType.Enemy);
    }
    Object.Destroy((Object) this.gameObject);
  }
}
