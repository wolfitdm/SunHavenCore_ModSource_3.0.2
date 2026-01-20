// Decompiled with JetBrains decompiler
// Type: Wish.EliosShadow
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EliosShadow : MonoBehaviour, IInitializeOnSceneLoad
{
  public GameObject gameObjects;
  public Progress progress;

  private void Awake() => this.gameObjects.SetActive(false);

  public void Initialize()
  {
    if ((bool) (Object) Player.Instance)
      this.DoShadow();
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() => this.DoShadow());
  }

  private void DoShadow()
  {
    if (DayCycle.Day >= 10 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      this.MoveToPlayer();
    else
      this.gameObjects.SetActive(false);
  }

  public int Order => 50;

  private void MoveToPlayer()
  {
    this.gameObjects.SetActive(true);
    Vector3 pos = Player.Instance.transform.position + new Vector3(0.0f, 0.0f, -10f);
    this.transform.position = pos + new Vector3(0.0f, -32f);
    this.transform.DOMove(pos, 5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.transform.DOMove(pos + new Vector3(0.0f, 200f), 25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear)));
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, true);
  }
}
