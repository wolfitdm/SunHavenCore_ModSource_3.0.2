// Decompiled with JetBrains decompiler
// Type: Wish.ConsumableStat
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ConsumableStat : UseItem
{
  [SerializeField]
  protected Vector2Int statRange = new Vector2Int(1, 3);
  [SerializeField]
  protected ItemData itemData;
  [SerializeField]
  protected StatType stat;
  public AudioClip audio;

  public override bool HasConsume => true;

  public override void Consume(int slot)
  {
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(this.stat, (float) (int) Random.Range((float) this.statRange.x, (float) this.statRange.y));
    if ((bool) (Object) this.audio)
      AudioManager.Instance.PlayAudio(this.audio);
    Player.Instance.Inventory.RemoveItem(this.itemData.id, 1, slot);
  }

  public override void Use1()
  {
    if (!MouseVisualManager.UsingController)
      return;
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(this.stat, (float) (int) Random.Range((float) this.statRange.x, (float) this.statRange.y));
    if ((bool) (Object) this.audio)
      AudioManager.Instance.PlayAudio(this.audio);
    Player.Instance.Inventory.RemoveItem(this.itemData.id, 1);
  }
}
