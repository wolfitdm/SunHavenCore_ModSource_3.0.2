// Decompiled with JetBrains decompiler
// Type: Wish.ProgressInspectable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ProgressInspectable : Inspectable, IInitializeOnSceneLoad
{
  [SerializeField]
  private Progress progress;
  [SerializeField]
  private string preprogress;
  [SerializeField]
  private string preprogressKey;
  [SerializeField]
  private string postprogress;
  [SerializeField]
  private string postprogressKey;

  public virtual void Initialize() => this.UpdateText();

  public int Order => 1000;

  public override void InteractionAction() => this.UpdateText();

  public override void EndInteractionAction() => this.UpdateText();

  private void UpdateText()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      this.inspectionText = LocalizeText.TranslateText(this.preprogressKey, this.preprogress);
    else
      this.inspectionText = LocalizeText.TranslateText(this.postprogressKey, this.postprogress);
  }
}
