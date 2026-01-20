// Decompiled with JetBrains decompiler
// Type: Wish.BossCraftingController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossCraftingController : MonoBehaviour
{
  public static BossCraftingController Instance;
  public Animator bossAnim;
  public Animator floatingAnim;
  public HungryMonster bundleOne;
  public HungryMonster bundleTwo;
  public HungryMonster bundleThree;
  public ItemData bundleOnePrefab;
  public ItemData bundleTwoPrefab;
  public ItemData bundleThreePrefab;
  [Header("Drops")]
  [SerializeField]
  private List<RandomArray> _drops;
  private Vector2Int size = Vector2Int.one;

  private void Awake() => BossCraftingController.Instance = this;

  public void GrabBundles()
  {
    foreach (HungryMonster componentsInChild in GameManager.DecorationContainer.GetComponentsInChildren<HungryMonster>(true))
    {
      if (!componentsInChild.transform.parent.name.Equals("Pre-Placed"))
      {
        if (componentsInChild.progressTokenWhenFull.progressID.Equals("HungrySlimeBundleOne"))
          this.bundleOne = componentsInChild;
        if (componentsInChild.progressTokenWhenFull.progressID.Equals("HungrySlimeBundleTwo"))
          this.bundleTwo = componentsInChild;
        if (componentsInChild.progressTokenWhenFull.progressID.Equals("HungrySlimeBundleThree"))
          this.bundleThree = componentsInChild;
      }
    }
  }

  public void OpenBundle()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleOne") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleTwo") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleThree"))
    {
      UIHandler.Instance.HideAllUI();
      if ((Object) this.bundleOne != (Object) null)
      {
        Player.Instance.Interactions.AddInteractable((IInteractable) this.bundleOne);
      }
      else
      {
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(0, 0, 0), this.bundleOnePrefab.id, new byte[0], true, true, false, true);
        this.GrabBundles();
      }
      this.bundleOne.Interact(0);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleOne") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleTwo") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleThree"))
    {
      UIHandler.Instance.HideAllUI();
      if ((Object) this.bundleTwo != (Object) null)
      {
        Player.Instance.Interactions.AddInteractable((IInteractable) this.bundleTwo);
      }
      else
      {
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(-40, 0, 0), this.bundleTwoPrefab.id, new byte[0], true, true, false, true);
        this.GrabBundles();
      }
      this.bundleTwo.Interact(0);
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleOne") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleTwo") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeBundleThree"))
      return;
    UIHandler.Instance.HideAllUI();
    if ((Object) this.bundleThree != (Object) null)
    {
      Player.Instance.Interactions.AddInteractable((IInteractable) this.bundleThree);
    }
    else
    {
      SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(-80, 0, 0), this.bundleThreePrefab.id, new byte[0], true, true, false, true);
      this.GrabBundles();
    }
    this.bundleThree.Interact(0);
  }

  public void ResetBundles()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HungrySlimeBundleOne", false);
    this.bundleOne.ClearMonster();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HungrySlimeBundleTwo", false);
    this.bundleTwo.ClearMonster();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HungrySlimeBundleThree", false);
    this.bundleThree.ClearMonster();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HungrySlimeRewardCutscene", false);
  }

  public IEnumerator GiveRewards()
  {
    BossCraftingController craftingController = this;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HungrySlimeDefeated", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HungrySlimeRewardCutscene", true);
    Player.Instance.AddEXP(ProfessionType.Farming, 250f);
    foreach (RandomArray drop in craftingController._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) craftingController.transform.position.x + (double) craftingController.size.x / 2.0 / 6.0 - 0.5), craftingController.transform.position.y, craftingController.transform.position.z, itemData.id, amount, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
    }
  }
}
