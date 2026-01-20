// Decompiled with JetBrains decompiler
// Type: Wish.FishingPermit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FishingPermit : UseItem
{
  [SerializeField]
  protected Progress progress;
  [SerializeField]
  private bool isSewerPermit;
  [SerializeField]
  private int tier;
  public static UnityAction onActivateLicense;

  public override bool HasConsume => true;

  public override void Consume(int slot)
  {
    if (!this.isSewerPermit)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progress.progressID, true);
      SingletonBehaviour<FarmAnimalHandler>.Instance.SetupFishNetCapacity();
      Player.Instance.Inventory.RemoveItemAt(slot);
    }
    else
    {
      if (ScenePortalManager.ActiveSceneName.Equals("WithergateBarn"))
      {
        SingletonBehaviour<NotificationStack>.Instance.SendNotification("You can't upgrade a barn while you're inside!");
        return;
      }
      switch (this.tier)
      {
        case 2:
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3"))
          {
            SingletonBehaviour<NotificationStack>.Instance.SendNotification("You must upgrade to a tier 1 barn first!");
            return;
          }
          break;
        case 3:
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3"))
          {
            SingletonBehaviour<NotificationStack>.Instance.SendNotification("You must upgrade to a tier 2 barn first!");
            return;
          }
          break;
      }
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.sfx_buildingUpgrade, this.transform.position);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progress.progressID, true);
      Player.Instance.Inventory.RemoveItemAt(slot);
    }
    UnityAction onActivateLicense = FishingPermit.onActivateLicense;
    if (onActivateLicense == null)
      return;
    onActivateLicense();
  }

  public override void Use1()
  {
    if (!MouseVisualManager.UsingController)
      return;
    if (!this.isSewerPermit)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progress.progressID, true);
      SingletonBehaviour<FarmAnimalHandler>.Instance.SetupFishNetCapacity();
      Player.Instance.Inventory.RemoveItemAt(PlayerInventory.CurrentSlot, 1);
    }
    else
    {
      if (ScenePortalManager.ActiveSceneName.Equals("WithergateBarn"))
      {
        SingletonBehaviour<NotificationStack>.Instance.SendNotification("You can't upgrade a barn while you're inside!");
        return;
      }
      switch (this.tier)
      {
        case 2:
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3"))
          {
            SingletonBehaviour<NotificationStack>.Instance.SendNotification("You must upgrade to a tier 1 barn first!");
            return;
          }
          break;
        case 3:
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3"))
          {
            SingletonBehaviour<NotificationStack>.Instance.SendNotification("You must upgrade to a tier 2 barn first!");
            return;
          }
          break;
      }
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.sfx_buildingUpgrade, this.transform.position);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progress.progressID, true);
      Player.Instance.Inventory.RemoveItemAt(PlayerInventory.CurrentSlot);
    }
    UnityAction onActivateLicense = FishingPermit.onActivateLicense;
    if (onActivateLicense == null)
      return;
    onActivateLicense();
  }
}
