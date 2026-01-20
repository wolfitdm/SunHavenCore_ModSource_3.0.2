// Decompiled with JetBrains decompiler
// Type: Wish.ArenaIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ArenaIntroCutscene : Cutscene
{
  protected override IEnumerator SceneRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ArenaIntroCutscene arenaIntroCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(46.125f, 63.75746f, 0.0f)).FacingDirection = Direction.South;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) arenaIntroCutscene).Continue));
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) arenaIntroCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
