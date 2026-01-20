// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenAnimation
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace DG.Tweening;

[AddComponentMenu("DOTween/DOTween Animation")]
public class DOTweenAnimation : ABSAnimationComponent
{
  public bool targetIsSelf = true;
  public GameObject targetGO;
  public bool tweenTargetIsTargetGO = true;
  public float delay;
  public float duration = 1f;
  public Ease easeType = Ease.OutQuad;
  public AnimationCurve easeCurve = new AnimationCurve(new Keyframe[2]
  {
    new Keyframe(0.0f, 0.0f),
    new Keyframe(1f, 1f)
  });
  public LoopType loopType;
  public int loops = 1;
  public string id = "";
  public bool isRelative;
  public bool isFrom;
  public bool isIndependentUpdate;
  public bool autoKill = true;
  public bool autoGenerate = true;
  public bool isActive = true;
  public bool isValid;
  public Component target;
  public DOTweenAnimation.AnimationType animationType;
  public DOTweenAnimation.TargetType targetType;
  public DOTweenAnimation.TargetType forcedTargetType;
  public bool autoPlay = true;
  public bool useTargetAsV3;
  public float endValueFloat;
  public Vector3 endValueV3;
  public Vector2 endValueV2;
  public Color endValueColor = new Color(1f, 1f, 1f, 1f);
  public string endValueString = "";
  public Rect endValueRect = new Rect(0.0f, 0.0f, 0.0f, 0.0f);
  public Transform endValueTransform;
  public bool optionalBool0;
  public bool optionalBool1;
  public float optionalFloat0;
  public int optionalInt0;
  public RotateMode optionalRotationMode;
  public ScrambleMode optionalScrambleMode;
  public ShakeRandomnessMode optionalShakeRandomnessMode;
  public string optionalString;
  private bool _tweenAutoGenerationCalled;
  private int _playCount = -1;
  private readonly List<Tween> _tmpTweens = new List<Tween>();

  public static event Action<DOTweenAnimation> OnReset;

  private static void Dispatch_OnReset(DOTweenAnimation anim)
  {
    if (DOTweenAnimation.OnReset == null)
      return;
    DOTweenAnimation.OnReset(anim);
  }

  private void Awake()
  {
    if (!this.isActive || !this.autoGenerate || this.animationType == DOTweenAnimation.AnimationType.Move && this.useTargetAsV3)
      return;
    this.CreateTween(andPlay: this.autoPlay);
    this._tweenAutoGenerationCalled = true;
  }

  private void Start()
  {
    if (this._tweenAutoGenerationCalled || !this.isActive || !this.autoGenerate)
      return;
    this.CreateTween(andPlay: this.autoPlay);
    this._tweenAutoGenerationCalled = true;
  }

  private void Reset() => DOTweenAnimation.Dispatch_OnReset(this);

  private void OnDestroy()
  {
    if (this.tween != null && this.tween.active)
      this.tween.Kill();
    this.tween = (Tween) null;
  }

  public void RewindThenRecreateTween()
  {
    if (this.tween != null && this.tween.active)
      this.tween.Rewind();
    this.CreateTween(true, false);
  }

  public void RewindThenRecreateTweenAndPlay()
  {
    if (this.tween != null && this.tween.active)
      this.tween.Rewind();
    this.CreateTween(true);
  }

  public void RecreateTween() => this.CreateTween(true, false);

  public void RecreateTweenAndPlay() => this.CreateTween(true);

