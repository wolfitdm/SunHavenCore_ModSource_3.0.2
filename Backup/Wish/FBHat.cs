// Decompiled with JetBrains decompiler
// Type: Wish.FBHat
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class FBHat : MonoBehaviour
{
  [SerializeField]
  private string HatName;
  [SerializeField]
  private GameObject Ball;
  private Vector3 moveTarget;
  private Animator anim;
  public int currentPos;
  private bool isSelected;
  public bool moving;
  private float speed;
  private float distance;

  private void Start() => this.anim = this.GetComponent<Animator>();

  public void Update() => this.MoveHat();

  public void InitializeMoveHat(Vector3 targetPos, float setSpeed)
  {
    this.moveTarget = targetPos;
    this.moving = true;
    this.speed = setSpeed;
  }

  private void MoveHat()
  {
    if (!this.moving)
      return;
    this.distance = Vector3.Distance(this.transform.position, this.moveTarget);
    if ((double) this.distance > 0.05000000074505806)
    {
      this.transform.position = new Vector3(Mathf.Lerp(this.transform.position.x, this.moveTarget.x, this.speed * Time.deltaTime), this.moveTarget.y, this.transform.position.z);
    }
    else
    {
      this.transform.position = this.moveTarget;
      this.moving = false;
    }
  }

  public void ResetHatAnim() => this.anim.Play("Idle");

  public void LiftGlowHat(bool won)
  {
    if (won)
      this.anim.Play("GlowHat_Lift");
    else
      this.anim.Play("GlowHat_LiftEmpty");
    this.isSelected = true;
  }

  public void DropGlowHat(bool won)
  {
    if (this.isSelected)
    {
      if (won)
        this.anim.Play("GlowHat_Drop");
      else
        this.anim.Play("GlowHat_DropEmpty");
      this.isSelected = false;
    }
    this.Invoke("ResetHatAnim", 0.75f);
  }

  public void LiftHat()
  {
    switch (this.HatName)
    {
      case "Left":
        this.anim.Play("Hat_LiftEmpty");
        break;
      case "Middle":
        this.anim.Play("Hat_LiftEmpty");
        break;
      case "Right":
        this.anim.Play("Hat_Lift");
        break;
    }
  }

  public void DropHat()
  {
    switch (this.HatName)
    {
      case "Left":
        this.anim.Play("Hat_Drop");
        break;
      case "Middle":
        this.anim.Play("Hat_DropEmpty");
        break;
      case "Right":
        this.anim.Play("Hat_DropEmpty");
        break;
    }
  }

  public void ShowBall() => this.Ball.SetActive(true);

  public void HideBall() => this.Ball.SetActive(false);

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.name.Contains("Home00"))
      this.currentPos = 0;
    if (other.name.Contains("Home01"))
      this.currentPos = 1;
    if (!other.name.Contains("Home02"))
      return;
    this.currentPos = 2;
  }
}
