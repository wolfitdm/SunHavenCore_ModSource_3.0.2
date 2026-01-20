// Decompiled with JetBrains decompiler
// Type: Wish.BossMiningGraphicsController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossMiningGraphicsController : MonoBehaviour
{
  public static BossMiningGraphicsController Instance;
  [SerializeField]
  private Camera cam;
  private bool doOnce;
  [SerializeField]
  private GameObject shard_00;
  [SerializeField]
  private GameObject shard_01;
  private int spawnCount;
  [Header("Meteor")]
  [SerializeField]
  private GameObject[] meteor;
  [SerializeField]
  private float xMin;
  [SerializeField]
  private float xMax;
  [SerializeField]
  private float yMin;
  [SerializeField]
  private float yMax;
  private bool spawnMeteors;
  [Header("Sounds")]
  public AudioClip SFX_RocksFalling;
  public AudioClip SFX_RangeAttack;
  public AudioSource SFX_Confusion;
  public AudioSource SFX_Spin;
  private bool _playSoundOnce;

  private void Awake() => BossMiningGraphicsController.Instance = this;

  private void Update()
  {
    if (!this.doOnce)
      return;
    this.cam.transform.position = Player.Instance.CameraController.transform.position;
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    Rock component = col.GetComponent<Rock>();
    if (!(bool) (Object) component || BossMiningController.Instance.sleeping || !BossMiningController.Instance.MoveTowards || BossMiningController.Instance.isDead)
      return;
    component.Hit(999f, 100f, true, rustyKeyDropMultiplier: 0.0f, brokeUsingPickaxe: false);
  }

  public void RocksFall()
  {
    this.StartCoroutine(this.SpawnMeteors());
    DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.SpawnRocks(16182, 0.49f, 0.72f, 8f, 0.775f)));
  }

  public void GemRocksFall()
  {
    this.SpawnGems(new List<int>()
    {
      10610,
      10611,
      10612,
      10613,
      10614,
      10615,
      10859
    }, 0.25f, 0.35f, 8f, 0.45f);
  }

  public void MoveTowards()
  {
    BossMiningController.Instance.MoveTowards = true;
    this.spawnCount = 0;
    if (this._playSoundOnce)
      return;
    this.SFX_Spin.loop = true;
    this.SFX_Spin.Play();
    this._playSoundOnce = true;
  }

  public void Stop()
  {
    BossMiningController.Instance.MoveTowards = false;
    this.SFX_Spin.loop = false;
    this._playSoundOnce = false;
  }

  public void DazeSound()
  {
    if (this._playSoundOnce)
      return;
    this.SFX_Confusion.loop = true;
    this.SFX_Confusion.Play();
    this._playSoundOnce = true;
  }

  public void SpawnAttackShard()
  {
    this.StartCoroutine(this.SpawnGroup());
    AudioManager.Instance.PlayAudio(this.SFX_RangeAttack, 0.75f);
  }

  private IEnumerator SpawnGroup()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    BossMiningGraphicsController graphicsController = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      GameObject tempShard2 = Object.Instantiate<GameObject>(graphicsController.shard_01, new Vector3(graphicsController.transform.position.x, graphicsController.transform.position.y, 0.0f), Quaternion.identity);
      DOVirtual.DelayedCall(5f, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) tempShard2)), false);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    GameObject tempShard1 = Object.Instantiate<GameObject>(graphicsController.shard_00, new Vector3(graphicsController.transform.position.x, graphicsController.transform.position.y, 0.0f), Quaternion.identity);
    DOVirtual.DelayedCall(5f, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) tempShard1)), false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.1f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void DeleteMeteors()
  {
    this.StopCoroutine(this.SpawnMeteors());
    foreach (Component component in Object.FindObjectsOfType(typeof (MeteorController)) as MeteorController[])
      DestroyUtilities.DestroyDebug((Object) component.gameObject);
  }

  private IEnumerator SpawnMeteors()
  {
    for (int i = 0; i < 5; ++i)
    {
      Vector2 position = new Vector2(Random.Range(this.xMin, this.xMax), Random.Range(this.yMin, this.yMax));
      Object.Instantiate<GameObject>(this.meteor[Random.Range(0, this.meteor.Length)], (Vector3) position, Quaternion.identity);
      position = new Vector2(Random.Range(this.xMin, this.xMax), Random.Range(this.yMin, this.yMax));
      Object.Instantiate<GameObject>(this.meteor[Random.Range(0, this.meteor.Length)], (Vector3) position, Quaternion.identity);
      yield return (object) new WaitForSeconds(0.15f);
    }
  }

  private void SpawnRocks(
    int id,
    float randomRangeMin,
    float randomRangeMax,
    float perlinSmoothness,
    float randomMax)
  {
    AudioManager.Instance.PlayAudio(this.SFX_RocksFalling, 0.75f);
    float num1 = Random.Range(randomRangeMin, randomRangeMax);
    float num2 = Random.value * 10000f;
    for (int x = 0; x < 256 /*0x0100*/; ++x)
    {
      for (int y = 0; y < 256 /*0x0100*/; ++y)
      {
        Vector2Int position = new Vector2Int(x, y);
        float num3 = Mathf.PerlinNoise((float) x / perlinSmoothness + num2, (float) y / perlinSmoothness);
        if ((double) Mathf.Lerp(0.05f, randomMax, Random.value) / (double) num1 < 0.05000000074505806 + (double) num3 * (double) num3 * (double) num3 && SingletonBehaviour<GameManager>.Instance.CanSpawnOre(position))
          SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(position.x * 6, position.y * 6, 0), id, new byte[0], true, true, false, true);
      }
    }
  }

  private void SpawnGems(
    List<int> ids,
    float randomRangeMin,
    float randomRangeMax,
    float perlinSmoothness,
    float randomMax)
  {
    AudioManager.Instance.PlayAudio(this.SFX_RocksFalling, 0.75f);
    float num1 = Random.Range(randomRangeMin, randomRangeMax);
    float num2 = Random.value * 10000f;
    for (int x = 0; x < 256 /*0x0100*/; ++x)
    {
      for (int y = 0; y < 256 /*0x0100*/; ++y)
      {
        Vector2Int position = new Vector2Int(x, y);
        float num3 = Mathf.PerlinNoise((float) x / perlinSmoothness + num2, (float) y / perlinSmoothness);
        if ((double) Mathf.Lerp(0.05f, randomMax, Random.value) / (double) num1 < 0.05000000074505806 + (double) num3 * (double) num3 * (double) num3 && SingletonBehaviour<GameManager>.Instance.CanSpawnOre(position))
          SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(position.x * 6, position.y * 6, 0), ids[Random.Range(0, ids.Count)], new byte[0], true, true, false, true);
      }
    }
  }
}
