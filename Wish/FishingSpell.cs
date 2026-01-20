// Decompiled with JetBrains decompiler
// Type: Wish.FishingSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FishingSpell : SpellUseItem
{
  [SerializeField]
  private FishingBubble _fishingBubblePrefab;

  public override void UseDown1()
  {
    Vector2 offset = this.GetOffset();
    int nodeAmount = GameSave.Fishing.GetNodeAmount("Fishing7a");
    if ((double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset))
      return;
    this.StartCoroutine(this.Cast(this.player.facingDirection, nodeAmount));
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)]);
    this.SpellEvent(offset, ZeroFormatterSerializer.Serialize<SpellData>(new SpellData()
    {
      skillLevel = (byte) nodeAmount
    }));
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    byte skillLevel = 1;
    SpellData data;
    if (UseItem.DeserializeMeta<SpellData>(meta, out data))
      skillLevel = data.skillLevel;
    this.Attack(mousePosition);
    this.StartCoroutine(this.Cast(this.player.facingDirection, (int) skillLevel, false));
  }

  private IEnumerator Cast(Direction direction, int skillLevel, bool fromLocalPlayer = true)
  {
    FishingSpell fishingSpell = this;
    fishingSpell.Casting = true;
    fishingSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.3f / fishingSpell.AttackSpeed());
    fishingSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.1f / fishingSpell.AttackSpeed());
    Object.Instantiate<FishingBubble>(fishingSpell._fishingBubblePrefab, fishingSpell.transform.position + new Vector3(0.0f, 0.0f, -2f), Quaternion.identity).SetBubblePath(direction, skillLevel, fromLocalPlayer);
    yield return (object) new WaitForSeconds(0.45f / fishingSpell.AttackSpeed());
    fishingSpell._swingAnimation = SwingAnimation.None;
    fishingSpell.Casting = false;
  }
}
