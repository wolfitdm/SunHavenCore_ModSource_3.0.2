// Decompiled with JetBrains decompiler
// Type: Wish.DeliveryDragonCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DeliveryDragonCutscene : OvernightCutscene
{
  [SerializeField]
  private GameObject dragonPrefab;
  private GameObject dragon;

  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(340.4167f, 124.2151f, 0.0f);
    Player.Instance.SetPosition(position);
    this.dragon = Object.Instantiate<GameObject>(this.dragonPrefab, position + new Vector3(-5f, -15f, -12f), Quaternion.identity);
    this.dragon.transform.DOBlendableMoveBy(new Vector3(5f, 10f, 0.0f), 4.5f);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    DeliveryDragonCutscene deliveryDragonCutscene = this;
    yield return (object) new WaitForSeconds(2f);
    bool correctAnswer = false;
    string correctNpc = "";
    int num = Random.Range(0, 3);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.DeliveryDragon);
    switch (num)
    {
      case 0:
        correctNpc = "Lucia";
        yield return (object) deliveryDragonCutscene.DialogueSingle(ScriptLocalization.DeliveryDragon_D1, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DeliveryDragon_O1A, (UnityAction) (() => correctAnswer = true)),
          (ScriptLocalization.DeliveryDragon_O1B, (UnityAction) (() => correctAnswer = false)),
          (ScriptLocalization.DeliveryDragon_O1C, (UnityAction) (() => correctAnswer = false)),
          (ScriptLocalization.DeliveryDragon_O1D, (UnityAction) (() => correctAnswer = false))
        }, false);
        break;
      case 1:
        correctNpc = "Wornhardt";
        yield return (object) deliveryDragonCutscene.DialogueSingle(ScriptLocalization.DeliveryDragon_D2, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DeliveryDragon_O2A, (UnityAction) (() => correctAnswer = false)),
          (ScriptLocalization.DeliveryDragon_O2B, (UnityAction) (() => correctAnswer = false)),
          (ScriptLocalization.DeliveryDragon_O2C, (UnityAction) (() => correctAnswer = true)),
          (ScriptLocalization.DeliveryDragon_O2D, (UnityAction) (() => correctAnswer = false))
        }, false);
        break;
      case 2:
        correctNpc = "Solon";
        yield return (object) deliveryDragonCutscene.DialogueSingle(ScriptLocalization.DeliveryDragon_D3, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DeliveryDragon_O3D, (UnityAction) (() => correctAnswer = true)),
          (ScriptLocalization.DeliveryDragon_O3C, (UnityAction) (() => correctAnswer = false)),
          (ScriptLocalization.DeliveryDragon_O3B, (UnityAction) (() => correctAnswer = false)),
          (ScriptLocalization.DeliveryDragon_O3A, (UnityAction) (() => correctAnswer = false))
        }, false);
        break;
    }
    yield return (object) deliveryDragonCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveryDragon_D4, false);
    DialogueController.Instance.SetDefaultBox();
    if (correctAnswer)
    {
      yield return (object) deliveryDragonCutscene.DialogueSingleNoResponse(ScriptLocalization.DeliveryDragon_D5, true);
      Player.Instance.Inventory.AddItem(18025);
    }
    else
      yield return (object) deliveryDragonCutscene.DialogueSingleNoResponse($"{ScriptLocalization.DeliveryDragon_D6} {correctNpc}!", true);
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.dragon)
      return;
    DestroyUtilities.DestroyDebug((Object) this.dragon.gameObject);
  }
}
