// Decompiled with JetBrains decompiler
// Type: Wish.Water
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class Water : MonoBehaviour
{
  [SerializeField]
  private Material _liquidMaterial;
  [SerializeField]
  private float _waterBob = 0.25f;
  [SerializeField]
  private float _bobDuration = 5f;
  [SerializeField]
  private bool _updateMeshOnValidate;
  [SerializeField]
  private LiquidType liquidType;

  private void UpdateWaterMesh()
  {
    Material material = new Material(this._liquidMaterial);
    material.SetTextureScale("_NoiseTex", (Vector2) (this.transform.localScale / 3f));
    this.GetComponent<MeshRenderer>().material = material;
  }

  private void UpdateLavaMesh()
  {
    Material material = new Material(this._liquidMaterial);
    material.SetTextureScale("_NoiseTex", new Vector2(this.transform.localScale.x / 1f, this.transform.localScale.y / 3f));
    this.GetComponent<MeshRenderer>().material = material;
  }

  private void Start()
  {
    this.transform.DOLocalMoveZ(this.transform.localPosition.z + this._waterBob, this._bobDuration).SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(-1, LoopType.Yoyo).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine);
  }
}
