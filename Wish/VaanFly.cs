// Decompiled with JetBrains decompiler
// Type: Wish.VaanFly
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class VaanFly : MonoBehaviour, IInitializeOnSceneLoad
{
  public Progress flyProgress;
  public NPCAI vaan;
  public bool useEndSpot;
  public Vector2 endSpot;

  private void Awake()
  {
    this.vaan.gameObject.SetActive(false);
    this.vaan.followGround = false;
  }

  public void Initialize()
  {
    if (DayCycle.Day < 6 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.flyProgress.progressID))
      return;
    this.MakeVaanFly();
  }

  public int Order => 50;

  private void MakeVaanFly()
  {
    this.vaan.flying = true;
    this.vaan.freezeMovementAnimation = true;
    this.vaan.canInteract = false;
    this.vaan.gameObject.SetActive(true);
    NPCAI vaan = this.vaan;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = (Vector2) this.transform.position
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) (Player.Instance.transform.position + new Vector3(-4f, 0.0f, this.transform.position.z))
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) (this.useEndSpot ? new Vector3(this.endSpot.x, this.endSpot.y, this.transform.position.z) : Player.Instance.transform.position + new Vector3(0.0f, 150f, this.transform.position.z))
    });
    UnityAction onComplete = (UnityAction) (() => this.vaan.gameObject.SetActive(false));
    vaan.SetFullPath(path, onComplete, 0.0f, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.flyProgress.progressID, true);
  }
}
