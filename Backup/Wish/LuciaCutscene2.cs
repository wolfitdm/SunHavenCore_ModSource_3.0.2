// Decompiled with JetBrains decompiler
// Type: Wish.LuciaCutscene2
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

public class LuciaCutscene2 : Cutscene
{
  public int house;

  public override void Complete()
  {
    base.Complete();
    SingletonBehaviour<GameManager>.Instance.EnableUI();
    Cutscene.WithinMultipartCutscene = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    LuciaCutscene2 luciaCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) luciaCutscene2).Continue));
    yield return (object) luciaCutscene2.WaitForContinue();
    Player.Instance.SetPosition((Vector3) (SingletonBehaviour<GameSave>.Instance.CurrentWorld.HousePortalSpots[luciaCutscene2.house].ToVector2() + new Vector2(0.0f, -3f)));
    List<PathDescription> playerPath = new List<PathDescription>();
    string sceneToLoad = "Tier1House" + luciaCutscene2.house.ToString();
    playerPath.Add(new PathDescription()
    {
      location = (Vector2) Player.Instance.transform.position,
      teleport = false
    });
    playerPath.Add(new PathDescription()
    {
      location = SingletonBehaviour<GameSave>.Instance.CurrentWorld.HousePortalSpots[luciaCutscene2.house].ToVector2() + new Vector2(0.0f, -1f),
      teleport = false
    });
    ScenePortalSpot.playerHouseNumber = luciaCutscene2.house;
    DOVirtual.DelayedCall(0.3f, (TweenCallback) (() => Player.Instance.SetFullPath(playerPath, 2.5f, (UnityAction) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(48f, 64.75f), sceneToLoad, onLoad: new UnityAction(((Cutscene) this).Continue))))));
    yield return (object) luciaCutscene2.WaitForContinue();
    luciaCutscene2.Complete();
  }
}
