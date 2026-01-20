// Decompiled with JetBrains decompiler
// Type: Wish.FishingRoom
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FishingRoom : MonoBehaviour, IInitializeOnSceneLoad, IDisableOnSceneUnload
{
  [SerializeField]
  private TextMeshProUGUI timerTMP;
  private float timer = 300f;
  private bool beginSession;

  private void Update()
  {
    if (this.beginSession)
    {
      this.timer -= Time.deltaTime;
      this.timer = Mathf.Max(0.0f, this.timer);
    }
    this.timerTMP.text = $"Time left: {((int) this.timer / 60).ToString()}:{((int) ((double) this.timer % 60.0)).ToString("D2")}";
    if ((double) this.timer > 0.0 || Player.Instance.IsFishing)
      return;
    this.EndTime();
  }

  private void EndTime()
  {
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(134.5833f, 129.813f), "Sewer");
  }

  public void Initialize()
  {
    this.timer = 300f;
    FishSpawnManager.fishSpawnGlobalMultiplier = 1.65f;
    Player.Instance.PausePlayerWithDialogue("fishRoom", "We've arrived, traveler. The Midnight Isle is a cursed place, so I shall not anchor here more than 5 minutes... But whenever I have come here in the past, I've always caught a bounty of valuable fish.[]Make haste and catch your bounty, little one.", (UnityAction) (() => this.beginSession = true));
  }

  public void Disable()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (FishingRoom), true);
    FishSpawnManager.fishSpawnGlobalMultiplier = 1f;
  }

  public int Order => 1001;
}
