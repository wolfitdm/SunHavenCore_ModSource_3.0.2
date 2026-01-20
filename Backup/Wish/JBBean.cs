// Decompiled with JetBrains decompiler
// Type: Wish.JBBean
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class JBBean : MonoBehaviour
{
  public Vector3 moveTarget;
  public static List<int> PositionInJarNumbers = new List<int>();
  private bool moving;
  private bool bobbing;

  private void Start()
  {
    this.moving = true;
    this.moveTarget = JBController.Instance.JellyPath[0].transform.position;
  }

  private void Update()
  {
    if (this.moving)
    {
      DOTween.To((DOGetter<Vector3>) (() => this.transform.position), (DOSetter<Vector3>) (x => this.transform.position = x), this.moveTarget, 0.1f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine);
    }
    else
    {
      Vector3 endValue1 = new Vector3(this.transform.position.x, this.transform.position.y + 1f, this.transform.position.z);
      Vector3 endValue2 = new Vector3(this.transform.position.x, this.transform.position.y - 1f, this.transform.position.z);
      if (this.bobbing)
        DOTween.To((DOGetter<Vector3>) (() => this.transform.position), (DOSetter<Vector3>) (y => this.transform.position = y), endValue1, 0.2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine);
      else
        DOTween.To((DOGetter<Vector3>) (() => this.transform.position), (DOSetter<Vector3>) (y => this.transform.position = y), endValue2, 0.2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine);
    }
  }

  private void Bob() => this.bobbing = !this.bobbing;

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.name.Contains("Point00"))
      this.moveTarget = JBController.Instance.JellyPath[1].transform.position;
    if (other.name.Contains("Point01"))
      this.moveTarget = JBController.Instance.JellyPath[2].transform.position;
    if (other.name.Contains("Point02"))
      this.moveTarget = JBController.Instance.JellyPath[3].transform.position;
    if (other.name.Contains("Point03"))
      this.moveTarget = JBController.Instance.JellyPath[4].transform.position;
    if (other.name.Contains("Point04"))
      this.moveTarget = JBController.Instance.JellyPath[5].transform.position;
    if (other.name.Contains("Point05"))
      this.moveTarget = JBController.Instance.JellyPath[6].transform.position;
    if (!other.name.Contains("Point06"))
      return;
    AudioManager.Instance.PlayAudio(JBController.Instance.SFX_BeanDrop, 1f);
    this.transform.position = this.moveTarget;
    int index = this.NewNumber(JBController.Instance.JarPos.Length);
    this.moveTarget = JBController.Instance.JarPos[index].transform.position;
    this.Invoke("EndMoving", 0.5f);
  }

  private void EndMoving()
  {
    this.moving = false;
    this.InvokeRepeating("Bob", 0.0f, 0.5f);
  }

  private int NewNumber(int r)
  {
    int num = 0;
    while (num == 0)
    {
      num = Random.Range(0, r);
      if (!JBBean.PositionInJarNumbers.Contains(num))
        JBBean.PositionInJarNumbers.Add(num);
      else
        num = 0;
    }
    return num;
  }
}
