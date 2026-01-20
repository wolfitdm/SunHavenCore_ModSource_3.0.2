// Decompiled with JetBrains decompiler
// Type: Wish.GameLoader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace Wish;

public class GameLoader : MonoBehaviour
{
  private bool _loadedGame;

  private void LateUpdate()
  {
    if (this._loadedGame)
      return;
    SceneManager.SetActiveScene(SceneManager.GetSceneAt(1));
    this._loadedGame = true;
    this.enabled = false;
  }
}
