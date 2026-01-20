// Decompiled with JetBrains decompiler
// Type: Debris
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
public class Debris : MonoBehaviour
{
  private float gravity = -500f;
  private float velocity;
  private float initialVelocity;
  public Transform sprite;
  private bool sleep;
  private float angularVelocity;
  private float height;
  private Rigidbody2D rb;
  private Vector2 startingPosition;
  public bool destroyOnLand;
  private ParticleSystem m_System;
  private ParticleSystem.Particle[] m_Particles;
  public float m_Drift = 0.01f;

  private void Start()
  {
    this.rb = this.GetComponent<Rigidbody2D>();
    this.startingPosition = (Vector2) this.transform.localPosition;
    this.initialVelocity = Random.Range(8f, 12f);
    this.velocity = this.initialVelocity;
    this.angularVelocity = this.rb.angularVelocity;
    this.rb.angularVelocity = 0.0f;
  }

  private void LateUpdate()
  {
    this.InitializeIfNeeded();
    int particles = this.m_System.GetParticles(this.m_Particles);
    for (int index = 0; index < particles; ++index)
      this.m_Particles[index].position += Vector3.up * this.m_Drift;
    this.m_System.SetParticles(this.m_Particles, particles);
  }

  private void InitializeIfNeeded()
  {
    if ((Object) this.m_System == (Object) null)
      this.m_System = this.GetComponent<ParticleSystem>();
    ParticleSystem.MainModule main;
    if (this.m_Particles != null)
    {
      int length = this.m_Particles.Length;
      main = this.m_System.main;
      int maxParticles = main.maxParticles;
      if (length >= maxParticles)
        return;
    }
    main = this.m_System.main;
    this.m_Particles = new ParticleSystem.Particle[main.maxParticles];
  }

  private void Update()
  {
    if (this.sleep)
      return;
    this.velocity += -30f * Time.deltaTime;
    this.height += this.velocity * Time.deltaTime;
    this.sprite.localPosition = (Vector3) (new Vector2(0.0f, this.height) + this.startingPosition);
    this.sprite.Rotate(0.0f, 0.0f, this.angularVelocity * Time.deltaTime);
    if ((double) this.height > 0.0)
      return;
    if (this.destroyOnLand)
    {
      DestroyUtilities.DestroyDebug((Object) this.gameObject);
    }
    else
    {
      this.height = 0.0f;
      this.velocity = (float) (-(double) this.velocity * 0.75);
    }
  }
}
