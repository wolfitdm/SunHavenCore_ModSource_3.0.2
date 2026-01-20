// Decompiled with JetBrains decompiler
// Type: Wish.SeedilCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class SeedilCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject seedilPrefab;
  private GameObject seedil;

  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(317f, 157.4976f, -1.41421f);
    Player.Instance.SetPosition(position);
    this.seedil = Object.Instantiate<GameObject>(this.seedilPrefab, position, Quaternion.identity);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    SeedilCutscene seedilCutscene = this;
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Seedil);
    yield return (object) seedilCutscene.DialogueSingleNoResponse(ScriptLocalization.Seedil_Dialogue, true);
    Player.Instance.Inventory.AddItem(12055, 5, 0, true);
    Player.Instance.Inventory.AddItem(12000, 10, 0, true);
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.seedil)
      return;
    DestroyUtilities.DestroyDebug((Object) this.seedil.gameObject);
  }
}
