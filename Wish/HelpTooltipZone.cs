// Decompiled with JetBrains decompiler
// Type: Wish.HelpTooltipZone
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class HelpTooltipZone : MonoBehaviour
{
  public string helpProgress;
  public int helpID;
  [Space]
  public string title;
  public string keyTitle;
  [Space]
  [TextArea(10, 50)]
  public string description;
  public string keyDescription;

  private void OnTriggerEnter2D(Collider2D collider)
  {
    Player component = collider.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    this.SendHelpTooltip();
  }

  private void SendHelpTooltip()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.helpProgress))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(LocalizeText.TranslateText(this.keyTitle, this.title), LocalizeText.TranslateText(this.keyDescription, this.description), new List<(Transform, Vector3, Direction)>(), this.helpID, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.helpProgress, true)));
  }
}
