// Decompiled with JetBrains decompiler
// Type: Wish.ControlGuide
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ControlGuide : MonoBehaviour, IInitializeOnSceneLoad
{
  public static ControlGuide Instance;
  [SerializeField]
  private GameObject controlGuideGO;
  [SerializeField]
  private GameObject controlGuideInventoryGO;
  [SerializeField]
  private ControlGuideData[] controlGuides;
  private int completedTasks;

  public int Order => 3000;

  private void Awake() => ControlGuide.Instance = this;

  public void Initialize()
  {
  }

  public void OpenControlGuide(bool fromInventory)
  {
  }

  public void CloseControlGuide(bool fromInventory)
  {
  }

  public void SetTaskComplete(string taskID)
  {
  }
}
