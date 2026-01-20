// Decompiled with JetBrains decompiler
// Type: Wish.NotificationStack
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
namespace Wish;

public class NotificationStack : SingletonBehaviour<NotificationStack>
{
  [SerializeField]
  private Notification notificationPrefab;
  [SerializeField]
  private Transform notificationsParent;
  [Header("Notification Backgrounds")]
  [SerializeField]
  private Sprite foodRecipeSprite;
  [SerializeField]
  private Sprite otherRecipeSprite;
  [SerializeField]
  private Sprite defaultNotificationSprite;
  [SerializeField]
  private Sprite playerJoinSprite;
  private Dictionary<string, NotificationTween> notifications = new Dictionary<string, NotificationTween>();

  public void SendNotification(string text, int id = 0, int amount = 0, bool unique = false, bool error = false)
  {
    if (text.IsNullOrWhitespace())
      return;
    NotificationTween notification;
    if (!unique && this.notifications.TryGetValue(text, out notification))
    {
      notification.notification.SetupNotification(this.notificationsParent, text, this.defaultNotificationSprite, id, (float) amount + notification.notification.Amount);
      Tween destroyTween = notification.destroyTween;
      if (destroyTween != null)
        destroyTween.Kill();
      notification.destroyTween = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) notification.notification.gameObject);
        this.notifications.Remove(text);
      })).SetUpdate<Tween>(true);
      Tween fadeTween = notification.fadeTween;
      if (fadeTween != null)
        fadeTween.Kill();
      notification.fadeTween = DOVirtual.DelayedCall(6f, (TweenCallback) (() => notification.notification.Fade(2f))).SetUpdate<Tween>(true);
    }
    else
    {
      Notification newNotification = UnityEngine.Object.Instantiate<Notification>(this.notificationPrefab, new Vector3(168f, -32f, 0.0f), Quaternion.identity, this.transform);
      Tween tween1 = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) newNotification.gameObject);
        this.notifications.Remove(text);
      })).SetUpdate<Tween>(true);
      Tween tween2 = DOVirtual.DelayedCall(6f, (TweenCallback) (() => newNotification.Fade(2f))).SetUpdate<Tween>(true);
      this.notifications[text] = new NotificationTween()
      {
        notification = newNotification,
        destroyTween = tween1,
        fadeTween = tween2
      };
      newNotification.SetupNotification(this.notificationsParent, text, this.defaultNotificationSprite, id, (float) amount);
      newNotification.transform.SetAsLastSibling();
    }
  }

  public void SendRecipeUnlockNotification(string recipeName, RecipeType recipeType, int id)
  {
    string text = recipeType.ToString() + recipeName;
    NotificationTween notification;
    if (this.notifications.TryGetValue(text, out notification))
    {
      switch (recipeType)
      {
        case RecipeType.Normal:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.foodRecipeSprite, id);
          break;
        case RecipeType.Anvil:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.otherRecipeSprite, id);
          break;
        case RecipeType.Furnace:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.otherRecipeSprite, id);
          break;
        case RecipeType.AdvancedFurnitureCrafter:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.otherRecipeSprite, id);
          break;
        default:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.foodRecipeSprite, id);
          break;
      }
      Tween destroyTween = notification.destroyTween;
      if (destroyTween != null)
        destroyTween.Kill();
      notification.destroyTween = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) notification.notification.gameObject);
        this.notifications.Remove(text);
      })).SetUpdate<Tween>(true);
      Tween fadeTween = notification.fadeTween;
      if (fadeTween != null)
        fadeTween.Kill();
      notification.fadeTween = DOVirtual.DelayedCall(6f, (TweenCallback) (() => notification.notification.Fade(2f))).SetUpdate<Tween>(true);
    }
    else
    {
      Notification newNotification = UnityEngine.Object.Instantiate<Notification>(this.notificationPrefab, new Vector3(168f, -32f, 0.0f), Quaternion.identity, this.transform);
      Tween tween1 = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) newNotification.gameObject);
        this.notifications.Remove(text);
      })).SetUpdate<Tween>(true);
      Tween tween2 = DOVirtual.DelayedCall(6f, (TweenCallback) (() => newNotification.Fade(2f))).SetUpdate<Tween>(true);
      this.notifications[text] = new NotificationTween()
      {
        notification = newNotification,
        destroyTween = tween1,
        fadeTween = tween2
      };
      switch (recipeType)
      {
        case RecipeType.Normal:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.foodRecipeSprite, id);
          break;
        case RecipeType.Anvil:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.otherRecipeSprite, id);
          break;
        case RecipeType.Furnace:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.otherRecipeSprite, id);
          break;
        case RecipeType.AdvancedFurnitureCrafter:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.otherRecipeSprite, id);
          break;
        default:
          notification.notification.SetupNotification(this.notificationsParent, $"New Recipe Unlocked: {recipeName}!", this.foodRecipeSprite, id);
          break;
      }
      newNotification.transform.SetAsLastSibling();
    }
  }

  public IEnumerator PlayerJoinedNotification(string playerName)
  {
    yield return (object) new WaitForSeconds(0.5f);
    this.SendConnectionNotification(playerName);
  }

  public void SendConnectionNotification(string playerName)
  {
    string text = playerName;
    NotificationTween notification;
    if (this.notifications.TryGetValue(text, out notification))
    {
      notification.notification.SetupNotification(this.notificationsParent, Regex.Replace(ScriptLocalization.PlayerJoined, "1111", text) ?? "", this.playerJoinSprite);
      Tween destroyTween = notification.destroyTween;
      if (destroyTween != null)
        destroyTween.Kill();
      notification.destroyTween = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) notification.notification.gameObject);
        this.notifications.Remove(text);
      })).SetUpdate<Tween>(true);
      Tween fadeTween = notification.fadeTween;
      if (fadeTween != null)
        fadeTween.Kill();
      notification.fadeTween = DOVirtual.DelayedCall(6f, (TweenCallback) (() => notification.notification.Fade(2f))).SetUpdate<Tween>(true);
    }
    else
    {
      Notification newNotification = UnityEngine.Object.Instantiate<Notification>(this.notificationPrefab, new Vector3(168f, -32f, 0.0f), Quaternion.identity, this.transform);
      Tween tween1 = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) newNotification.gameObject);
        this.notifications.Remove(playerName);
      })).SetUpdate<Tween>(true);
      Tween tween2 = DOVirtual.DelayedCall(6f, (TweenCallback) (() => newNotification.Fade(2f))).SetUpdate<Tween>(true);
      this.notifications[playerName] = new NotificationTween()
      {
        notification = newNotification,
        destroyTween = tween1,
        fadeTween = tween2
      };
      newNotification.SetupNotification(this.notificationsParent, Regex.Replace(ScriptLocalization.PlayerJoined, "1111", playerName) ?? "", this.playerJoinSprite);
      newNotification.transform.SetAsLastSibling();
    }
  }

  public void SendStatNotification(float stat, StatType statType, int totalEaten, bool subtract = false)
  {
    string text = statType.ToString() + (totalEaten <= 0 ? "" : "food");
    NotificationTween notification;
    if (this.notifications.TryGetValue(text, out notification))
    {
      float stat1 = stat + notification.notification.Amount;
      string statValue = NotificationStack.GetStatValue(stat1, statType);
      if (!subtract)
      {
        Notification notification1 = notification.notification;
        Transform notificationsParent = this.notificationsParent;
        string[] strArray = new string[5]
        {
          "+",
          statValue,
          " ",
          Stat.GetStatString(statType),
          null
        };
        string str;
        if (totalEaten > 0)
          str = $" ({totalEaten.ToString()} {ScriptLocalization.Eaten})";
        else
          str = "";
        strArray[4] = str;
        string text1 = string.Concat(strArray);
        Sprite notificationSprite = this.defaultNotificationSprite;
        notification1.SetupNotification(notificationsParent, text1, notificationSprite);
      }
      else
      {
        Notification notification2 = notification.notification;
        Transform notificationsParent = this.notificationsParent;
        string str1 = statValue;
        string statString = Stat.GetStatString(statType);
        string str2;
        if (totalEaten > 0)
          str2 = $" ({totalEaten.ToString()} {ScriptLocalization.Eaten})";
        else
          str2 = "";
        string text2 = $"{str1} {statString}{str2}";
        Sprite notificationSprite = this.defaultNotificationSprite;
        notification2.SetupNotification(notificationsParent, text2, notificationSprite);
      }
      Tween destroyTween = notification.destroyTween;
      if (destroyTween != null)
        destroyTween.Kill();
      notification.destroyTween = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) notification.notification.gameObject);
        this.notifications.Remove(text);
      })).SetUpdate<Tween>(true);
      Tween fadeTween = notification.fadeTween;
      if (fadeTween != null)
        fadeTween.Kill();
      notification.fadeTween = DOVirtual.DelayedCall(6f, (TweenCallback) (() => notification.notification.Fade(2f))).SetUpdate<Tween>(true);
      notification.notification.Amount = stat1;
    }
    else
    {
      Notification newNotification = UnityEngine.Object.Instantiate<Notification>(this.notificationPrefab, new Vector3(168f, -32f, 0.0f), Quaternion.identity, this.transform);
      Tween tween1 = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) newNotification.gameObject);
        this.notifications.Remove(text);
      })).SetUpdate<Tween>(true);
      Tween tween2 = DOVirtual.DelayedCall(6f, (TweenCallback) (() => newNotification.Fade(2f))).SetUpdate<Tween>(true);
      this.notifications[text] = new NotificationTween()
      {
        notification = newNotification,
        destroyTween = tween1,
        fadeTween = tween2
      };
      string statValue = NotificationStack.GetStatValue(stat, statType);
      if (!subtract)
      {
        Notification notification3 = newNotification;
        Transform notificationsParent = this.notificationsParent;
        string[] strArray = new string[5]
        {
          "+",
          statValue,
          " ",
          Stat.GetStatString(statType),
          null
        };
        string str;
        if (totalEaten > 0)
          str = $" ({totalEaten.ToString()} {ScriptLocalization.Eaten})";
        else
          str = "";
        strArray[4] = str;
        string text3 = string.Concat(strArray);
        Sprite notificationSprite = this.defaultNotificationSprite;
        notification3.SetupNotification(notificationsParent, text3, notificationSprite);
      }
      else
      {
        Notification notification4 = newNotification;
        Transform notificationsParent = this.notificationsParent;
        string str3 = statValue;
        string statString = Stat.GetStatString(statType);
        string str4;
        if (totalEaten > 0)
          str4 = $" ({totalEaten.ToString()} {ScriptLocalization.Eaten})";
        else
          str4 = "";
        string text4 = $"{str3} {statString}{str4}";
        Sprite notificationSprite = this.defaultNotificationSprite;
        notification4.SetupNotification(notificationsParent, text4, notificationSprite);
      }
      newNotification.transform.SetAsLastSibling();
      newNotification.Amount = stat;
    }
  }

  private static string GetStatValue(float stat, StatType statType)
  {
    if (statType <= StatType.Movespeed)
    {
      if (statType != StatType.AttackSpeed && statType != StatType.Movespeed)
        goto label_4;
    }
    else if (statType != StatType.BonusCombatEXP && statType != StatType.CritDamage)
      goto label_4;
    string statValue = $"{(ValueType) (float) ((double) stat * 100.0):0.00}" + "%";
    goto label_5;
label_4:
    statValue = $"{stat:0.00}";
label_5:
    return statValue;
  }
}