  public void CreateTween(bool regenerateIfExists = false, bool andPlay = true)
  {
    if (!this.isValid)
    {
      if (!regenerateIfExists)
        return;
      Debug.LogWarning((object) $"{this.gameObject.name} :: This DOTweenAnimation isn't valid and its tween won't be created", (UnityEngine.Object) this.gameObject);
    }
    else
    {
      if (this.tween != null)
      {
        if (this.tween.active)
        {
          if (!regenerateIfExists)
            return;
          this.tween.Kill();
        }
        this.tween = (Tween) null;
      }
      GameObject tweenGo = this.GetTweenGO();
      if ((UnityEngine.Object) this.target == (UnityEngine.Object) null || (UnityEngine.Object) tweenGo == (UnityEngine.Object) null)
      {
        if (this.targetIsSelf && (UnityEngine.Object) this.target == (UnityEngine.Object) null)
          Debug.LogWarning((object) $"{this.gameObject.name} :: This DOTweenAnimation's target is NULL, because the animation was created with a DOTween Pro version older than 0.9.255. To fix this, exit Play mode then simply select this object, and it will update automatically", (UnityEngine.Object) this.gameObject);
        else
          Debug.LogWarning((object) $"{this.gameObject.name} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.", (UnityEngine.Object) this.gameObject);
      }
      else
      {
        if (this.forcedTargetType != DOTweenAnimation.TargetType.Unset)
          this.targetType = this.forcedTargetType;
        if (this.targetType == DOTweenAnimation.TargetType.Unset)
          this.targetType = DOTweenAnimation.TypeToDOTargetType(this.target.GetType());
        switch (this.animationType)
        {
          case DOTweenAnimation.AnimationType.Move:
            if (this.useTargetAsV3)
            {
              this.isRelative = false;
              if ((UnityEngine.Object) this.endValueTransform == (UnityEngine.Object) null)
              {
                Debug.LogWarning((object) $"{this.gameObject.name} :: This tween's TO target is NULL, a Vector3 of (0,0,0) will be used instead", (UnityEngine.Object) this.gameObject);
                this.endValueV3 = Vector3.zero;
              }
              else if (this.targetType == DOTweenAnimation.TargetType.RectTransform)
              {
                RectTransform endValueTransform = this.endValueTransform as RectTransform;
                if ((UnityEngine.Object) endValueTransform == (UnityEngine.Object) null)
                {
                  Debug.LogWarning((object) $"{this.gameObject.name} :: This tween's TO target should be a RectTransform, a Vector3 of (0,0,0) will be used instead", (UnityEngine.Object) this.gameObject);
                  this.endValueV3 = Vector3.zero;
                }
                else
                {
                  RectTransform target = this.target as RectTransform;
                  if ((UnityEngine.Object) target == (UnityEngine.Object) null)
                    Debug.LogWarning((object) $"{this.gameObject.name} :: This tween's target and TO target are not of the same type. Please reassign the values", (UnityEngine.Object) this.gameObject);
                  else
                    this.endValueV3 = (Vector3) DOTweenModuleUI.Utils.SwitchToRectTransform(endValueTransform, target);
                }
              }
              else
                this.endValueV3 = this.endValueTransform.position;
            }
            switch (this.targetType)
            {
              case DOTweenAnimation.TargetType.RectTransform:
                this.tween = (Tween) ((RectTransform) this.target).DOAnchorPos3D(this.endValueV3, this.duration, this.optionalBool0);
                break;
              case DOTweenAnimation.TargetType.Rigidbody:
                this.tween = (Tween) ((Rigidbody) this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
                break;
              case DOTweenAnimation.TargetType.Rigidbody2D:
                this.tween = (Tween) ((Rigidbody2D) this.target).DOMove((Vector2) this.endValueV3, this.duration, this.optionalBool0);
                break;
              case DOTweenAnimation.TargetType.Transform:
                this.tween = (Tween) ((Transform) this.target).DOMove(this.endValueV3, this.duration, this.optionalBool0);
                break;
            }
            break;
          case DOTweenAnimation.AnimationType.LocalMove:
            this.tween = (Tween) tweenGo.transform.DOLocalMove(this.endValueV3, this.duration, this.optionalBool0);
            break;
          case DOTweenAnimation.AnimationType.Rotate:
            switch (this.targetType)
            {
              case DOTweenAnimation.TargetType.Rigidbody:
                this.tween = (Tween) ((Rigidbody) this.target).DORotate(this.endValueV3, this.duration, this.optionalRotationMode);
                break;
              case DOTweenAnimation.TargetType.Rigidbody2D:
                this.tween = (Tween) ((Rigidbody2D) this.target).DORotate(this.endValueFloat, this.duration);
                break;
              case DOTweenAnimation.TargetType.Transform:
                this.tween = (Tween) ((Transform) this.target).DORotate(this.endValueV3, this.duration, this.optionalRotationMode);
                break;
            }
            break;
          case DOTweenAnimation.AnimationType.LocalRotate:
            this.tween = (Tween) tweenGo.transform.DOLocalRotate(this.endValueV3, this.duration, this.optionalRotationMode);
            break;
          case DOTweenAnimation.AnimationType.Scale:
            int targetType = (int) this.targetType;
            this.tween = (Tween) tweenGo.transform.DOScale(this.optionalBool0 ? new Vector3(this.endValueFloat, this.endValueFloat, this.endValueFloat) : this.endValueV3, this.duration);
            break;
          case DOTweenAnimation.AnimationType.Color:
            this.isRelative = false;
            switch (this.targetType)
            {
              case DOTweenAnimation.TargetType.Image:
                this.tween = (Tween) ((Graphic) this.target).DOColor(this.endValueColor, this.duration);
                break;
              case DOTweenAnimation.TargetType.Light:
                this.tween = (Tween) ((Light) this.target).DOColor(this.endValueColor, this.duration);
                break;
              case DOTweenAnimation.TargetType.Renderer:
                this.tween = (Tween) ((Renderer) this.target).material.DOColor(this.endValueColor, this.duration);
                break;
              case DOTweenAnimation.TargetType.SpriteRenderer:
                this.tween = (Tween) ((SpriteRenderer) this.target).DOColor(this.endValueColor, this.duration);
                break;
              case DOTweenAnimation.TargetType.Text:
                this.tween = (Tween) DOTweenModuleUI.DOColor((Text) this.target, this.endValueColor, this.duration);
                break;
            }
            break;
          case DOTweenAnimation.AnimationType.Fade:
            this.isRelative = false;
            switch (this.targetType)
            {
              case DOTweenAnimation.TargetType.CanvasGroup:
                this.tween = (Tween) ((CanvasGroup) this.target).DOFade(this.endValueFloat, this.duration);
                break;
              case DOTweenAnimation.TargetType.Image:
                this.tween = (Tween) ((Graphic) this.target).DOFade(this.endValueFloat, this.duration);
                break;
              case DOTweenAnimation.TargetType.Light:
                this.tween = (Tween) ((Light) this.target).DOIntensity(this.endValueFloat, this.duration);
                break;
              case DOTweenAnimation.TargetType.Renderer:
                this.tween = (Tween) ((Renderer) this.target).material.DOFade(this.endValueFloat, this.duration);
                break;
              case DOTweenAnimation.TargetType.SpriteRenderer:
                this.tween = (Tween) ((SpriteRenderer) this.target).DOFade(this.endValueFloat, this.duration);
                break;
              case DOTweenAnimation.TargetType.Text:
                this.tween = (Tween) DOTweenModuleUI.DOFade((Text) this.target, this.endValueFloat, this.duration);
                break;
            }
            break;
          case DOTweenAnimation.AnimationType.Text:
            if (this.targetType == DOTweenAnimation.TargetType.Text)
            {
              this.tween = (Tween) ((Text) this.target).DOText(this.endValueString, this.duration, this.optionalBool0, this.optionalScrambleMode, this.optionalString);
              break;
            }
            break;
          case DOTweenAnimation.AnimationType.PunchPosition:
            switch (this.targetType)
            {
              case DOTweenAnimation.TargetType.RectTransform:
                this.tween = (Tween) ((RectTransform) this.target).DOPunchAnchorPos((Vector2) this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
                break;
              case DOTweenAnimation.TargetType.Transform:
                this.tween = (Tween) ((Transform) this.target).DOPunchPosition(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0, this.optionalBool0);
                break;
            }
            break;
          case DOTweenAnimation.AnimationType.PunchRotation:
            this.tween = (Tween) tweenGo.transform.DOPunchRotation(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
            break;
          case DOTweenAnimation.AnimationType.PunchScale:
            this.tween = (Tween) tweenGo.transform.DOPunchScale(this.endValueV3, this.duration, this.optionalInt0, this.optionalFloat0);
            break;
          case DOTweenAnimation.AnimationType.ShakePosition:
            switch (this.targetType)
            {
              case DOTweenAnimation.TargetType.RectTransform:
                this.tween = (Tween) ((RectTransform) this.target).DOShakeAnchorPos(this.duration, (Vector2) this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0, this.optionalBool1, this.optionalShakeRandomnessMode);
                break;
              case DOTweenAnimation.TargetType.Transform:
                this.tween = (Tween) ((Transform) this.target).DOShakePosition(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool0, this.optionalBool1, this.optionalShakeRandomnessMode);
                break;
            }
            break;
          case DOTweenAnimation.AnimationType.ShakeRotation:
            this.tween = (Tween) tweenGo.transform.DOShakeRotation(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool1, this.optionalShakeRandomnessMode);
            break;
          case DOTweenAnimation.AnimationType.ShakeScale:
            this.tween = (Tween) tweenGo.transform.DOShakeScale(this.duration, this.endValueV3, this.optionalInt0, this.optionalFloat0, this.optionalBool1, this.optionalShakeRandomnessMode);
            break;
          case DOTweenAnimation.AnimationType.CameraAspect:
            this.tween = (Tween) ((Camera) this.target).DOAspect(this.endValueFloat, this.duration);
            break;
          case DOTweenAnimation.AnimationType.CameraBackgroundColor:
            this.tween = (Tween) ((Camera) this.target).DOColor(this.endValueColor, this.duration);
            break;
          case DOTweenAnimation.AnimationType.CameraFieldOfView:
            this.tween = (Tween) ((Camera) this.target).DOFieldOfView(this.endValueFloat, this.duration);
            break;
          case DOTweenAnimation.AnimationType.CameraOrthoSize:
            this.tween = (Tween) ((Camera) this.target).DOOrthoSize(this.endValueFloat, this.duration);
            break;
          case DOTweenAnimation.AnimationType.CameraPixelRect:
            this.tween = (Tween) ((Camera) this.target).DOPixelRect(this.endValueRect, this.duration);
            break;
          case DOTweenAnimation.AnimationType.CameraRect:
            this.tween = (Tween) ((Camera) this.target).DORect(this.endValueRect, this.duration);
            break;
          case DOTweenAnimation.AnimationType.UIWidthHeight:
            this.tween = (Tween) ((RectTransform) this.target).DOSizeDelta(this.optionalBool0 ? new Vector2(this.endValueFloat, this.endValueFloat) : this.endValueV2, this.duration);
            break;
          case DOTweenAnimation.AnimationType.FillAmount:
            this.tween = (Tween) ((Image) this.target).DOFillAmount(this.endValueFloat, this.duration);
            break;
        }
        if (this.tween == null)
          return;
        if (this.isFrom)
          ((Tweener) this.tween).From<Tweener>(this.isRelative);
        else
          this.tween.SetRelative<Tween>(this.isRelative);
        this.tween.SetTarget<Tween>((object) this.GetTweenTarget()).SetDelay<Tween>(this.delay).SetLoops<Tween>(this.loops, this.loopType).SetAutoKill<Tween>(this.autoKill).OnKill<Tween>((TweenCallback) (() => this.tween = (Tween) null));
        if (this.isSpeedBased)
          this.tween.SetSpeedBased<Tween>();
        if (this.easeType == Ease.INTERNAL_Custom)
          this.tween.SetEase<Tween>(this.easeCurve);
        else
          this.tween.SetEase<Tween>(this.easeType);
        if (!string.IsNullOrEmpty(this.id))
          this.tween.SetId<Tween>(this.id);
        this.tween.SetUpdate<Tween>(this.isIndependentUpdate);
        if (this.hasOnStart)
        {
          if (this.onStart != null)
            this.tween.OnStart<Tween>(new TweenCallback(this.onStart.Invoke));
        }
        else
          this.onStart = (UnityEvent) null;
        if (this.hasOnPlay)
        {
          if (this.onPlay != null)
            this.tween.OnPlay<Tween>(new TweenCallback(this.onPlay.Invoke));
        }
        else
          this.onPlay = (UnityEvent) null;
        if (this.hasOnUpdate)
        {
          if (this.onUpdate != null)
            this.tween.OnUpdate<Tween>(new TweenCallback(this.onUpdate.Invoke));
        }
        else
          this.onUpdate = (UnityEvent) null;
        if (this.hasOnStepComplete)
        {
          if (this.onStepComplete != null)
            this.tween.OnStepComplete<Tween>(new TweenCallback(this.onStepComplete.Invoke));
        }
        else
          this.onStepComplete = (UnityEvent) null;
        if (this.hasOnComplete)
        {
          if (this.onComplete != null)
            this.tween.OnComplete<Tween>(new TweenCallback(this.onComplete.Invoke));
        }
        else
          this.onComplete = (UnityEvent) null;
        if (this.hasOnRewind)
        {
          if (this.onRewind != null)
            this.tween.OnRewind<Tween>(new TweenCallback(this.onRewind.Invoke));
        }
        else
          this.onRewind = (UnityEvent) null;
        if (andPlay)
          this.tween.Play<Tween>();
        else
          this.tween.Pause<Tween>();
        if (!this.hasOnTweenCreated || this.onTweenCreated == null)
          return;
        this.onTweenCreated.Invoke();
      }
    }
  }

  public List<Tween> GetTweens()
  {
    List<Tween> tweens = new List<Tween>();
    foreach (DOTweenAnimation component in this.GetComponents<DOTweenAnimation>())
    {
      if (component.tween != null && component.tween.active)
        tweens.Add(component.tween);
    }
    return tweens;
  }

  public void SetAnimationTarget(
    Component tweenTarget,
    bool useTweenTargetGameObjectForGroupOperations = true)
  {
    if (DOTweenAnimation.TypeToDOTargetType(this.target.GetType()) != this.targetType)
    {
      Debug.LogError((object) "DOTweenAnimation ► SetAnimationTarget: the new target is of a different type from the one set in the Inspector");
    }
    else
    {
      this.target = tweenTarget;
      this.targetGO = this.target.gameObject;
      this.tweenTargetIsTargetGO = useTweenTargetGameObjectForGroupOperations;
    }
  }

  public override void DOPlay() => DOTween.Play((object) this.GetTweenTarget());

  public override void DOPlayBackwards() => DOTween.PlayBackwards((object) this.GetTweenTarget());

  public override void DOPlayForward() => DOTween.PlayForward((object) this.GetTweenTarget());

  public override void DOPause() => DOTween.Pause((object) this.GetTweenTarget());

  public override void DOTogglePause() => DOTween.TogglePause((object) this.GetTweenTarget());

  public override void DORewind()
  {
    this._playCount = -1;
    DOTweenAnimation[] components = this.gameObject.GetComponents<DOTweenAnimation>();
    for (int index = components.Length - 1; index > -1; --index)
    {
      Tween tween = components[index].tween;
      if (tween != null && tween.IsInitialized())
        components[index].tween.Rewind();
    }
  }

  public override void DORestart() => this.DORestart(false);

  public override void DORestart(bool fromHere)
  {
    this._playCount = -1;
    if (this.tween == null)
    {
      if (Debugger.logPriority <= 1)
        return;
      Debugger.LogNullTween(this.tween);
    }
    else
    {
      if (fromHere && this.isRelative)
        this.ReEvaluateRelativeTween();
      DOTween.Restart((object) this.GetTweenTarget());
    }
  }

  public override void DOComplete() => DOTween.Complete((object) this.GetTweenTarget());

  public override void DOGotoAndPause(float time) => this.DOGoto(time, false);

  public override void DOGotoAndPlay(float time) => this.DOGoto(time, true);

  private void DOGoto(float time, bool andPlay)
  {
    this._tmpTweens.Clear();
    DOTween.TweensByTarget((object) this.GetTweenTarget(), fillableList: (List<Tween>) this._tmpTweens);
    if (this._tmpTweens.Count == 0)
    {
      Debugger.LogWarning((object) ((andPlay ? "DOGotoAndPlay" : "DoGotoAndPause") + " ► tween doesn't exist"));
    }
    else
    {
      for (int index = 0; index < this._tmpTweens.Count; ++index)
        this._tmpTweens[index].Goto(time, andPlay);
    }
    this._tmpTweens.Clear();
  }

  public override void DOKill()
  {
    DOTween.Kill((object) this.GetTweenTarget());
    this.tween = (Tween) null;
  }

  public void DOPlayById(string id) => DOTween.Play((object) this.GetTweenTarget(), (object) id);

  public void DOPlayAllById(string id) => DOTween.Play((object) id);

  public void DOPauseAllById(string id) => DOTween.Pause((object) id);

  public void DOPlayBackwardsById(string id)
  {
    DOTween.PlayBackwards((object) this.GetTweenTarget(), (object) id);
  }

  public void DOPlayBackwardsAllById(string id) => DOTween.PlayBackwards((object) id);

  public void DOPlayForwardById(string id)
  {
    DOTween.PlayForward((object) this.GetTweenTarget(), (object) id);
  }

  public void DOPlayForwardAllById(string id) => DOTween.PlayForward((object) id);

  public void DOPlayNext()
  {
    DOTweenAnimation[] components = this.GetComponents<DOTweenAnimation>();
    while (this._playCount < components.Length - 1)
    {
      ++this._playCount;
      DOTweenAnimation doTweenAnimation = components[this._playCount];
      if ((UnityEngine.Object) doTweenAnimation != (UnityEngine.Object) null && doTweenAnimation.tween != null && doTweenAnimation.tween.active && !doTweenAnimation.tween.IsPlaying() && !doTweenAnimation.tween.IsComplete())
      {
        doTweenAnimation.tween.Play<Tween>();
        break;
      }
    }
  }

  public void DORewindAndPlayNext()
  {
    this._playCount = -1;
    DOTween.Rewind((object) this.GetTweenTarget());
    this.DOPlayNext();
  }

  public void DORewindAllById(string id)
  {
    this._playCount = -1;
    DOTween.Rewind((object) id);
  }

  public void DORestartById(string id)
  {
    this._playCount = -1;
    DOTween.Restart((object) this.GetTweenTarget(), (object) id);
  }

  public void DORestartAllById(string id)
  {
    this._playCount = -1;
    DOTween.Restart((object) id);
  }

  public void DOKillById(string id) => DOTween.Kill((object) this.GetTweenTarget(), (object) id);

  public void DOKillAllById(string id) => DOTween.Kill((object) id);

  public static DOTweenAnimation.TargetType TypeToDOTargetType(System.Type t)
  {
    string str = t.ToString();
    int num = str.LastIndexOf(".");
    if (num != -1)
      str = str.Substring(num + 1);
    if (str.IndexOf("Renderer") != -1 && str != "SpriteRenderer")
      str = "Renderer";
    if (str == "RawImage" || str == "Graphic")
      str = "Image";
    return (DOTweenAnimation.TargetType) Enum.Parse(typeof (DOTweenAnimation.TargetType), str);
  }

  public Tween CreateEditorPreview()
  {
    if (Application.isPlaying)
      return (Tween) null;
    this.CreateTween(true, this.autoPlay);
    return this.tween;
  }

  private GameObject GetTweenGO() => !this.targetIsSelf ? this.targetGO : this.gameObject;

  private GameObject GetTweenTarget()
  {
    return !this.targetIsSelf && this.tweenTargetIsTargetGO ? this.targetGO : this.gameObject;
  }

  private void ReEvaluateRelativeTween()
  {
    GameObject tweenGo = this.GetTweenGO();
    if ((UnityEngine.Object) tweenGo == (UnityEngine.Object) null)
      Debug.LogWarning((object) $"{this.gameObject.name} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.", (UnityEngine.Object) this.gameObject);
    else if (this.animationType == DOTweenAnimation.AnimationType.Move)
    {
      ((Tweener) this.tween).ChangeEndValue((object) (tweenGo.transform.position + this.endValueV3), true);
    }
    else
    {
      if (this.animationType != DOTweenAnimation.AnimationType.LocalMove)
        return;
      ((Tweener) this.tween).ChangeEndValue((object) (tweenGo.transform.localPosition + this.endValueV3), true);
    }
  }

  public enum AnimationType
  {
    None,
    Move,
    LocalMove,
    Rotate,
    LocalRotate,
    Scale,
    Color,
    Fade,
    Text,
    PunchPosition,
    PunchRotation,
    PunchScale,
    ShakePosition,
    ShakeRotation,
    ShakeScale,
    CameraAspect,
    CameraBackgroundColor,
    CameraFieldOfView,
    CameraOrthoSize,
    CameraPixelRect,
    CameraRect,
    UIWidthHeight,
    FillAmount,
  }

  public enum TargetType
  {
    Unset,
    Camera,
    CanvasGroup,
    Image,
    Light,
    RectTransform,
    Renderer,
    SpriteRenderer,
    Rigidbody,
    Rigidbody2D,
    Text,
    Transform,
    tk2dBaseSprite,
    tk2dTextMesh,
    TextMeshPro,
    TextMeshProUGUI,
  }
}
