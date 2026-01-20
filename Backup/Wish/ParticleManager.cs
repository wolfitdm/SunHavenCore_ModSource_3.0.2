// Decompiled with JetBrains decompiler
// Type: Wish.ParticleManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ParticleManager : MonoBehaviour
{
  public static ParticleManager Instance;
  public ParticleSystem testParticle;
  public ParticleSystem expParticle;

  private void Awake()
  {
    if (!(bool) (Object) ParticleManager.Instance)
      ParticleManager.Instance = this;
    else
      DestroyUtilities.DestroyDebug((Object) this);
  }

  public ParticleSystem InstantiateParticle(ParticleSystem particle, Vector3 position)
  {
    ParticleSystem particleSystem = Object.Instantiate<ParticleSystem>(particle, position, Quaternion.identity, this.transform);
    DestroyUtilities.DestroyDebug((Object) particleSystem.gameObject, particleSystem.main.startLifetime.constantMax - 0.025f);
    return particleSystem;
  }

  public ParticleSystem InstantiateParticle(
    ParticleSystem particle,
    Vector3 position,
    float destroyTime,
    Transform parent = null)
  {
    ParticleSystem particleSystem = Object.Instantiate<ParticleSystem>(particle, position, Quaternion.identity, (Object) parent == (Object) null ? this.transform : parent);
    DestroyUtilities.DestroyDebug((Object) particleSystem.gameObject, destroyTime);
    return particleSystem;
  }

  public GameObject InstantiateAnimation(GameObject particle, Vector3 position)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(particle, position, Quaternion.identity);
    Animator animator = gameObject.GetComponent<Animator>();
    if ((Object) animator == (Object) null)
      animator = gameObject.GetComponentInChildren<Animator>();
    if ((bool) (Object) animator)
      DestroyUtilities.DestroyDebug((Object) gameObject, animator.runtimeAnimatorController.animationClips[0].length - 0.025f);
    return gameObject;
  }

  public GameObject InstantiateAnimation(
    GameObject particle,
    Vector3 position,
    Transform parent,
    bool rotate = true)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(particle, position, rotate ? Quaternion.Euler(-45f, 0.0f, 0.0f) : Quaternion.identity, parent);
    DestroyUtilities.DestroyDebug((Object) gameObject, gameObject.GetComponent<Animator>().runtimeAnimatorController.animationClips[0].length - 0.025f);
    return gameObject;
  }

  public GameObject InstantiateAnimation(GameObject particle, Vector3 position, float duration)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(particle, position, Quaternion.identity);
    DestroyUtilities.DestroyDebug((Object) gameObject, duration);
    return gameObject;
  }

  public GameObject InstantiateAnimation(
    GameObject particle,
    Vector3 position,
    float duration,
    Transform parent)
  {
    GameObject gameObject = Object.Instantiate<GameObject>(particle, position, Quaternion.identity, parent);
    DestroyUtilities.DestroyDebug((Object) gameObject, duration);
    return gameObject;
  }
}
