// Decompiled with JetBrains decompiler
// Type: Wish.PatchNotesHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using TMPro;

#nullable disable
namespace Wish;

public class PatchNotesHandler : SingletonBehaviour<PatchNotesHandler>
{
  public TextMeshProUGUI patchNotesTitle;
  public TextMeshProUGUI patchNotesText;
  public Dictionary<string, MultiLineString> patchNotes = new Dictionary<string, MultiLineString>();
  public Dictionary<string, MultiLineString> switchPatchNotes = new Dictionary<string, MultiLineString>();
  public MainMenuController mainMenuController;

  public void SetToPatchNotes(string notes)
  {
    MultiLineString multiLineString;
    this.patchNotesText.text = this.patchNotes.TryGetValue(notes, out multiLineString) ? multiLineString.text : string.Empty;
    this.patchNotesTitle.text = $"Patch {notes} Notes";
    this.mainMenuController.LoadPatchNotes();
  }
}
