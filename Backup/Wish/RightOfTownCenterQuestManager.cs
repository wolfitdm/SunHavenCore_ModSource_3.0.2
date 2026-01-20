// Decompiled with JetBrains decompiler
// Type: Wish.RightOfTownCenterQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class RightOfTownCenterQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private PlayerBirthdaySurpriseCutscene playerBirthdaySurpriseCutscene;
  public NPCAI ronald;

  public int Order => 100;

  public void Initialize()
  {
    if ((bool) (Object) Player.Instance)
      this.SetInitialNPCs();
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() => this.SetInitialNPCs());
  }

  private void SetInitialNPCs()
  {
    this.SpawnRonald(SingletonBehaviour<DayCycle>.Instance.Time.Hour, 0);
  }

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.SpawnRonald);
    DayCycle.OnHourChange += new UnityAction<int, int>(this.DespawnRonald);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.SpawnRonald);
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.DespawnRonald);
  }

  private void SpawnRonald(int hour, int minute)
  {
    if ((bool) (Object) this.ronald || hour < 6 || hour > 23 || !Player.Instance.QuestList.HasQuest("PlayerBirthdayQuest"))
      return;
    this.ronald = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Ronald", new Vector3(173.9167f, 188.0315f, 0.0f));
    this.ronald.QuestReadyToTurnIn("PlayerBirthdayQuest");
    this.ronald.onInteract += (UnityAction) (() =>
    {
      if (!(bool) (Object) this.playerBirthdaySurpriseCutscene)
        return;
      this.playerBirthdaySurpriseCutscene.ronald = this.ronald;
      this.playerBirthdaySurpriseCutscene.Begin();
    });
  }

  private void DespawnRonald(int hour, int minute)
  {
    if (!(bool) (Object) this.ronald || hour >= 6 && hour <= 18)
      return;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.ronald);
  }
}
