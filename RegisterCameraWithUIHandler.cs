// Decompiled with JetBrains decompiler
// Type: RegisterCameraWithUIHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class RegisterCameraWithUIHandler : MonoBehaviour
{
  private Camera playerCamera;

  private void Start()
  {
    Player player = this.GetComponentInParent<Player>();
    this.playerCamera = this.gameObject.GetComponent<Camera>();
    if ((bool) (Object) Player.Instance)
    {
      if (!((Object) player == (Object) Player.Instance))
        return;
      this.RegisterSelfWithUIHandler();
      this.playerCamera.enabled = false;
    }
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() =>
      {
        if (!((Object) player == (Object) Player.Instance))
          return;
        this.RegisterSelfWithUIHandler();
        this.playerCamera.enabled = false;
      });
  }

  private void RegisterSelfWithUIHandler()
  {
    if ((Object) UIHandler.Instance != (Object) null)
      UIHandler.Instance.playerCamera = this.gameObject.GetComponent<Camera>();
    else
      this.StartCoroutine(this.TryToRegisterUntilSuccessful());
  }

  private IEnumerator TryToRegisterUntilSuccessful()
  {
    do
    {
      yield return (object) null;
      if ((Object) UIHandler.Instance != (Object) null)
        UIHandler.Instance.playerCamera = this.playerCamera;
    }
    while ((Object) UIHandler.Instance == (Object) null);
  }
}
