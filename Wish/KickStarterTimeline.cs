// Decompiled with JetBrains decompiler
// Type: Wish.KickStarterTimeline
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class KickStarterTimeline : MonoBehaviour
{
  public Candle firstCandle;
  public List<Candle> allCandles;
  public Transform startPos;
  private NPC lucia;
  private Light light;

  private void OnEnable()
  {
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.K))
      this.StepStart();
    if (Input.GetKeyDown(KeyCode.M))
    {
      Player.Instance.transform.Find("Graphics").gameObject.SetActive(false);
      Player.Instance.transform.Find("Shadow").gameObject.SetActive(false);
    }
    if (!Input.GetKeyDown(KeyCode.L))
      return;
    Player.Instance.transform.Find("Graphics").gameObject.SetActive(true);
    Player.Instance.transform.Find("Shadow").gameObject.SetActive(true);
  }

  public void StepStart()
  {
    this.lucia = Object.FindObjectOfType<NPC>();
    Player.Instance.Stats.Set(StatType.Movespeed, 1.5f / Player.Instance.MoveSpeed);
    this.light = this.lucia.GetComponentInChildren<Light>(true);
    this.lucia.transform.position = this.startPos.position;
    this.lucia.SetTarget((Vector2) (this.lucia.transform.position + new Vector3(0.0f, 2f, 0.0f)));
    this.lucia.OnDestinationReached += (UnityAction) (() => DOVirtual.DelayedCall(1f, new TweenCallback(this.Step0)));
    Player.Instance.transform.Find("Graphics").gameObject.SetActive(false);
    Player.Instance.transform.Find("Shadow").gameObject.SetActive(false);
    this.StartCoroutine(this.DelayStep0Light());
    this.firstCandle.TurnOff();
    foreach (Candle allCandle in this.allCandles)
      allCandle.TurnOff();
  }

  public void Step0()
  {
    this.lucia.OnDestinationReached -= new UnityAction(this.Step0);
    this.lucia.SetTarget((Vector2) (this.firstCandle.transform.position + new Vector3(0.0f, -0.5f, 0.0f)));
    this.lucia.OnDestinationReached += new UnityAction(this.Step1);
  }

  public void Step1()
  {
    this.lucia.OnDestinationReached -= new UnityAction(this.Step1);
    this.firstCandle.TurnOn();
    SingletonBehaviour<DayCycle>.Instance.SetLightSettings(new LightSettings[1]
    {
      new LightSettings()
      {
        globalLightColor = new Color(0.6745098f, 0.8117647f, 1f, 1f),
        globalLightIntensity = 0.35f,
        hour = 6
      }
    });
    DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.lucia.facingDirection = Direction.South));
    DOVirtual.DelayedCall(2f, (TweenCallback) (() => this.lucia.GetComponent<AnimationHandler>().PushAnimation("Glow")));
    this.light = this.lucia.GetComponentInChildren<Light>(true);
    this.light.intensity = 0.65f;
    this.light.range = 0.0f;
    DOVirtual.DelayedCall(2.25f, (TweenCallback) (() =>
    {
      this.light.gameObject.SetActive(true);
      DOVirtual.Float(1f, 9f, 1.15f, (TweenCallback<float>) (value => this.light.range = value)).SetEase<Tweener>(Ease.OutQuad);
      DOVirtual.Float(this.light.intensity, 0.0f, 0.4f, (TweenCallback<float>) (value => this.light.intensity = value)).SetDelay<Tweener>(0.95f);
    }));
    DOVirtual.DelayedCall(3.05f, new TweenCallback(this.Step2));
  }

  public void Step2()
  {
    DOVirtual.DelayedCall(0.15f, (TweenCallback) (() => SingletonBehaviour<DayCycle>.Instance.SetLightSettings(new LightSettings[1]
    {
      new LightSettings()
      {
        globalLightColor = new Color(0.6745098f, 0.8117647f, 1f, 1f),
        globalLightIntensity = 0.65f,
        hour = 6
      }
    })));
    foreach (Candle allCandle in this.allCandles)
    {
      if (!((Object) allCandle == (Object) this.firstCandle))
      {
        allCandle.TurnOn();
        Light componentInChildren = allCandle.GetComponentInChildren<Light>();
        Color color = componentInChildren.color;
        componentInChildren.color = this.light.color;
        componentInChildren.DOColor(color, 0.33f);
      }
    }
  }

  private IEnumerator DelayStep0Light()
  {
    yield return (object) new WaitForFixedUpdate();
    SingletonBehaviour<DayCycle>.Instance.SetLightSettings(new LightSettings[1]
    {
      new LightSettings()
      {
        globalLightColor = new Color(0.6745098f, 0.8117647f, 1f, 1f),
        globalLightIntensity = 0.35f,
        hour = 6
      }
    });
  }
}
