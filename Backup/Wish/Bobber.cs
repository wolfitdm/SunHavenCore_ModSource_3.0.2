// Decompiled with JetBrains decompiler
// Type: Wish.Bobber
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Bobber : MonoBehaviour
{
  public Slider miniGameSlider;
  public RectTransform winArea;
  public List<RectTransform> sweetSpotTransforms;
  public AnimationCurve miniGameCurve;
  public TextMeshProUGUI hitSweetSpotTMP;
  private Animator _animator;
  private Tween miniGameTween;
  private float winMin;
  private float winMax;
  private List<Vector2> sweetSpots = new List<Vector2>();
  private CircleCollider2D collider;
  private float bobberRadius;
  [SerializeField]
  private GameObject controlGuide;
  public Queue<FishingMiniGame> queuedMinigames = new Queue<FishingMiniGame>();
  private Tween hitSweetSpotTween;
  private float speed;
  private bool goingRight = true;

  public FishingRod FishingRod { get; set; }

  public bool MiniGameInProgress { get; set; }

  private void Awake()
  {
    this._animator = this.GetComponent<Animator>();
    this.collider = this.GetComponent<CircleCollider2D>();
    this.miniGameSlider.gameObject.SetActive(false);
    this.bobberRadius = this.collider.radius;
    this.hitSweetSpotTMP.gameObject.SetActive(false);
    this.controlGuide.SetActive(false);
  }

  private void OnEnable()
  {
    if (!GameSave.Fishing.GetNode("Fishing1b"))
      return;
    this.collider.radius = this.bobberRadius * (float) (1.0 + 0.10000000149011612 * (double) GameSave.Fishing.GetNodeAmount("Fishing1b"));
  }

  public void Bite()
  {
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.smallWaterDistortionRipples, this.transform.position + new Vector3(0.0f, 0.9f, 0.0f));
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.waterSplashParticles, this.transform.position);
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
    {
      ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.verySmallWaterDistortionRipples, this.transform.position + new Vector3(0.0f, 0.9f, 0.0f));
      ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.waterSplashParticles, this.transform.position);
    }));
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.bigBiteSound, this.transform.position, 0.35f);
    this.transform.DOBlendableMoveBy(new Vector3(0.0f, 0.0f, 0.3f), 0.225f);
    this.transform.DOBlendableMoveBy(new Vector3(0.0f, 0.0f, -0.3f), 0.85f).SetDelay<Tweener>(0.225f);
  }

  public void SmallBite()
  {
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.verySmallWaterDistortionRipples, this.transform.position + new Vector3(0.0f, 0.9f, 0.0f));
    this.transform.DOBlendableMoveBy(new Vector3(0.0f, 0.0f, 0.1f), 0.125f);
    this.transform.DOBlendableMoveBy(new Vector3(0.0f, 0.0f, -0.1f), 0.5f).SetDelay<Tweener>(0.125f);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.smallBiteSound, this.transform.position, 0.4f);
  }

  public void Bobbing(bool bobbing) => this._animator.SetInteger("Animation", bobbing ? 0 : 1);

  public void StartMiniGame(FishData fishData)
  {
    this.StartMiniGame(fishData.fishingMinigame[0]);
    if (fishData.fishingMinigame.Count < 2)
      return;
    for (int index = 1; index < fishData.fishingMinigame.Count; ++index)
      this.queuedMinigames.Enqueue(fishData.fishingMinigame[index]);
  }

  public void StartMiniGame(FishingMiniGame miniGame)
  {
    this.MiniGameInProgress = true;
    this.GenerateWinArea(miniGame);
    this.miniGameSlider.gameObject.SetActive(true);
    this.miniGameSlider.value = 0.0f;
    this.speed = Mathf.Lerp(5f, 0.3f, Mathf.Pow(miniGame.barMovementSpeed, 0.125f));
    if (GameSave.Fishing.GetNode("Fishing2b"))
      this.speed *= (float) (1.0 + 0.05000000074505806 * (double) GameSave.Fishing.GetNodeAmount("Fishing2b"));
    if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari && (bool) (Object) Player.Instance.FishingRod && (Player.Instance.FishingRod.fishingRodType == FishingRodType.Nelvari || Player.Instance.FishingRod.fishingRodType == FishingRodType.Branch))
      this.speed *= 1.15f;
    if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate && (bool) (Object) Player.Instance.FishingRod && Player.Instance.FishingRod.fishingRodType == FishingRodType.Withergate)
      this.speed *= 1.15f;
    this.goingRight = false;
    this.speed *= 1f + Player.Instance.GetStat(StatType.FishingMinigameSpeed);
    this.miniGameTween = (Tween) DOVirtual.Float(0.0f, 1f, this.speed, (TweenCallback<float>) (value => this.miniGameSlider.value = Mathf.Lerp(this.miniGameSlider.value, value, 0.5f))).SetLoops<Tweener>(-1, LoopType.Yoyo).SetEase<Tweener>(this.miniGameCurve).SetUpdate<Tweener>(UpdateType.Normal).OnComplete<Tweener>((TweenCallback) (() => this.goingRight = !this.goingRight));
  }

  public bool FinishMiniGame(out float sweetSpot, out bool miniGameComplete)
  {
    this.speed = 0.0f;
    Tween miniGameTween = this.miniGameTween;
    if (miniGameTween != null)
      miniGameTween.Kill();
    this.MiniGameInProgress = false;
    bool flag1 = false;
    bool flag2 = false;
    sweetSpot = 0.0f;
    for (int index = 0; index < this.sweetSpots.Count; ++index)
    {
      Vector2 sweetSpot1 = this.sweetSpots[index];
      if ((double) this.miniGameSlider.value >= (double) sweetSpot1.x && (double) this.miniGameSlider.value <= (double) sweetSpot1.y)
        flag2 = true;
      if (flag2)
      {
        Tween hitSweetSpotTween = this.hitSweetSpotTween;
        if (hitSweetSpotTween != null)
          hitSweetSpotTween.Kill(true);
        this.hitSweetSpotTMP.gameObject.SetActive(true);
        float originaly = this.hitSweetSpotTMP.transform.position.y;
        this.hitSweetSpotTMP.transform.position = new Vector3(this.sweetSpotTransforms[index].position.x, this.hitSweetSpotTMP.transform.position.y, this.sweetSpotTransforms[index].position.z);
        this.hitSweetSpotTween = (Tween) this.hitSweetSpotTMP.transform.DOMoveY(20f, 2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(true).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
        {
          this.hitSweetSpotTMP.gameObject.SetActive(false);
          this.hitSweetSpotTMP.transform.position = new Vector3(this.hitSweetSpotTMP.transform.position.x, originaly, this.hitSweetSpotTMP.transform.position.z);
        }));
        flag1 = true;
        sweetSpot += 1f / (float) this.sweetSpots.Count;
      }
    }
    Player.Instance.EmoteSurprised();
    if ((double) this.miniGameSlider.value >= (double) this.winMin && (double) this.miniGameSlider.value <= (double) this.winMax)
      flag1 = true;
    if (this.queuedMinigames.Count > 0)
    {
      this.StartMiniGame(this.queuedMinigames.Dequeue());
      miniGameComplete = false;
    }
    else
      miniGameComplete = true;
    if (flag1 && (double) sweetSpot > 0.0)
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.fishingMiniGamePerfect, this.transform.position, 0.5f);
    else if (flag1)
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.fishingMiniGameHit, this.transform.position, 0.5f);
    else
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.fishingMiniGameMiss, this.transform.position, 0.5f);
    return flag1;
  }

  public void FailMiniGame()
  {
    this.MiniGameInProgress = false;
    Tween miniGameTween = this.miniGameTween;
    if (miniGameTween != null)
      miniGameTween.Kill();
    this.queuedMinigames.Clear();
  }

  public void ResetMiniGame()
  {
    this.MiniGameInProgress = false;
    Tween miniGameTween = this.miniGameTween;
    if (miniGameTween != null)
      miniGameTween.Kill();
    this.miniGameSlider.gameObject.SetActive(false);
    this.queuedMinigames.Clear();
  }

  private void GenerateWinArea(FishingMiniGame miniGame)
  {
    float num1 = Mathf.Clamp((miniGame.winAreaSize * (float) (1.0 + (double) Player.Instance.FishingSkill / 75.0 / 3.0) + (float) ((double) Player.Instance.FishingSkill / 350.0 / 3.0)) * ((float) (1.0 + 0.05000000074505806 * (double) GameSave.Fishing.GetNodeAmount("Fishing4b")) + Player.Instance.GetStat(StatType.FishingWinArea)) * (GameSave.CurrentCharacter.race == (byte) 3 ? 1.15f : 1f), 0.0f, 1f);
    float min1 = num1 / 2f;
    float num2 = Mathf.Clamp(miniGame.winAreaLocation, min1, 1f - min1);
    this.winMin = num2 - min1;
    this.winMax = num2 + min1;
    this.sweetSpots.Clear();
    foreach (Component sweetSpotTransform in this.sweetSpotTransforms)
      sweetSpotTransform.gameObject.SetActive(false);
    for (int index = 0; index < miniGame.sweetSpots.Count; ++index)
    {
      SweetSpot sweetSpot = miniGame.sweetSpots[index];
      float num3 = sweetSpot.sweetSpotSize * ((float) (1.0 + 0.05000000074505806 * (double) GameSave.Fishing.GetNodeAmount("Fishing7b")) + Player.Instance.GetStat(StatType.FishingSweetSpotArea)) * (GameSave.CurrentCharacter.race == (byte) 3 ? 1.3f : 1f);
      float min2 = num3 / 2f;
      float num4 = Mathf.Clamp(num2 + sweetSpot.sweetSpotOffset * (min1 - min2), min2, 1f - min2);
      this.sweetSpots.Add(new Vector2(num4 - min2, num4 + min2));
      RectTransform sweetSpotTransform = this.sweetSpotTransforms[index];
      sweetSpotTransform.gameObject.SetActive(true);
      sweetSpotTransform.anchoredPosition = new Vector2((float) ((double) num4 * 130.0 - 65.0 - ((double) num2 * 130.0 - 65.0)), 0.0f);
      sweetSpotTransform.sizeDelta = new Vector2(num3 * 130f, sweetSpotTransform.sizeDelta.y);
    }
    this.winArea.anchoredPosition = new Vector2((float) ((double) num2 * 130.0 - 65.0), 0.0f);
    this.winArea.sizeDelta = new Vector2(num1 * 130f, this.winArea.sizeDelta.y);
  }
}
