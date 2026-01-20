// Decompiled with JetBrains decompiler
// Type: Wish.DynusShadowCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class DynusShadowCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject shadowPrefab;
  private GameObject shadow;

  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(340.4167f, 124.2151f, 0.0f);
    Player.Instance.SetPosition(position);
    this.shadow = Object.Instantiate<GameObject>(this.shadowPrefab, position + new Vector3(0.0f, -15f, -12f), Quaternion.identity);
    this.shadow.transform.DOBlendableMoveBy(new Vector3(5f, 35f, 0.0f), 12f);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    DynusShadowCutscene dynusShadowCutscene = this;
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox("???");
    yield return (object) dynusShadowCutscene.DialogueSingleNoResponse(ScriptLocalization.DynusShadow_D1, false);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) dynusShadowCutscene.DialogueSingleNoResponse(ScriptLocalization.DynusShadow_D2, true);
    Player.Instance.Inventory.AddItem(21130);
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.shadow)
      return;
    DestroyUtilities.DestroyDebug((Object) this.shadow.gameObject);
  }
}
