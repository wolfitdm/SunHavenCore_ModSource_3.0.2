// Decompiled with JetBrains decompiler
// Type: Wish.MuseumCulturalController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SunHaven.DataSystems;
using UnityEngine;

#nullable disable
namespace Wish;

public class MuseumCulturalController : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private NPCAI covington;
  [SerializeField]
  private TextAsset preComplete;
  [SerializeField]
  private TextAsset complete;
  [SerializeField]
  private DialogueDataType newPreComplete;
  [SerializeField]
  private DialogueDataType newComplete;

  public virtual void Initialize()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("MuseumComplete"))
      this.covington._currentCycle = this.newPreComplete;
    else
      this.covington._currentCycle = this.newComplete;
  }

  public int Order => 1000;
}
