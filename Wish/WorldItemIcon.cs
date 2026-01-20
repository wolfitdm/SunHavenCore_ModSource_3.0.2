// Decompiled with JetBrains decompiler
// Type: Wish.WorldItemIcon
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using PSS;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WorldItemIcon : MonoBehaviour
{
  [SerializeField]
  private SpriteRenderer meshGenerator;

  public void Initialize(Item item)
  {
    if (item == null || !Database.ValidID(item.ID()))
    {
      Debug.Log((object) "Invalid Item");
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
    }
    else
      Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
      {
        this.meshGenerator.sprite = item.ID() != 0 ? itemData.icon : SingletonBehaviour<Prefabs>.Instance.coins;
        this.meshGenerator.enabled = true;
        Transform child = this.transform.GetChild(0);
        double num1 = 0.5 - (double) itemData.icon.pivot.x / 24.0;
        Rect rect = itemData.icon.rect;
        double x1 = (double) rect.max.x;
        rect = itemData.icon.rect;
        double x2 = (double) rect.min.x;
        double num2 = x1 - x2;
        Vector3 vector3 = (Vector3) new Vector2((float) (num1 * num2 / -24.0), 0.0f);
        child.localPosition = vector3;
      }));
  }

  public static WorldItemIcon Spawn(float x, float y, float z, Item item)
  {
    if (!Database.ValidID(item.ID()))
      return (WorldItemIcon) null;
    WorldItemIcon component = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.WorldItemIcon, new Vector3(x, y, z), Quaternion.identity).gameObject.GetComponent<WorldItemIcon>();
    component.Initialize(item);
    return component;
  }

  public void GoTo(Transform target, Vector3 offset, UnityAction onReachedTarget)
  {
    DOVirtual.Float(0.0f, 1f, 1.25f, (TweenCallback<float>) (value => this.transform.position = Vector3.Lerp(this.transform.position, target.position + offset, value))).SetEase<Tweener>(Ease.InExpo).OnComplete<Tweener>((TweenCallback) (() =>
    {
      this.transform.position = target.position + offset;
      UnityAction unityAction = onReachedTarget;
      if (unityAction == null)
        return;
      unityAction();
    }));
  }

  private IEnumerator GoToRoutine(Transform target, Vector3 offset, UnityAction onReachedTarget)
  {
    WorldItemIcon worldItemIcon = this;
    while ((double) (worldItemIcon.transform.position - target.position - offset).magnitude > 0.125)
      yield return (object) null;
    worldItemIcon.transform.position = target.position + offset;
    UnityAction unityAction = onReachedTarget;
    if (unityAction != null)
      unityAction();
  }
}
