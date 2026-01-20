// Decompiled with JetBrains decompiler
// Type: Wish.GhostWateringCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class GhostWateringCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject ghostPrefab;
  private GameObject ghost;
  private bool foundCrop;

  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(354.4167f, 124.2151f, 0.0f);
    this.ghost = Object.Instantiate<GameObject>(this.ghostPrefab, position, Quaternion.identity);
    Crop objectOfType = Object.FindObjectOfType<Crop>();
    if ((bool) (Object) objectOfType)
    {
      position = objectOfType.transform.position;
      this.foundCrop = true;
    }
    Player.Instance.SetPosition(position);
    this.ghost.transform.position = position + new Vector3(-3f, 0.0f, 0.0f);
    if (!this.foundCrop)
      return;
    this.ghost.transform.DOBlendableMoveBy(new Vector3(2.5f, 0.0f, 0.0f), 2f).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() => DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.ghost.GetComponentInChildren<Animator>().Play("Water")))));
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    GhostWateringCutscene wateringCutscene = this;
    yield return (object) new WaitForSeconds(0.75f);
    DialogueController.Instance.SetDefaultBox();
    if (wateringCutscene.foundCrop)
    {
      yield return (object) new WaitForSeconds(1.5f);
      yield return (object) wateringCutscene.DialogueSingleNoResponse(ScriptLocalization.GhostWatering_D1, true);
      Player.Instance.Inventory.AddItem(12049, 3, 0, true);
    }
    else
    {
      yield return (object) wateringCutscene.DialogueSingleNoResponse(ScriptLocalization.GhostWatering_D2, true);
      Player.Instance.Inventory.AddItem(12049, 5, 0, true);
      Player.Instance.Inventory.AddItem(12000, 5, 0, true);
    }
    yield return (object) new WaitForSeconds(0.75f);
    wateringCutscene.ghost.GetComponentInChildren<Animator>().Play("Disappear");
    yield return (object) new WaitForSeconds(2.5f);
    if ((bool) (Object) wateringCutscene.ghost)
      DestroyUtilities.DestroyDebug((Object) wateringCutscene.ghost.gameObject);
    yield return (object) new WaitForSeconds(0.5f);
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.ghost)
      return;
    DestroyUtilities.DestroyDebug((Object) this.ghost.gameObject);
  }
}
