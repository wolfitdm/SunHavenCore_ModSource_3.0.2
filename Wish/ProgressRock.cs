// Decompiled with JetBrains decompiler
// Type: Wish.ProgressRock
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ProgressRock : Rock, IInitializeOnSceneLoad
{
  [SerializeField]
  private ItemData itemToDrop;
  [SerializeField]
  private QuestAsset quest;
  [SerializeField]
  private ProgressCheck progress;

  public override bool Pickaxeable => this.pickaxeable && this.isActiveAndEnabled;

  protected override void HandleRockDrop(
    bool homeIn,
    float rustyKeyDropMultiplier,
    bool brokeUsingPickaxe)
  {
    this.progress.SetIncomplete();
    if ((bool) (Object) this.quest)
      Player.Instance.QuestList.StartQuest(this.quest);
    Vector3 vector3 = new Vector3(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z);
    Pickup.Spawn(vector3.x, vector3.y, vector3.z, this.itemToDrop.id);
    this.Disable();
  }

  protected void Enable()
  {
    this.UpdatePosition();
    this.graphics.gameObject.SetActive(true);
    this.enabled = true;
  }

  protected void Disable()
  {
    this.graphics.gameObject.SetActive(false);
    this.enabled = false;
  }

  public void Initialize()
  {
    if (this.progress.IsComplete())
      this.Enable();
    else
      this.Disable();
  }

  public int Order => 1001;

  public void SetActive()
  {
    this.progress.SetComplete();
    this.Initialize();
  }
}
