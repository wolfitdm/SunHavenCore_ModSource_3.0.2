// Decompiled with JetBrains decompiler
// Type: Wish.ShootingStarCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ShootingStarCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject shootingStarPrefab;
  private GameObject shootingStar;

  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(340.6667f, 120.7385f, 0.0f);
    Player.Instance.SetPosition(position);
    Vector3 originalPosition = position + new Vector3(18f, 12f, -12f);
    this.shootingStar = UnityEngine.Object.Instantiate<GameObject>(this.shootingStarPrefab, originalPosition, Quaternion.identity);
    bool playedAnimation = false;
    DOVirtual.Float(0.0f, 1f, 3.5f, (TweenCallback<float>) (value =>
    {
      this.shootingStar.transform.position = Vector3.Lerp(originalPosition, position, value);
      if ((double) value < 0.98000001907348633 || playedAnimation)
        return;
      this.shootingStar.GetComponentInChildren<Animator>().Play("Crash");
      this.DelayOneFrame((Action) (() => this.shootingStar.GetComponentInChildren<MeshGenerator>().SetDefault()));
      playedAnimation = true;
    })).SetEase<Tweener>(Ease.Linear);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    ShootingStarCutscene shootingStarCutscene = this;
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) shootingStarCutscene.DialogueSingleWithResponse(ScriptLocalization.ShootingStart_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShootingStar_O4, (UnityAction) (() => Player.Instance.Inventory.AddItem(12007, 3, true))),
      (ScriptLocalization.ShootingStar_O3, (UnityAction) (() => Player.Instance.Inventory.AddItem(60000, 750, true))),
      (ScriptLocalization.ShootingStar_O2, (UnityAction) (() => Player.Instance.Inventory.AddItem(1201, 8, true))),
      (ScriptLocalization.ShootingStar_O1, (UnityAction) (() => Player.Instance.Inventory.AddItem(15025, 1, true)))
    }, new List<string>()
    {
      ScriptLocalization.ShootingStar_D2,
      ScriptLocalization.ShootingStar_D2,
      ScriptLocalization.ShootingStar_D2,
      ScriptLocalization.ShootingStar_D2
    }, true);
  }

  private void OnDestroy()
  {
    if (!(bool) (UnityEngine.Object) this.shootingStar)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.shootingStar.gameObject);
  }
}
