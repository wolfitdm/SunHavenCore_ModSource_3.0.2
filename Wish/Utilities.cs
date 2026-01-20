// Decompiled with JetBrains decompiler
// Type: Wish.Utilities
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Wish;

public static class Utilities
{
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("Utilities.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("Utilities.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("Utilities.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("Utilities.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("Utilities.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("Utilities.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("Utilities.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("Utilities.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("Utilities.Step9");
  private static Plane plane = new Plane(Vector3.back, Vector3.zero);
  private static Collider2D[] colliders = new Collider2D[64 /*0x40*/];
  private static System.Random rng = new System.Random();

  public static bool Chance(float chance) => (double) UnityEngine.Random.value <= (double) chance;

  public static int SeededRandomRange(int seed, int min, int max)
  {
    UnityEngine.Random.InitState(seed);
    return UnityEngine.Random.Range(min, max);
  }

  public static bool CoinFlip() => (double) UnityEngine.Random.value <= 0.5;

  public static IEnumerator WaitForAllToComplete(List<bool> loads, UnityAction onComplete)
  {
    yield return (object) new WaitUntil((Func<bool>) (() =>
    {
      bool complete = true;
      foreach (bool load in loads)
        complete &= load;
      return complete;
    }));
    UnityAction unityAction = onComplete;
    if (unityAction != null)
      unityAction();
  }

  public static int Mod(int k, int n) => (k %= n) >= 0 ? k : k + n;

  public static int FixedFrameCount() => Mathf.RoundToInt(Time.fixedTime / Time.fixedDeltaTime);

  public static bool RunEveryXFrames(int frameCount, int index)
  {
    return (Time.frameCount + index) % frameCount == 0;
  }

  public static Vector2Int MousePositionInt()
  {
    Vector2 vector2 = Utilities.MousePositionExact();
    return new Vector2Int((int) vector2.x, (int) ((double) vector2.y / 1.4142135381698608));
  }

  public static Vector2 MousePositionFloat(float multiplier = 0.75f)
  {
    Vector2 vector2 = Utilities.MousePositionExact(multiplier);
    return new Vector2(vector2.x, vector2.y / 1.41421354f);
  }

  public static Vector2 MousePosition(float multiplier = 0.75f)
  {
    Vector2 vector2 = Utilities.MousePositionExact(multiplier);
    return new Vector2(vector2.x, vector2.y);
  }

  public static Vector2 MousePositionExact(float multiplier = 0.75f)
  {
    if (MouseVisualManager.UsingController)
    {
      Vector2 vector2_1 = new Vector2(PlayerInput.GetAxis("RightHorizontal"), PlayerInput.GetAxis("RightVertical"));
      Vector2 vector2_2 = (double) vector2_1.magnitude > 0.05000000074505806 ? vector2_1.normalized : Player.Instance.lastWalkingDirection;
      return (Vector2) (Player.Instance.OffsetPosition + new Vector3(multiplier * vector2_2.x, multiplier * 1.41421354f * vector2_2.y));
    }
    Camera camera = Player.Instance.Camera;
    Ray ray = camera.ScreenPointToRay(MouseVisualManager.mousePosition);
    float enter;
    Utilities.plane.Raycast(ray, out enter);
    Vector3 point = ray.GetPoint(enter);
    point.x += (float) (((double) Player.Instance.transform.position.x - (double) camera.transform.position.x) / ((double) Screen.width / 48.0));
    return (Vector2) point;
  }

  public static void SetActiveIfNot(this GameObject gameObject, bool active)
  {
    if (gameObject.activeSelf == active)
      return;
    gameObject.SetActive(active);
  }

  public static string ReplaceTextUsingDictionary(
    string text,
    Dictionary<string, string> replacements)
  {
    foreach (KeyValuePair<string, string> replacement in replacements)
      text = Regex.Replace(text, Regex.Escape(replacement.Key), replacement.Value, RegexOptions.IgnoreCase);
    return text;
  }

  public static Vector2 ExtendedMousePositionFloat()
  {
    Vector2 vector2 = Utilities.ExtendedMousePosition();
    return new Vector2(vector2.x, vector2.y / 1.41421354f);
  }

  public static Vector2 ExtendedMousePosition()
  {
    if (MouseVisualManager.UsingController)
    {
      Vector2 vector2_1 = new Vector2(PlayerInput.GetAxis("RightHorizontal"), PlayerInput.GetAxis("RightVertical"));
      Vector2 vector2_2 = (double) vector2_1.magnitude > 0.05000000074505806 ? vector2_1.normalized : Player.Instance.lastWalkingDirection;
      return (Vector2) (Player.Instance.OffsetPosition + new Vector3(2f * vector2_2.x, 2.828427f * vector2_2.y));
    }
    Camera camera = Player.Instance.Camera;
    Ray ray = camera.ScreenPointToRay(MouseVisualManager.mousePosition);
    float enter;
    Utilities.plane.Raycast(ray, out enter);
    Vector3 point = ray.GetPoint(enter);
    point.x += (float) (((double) Player.Instance.transform.position.x - (double) camera.transform.position.x) / ((double) Screen.width / 48.0));
    return (Vector2) point;
  }

  public static Vector2 MousePositionRounded()
  {
    Vector2 vector2 = Utilities.MousePositionExact();
    return new Vector2((float) (int) vector2.x, (float) (int) ((double) vector2.y / 1.4142135381698608) * 1.41421354f);
  }

  public static float RoundToInt(float n) => (float) Mathf.RoundToInt(n);

  public static float RoundToRootTwo(float n)
  {
    return (float) Mathf.RoundToInt(n * 0.707106769f) * 1.41421354f;
  }

  public static Vector2 RoundToTile(Vector2 vector)
  {
    return new Vector2(Utilities.RoundToInt(vector.x), Utilities.RoundToRootTwo(vector.y));
  }

  public static Vector2 RoundToHalfTile(Vector2 vector)
  {
    return new Vector2((float) Mathf.RoundToInt(vector.x * 2f) * 0.5f, (float) ((double) Mathf.RoundToInt((float) ((double) vector.y * 0.70710676908493042 * 2.0)) * 1.4142135381698608 * 0.5));
  }

  public static float AngleFromMouse(Vector2 position)
  {
    Vector2 vector2 = Utilities.DirectionFromMouse(position);
    return Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
  }

  public static float AngleFromGivenMousePos(Vector2 position, Vector2 mousePos)
  {
    return Utilities.AngleFromOffset(Utilities.DirectionFromGivenMousePos(position, mousePos));
  }

  public static float AngleFromOffset(Vector2 directionFromMousePos)
  {
    return Mathf.Atan2(directionFromMousePos.y, directionFromMousePos.x) * 57.29578f;
  }

  public static float Angle(Vector2 a, Vector2 b)
  {
    a.y /= 1.41421354f;
    b.y /= 1.41421354f;
    a.x -= b.x;
    a.y -= b.y;
    return Mathf.Atan2(a.y, a.x) * 57.29578f;
  }

  public static Vector2 DirectionFromGivenMousePos(Vector2 position, Vector2 mousePos)
  {
    Vector2 screenPoint = (Vector2) Player.Instance.Camera.WorldToScreenPoint((Vector3) position);
    mousePos.x -= screenPoint.x;
    mousePos.y -= screenPoint.y;
    mousePos.y *= 1.41421354f;
    return mousePos;
  }

  public static Vector2 DirectionFromMouse(Vector2 position)
  {
    Vector2 mousePosition = (Vector2) Input.mousePosition;
    Vector2 screenPoint = (Vector2) Player.Instance.Camera.WorldToScreenPoint((Vector3) position);
    mousePosition.x -= screenPoint.x;
    mousePosition.y -= screenPoint.y;
    mousePosition.y *= 1.41421354f;
    return mousePosition;
  }

  public static Vector2 DirectionFromMouse(Vector2 mousePos, Vector2 position)
  {
    Vector2 screenPoint = (Vector2) Player.Instance.Camera.WorldToScreenPoint((Vector3) position);
    mousePos.x -= screenPoint.x;
    mousePos.y -= screenPoint.y;
    mousePos.y *= 1.41421354f;
    return mousePos;
  }

  public static float DirectionFrom(Vector2 positionA, Vector2 positionB)
  {
    positionA.x -= positionB.x;
    positionA.y -= positionB.y;
    positionA.y *= 1.41421354f;
    return Mathf.Atan2(positionA.y, positionA.x) * 57.29578f;
  }

  public static Quaternion RotationFromDirection(Direction direction)
  {
    switch (direction)
    {
      case Direction.North:
        return Quaternion.Euler(0.0f, 0.0f, 90f);
      case Direction.South:
        return Quaternion.Euler(0.0f, 0.0f, 270f);
      case Direction.West:
        return Quaternion.Euler(0.0f, 0.0f, 180f);
      default:
        return Quaternion.Euler(0.0f, 0.0f, 0.0f);
    }
  }

  public static Vector3 ScaleFromDirection(Direction direction)
  {
    switch (direction)
    {
      case Direction.North:
      case Direction.South:
        return new Vector3(1.41421354f, 1f, 1f);
      default:
        return new Vector3(1f, 1.41421354f, 1f);
    }
  }

  public static Vector3 OffsetFromDirection(Direction direction)
  {
    switch (direction)
    {
      case Direction.North:
        return new Vector3(0.0f, 1.41421354f, 0.0f);
      case Direction.South:
        return new Vector3(0.0f, -1.41421354f, 0.0f);
      case Direction.East:
        return new Vector3(1f, 0.0f, 0.0f);
      default:
        return new Vector3(-1f, 0.0f, 0.0f);
    }
  }

  public static Direction GetDirectionFromMouse()
  {
    Vector2 vector2 = Utilities.DirectionFromMouse((Vector2) Input.mousePosition, (Vector2) (Player.Instance.transform.position + new Vector3(0.0f, 0.707106769f - Player.Instance.Graphics.position.z, 0.0f)));
    return (double) Mathf.Abs(vector2.x) <= (double) Mathf.Abs(vector2.y / 1.41421354f) ? ((double) Mathf.Sign(vector2.y) == 1.0 ? Direction.North : Direction.South) : ((double) Mathf.Sign(vector2.x) == 1.0 ? Direction.East : Direction.West);
  }

  public static Vector2 RandomPointInCircle(float radius)
  {
    float num1 = 6.28318548f * UnityEngine.Random.value;
    float num2 = UnityEngine.Random.value + UnityEngine.Random.value;
    float num3 = (double) num2 <= 1.0 ? num2 : 2f - num2;
    return new Vector2(radius * num3 * Mathf.Cos(num1 * 57.29578f), radius * num3 * Mathf.Sin(num1 * 57.29578f));
  }

  public static float NextGaussianDouble(float mean, float sigma)
  {
    float num1;
    float f;
    do
    {
      num1 = (float) (2.0 * (double) UnityEngine.Random.value - 1.0);
      float num2 = (float) (2.0 * (double) UnityEngine.Random.value - 1.0);
      f = (float) ((double) num1 * (double) num1 + (double) num2 * (double) num2);
    }
    while ((double) f >= 1.0);
    float num3 = Mathf.Sqrt(-2f * Mathf.Log(f) / f);
    return num1 * num3 * sigma + mean;
  }

  public static float NormalizedRandom(float minValue, float maxValue)
  {
    float mean = (float) (((double) minValue + (double) maxValue) / 2.0);
    float sigma = (float) (((double) maxValue - (double) mean) / 3.0);
    float num;
    do
    {
      num = Utilities.NextGaussianDouble(mean, sigma);
    }
    while ((double) num > (double) maxValue || (double) num < (double) minValue);
    return num;
  }

  public static string TranslateProfession(string profession)
  {
    switch (profession)
    {
      case "Combat":
        return ScriptLocalization.Skills_Combat;
      case "Fishing":
        return ScriptLocalization.Skills_Fishing;
      case "Farming":
        return ScriptLocalization.Skills_Farming;
      case "Exploration":
        return ScriptLocalization.Skills_Exploration;
      case "Mining":
        return ScriptLocalization.Skills_Mining;
      default:
        return (string) null;
    }
  }

  public static string TranslateArmorType(string armorType)
  {
    switch (armorType)
    {
      case "Amulet":
        return ScriptLocalization.Amulet;
      case "Back":
        return ScriptLocalization.Back;
      case "Chest":
        return ScriptLocalization.Chest;
      case "Gloves":
        return ScriptLocalization.Gloves;
      case "Hat":
        return ScriptLocalization.Hat;
      case "Keepsake":
        return ScriptLocalization.Keepsake;
      case "Pants":
        return ScriptLocalization.Pants;
      case "Ring":
        return ScriptLocalization.Ring;
      default:
        return "";
    }
  }

  public static string TranslateSeason(Season season)
  {
    string str;
    switch (season)
    {
      case Season.Spring:
        str = ScriptLocalization.Spring;
        break;
      case Season.Summer:
        str = ScriptLocalization.Summer;
        break;
      case Season.Fall:
        str = ScriptLocalization.Fall;
        break;
      case Season.Winter:
        str = ScriptLocalization.Winter;
        break;
      default:
        str = ScriptLocalization.Spring;
        break;
    }
    return str;
  }

  public static string TranslateStat(StatType stat)
  {
    switch (stat)
    {
      case StatType.Health:
        return ScriptLocalization.Health;
      case StatType.Mana:
        return ScriptLocalization.Mana;
      case StatType.AttackDamage:
        return ScriptLocalization.Stats_AttackDamage;
      case StatType.AttackSpeed:
        return ScriptLocalization.AttackSpeed;
      case StatType.HealthRegen:
        return ScriptLocalization.UI_Stats_HPRegen;
      case StatType.ManaRegen:
        return ScriptLocalization.UI_Stats_ManaRegen;
      case StatType.Movespeed:
        return ScriptLocalization.Movespeed;
      case StatType.Jump:
        return ScriptLocalization.Stats_JumpHeight;
      case StatType.SpellDamage:
        return ScriptLocalization.Stats_SpellDamage;
      case StatType.Crit:
        return ScriptLocalization.Stats_CriticalChance;
      case StatType.Defense:
        return ScriptLocalization.Stats_Defense;
      case StatType.Accuracy:
        return ScriptLocalization.Stats_Accuracy;
      default:
        return stat.ToString();
    }
  }

  public static void UnlockAcheivement(int achievementID)
  {
    if (!SteamManager.Initialized)
      return;
    SteamUserStats.SetAchievement("ACH_" + achievementID.ToString());
    SteamUserStats.StoreStats();
  }

  public static void UnlockMultipleAcheivements(List<int> achievementIDs)
  {
    if (!SteamManager.Initialized)
      return;
    foreach (int achievementId in achievementIDs)
      SteamUserStats.SetAchievement("ACH_" + achievementId.ToString());
    SteamUserStats.StoreStats();
  }

  public static bool HasAcheivement(int achievementID)
  {
    bool pbAchieved;
    return SteamManager.Initialized && SteamUserStats.GetAchievement(StringHelper.StringAchievementFromInt[achievementID], out pbAchieved) && pbAchieved;
  }

  public static void DOUIOpen(this Transform transform)
  {
    transform.DOScale(1f, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine).From(0.05f).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }

  public static void DOUIFadeIn(this Transform transform, float dist = 100f, float delay = 0.0f)
  {
    transform.DOKill(true);
    Vector3 localPosition = transform.localPosition;
    transform.localPosition -= new Vector3(0.0f, dist, 0.0f);
    transform.DOLocalMove(localPosition, 0.4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(delay).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    CanvasGroup component = transform.GetComponent<CanvasGroup>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.DOKill();
    component.alpha = 0.0f;
    component.DOFade(1f, 0.4f).SetDelay<TweenerCore<float, float, FloatOptions>>(delay).SetUpdate<TweenerCore<float, float, FloatOptions>>(true);
  }

  public static void DOUIFadeInLeft(this Transform transform, float dist = 100f, float delay = 0.0f)
  {
    transform.DOKill(true);
    Vector3 localPosition = transform.localPosition;
    transform.localPosition += new Vector3(dist, 0.0f, 0.0f);
    transform.DOLocalMove(localPosition, 0.75f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(delay).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    CanvasGroup component = transform.GetComponent<CanvasGroup>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.DOKill();
    component.alpha = 0.0f;
    component.DOFade(1f, 0.4f).SetDelay<TweenerCore<float, float, FloatOptions>>(delay).SetUpdate<TweenerCore<float, float, FloatOptions>>(true);
  }

  public static void DestroyChildren(this Transform transform)
  {
    foreach (Component component in transform)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
  }

  public static void SetToPlayerScene(this Transform transform)
  {
    transform.SetParent(SingletonBehaviour<Prefabs>.Instance.transform, true);
    transform.SetParent((Transform) null, true);
  }

  public static void SetToAssetScene(this Transform transform)
  {
    if (GameManager.ApplicationQuitting)
      return;
    transform.SetParent(SingletonBehaviour<GameManager>.Instance.dataLayer.transform, true);
    transform.SetParent((Transform) null, true);
  }

  public static string RemoveWhitespace(this string input)
  {
    return new string(((IEnumerable<char>) input.ToCharArray()).Where<char>((Func<char, bool>) (c => !char.IsWhiteSpace(c))).ToArray<char>());
  }

  public static string FormatWithCommas(this int input)
  {
    if (input == 0)
      return "0";
    StringBuilder stringBuilder = new StringBuilder();
    bool flag = input < 0;
    if (flag)
      input = -input;
    int num = 0;
    while (input > 0)
    {
      if (num > 0 && num % 3 == 0)
        stringBuilder.Insert(0, ',');
      stringBuilder.Insert(0, (char) (48 /*0x30*/ + input % 10));
      input /= 10;
      ++num;
    }
    if (flag)
      stringBuilder.Insert(0, '-');
    return stringBuilder.ToString();
  }

  public static string FormatToOneDecimal(this float input) => $"{input:0.##}";

  public static string FormatToTwoDecimal(this float input) => $"{input:0.##}";

  public static string FormatToPercentage(this float input)
  {
    return ((int) ((double) input * 100.0 + 1.0 / 1000.0)).ToString() + "%";
  }

  public static string FormatTo100(this float input)
  {
    return ((int) ((double) input * 100.0 + 1.0 / 1000.0)).ToString();
  }

  public static string FormatToUpperCase(this string input)
  {
    return new CultureInfo("en-US", false).TextInfo.ToTitleCase(Regex.Replace(input, "_", " "));
  }

  public static void Invoke(this MonoBehaviour me, Action theDelegate, float time)
  {
    me.StartCoroutine(Utilities.ExecuteAfterTime(theDelegate, time));
  }

  private static IEnumerator ExecuteAfterTime(Action theDelegate, float delay)
  {
    yield return (object) new WaitForSeconds(delay);
    theDelegate();
  }

  public static void DelayOneFrame(this MonoBehaviour me, Action theDelegate)
  {
    if ((UnityEngine.Object) me == (UnityEngine.Object) null || theDelegate == null)
      return;
    if (!me.gameObject.activeInHierarchy)
      return;
    try
    {
      me.StartCoroutine(Utilities.ExecuteAfterOneFrameDelay(theDelegate));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
  }

  private static IEnumerator ExecuteAfterOneFrameDelay(Action theDelegate)
  {
    yield return (object) null;
    theDelegate();
  }

  public static void DelayMultipleFrames(this MonoBehaviour me, Action theDelegate, int frames = 1)
  {
    me.StartCoroutine(Utilities.ExecuteAfterMultipleFrameDelay(theDelegate, frames));
  }

  private static IEnumerator ExecuteAfterMultipleFrameDelay(Action theDelegate, int frames = 1)
  {
    for (int i = 0; i < frames; ++i)
      yield return (object) null;
    theDelegate();
  }

  public static void FlipX(this Transform transform)
  {
    transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
  }

  public static void PositiveX(this Transform transform)
  {
    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
  }

  public static void NegativeX(this Transform transform)
  {
    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
  }

  public static void FlipY(this Transform transform)
  {
    transform.localScale = new Vector3(transform.localScale.x, -transform.localScale.y, transform.localScale.z);
  }

  public static void FlipZ(this Transform transform)
  {
    transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, -transform.localScale.z);
  }

  public static void UIPopupEnable(this Transform transform, bool active)
  {
    if (active)
    {
      transform.gameObject.SetActive(true);
      transform.DOScale(1f, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine).From(0.05f).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    }
    else
      transform.DOScale(0.05f, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => transform.gameObject.SetActive(false))).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }

  public static Transform GetFirstCollision(this Collider2D collider, string tag)
  {
    int contacts = collider.GetContacts(Utilities.colliders);
    for (int index = 0; index < contacts; ++index)
    {
      if (Utilities.colliders[index].tag.Equals(tag))
        return Utilities.colliders[index].transform;
    }
    return (Transform) null;
  }

  public static Transform GetFirstCollision(this Collider2D collider)
  {
    return collider.GetContacts(Utilities.colliders) > 0 ? Utilities.colliders[0].transform : (Transform) null;
  }

  public static Transform GetFirstCollision(this Collider2D collider, ContactFilter2D contactFilter)
  {
    return collider.GetContacts(contactFilter, Utilities.colliders) > 0 ? Utilities.colliders[0].transform : (Transform) null;
  }

  public static Vector3 ToVector3(this Vector3Int vector3int)
  {
    return new Vector3((float) vector3int.x, (float) vector3int.y, (float) vector3int.z);
  }

  public static Vector2 ToVector2(this Vector2Int vector3int)
  {
    return new Vector2((float) vector3int.x, (float) vector3int.y);
  }

  public static Vector2 ToVector2(this Vector3Int vector3int)
  {
    return new Vector2((float) vector3int.x, (float) vector3int.y);
  }

  public static void PlayWithRandomPitch(this AudioSource audioSource, float min, float max)
  {
    audioSource.pitch = UnityEngine.Random.Range(min, max);
    audioSource.Play();
  }

  public static RaycastHit2D BoxCast(
    Vector2 origen,
    Vector2 size,
    float angle,
    Vector2 direction,
    float distance,
    int mask = -1)
  {
    return mask != -1 ? Physics2D.BoxCast(origen, size, angle, direction, distance, mask) : Physics2D.BoxCast(origen, size, angle, direction, distance);
  }

  public static void DrawBox(
    Vector2 origen,
    Vector2 size,
    float angle,
    Vector2 direction,
    float distance)
  {
  }

  public static GameObject FindObject(GameObject parent, string name)
  {
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      return (GameObject) null;
    foreach (Transform componentsInChild in parent.GetComponentsInChildren<Transform>(true))
    {
      if (componentsInChild.name == name)
        return componentsInChild.gameObject;
    }
    return (GameObject) null;
  }

  public static void Shuffle<T>(this IList<T> list)
  {
    int count = list.Count;
    while (count > 1)
    {
      --count;
      int index = Utilities.rng.Next(count + 1);
      T obj = list[index];
      list[index] = list[count];
      list[count] = obj;
    }
  }

  public static T RandomItem<T>(this IList<T> list) => list[UnityEngine.Random.Range(0, list.Count)];

  public static U RandomItem<T, U>(this IDictionary<T, U> list)
  {
    return list.ElementAt<KeyValuePair<T, U>>(UnityEngine.Random.Range(0, list.Count)).Value;
  }

  public static IList<T> Clone<T>(this IList<T> listToClone) where T : ICloneable
  {
    return (IList<T>) listToClone.Select<T, T>((Func<T, T>) (item => (T) item.Clone())).ToList<T>();
  }

  public static List<AI> NPCCast(Vector2 position, float radius)
  {
    int layerMask = 0 | 1 << LayerMask.NameToLayer("NPC");
    return ((IEnumerable<RaycastHit2D>) Physics2D.CircleCastAll(position, radius, Vector2.zero, 0.0f, layerMask)).Select<RaycastHit2D, AI>((Func<RaycastHit2D, AI>) (raycastHit2D => raycastHit2D.transform.GetComponent<AI>())).Where<AI>((Func<AI, bool>) (ai => (bool) (UnityEngine.Object) ai)).ToList<AI>();
  }

  public static List<EnemyAI> EnemyCast(Vector2 position, float radius)
  {
    int layerMask = 0 | 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("FlyingEnemy");
    return ((IEnumerable<RaycastHit2D>) Physics2D.CircleCastAll(position, radius, Vector2.zero, 0.0f, layerMask)).Select<RaycastHit2D, EnemyAI>((Func<RaycastHit2D, EnemyAI>) (raycastHit2D => raycastHit2D.transform.GetComponent<EnemyAI>())).Where<EnemyAI>((Func<EnemyAI, bool>) (ai => (UnityEngine.Object) ai != (UnityEngine.Object) null && ai.Active && ai.Scene.Equals(ScenePortalManager.ActiveSceneName))).ToList<EnemyAI>();
  }

  public static List<T> CircleCast<T>(Vector2 position, float radius)
  {
    return ((IEnumerable<RaycastHit2D>) Physics2D.CircleCastAll(position, radius, Vector2.zero, 0.0f)).Select<RaycastHit2D, T>((Func<RaycastHit2D, T>) (raycastHit2D => raycastHit2D.transform.GetComponent<T>())).ToList<T>();
  }

  public static void RemoveAll<TKey, TValue>(
    this IDictionary<TKey, TValue> dict,
    Func<TKey, bool> predicate)
  {
    foreach (TKey key in dict.Keys.Where<TKey>(predicate).ToList<TKey>())
      dict.Remove(key);
  }

  public static Item DeepCloneItem(this Item item) => GameSaveConverter.ConvertItem(item);

  public static void Find<T>(List<T> result, bool includeInactive = false)
  {
    result.Clear();
    for (int index = 0; index < SceneManager.sceneCount; ++index)
    {
      foreach (GameObject rootGameObject in SceneManager.GetSceneAt(index).GetRootGameObjects())
      {
        T[] componentsInChildren = rootGameObject.GetComponentsInChildren<T>(includeInactive);
        result.AddRange((IEnumerable<T>) componentsInChildren);
      }
    }
    if (!((UnityEngine.Object) SharedManager.Instance != (UnityEngine.Object) null))
      return;
    foreach (GameObject rootGameObject in SharedManager.Instance.gameObject.scene.GetRootGameObjects())
    {
      T[] componentsInChildren = rootGameObject.GetComponentsInChildren<T>(true);
      result.AddRange((IEnumerable<T>) componentsInChildren);
    }
  }

  public static void RemoveSelectedItem(this Player player)
  {
    player.Inventory.RemoveItemAt(player.ItemIndex);
  }

  public static int GetStableHashCode(this string str)
  {
    int num1 = 5381;
    int num2 = num1;
    for (int index = 0; index < str.Length && str[index] != char.MinValue; index += 2)
    {
      num1 = (num1 << 5) + num1 ^ (int) str[index];
      if (index != str.Length - 1 && str[index + 1] != char.MinValue)
        num2 = (num2 << 5) + num2 ^ (int) str[index + 1];
      else
        break;
    }
    return num1 + num2 * 1566083941;
  }
}
