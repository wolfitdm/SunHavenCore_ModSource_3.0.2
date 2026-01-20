// Decompiled with JetBrains decompiler
// Type: Wish.BossFishGameController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossFishGameController : MonoBehaviour, IInitializeOnSceneLoad
{
  public static BossFishGameController Instance;
  [SerializeField]
  private NPCAI peter;
  public HungryMonster fishBundle;

  public int Order => 100;

  public virtual void Initialize()
  {
    BossFishGameController.Instance = this;
    if (!Cutscene.Active)
    {
      this.peter.transform.GetChild(1).transform.parent = (Transform) null;
      this.peter.transform.position = (Vector3) new Vector2(113.1667f, 131f);
      this.peter.FacingDirection = Direction.North;
    }
    this.StartCoroutine(this.GrabBundle());
  }

  public IEnumerator GrabBundle()
  {
    yield return (object) new WaitUntil((Func<bool>) (() => !SingletonBehaviour<ScenePortalManager>.Instance.StillLoading));
    foreach (HungryMonster componentsInChild in GameManager.DecorationContainer.GetComponentsInChildren<HungryMonster>(true))
    {
      if (!componentsInChild.transform.parent.name.Equals("Pre-Placed") && componentsInChild.progressTokenWhenFull.progressID.Equals("PeterBombFishBundle"))
        this.fishBundle = componentsInChild;
    }
  }

  public void OpenFishBundle()
  {
    this.GrabBundle();
    UIHandler.Instance.HideAllUI();
    Player.Instance.Interactions.AddInteractable((IInteractable) this.fishBundle);
    this.fishBundle.Interact(0);
  }

  public void ResetBundle()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("PeterBombFishBundle", false);
    this.fishBundle.ClearMonster();
  }
}
