// Decompiled with JetBrains decompiler
// Type: Wish.TextureNPC
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class TextureNPC : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject npc;
  [SerializeField]
  private GameObject objectsToHide;
  [SerializeField]
  private bool hideDuringCutscene;
  [SerializeField]
  private TextureNpcLocation location;
  [SerializeField]
  private bool isAllYear;
  [SerializeField]
  private Season season;
  [SerializeField]
  private bool hasDayRange;
  [SerializeField]
  private int startDay;
  [SerializeField]
  private int endDay;
  [SerializeField]
  private bool hideAtNight;
  [SerializeField]
  private Progress progress;
  [SerializeField]
  private Inspectable inspect;
  [SerializeField]
  private bool hasYearlyDialogue;
  [SerializeField]
  private string[] dialogueCycles;
  [SerializeField]
  private string[] keyDialogueCycles;
  [SerializeField]
  private bool hasRandomDialogue;
  [SerializeField]
  private string[] randomDialogue;
  [SerializeField]
  private string[] keyRandomDialogue;

  public int Order => 1000;

  public virtual void Initialize()
  {
    if ((UnityEngine.Object) this.npc == (UnityEngine.Object) null)
      return;
    this.UpdateNpcVisibility();
    this.UpdateDialogueCycle();
  }

  private void OnEnable()
  {
    if (this.hideDuringCutscene)
      Cutscene.OnCutsceneStateChanged += new Action<bool>(this.HandleCutsceneStateChanged);
    if ((UnityEngine.Object) this.inspect != (UnityEngine.Object) null && this.hasRandomDialogue)
      this.inspect.OnBeforeInspect += new Action(this.HandleInspectableInteracted);
    this.UpdateNpcVisibility();
  }

  private void OnDisable()
  {
    if (this.hideDuringCutscene)
      Cutscene.OnCutsceneStateChanged -= new Action<bool>(this.HandleCutsceneStateChanged);
    if (!((UnityEngine.Object) this.inspect != (UnityEngine.Object) null) || !this.hasRandomDialogue)
      return;
    this.inspect.OnBeforeInspect -= new Action(this.HandleInspectableInteracted);
  }

  private void HandleCutsceneStateChanged(bool _) => this.UpdateNpcVisibility();

  private void UpdateNpcVisibility()
  {
    if ((UnityEngine.Object) this.npc == (UnityEngine.Object) null)
      return;
    bool flag = (!this.hideDuringCutscene ? 0 : (Cutscene.Active ? 1 : 0)) == 0 && this.ShouldShowNpc();
    this.npc.SetActive(flag);
    if (!((UnityEngine.Object) this.objectsToHide != (UnityEngine.Object) null))
      return;
    this.objectsToHide.SetActive(!flag);
  }

  private bool ShouldShowNpc()
  {
    return this.CheckSeason() && this.CheckDay() && this.CheckTime(SingletonBehaviour<DayCycle>.Instance.Time.Hour, SingletonBehaviour<DayCycle>.Instance.Time.Minute) && this.CheckProgress() && (this.location != TextureNpcLocation.Exterior || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Raining"));
  }

  private bool CheckSeason()
  {
    return this.isAllYear || SingletonBehaviour<DayCycle>.Instance.Season == this.season;
  }

  private bool CheckDay()
  {
    return !this.hasDayRange || DayCycle.MonthDay >= this.startDay && DayCycle.MonthDay <= this.endDay;
  }

  private bool CheckTime(int dayHour, int minute) => !this.hideAtNight || dayHour < 19;

  private bool CheckProgress()
  {
    return (UnityEngine.Object) this.progress == (UnityEngine.Object) null || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID);
  }

  private void UpdateDialogueCycle()
  {
    if (!this.hasYearlyDialogue || (UnityEngine.Object) this.inspect == (UnityEngine.Object) null || this.dialogueCycles == null || this.keyDialogueCycles == null)
      return;
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    int index = -1;
    switch (season)
    {
      case Season.Spring:
        index = 0;
        break;
      case Season.Summer:
        index = 1;
        break;
      case Season.Fall:
        index = 3;
        break;
      case Season.Winter:
        index = 2;
        break;
    }
    if (index < 0 || this.dialogueCycles.Length <= index)
      return;
    this.inspect.keyInspectionText = this.keyDialogueCycles.Length > index ? this.keyDialogueCycles[index] : string.Empty;
    this.inspect.inspectionText = this.dialogueCycles[index];
  }

  private void UpdateRandomDialogue()
  {
    if (!this.hasRandomDialogue || (UnityEngine.Object) this.inspect == (UnityEngine.Object) null || this.randomDialogue == null || this.randomDialogue.Length == 0)
      return;
    int index = UnityEngine.Random.Range(0, this.randomDialogue.Length);
    this.inspect.keyInspectionText = this.keyRandomDialogue == null || this.keyRandomDialogue.Length <= index ? string.Empty : this.keyRandomDialogue[index];
    this.inspect.inspectionText = this.randomDialogue[index];
  }

  private void HandleInspectableInteracted() => this.UpdateRandomDialogue();
}
