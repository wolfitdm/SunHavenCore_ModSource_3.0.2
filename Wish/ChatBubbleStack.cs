// Decompiled with JetBrains decompiler
// Type: Wish.ChatBubbleStack
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class ChatBubbleStack : MonoBehaviour
{
  [SerializeField]
  private ChatBubble notificationPrefab;
  [SerializeField]
  private Transform notificationsParent;
  private Dictionary<string, ChatBubbleTween> notifications = new Dictionary<string, ChatBubbleTween>();

  public void SendNotification(string text)
  {
    if (text.IsNullOrWhitespace())
      return;
    ChatBubble newNotification = Object.Instantiate<ChatBubble>(this.notificationPrefab, this.notificationsParent.transform);
    Tween tween1 = DOVirtual.DelayedCall(8f, (TweenCallback) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) newNotification.gameObject);
      this.notifications.Remove(text);
    }));
    Tween tween2 = DOVirtual.DelayedCall(7f, (TweenCallback) (() => newNotification.Fade(1f)));
    foreach (KeyValuePair<string, ChatBubbleTween> notification in this.notifications)
      notification.Value.notification.SetAsNotLastBubble();
    this.notifications[text] = new ChatBubbleTween()
    {
      notification = newNotification,
      destroyTween = tween1,
      fadeTween = tween2
    };
    newNotification.SetupNotification(this.notificationsParent, text);
    newNotification.transform.SetAsLastSibling();
    newNotification.transform.localScale = Vector3.zero;
    newNotification.transform.DOScale(Vector3.one, 0.2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
  }
}
