// Decompiled with JetBrains decompiler
// Type: Wish.EarthquakeSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class EarthquakeSpell : SpellUseItem
{
  [SerializeField]
  private Earthspike earthSpike;
  [SerializeField]
  private float fireballSpeed = 20f;

  public override void UseDown1()
  {
    Vector2 offset = Utilities.DirectionFromMouse((Vector2) Input.mousePosition, (Vector2) (this.player.transform.position + new Vector3(0.0f, 0.707106769f - this.player.Graphics.position.z, 0.0f)));
    int nodeAmount = GameSave.Farming.GetNodeAmount("Farming5a");
    if ((double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset))
      return;
    this.StartCoroutine(this.Cast(nodeAmount));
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
    this.StartCoroutine(this.Cast((int) skillLevel, false));
  }

  private IEnumerator Cast(int skillLevel, bool fromLocalPlayer = true)
  {
    EarthquakeSpell earthquakeSpell = this;
    earthquakeSpell.Casting = true;
    earthquakeSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.25f / earthquakeSpell.AttackSpeed());
    earthquakeSpell._swingAnimation = SwingAnimation.SpellCast;
    yield return (object) new WaitForSeconds(0.1f / earthquakeSpell.AttackSpeed());
    earthquakeSpell.StartCoroutine(earthquakeSpell.SpawnEarthquake(earthquakeSpell.player.Position, skillLevel, fromLocalPlayer));
    yield return (object) new WaitForSeconds(0.35f / earthquakeSpell.AttackSpeed());
    earthquakeSpell._swingAnimation = SwingAnimation.None;
    earthquakeSpell.Casting = false;
  }

  public IEnumerator SpawnEarthquake(Vector2Int position, int skillLevel, bool fromLocalPlayer = true)
  {
    int numRings = 5;
    Vector2 realPosition = new Vector2((float) position.x, (float) position.y * 1.41421354f);
    int i;
    if (numRings % 2 == 1)
    {
      for (i = 0; (double) i < (double) numRings / 2.0; ++i)
      {
        for (int index1 = -i; index1 <= i; ++index1)
        {
          for (int index2 = -i; index2 <= i; ++index2)
          {
            if (index1 == -i || index1 == i || index2 == -i || index2 == i)
            {
              Vector2Int position1 = new Vector2Int(position.x + index1, position.y + index2);
              if (SingletonBehaviour<TileManager>.Instance.IsHoeable(position1) || SingletonBehaviour<TileManager>.Instance.IsFarmable(position1))
              {
                Vector2 vector2_1 = (Vector2) new Vector3((float) (position.x + index1), (float) (position.y + index2) * 1.41421354f);
                Earthspike earthspike = Object.Instantiate<Earthspike>(this.earthSpike, (Vector3) (vector2_1 + new Vector2(0.5f, 0.0f)), Quaternion.identity);
                Vector2 vector2_2 = vector2_1 - realPosition;
                Direction direction = (double) Mathf.Abs(vector2_2.x) <= (double) Mathf.Abs(vector2_2.y / 1.41421354f) ? ((double) Mathf.Sign(vector2_2.y) == 1.0 ? Direction.North : Direction.South) : ((double) Mathf.Sign(vector2_2.x) == 1.0 ? Direction.East : Direction.West);
                Vector2Int position2 = position1;
                int num1 = (int) direction;
                int num2 = fromLocalPlayer ? 1 : 0;
                earthspike.Initialize(position2, (Direction) num1, num2 != 0);
              }
            }
          }
        }
        yield return (object) new WaitForSeconds(0.1f);
      }
    }
    else
    {
      for (i = 0; (double) i <= (double) numRings / 2.0; ++i)
      {
        for (int index3 = -i; index3 < i; ++index3)
        {
          for (int index4 = -i; index4 < i; ++index4)
          {
            if (index3 == -i || index3 == i - 1 || index4 == -i || index4 == i - 1)
            {
              Vector2Int position3 = new Vector2Int((int) ((double) (position.x + index3) + 0.5), (int) ((double) (position.y + index4) + 0.5));
              if (SingletonBehaviour<TileManager>.Instance.IsHoeable(position3) || SingletonBehaviour<TileManager>.Instance.IsFarmable(position3))
              {
                Vector2 vector2_3 = (Vector2) new Vector3((float) (position.x + index3), (float) (position.y + index4) * 1.41421354f);
                Earthspike earthspike = Object.Instantiate<Earthspike>(this.earthSpike, (Vector3) (vector2_3 + new Vector2(0.5f, 0.0f)), Quaternion.identity);
                Vector2 vector2_4 = vector2_3 - realPosition;
                Direction direction = (double) Mathf.Abs(vector2_4.x) <= (double) Mathf.Abs(vector2_4.y / 1.41421354f) ? ((double) Mathf.Sign(vector2_4.y) == 1.0 ? Direction.North : Direction.South) : ((double) Mathf.Sign(vector2_4.x) == 1.0 ? Direction.East : Direction.West);
                Vector2Int position4 = position3;
                int num3 = (int) direction;
                int num4 = fromLocalPlayer ? 1 : 0;
                earthspike.Initialize(position4, (Direction) num3, num4 != 0);
              }
            }
          }
        }
        yield return (object) new WaitForSeconds(0.1f);
      }
    }
  }
}
