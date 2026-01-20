// Decompiled with JetBrains decompiler
// Type: Wish.FloatingTextManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class FloatingTextManager : SerializedMonoBehaviour
{
  public static FloatingTextManager Instance;
  [Header("Prefabs")]
  [SerializeField]
  private FloatingText _floatingTextPrefab;
  [Header("Floating Text Settings")]
  [SerializeField]
  private float _height;
  [SerializeField]
  private float _duration;
  [SerializeField]
  private Ease _ease;
  [SerializeField]
  private Dictionary<DamageType, Color> _damageColors = new Dictionary<DamageType, Color>();
  [SerializeField]
  private Dictionary<DamageType, Color> _critDamageColors = new Dictionary<DamageType, Color>();
  [SerializeField]
  private Color orbsColor;
  [SerializeField]
  private Color ticketsColor;
  private Vector3 prevLocation1;
  private Vector3 prevLocation2;
  private Vector3 prevLocation3;
  private Dictionary<Vector3Int, (float, int)> comboDictionary = new Dictionary<Vector3Int, (float, int)>();

  private void Awake()
  {
    if ((bool) (Object) FloatingTextManager.Instance)
      return;
    FloatingTextManager.Instance = this;
  }

  private Vector3 GetNextLocation(Vector3 input, bool useCombo = false)
  {
    Vector3 vector3 = input;
    if (useCombo)
    {
      Vector3Int key = new Vector3Int(Mathf.RoundToInt(vector3.x), Mathf.RoundToInt(vector3.y), Mathf.RoundToInt(vector3.z));
      if (this.comboDictionary.ContainsKey(key) && (this.comboDictionary[key].Item2 == 0 || (double) Time.time <= (double) this.comboDictionary[key].Item1 + 0.40000000596046448))
      {
        this.comboDictionary[key] = (Time.time, this.comboDictionary[key].Item2 + 1);
        int num = this.comboDictionary[key].Item2;
        input += new Vector3((float) ((double) (num % 8) * 0.15000000596046448 + (double) (num / 8 % 4) * 0.5), (float) (num % 8) * 0.35f, (float) -(num % 8) * 0.35f);
      }
      else
        this.comboDictionary[key] = (Time.time, 0);
    }
    else
    {
      float f1 = input.x - this.prevLocation1.x;
      if ((double) Mathf.Abs(f1) < 0.5)
      {
        input.x += f1 + Random.Range(0.0f, 0.25f) * Mathf.Sign(f1);
        input.y -= 0.15f;
      }
      float f2 = input.x - this.prevLocation2.x;
      if ((double) Mathf.Abs(f2) < 0.40000000596046448)
      {
        input.x -= f2 + Random.Range(0.0f, 0.45f) * Mathf.Sign(f2);
        input.y -= 0.15f;
      }
      float f3 = input.x - this.prevLocation3.x;
      if ((double) Mathf.Abs(f3) < 0.30000001192092896)
      {
        input.x += f3 + Random.Range(0.0f, 0.65f) * Mathf.Sign(f3);
        input.y -= 0.15f;
      }
      this.prevLocation1 = input;
      this.prevLocation2 = this.prevLocation1;
      this.prevLocation3 = this.prevLocation2;
    }
    return input;
  }

  public void SpawnFloatingDamageText(
    int damage,
    Vector3 position,
    DamageType damageType,
    bool crit = false,
    bool dodge = false)
  {
    float fontSize = (float) ((crit ? 1.0 : 0.75) * (damageType == DamageType.PlayerBleed | dodge ? 0.6600000262260437 : 1.0));
    float duration = this._duration * (damageType == DamageType.PlayerBleed ? 0.66f : 1f);
    position = this.GetNextLocation(position, true);
    damage = Mathf.Max(1, damage);
    Object.Instantiate<FloatingText>(this._floatingTextPrefab, position + new Vector3(0.0f, -8f, -8f), Quaternion.identity, this.transform).SetFloatingText(damageType == DamageType.Heal ? "+" + damage.ToString() : (dodge ? "Dodge!" : damage.ToString()), this._height, duration, this._ease, crit ? this._critDamageColors[damageType] : (dodge ? this._critDamageColors[DamageType.Player] : this._damageColors[damageType]), fontSize);
  }

  public void SpawnFloatingText(string text, Vector3 position)
  {
    position = this.GetNextLocation(position);
    Object.Instantiate<FloatingText>(this._floatingTextPrefab, position + new Vector3(0.0f, -8f, -8f), Quaternion.identity, this.transform).SetFloatingText(text, this._height, this._duration, this._ease, Color.white, 0.5f);
  }

  public void SpawnFloatingExperienceText(
    int experience,
    Vector3 position,
    ProfessionType profession)
  {
    position = this.GetNextLocation(position);
    Object.Instantiate<FloatingText>(this._floatingTextPrefab, position + new Vector3(0.0f, -8f, -8f), Quaternion.identity, this.transform).SetFloatingText($"+{experience.ToString()} {profession.ToString()} exp", this._height, this._duration, this._ease, Color.green, 0.5f);
  }

  public void SpawnFloatingGoldText(int gold, Vector3 position)
  {
    position = this.GetNextLocation(position);
    Object.Instantiate<FloatingText>(this._floatingTextPrefab, position + new Vector3(0.0f, -8f, -8f), Quaternion.identity, this.transform).SetFloatingText($"{(gold > 0 ? "+" : "")}{gold.ToString()} <sprite=\"gold_icon\" index=0>", this._height, this._duration * 1.5f, this._ease, gold > 0 ? Color.yellow : Color.red, gold > 0 ? 0.5f : 0.8f);
  }

  public void SpawnFloatingTicketsText(int gold, Vector3 position)
  {
    position = this.GetNextLocation(position);
    Object.Instantiate<FloatingText>(this._floatingTextPrefab, position + new Vector3(0.0f, -8f, -8f), Quaternion.identity, this.transform).SetFloatingText($"{(gold > 0 ? "+" : "")}{gold.ToString()} <sprite=\"ticket_icon\" index=0>", this._height, this._duration * 1.5f, this._ease, gold > 0 ? this.ticketsColor : Color.red, gold > 0 ? 0.5f : 0.8f);
  }

  public void SpawnFloatingOrbsText(int gold, Vector3 position)
  {
    position = this.GetNextLocation(position);
    Object.Instantiate<FloatingText>(this._floatingTextPrefab, position + new Vector3(0.0f, -8f, -8f), Quaternion.identity, this.transform).SetFloatingText($"{(gold > 0 ? "+" : "")}{gold.ToString()} <sprite=\"orb_icon\" index=0>", this._height, this._duration * 1.5f, this._ease, gold > 0 ? this.orbsColor : Color.red, gold > 0 ? 0.5f : 0.8f);
  }

  public void SpawnFloatingManaUsageText(int amount, Vector3 position)
  {
    position = this.GetNextLocation(position);
    Object.Instantiate<FloatingText>(this._floatingTextPrefab, position + new Vector3(0.0f, -8f, -8f), Quaternion.identity, this.transform).SetFloatingText((amount > 0 ? "+" : "") + amount.ToString(), this._height, this._duration * 1.5f, this._ease, this._damageColors[DamageType.UseMana], 0.333f);
  }
}
