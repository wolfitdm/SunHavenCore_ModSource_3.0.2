// Decompiled with JetBrains decompiler
// Type: Wish.Selectable`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(8000)]
public class Selectable<T> : UseItem where T : Decoration
{
  protected T _currentDecoration;
  protected GameObject _selection;
  protected Vector2 pos;
  protected bool canUpdateSelection = true;

  protected virtual void Awake()
  {
    this._selection = this.transform.Find("Selection").gameObject;
    this._selection.transform.SetToPlayerScene();
    this._selection.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
    this._selection.transform.rotation = Quaternion.identity;
  }

  protected virtual void LateUpdate()
  {
    if (GameManager.SceneTransitioning || !this.canUpdateSelection)
      return;
    switch (this.player.facingDirection)
    {
      case Direction.North:
        this.transform.localPosition = new Vector3(0.0f, 0.025f, 0.3333f);
        break;
      case Direction.South:
        this.transform.localPosition = new Vector3(0.0f, 0.025f, -0.3333f);
        break;
      default:
        this.transform.localPosition = new Vector3(0.0f, 0.025f, 0.0f);
        break;
    }
    this.pos = Utilities.MousePositionFloat();
    float num = 2f;
    this.pos.x = Mathf.Clamp(this.pos.x, this.player.ExactGraphicsPosition.x - num, this.player.ExactGraphicsPosition.x + num);
    this.pos.y = Mathf.Clamp(this.pos.y, this.player.ExactGraphicsPosition.y - num, this.player.ExactGraphicsPosition.y + num);
    T obj;
    this._currentDecoration = SingletonBehaviour<GameManager>.Instance.TryGetObject<T>(new Vector3Int((int) this.pos.x, (int) ((double) this.pos.y - (double) this.Player.Graphics.position.z), 0), out obj) ? obj : default (T);
    if ((bool) (Object) this._currentDecoration)
      this.SetSelectionOnDecoration((Decoration) this._currentDecoration);
    else
      this._selection.SetActive(false);
  }

  protected virtual void OnDisable()
  {
    if (GameManager.ApplicationQuitting || GameManager.SceneTransitioning)
      return;
    DestroyUtilities.DestroyDebug((Object) this._selection);
  }

  protected void SetSelectionOnDecoration(Decoration decoration)
  {
    if (!(bool) (Object) decoration || !(bool) (Object) this._selection)
      return;
    this._selection.SetActive(true);
    Transform transform = this._selection.gameObject.transform;
    double x1 = (double) decoration.transform.position.x;
    Vector2Int size = decoration.Size;
    double num1 = 0.5 * (double) size.x / 6.0;
    double x2 = x1 + num1;
    double y1 = (double) decoration.transform.position.y;
    size = decoration.Size;
    double num2 = 0.5 * (double) size.y / 6.0 * 1.4142135381698608;
    double y2 = y1 + num2;
    double z = (double) decoration.transform.position.z;
    Vector3 vector3 = new Vector3((float) x2, (float) y2, (float) z);
    transform.position = vector3;
    this._selection.gameObject.transform.position += new Vector3(0.0f, -0.25f, -0.25f);
    this._selection.GetComponent<SpriteRenderer>().size = decoration.Size.ToVector2() / 6f + Vector2.one * 0.25f;
  }
}
