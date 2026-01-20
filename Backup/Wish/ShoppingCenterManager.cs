// Decompiled with JetBrains decompiler
// Type: Wish.ShoppingCenterManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ShoppingCenterManager : MonoBehaviour
{
  public ShoppingCenterType shoppingCenterType;
  [Header("Assets")]
  [SerializeField]
  private List<GameObject> _preWishAssets;
  [SerializeField]
  private List<GameObject> _postWishAssets;
  private Dictionary<AI, Vector3> npcPosition = new Dictionary<AI, Vector3>();

  private void Awake()
  {
  }

  private void Update()
  {
    if (!PlayerInput.AllowInput || !Input.GetKeyDown(KeyCode.T))
      return;
    this.SetNPCAnimations();
  }

  public void SetNPCAnimations()
  {
    AI woman1 = GameObject.Find("Woman1").GetComponent<AI>();
    woman1.transform.position = this.npcPosition[woman1];
    this.npcPosition[woman1] = woman1.transform.position;
    woman1.gameObject.SetActive(false);
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      woman1.gameObject.SetActive(true);
      DOVirtual.DelayedCall(0.75f, (TweenCallback) (() => woman1.SetFullPath()));
    }));
    AI woman2 = GameObject.Find("Woman2").GetComponent<AI>();
    woman2.transform.position = this.npcPosition[woman2];
    woman2.gameObject.SetActive(true);
    woman2.SetFullPath((UnityAction) (() => DOVirtual.DelayedCall(0.75f, (TweenCallback) (() => woman2.gameObject.SetActive(false)))));
    AI component = GameObject.Find("Nathaniel").GetComponent<AI>();
    component.transform.position = this.npcPosition[component];
    component.gameObject.SetActive(true);
    component.SetFullPath();
  }

  public void SetToPreWish()
  {
    foreach (GameObject preWishAsset in this._preWishAssets)
      preWishAsset.SetActive(true);
    foreach (GameObject postWishAsset in this._postWishAssets)
      postWishAsset.SetActive(false);
  }

  public void SetToPostWish()
  {
    foreach (GameObject preWishAsset in this._preWishAssets)
      preWishAsset.SetActive(false);
    foreach (GameObject postWishAsset in this._postWishAssets)
      postWishAsset.SetActive(true);
  }

  public void SetWish()
  {
    switch (this.shoppingCenterType)
    {
      case ShoppingCenterType.PreWish:
        this.SetToPreWish();
        break;
      case ShoppingCenterType.PostWish:
        this.SetToPostWish();
        break;
    }
  }
}
