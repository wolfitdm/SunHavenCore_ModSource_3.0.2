// Decompiled with JetBrains decompiler
// Type: Wish.FBBall
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class FBBall : MonoBehaviour
{
  [SerializeField]
  private Transform moveTarget;
  [SerializeField]
  private Transform leftHat;
  private Transform target;
  private Vector3 startingPos;
  private float speed;
  private bool moving;
  private float distance;

  private void Start()
  {
    this.startingPos = this.transform.position;
    this.speed = 3f;
  }

  public void Update() => this.MoveBall();

  public void InitializeMoveBall()
  {
    this.target = this.moveTarget;
    this.moving = true;
  }

  private void MoveBall()
  {
    if (!this.moving)
      return;
    this.distance = Vector3.Distance(this.transform.position, this.target.position);
    if ((double) this.distance > 0.05000000074505806)
    {
      float t = this.speed * Time.deltaTime;
      this.transform.position = new Vector3(Mathf.Lerp(this.transform.position.x, this.target.position.x, t), Mathf.Lerp(this.transform.position.y, this.target.position.y, t), this.transform.position.z);
    }
    else
    {
      this.transform.position = this.target.position;
      this.moving = false;
    }
  }

  public void ResetBall()
  {
    this.moving = false;
    this.target = this.moveTarget;
    this.transform.position = this.startingPos;
  }

  public void SendToLeft()
  {
    this.target = this.leftHat;
    this.moving = true;
  }
}
