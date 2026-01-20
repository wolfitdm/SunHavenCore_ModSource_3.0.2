// Decompiled with JetBrains decompiler
// Type: Wish.CropCircleCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class CropCircleCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject eliosShadow;

  protected override void OnStartOvernightCutscene()
  {
    Object.Instantiate<GameObject>(this.eliosShadow, new Vector3(340.4167f, 124.2151f, 0.0f), Quaternion.identity).transform.DOBlendableMoveBy(new Vector3(5f, 40f, 0.0f), 10f);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    CropCircleCutscene cropCircleCutscene = this;
    yield return (object) new WaitForSeconds(2f);
    yield return (object) cropCircleCutscene.DialogueSingleNoResponse(ScriptLocalization.CropCircle_D1, true);
    Player.Instance.Inventory.AddItem(3044);
  }
}
