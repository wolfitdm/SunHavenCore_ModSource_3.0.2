// Decompiled with JetBrains decompiler
// Type: Wish.MountWhistle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using UnityEngine;

#nullable disable
namespace Wish;

public class MountWhistle : UseItem
{
  public PlayerMount mount;
  public ItemData itemData;

  public override void SetItemData(ItemData itemData)
  {
    base.SetItemData(itemData);
    this.itemData = itemData;
  }

  public override void UseDown1()
  {
    if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.UI_Notifications_MountIndoors);
    }
    else
    {
      if (this.player.costumeHandler.InCostume)
        return;
      if (this.player.Mounted)
      {
        this.player.UnMount();
      }
      else
      {
        this.player.ChangeMount(this.mount, this.itemData.id);
        this.player.SummonMount();
      }
    }
  }
}
