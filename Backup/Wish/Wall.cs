// Decompiled with JetBrains decompiler
// Type: Wish.Wall
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Wall : Entity, IInitializeOnSceneLoad, IInteractable
{
  [SerializeField]
  private string wallIndex;
  [SerializeField]
  private bool setToPlayerWallpaper;
  [SerializeField]
  private List<SpriteRenderer> spriteRenderers;
  [SerializeField]
  private ItemData defaultWallpaper;

  private bool CanInteract
  {
    get
    {
      return this.setToPlayerWallpaper && (bool) (UnityEngine.Object) Player.Instance && Player.Instance.ItemData is WallpaperData;
    }
  }

  private void OnEnable()
  {
    if (!this.setToPlayerWallpaper)
      return;
    GameSave.onSetProgressIntWorld += new UnityAction<string, int>(this.OnSetProgressIntWorld);
  }

  private void OnDisable()
  {
    if (!this.setToPlayerWallpaper)
      return;
    GameSave.onSetProgressIntWorld -= new UnityAction<string, int>(this.OnSetProgressIntWorld);
  }

  private void OnSetProgressIntWorld(string progress, int value)
  {
    if (!progress.Equals($"WallPaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.wallIndex}"))
      return;
    this.SetWallPaper(value, false);
  }

  public void Initialize()
  {
    if (!this.setToPlayerWallpaper)
      return;
    int wallpaperID;
    if (SingletonBehaviour<GameSave>.Instance.TryGetProgressIntWorld($"WallPaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.wallIndex}", out wallpaperID))
      this.SetWallPaper(wallpaperID, false);
    else
      this.SetWallPaper((UnityEngine.Object) this.defaultWallpaper != (UnityEngine.Object) null ? this.defaultWallpaper.id : 9600, false);
  }

  public int Order => 51;

  public void Interact(int interactType)
  {
    if (interactType != 0 || !this.CanInteract)
      return;
    this.SwapWallpapers();
  }

  private void SwapWallpapers()
  {
    int wallpaperID = Player.Instance.Item;
    int num1;
    int num2 = SingletonBehaviour<GameSave>.Instance.TryGetProgressIntWorld($"WallPaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.wallIndex}", out num1) ? num1 : ((UnityEngine.Object) this.defaultWallpaper != (UnityEngine.Object) null ? this.defaultWallpaper.id : 9600);
    Debug.Log((object) $"{wallpaperID.ToString()} {num2.ToString()}");
    if (wallpaperID == num2)
      return;
    this.SetWallPaper(wallpaperID, true);
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = Player.Instance.Graphics.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          "Set Wallpaper"
        },
        canInteract = this.CanInteract
      };
    }
  }

  public virtual float Height(Vector3Int pos)
  {
    return (float) (((double) pos.y / 6.0 - (double) this.transform.position.y / 1.4142135381698608) / 1.4142135381698608 - (double) this.transform.position.z / 1.4142135381698608 / 1.4142135381698608);
  }

  public void SetWallPaper(int wallpaperID, bool setProgress)
  {
    Database.GetData<WallpaperData>(wallpaperID, (Action<WallpaperData>) (wallpaperData =>
    {
      if (!(bool) (UnityEngine.Object) wallpaperData)
        return;
      this.SetWallPaper(wallpaperData.wallpaper);
      if (!setProgress)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"WallPaper{ScenePortalManager.ActiveSceneIndex.ToString()}{this.wallIndex}", wallpaperID);
    }));
  }

  public void SetWallPaper(WallpaperData wallpaperData)
  {
    this.SetWallPaper(wallpaperData.wallpaper);
  }

  public void SetWallPaper(Sprite wallpaperSprite)
  {
    foreach (SpriteRenderer spriteRenderer in this.spriteRenderers)
      spriteRenderer.sprite = wallpaperSprite;
  }
}
