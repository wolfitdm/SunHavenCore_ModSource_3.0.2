// Decompiled with JetBrains decompiler
// Type: Wish.PlayerCostumeHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class PlayerCostumeHandler : MonoBehaviour
{
  [SerializeField]
  private GameObject playerLayers;
  [SerializeField]
  private GameObject costumeLayers;
  [SerializeField]
  private Animator costumeAnimator;
  [SerializeField]
  private MeshGenerator meshGen;
  [SerializeField]
  private Transform prefabContainer;
  private Animator prefabAnimator;
  private Player player;
  public AudioClip SFX_Potion;

  public bool InCostume { get; private set; }

  private Animator Animator
  {
    get
    {
      return !((Object) this.prefabAnimator != (Object) null) ? this.costumeAnimator : this.prefabAnimator;
    }
  }

  private void Awake() => this.player = this.GetComponent<Player>();

  private void LateUpdate()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    this.HandleAnimations();
  }

  public GameObject SetCostume(RuntimeAnimatorController animator, GameObject prefab, float offset)
  {
    GameObject gameObject = (GameObject) null;
    this.costumeAnimator.runtimeAnimatorController = animator;
    this.prefabAnimator = (Animator) null;
    this.playerLayers.gameObject.SetActive(false);
    this.costumeLayers.gameObject.SetActive(true);
    this.prefabContainer.DestroyChildren();
    if ((bool) (Object) prefab)
    {
      gameObject = Object.Instantiate<GameObject>(prefab, this.prefabContainer);
      gameObject.transform.localPosition = new Vector3(0.0f + offset, 0.0f, 0.0f);
      this.meshGen.GetComponent<MeshRenderer>().enabled = false;
      this.meshGen.enabled = false;
      Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
      if ((bool) (Object) componentInChildren)
        this.prefabAnimator = componentInChildren;
    }
    else
    {
      this.meshGen.GetComponent<MeshRenderer>().enabled = true;
      this.meshGen.enabled = true;
      this.StartCoroutine(this.DelayResetMeshGen());
    }
    this.InCostume = true;
    return gameObject;
  }

  private IEnumerator DelayResetMeshGen()
  {
    yield return (object) null;
    this.meshGen.SetDefault();
  }

  public void RemoveCostume()
  {
    this.meshGen.flip = false;
    this.playerLayers.gameObject.SetActive(true);
    this.costumeLayers.gameObject.SetActive(false);
    this.InCostume = false;
  }

  private void HandleAnimations()
  {
    if (!(bool) (Object) this.Animator || !(bool) (Object) Player.Instance || !this.Animator.gameObject.activeInHierarchy || !(bool) (Object) this.Animator.runtimeAnimatorController)
      return;
    this.Animator.SetFloat("Speed", this.player.input.magnitude);
    this.Animator.SetInteger("Direction", (int) this.player.facingDirection);
  }
}
