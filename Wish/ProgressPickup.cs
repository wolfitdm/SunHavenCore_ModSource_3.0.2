// Decompiled with JetBrains decompiler
// Type: Wish.ProgressPickup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ProgressPickup : PickupDecoration, IInitializeOnSceneLoad
{
  [SerializeField]
  private ProgressCheck progress;
  [SerializeField]
  private QuestAsset quest;

  public new void Initialize()
  {
    this.gameObject.SetActive(this.progress.IsComplete() && !Player.Instance.QuestList.HasQuestInternal(this.quest.questName));
    this.meshGenerator.enabled = true;
    this.meshGenerator.GenerateMesh();
  }

  public new int Order => 1001;

  public override void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    Player.Instance.Pickup(this.itemData.id);
    this.gameObject.SetActive(false);
    this.progress.SetIncomplete();
    if (!(bool) (Object) this.quest)
      return;
    Player.Instance.QuestList.StartQuest(this.quest);
  }

  public void SetActive()
  {
    this.progress.SetComplete();
    this.Initialize();
  }
}
