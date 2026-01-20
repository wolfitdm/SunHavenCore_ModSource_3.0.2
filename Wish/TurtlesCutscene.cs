// Decompiled with JetBrains decompiler
// Type: Wish.TurtlesCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class TurtlesCutscene : OvernightCutscene
{
  protected override void OnStartOvernightCutscene()
  {
    Vector3 position = new Vector3(337.9167f, 75.54257f, 0.0f);
    Player.Instance.SetPosition(position);
  }

  protected override IEnumerator OnMiddleOfOvernightCutscene()
  {
    TurtlesCutscene turtlesCutscene = this;
    yield return (object) new WaitForSeconds(2f);
    yield return (object) turtlesCutscene.DialogueSingleNoResponse(ScriptLocalization.Turtles_D1, true);
  }
}
