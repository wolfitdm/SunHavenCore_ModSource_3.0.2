// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters21BCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class DarkWaters21BCutscene : Cutscene
{
  [SerializeField]
  private List<NPCAI> bandits;
  [SerializeField]
  private BoxCollider2D bossDamageBC;
  [SerializeField]
  private GameObject bossHealthBarGO;
  [SerializeField]
  private EnemyCanvas bossHealthBar;
  [SerializeField]
  private GameObject barrier;
  [Header("Drops")]
  [SerializeField]
  private List<RandomArray> _drops;
  public Vector2Int size = Vector2Int.one;

  private void OnDisable()
  {
    Cutscene.WithinMultipartCutscene = false;
    Cutscene.InInstancedCustcene = false;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Cutscene.WithinMultipartCutscene = false;
    Cutscene.InInstancedCustcene = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters21BCutscene waters21Bcutscene = this;
    UIHandler.Instance.HideAllUI();
    waters21Bcutscene.bossDamageBC.enabled = false;
    yield return (object) new WaitForSeconds(0.25f);
    waters21Bcutscene.StartCoroutine("GiveRewards");
    waters21Bcutscene.bossHealthBar.FadeOutHealthBar();
    yield return (object) new WaitForSeconds(1f);
    waters21Bcutscene.bossHealthBarGO.SetActive(false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters21Bcutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters21B_D01, true);
    waters21Bcutscene.barrier.SetActive(false);
    waters21Bcutscene.Complete();
  }

  private IEnumerator GiveRewards()
  {
    foreach (RandomArray drop in this._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) this.bandits[0].transform.position.x + (double) this.size.x / 2.0 / 6.0 - 0.5), this.bandits[0].transform.position.y, this.bandits[0].transform.position.z, itemData.id, amount, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
    }
  }
}
