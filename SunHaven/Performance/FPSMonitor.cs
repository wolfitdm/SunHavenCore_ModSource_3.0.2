// Decompiled with JetBrains decompiler
// Type: SunHaven.Performance.FPSMonitor
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SunHaven.Performance;

public class FPSMonitor : MonoBehaviour
{
  public static FPSMonitor instance;
  public float framesPerSecond;
  public float millisecondsPerFrame;
  public bool showFPS;
  public Text fpsText;
  public Text fpsLabel;
  private float minFPS;
  private float maxFPS = 300f;
  private float msec;
  private float fps;
  private int intFPS;
  private int lastFPS;

  private void Awake() => FPSMonitor.instance = this;

  private void Start()
  {
    this.SetFPSRangeFromStringHelper();
    this.ConfirmTextUIExist();
  }

  private void SetFPSRangeFromStringHelper()
  {
    this.minFPS = 0.0f;
    this.maxFPS = 200f;
  }

  private void ConfirmTextUIExist()
  {
    if ((Object) this.fpsText == (Object) null)
      Debug.LogError((object) "FPSMonitor requires fpsText Text UI reference.");
    if (!((Object) this.fpsLabel == (Object) null))
      return;
    Debug.LogError((object) "FPSMonitor requires fpsLabel Text UI reference.");
  }

  private void Update() => this.UpdateFramerate();

  private void UpdateFramerate()
  {
    this.msec = Time.deltaTime * 1000f;
    this.fps = 1f / Time.deltaTime;
    if ((double) this.fps > (double) this.maxFPS)
      this.fps = this.maxFPS;
    if ((double) this.fps < (double) this.minFPS)
      this.fps = this.minFPS;
    if (this.showFPS)
    {
      this.intFPS = (int) this.fps;
      if (this.intFPS != this.lastFPS)
        this.fpsText.text = StringHelper.StringFromInt[this.intFPS];
    }
    this.millisecondsPerFrame = this.msec;
    this.framesPerSecond = this.fps;
  }

  public void DisableFPSDisplay()
  {
    this.showFPS = false;
    this.fpsText.text = "";
    this.fpsLabel.text = "";
  }

  public void EnableFPSDisplay()
  {
    this.showFPS = true;
    this.fpsText.text = "";
    this.fpsLabel.text = "FPS";
  }
}
