// Decompiled with JetBrains decompiler
// Type: Wish.PlayerWinterBreath
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class PlayerWinterBreath : MonoBehaviour
{
  private Player player;
  private Direction direction;

  private void Awake() => this.player = this.GetComponent<Player>();

  private void LateUpdate()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    if (Player.Instance.PlayerGraphicsHidden)
      this.player.WinterBreath.SetActive(false);
    else
      this.HandleWinterBreath();
  }

  private void HandleWinterBreath()
  {
    if ((!((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null) ? 0 : (SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.BrinestoneDeeps ? 1 : 0)) != 0)
      return;
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    if ((bool) (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings)
    {
      string sceneName = SceneSettingsManager.Instance.GetCurrentSceneSettings.sceneName;
      if (sceneName.Contains("GreenHouse"))
      {
        if (sceneName.Contains("Spring"))
          season = Season.Spring;
        if (sceneName.Contains("Summer"))
          season = Season.Summer;
        if (sceneName.Contains("Fall"))
          season = Season.Fall;
        if (sceneName.Contains("Winter"))
          season = Season.Winter;
      }
    }
    if (season == Season.Winter)
    {
      SceneSettings sceneSettings;
      if (!SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings))
        return;
      if (!sceneSettings.interior)
      {
        if (!this.player.WinterBreath.activeInHierarchy)
          this.player.WinterBreath.SetActive(true);
        if (this.player.facingDirection == this.direction)
          return;
        switch (this.player.facingDirection)
        {
          case Direction.North:
            this.player.WinterBreath.transform.localPosition = new Vector3(-0.6f, 0.8f, 0.0f);
            break;
          case Direction.South:
            this.player.WinterBreath.transform.localPosition = new Vector3(-0.6f, -0.2f, -1f);
            break;
          case Direction.East:
            this.player.WinterBreath.transform.localPosition = new Vector3(0.0f, -0.2f, -1f);
            break;
          case Direction.West:
            this.player.WinterBreath.transform.localPosition = new Vector3(-1.2f, -0.2f, -1f);
            break;
        }
        this.direction = this.player.facingDirection;
      }
      else
      {
        if (!this.player.WinterBreath.activeInHierarchy)
          return;
        this.player.WinterBreath.SetActive(false);
      }
    }
    else
    {
      if (!this.player.WinterBreath.activeInHierarchy)
        return;
      this.player.WinterBreath.SetActive(false);
    }
  }
}
