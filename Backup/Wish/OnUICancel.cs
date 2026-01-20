// Decompiled with JetBrains decompiler
// Type: Wish.OnUICancel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class OnUICancel : SerializedMonoBehaviour
{
  public Action OnCancel;

  private void Update()
  {
    if (!PlayerInput.GetButtonDown("UICancel") || !((UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) null) && EventSystem.current.currentSelectedGameObject.GetComponent<ICancelHandler>() != null)
      return;
    Action onCancel = this.OnCancel;
    if (onCancel == null)
      return;
    onCancel();
  }
}
