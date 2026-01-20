// Decompiled with JetBrains decompiler
// Type: Wish.AnimationHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class AnimationHandler : SerializedMonoBehaviour
{
  [SerializeField]
  private Dictionary<string, AnimationClip> _animationClips = new Dictionary<string, AnimationClip>();
  private Stack<string> _clipStack = new Stack<string>();
  private MeshGenerator _meshGenerator;
  private float _timeOnCurrentFrame;
  private AnimationClip _currentClip;
  private int _frameIndex;

  private void Awake()
  {
    this._meshGenerator = this.GetComponent<MeshGenerator>();
    if ((bool) (Object) this._meshGenerator)
      return;
    this._meshGenerator = this.GetComponentInChildren<MeshGenerator>();
  }

  private void Update()
  {
    bool flag = this._clipStack.Count > 0;
    AnimationClip animationClip = flag ? this._animationClips[this._clipStack.Peek()] : this._currentClip;
    if ((Object) animationClip == (Object) null)
      return;
    this._meshGenerator.sprite = animationClip.Frames[this._frameIndex];
    this._timeOnCurrentFrame += Time.deltaTime;
    if ((double) this._timeOnCurrentFrame < 1.0 / (double) animationClip.FrameRate)
      return;
    this._timeOnCurrentFrame -= 1f / animationClip.FrameRate;
    this._frameIndex = (this._frameIndex + 1) % animationClip.Frames.Count;
    if (!flag || this._frameIndex != 0)
      return;
    this._clipStack.Pop();
  }

  public void SetAnimation(string clipName)
  {
    if ((Object) this._currentClip == (Object) this._animationClips[clipName])
      return;
    this._currentClip = this._animationClips[clipName];
    this._timeOnCurrentFrame = 0.0f;
    this._frameIndex = 0;
    this._meshGenerator.sprite = this._currentClip.Frames[this._frameIndex];
  }

  public void SetNoAnimation()
  {
    this._currentClip = (AnimationClip) null;
    this._meshGenerator.sprite = (Sprite) null;
  }

  public void PushAnimation(string clipName)
  {
    this._clipStack.Push(clipName);
    this._timeOnCurrentFrame = 0.0f;
    this._frameIndex = 0;
    this._meshGenerator.sprite = this._animationClips[clipName].Frames[this._frameIndex];
  }

  public float Duration(string clipName) => this._animationClips[clipName].Duration;
}
