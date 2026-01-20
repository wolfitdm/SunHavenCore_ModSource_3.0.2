// Decompiled with JetBrains decompiler
// Type: Wish.PetFestPlayerPet
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class PetFestPlayerPet : MonoBehaviour
{
  public static PetFestPlayerPet Instance;
  private Animator anim;
  private MeshGenerator mGen;
  [SerializeField]
  private Animator heartAnim;
  [SerializeField]
  private float speed;
  private int moveState;
  public float PlayerTime;
  public bool PlayerPetReachedFinishLine;
  private bool playerPetBeginsRace;

  private void Awake()
  {
    PetFestPlayerPet.Instance = this;
    this.anim = this.GetComponentInChildren<Animator>();
    this.mGen = this.GetComponentInChildren<MeshGenerator>();
  }

  private void Update()
  {
    if (!PetFestPetRace.Instance.IsRaceStarted)
      return;
    this.MovePet();
    if (!this.playerPetBeginsRace)
      return;
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.speed = 0.2f));
    this.playerPetBeginsRace = false;
  }

  public void SetPetAnimator(RuntimeAnimatorController petAnimatorController)
  {
    this.anim.runtimeAnimatorController = petAnimatorController;
    this.mGen.SetDefault();
    this.mGen.GenerateMesh();
  }

  private void MovePet()
  {
    if (!this.PlayerPetReachedFinishLine)
      this.PlayerTime += Time.deltaTime;
    if (this.PlayerPetReachedFinishLine)
      this.speed = 0.0f;
    if (this.moveState == 0 && (double) this.speed > 0.0)
    {
      this.anim.Play("Walk");
      this.moveState = 1;
    }
    if (this.moveState == 1 && (double) this.speed == 0.0)
    {
      this.anim.Play("Idle");
      this.moveState = 0;
    }
    if (this.PlayerPetReachedFinishLine)
      return;
    this.transform.Translate(Vector3.right * this.speed * Time.deltaTime);
    if ((double) this.transform.position.x < 229.0)
      return;
    this.PlayerPetReachedFinishLine = true;
  }

  public void IncreaseSpeed()
  {
    this.speed = Mathf.Min(1f, this.speed + 0.2f);
    this.heartAnim.Play("Play");
  }

  public void DecreaseSpeed(float amt) => this.speed = Mathf.Max(0.0f, this.speed - amt);
}
