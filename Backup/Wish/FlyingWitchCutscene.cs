// Decompiled with JetBrains decompiler
// Type: Wish.FlyingWitchCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FlyingWitchCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject shootingStar;

  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(340.6667f, 120.7385f, 0.0f);
    Player.Instance.SetPosition(position);
    GameObject gameObject = Object.Instantiate<GameObject>(this.shootingStar, position + new Vector3(-8f, -8f), Quaternion.identity);
    gameObject.transform.DOBlendableMoveBy(new Vector3(20f, 0.0f, 0.0f), 5f).SetEase<Tweener>(Ease.Linear);
    gameObject.transform.DOBlendableMoveBy(new Vector3(0.0f, 4f, -2f), 2.5f);
    gameObject.transform.DOBlendableMoveBy(new Vector3(0.0f, -2f, 1f), 2.5f).SetDelay<Tweener>(2.5f);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    FlyingWitchCutscene flyingWitchCutscene = this;
    yield return (object) new WaitForSeconds(2f);
    yield return (object) flyingWitchCutscene.DialogueSingleWithResponse("<i>It's a shooting star! What will you wish for?</i>", new List<(string, UnityAction)>()
    {
      ("I wish for powerful seeds!", (UnityAction) (() => Player.Instance.Inventory.AddItem(3044, 1, true))),
      ("I wish for money!", (UnityAction) (() => Player.Instance.Inventory.AddItem(3044, 1, true))),
      ("I wish for metal for smithing!", (UnityAction) (() => Player.Instance.Inventory.AddItem(3044, 1, true))),
      ("Give me fish. I want to wish for fish.", (UnityAction) (() => Player.Instance.Inventory.AddItem(3044, 1, true)))
    }, new List<string>()
    {
      "<i>Amazing! It looks like your wish was granted!</i>",
      "<i>Amazing! It looks like your wish was granted!</i>",
      "<i>Amazing! It looks like your wish was granted!</i>",
      "<i>Amazing! It looks like your wish was granted!</i>"
    }, true);
  }
}
