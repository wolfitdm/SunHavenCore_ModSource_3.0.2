// Decompiled with JetBrains decompiler
// Type: Wish.AnimationClip
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Animation Clip", menuName = "Animation Clip", order = 1)]
[Serializable]
public class AnimationClip : ScriptableObject
{
  [SerializeField]
  private float _frameRate;
  [Space]
  [SerializeField]
  private List<Sprite> _frames = new List<Sprite>();

  public float FrameRate => this._frameRate;

  public List<Sprite> Frames => this._frames;

  public float Duration => (float) this._frames.Count / this._frameRate;

  public void AddFrame(Sprite frame) => this._frames.Add(frame);

  public void RemoveFrame(Sprite frame) => this._frames.Remove(frame);

  public void SetFrameRate(float frameRate) => this._frameRate = frameRate;
}
