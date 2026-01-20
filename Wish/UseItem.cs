// Decompiled with JetBrains decompiler
// Type: Wish.UseItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class UseItem : MonoBehaviour
{
  [HideInInspector]
  protected Player player;

  public Player Player => this.player;

  public virtual bool HasConsume => false;

  public virtual bool HasConsumeInActionBar => false;

  public virtual bool RemoveCostume => true;

  public virtual void SetPlayer(Player player) => this.player = player;

  public virtual void SetItemData(ItemData itemData)
  {
  }

  public virtual void Use1()
  {
  }

  public virtual void Use2()
  {
  }

  public virtual void UseDown1()
  {
  }

  public virtual void UseDown2()
  {
  }

  public virtual void UseUp1()
  {
  }

  public virtual void UseUp2()
  {
  }

  public virtual void Consume(int slot)
  {
  }

  public virtual bool Using { get; }

  public bool IsWeapon => this is Weapon;

  public virtual void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
  }

  public static bool DeserializeMeta<T>(byte[] meta, out T data) where T : new()
  {
    if (meta != null)
    {
      if (meta.Length != 0)
      {
        try
        {
          data = ZeroFormatterSerializer.Deserialize<T>(meta);
        }
        catch (Exception ex)
        {
          Debug.Log((object) ex);
          data = new T();
          return false;
        }
        return (object) data != null;
      }
    }
    data = new T();
    return false;
  }

  protected Vector2 GetOffset()
  {
    if (!MouseVisualManager.UsingController)
      return Utilities.DirectionFromMouse((Vector2) (Input.mousePosition + new Vector3(-2f, 10f)), (Vector2) (this.player.transform.position + new Vector3(0.0f, 0.707106769f - this.player.Graphics.position.z, 0.0f)));
    Vector2 vector2 = new Vector2(PlayerInput.GetAxis("RightHorizontal"), PlayerInput.GetAxis("RightVertical"));
    return (double) vector2.magnitude <= 0.05000000074505806 ? Player.Instance.lastWalkingDirection : vector2.normalized;
  }

  protected Vector2 GetOffset(Vector3 position)
  {
    if (!MouseVisualManager.UsingController)
      return Utilities.DirectionFromMouse((Vector2) (Input.mousePosition + new Vector3(-2f, 10f)), (Vector2) (position + new Vector3(0.0f, 0.707106769f - this.player.Graphics.position.z, 0.0f)));
    Vector2 vector2 = new Vector2(PlayerInput.GetAxis("RightHorizontal"), PlayerInput.GetAxis("RightVertical"));
    return (Vector2) ((Vector3) ((double) vector2.magnitude > 0.05000000074505806 ? vector2.normalized : Player.Instance.lastWalkingDirection) - (position - this.player.Graphics.position) / 9f);
  }
}
