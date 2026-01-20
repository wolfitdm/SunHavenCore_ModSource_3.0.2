// Decompiled with JetBrains decompiler
// Type: Wish.BuffIconManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BuffIconManager : SingletonBehaviour<BuffIconManager>
{
  [SerializeField]
  private Transform buffIconsParent;
  [SerializeField]
  private BuffIcon buffIcon;
  private Dictionary<BuffType, BuffIcon> callers = new Dictionary<BuffType, BuffIcon>();
  [SerializeField]
  private Dictionary<BuffType, Sprite> playerBuffIconSprites = new Dictionary<BuffType, Sprite>();

  public BuffIcon SetBuffIcon(BuffType buffType)
  {
    BuffIcon buffIcon1;
    if (this.callers.TryGetValue(buffType, out buffIcon1))
      return buffIcon1;
    BuffIcon buffIcon2 = Object.Instantiate<BuffIcon>(this.buffIcon, this.buffIconsParent);
    buffIcon2.image.sprite = this.playerBuffIconSprites[buffType];
    this.callers[buffType] = buffIcon2;
    return buffIcon2;
  }

  public void RemoveBuffIcon(BuffType buffType)
  {
    BuffIcon buffIcon;
    if (!this.callers.TryGetValue(buffType, out buffIcon))
      return;
    DestroyUtilities.DestroyDebug((Object) buffIcon.gameObject);
    this.callers.Remove(buffType);
  }
}
