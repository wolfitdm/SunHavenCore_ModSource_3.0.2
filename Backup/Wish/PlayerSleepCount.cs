// Decompiled with JetBrains decompiler
// Type: Wish.PlayerSleepCount
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class PlayerSleepCount : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI playerSleepCount;

  private void Awake() => this.playerSleepCount.gameObject.SetActive(false);

  private void Update()
  {
    if (!GameManager.Multiplayer)
      return;
    int num = 0;
    foreach (NetworkGamePlayer networkGamePlayer in NetworkLobbyManager.Instance.GamePlayers.Values)
    {
      if (networkGamePlayer.sleeping)
        ++num;
    }
    if (num > 0)
    {
      this.playerSleepCount.gameObject.SetActive(true);
      this.playerSleepCount.text = $"{num.ToString()}/{NetworkLobbyManager.Instance.GamePlayers.Count.ToString()}";
    }
    else
      this.playerSleepCount.gameObject.SetActive(false);
  }
}
