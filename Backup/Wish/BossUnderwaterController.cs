// Decompiled with JetBrains decompiler
// Type: Wish.BossUnderwaterController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BossUnderwaterController : Entity, IInitializeOnSceneLoad
{
  public static BossUnderwaterController Instance;
  [SerializeField]
  private TheCall2Cutscene theCall2Cutscene;
  [SerializeField]
  protected GameObject tentaclesSummonPrefab;
  private List<EnemyAI> tentacles = new List<EnemyAI>();
  [SerializeField]
  private MeshGenerator _meshGenerator;
  [SerializeField]
  private EnemyCanvas healthCanvas;
  [SerializeField]
  private GameObject healthGO;
  [Header("Settings")]
  [SerializeField]
  private int initialHealth;
  private float _health;
  [SerializeField]
  private List<RandomArray> _drops;
  private Vector2Int size = Vector2Int.one;
  [SerializeField]
  private BoxCollider2D spawnAreaCollider;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  private new void Awake() => BossUnderwaterController.Instance = this;

  public int Order => 100;

  public virtual void Initialize() => this.InitializeHealth();

  private void InitializeHealth()
  {
    this._health = (float) this.initialHealth;
    this.healthCanvas.name.text = "Qwiz'lothra";
    this.healthCanvas.level.text = "?";
    this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString()}";
    this.healthCanvas.healthSlider.maxValue = (float) this.initialHealth;
    this.healthCanvas.healthSlider.value = this._health;
    this.healthCanvas.FadeOutHealthBar();
    DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => this.healthGO.SetActive(false)), false);
  }

  public void StartFight()
  {
    this.healthGO.SetActive(true);
    this.healthCanvas.FadeInHealthBar();
    for (int index = 0; index < 22; ++index)
      this.SpawnTentacle();
  }

  private void SpawnTentacle()
  {
    BossUnderwaterTentacleController newTentacle = Object.Instantiate<GameObject>(this.tentaclesSummonPrefab, this.PickRandomSpawnPoint(), Quaternion.identity).GetComponent<BossUnderwaterTentacleController>();
    newTentacle.SetAnimationState(6);
    newTentacle.animator.SetInteger("Animation", 6);
    BossUnderwaterTentacleController tentacleController = newTentacle;
    tentacleController.onDie = tentacleController.onDie + (UnityAction) (() => this.TakeDamage(newTentacle.Health));
    this.tentacles.Add((EnemyAI) newTentacle);
    DOVirtual.DelayedCall(1.2f, (TweenCallback) (() =>
    {
      newTentacle.SetAnimationState(0);
      newTentacle.animator.SetInteger("Animation", 0);
    }));
  }

  public void TakeDamage(float dmg)
  {
    if ((double) this._health > 0.0)
    {
      FloatingTextManager.Instance.SpawnFloatingDamageText((int) dmg, this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f), DamageType.Player);
      this._health -= dmg;
      this.healthCanvas.healthSlider.value = this._health;
      this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString()}";
      this.transform.localScale = new Vector3(1f, 1f, 1f);
      this.transform.DOScale(new Vector3(1.1f, 0.9f, 0.85f), 0.25f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
    }
    if ((double) this._health > 0.0)
      return;
    this.StartCoroutine(this.Dead());
  }

  private IEnumerator Dead()
  {
    this._health = 0.0f;
    this.healthCanvas.healthSlider.value = this._health;
    this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString()}";
    yield return (object) new WaitForSeconds(0.5f);
    this.healthCanvas.FadeOutHealthBar();
    yield return (object) new WaitForSeconds(1.5f);
    this.healthGO.SetActive(false);
    yield return (object) new WaitForSeconds(0.2f);
    this._meshGenerator.shader = SingletonBehaviour<Prefabs>.Instance.fadeMaterial;
    this._meshGenerator.GenerateMesh();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.Inventory.AddItem(13292, 1, 0, true);
    Player.Instance.Inventory.AddItem(60014, 20, 0, true);
    yield return (object) new WaitForSeconds(0.5f);
    this.theCall2Cutscene.Begin();
  }

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 1f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      Object.Instantiate<MainMusic>(music);
    }));
  }

  public Vector3 PickRandomSpawnPoint()
  {
    Bounds bounds1 = this.spawnAreaCollider.bounds;
    double x1 = (double) bounds1.min.x;
    bounds1 = this.spawnAreaCollider.bounds;
    double x2 = (double) bounds1.max.x;
    float x3 = Random.Range((float) x1, (float) x2);
    Bounds bounds2 = this.spawnAreaCollider.bounds;
    double y1 = (double) bounds2.min.y;
    bounds2 = this.spawnAreaCollider.bounds;
    double y2 = (double) bounds2.max.y;
    float y3 = Random.Range((float) y1, (float) y2);
    return new Vector3(x3, y3, 0.0f);
  }
}
