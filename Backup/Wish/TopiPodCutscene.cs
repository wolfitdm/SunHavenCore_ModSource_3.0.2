// Decompiled with JetBrains decompiler
// Type: Wish.TopiPodCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TopiPodCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _paths;
  [SerializeField]
  private GameObject _podAndDog;
  [SerializeField]
  private UnityEngine.AnimationClip _podAndDogAnimation;
  [SerializeField]
  private AI _dog;
  [SerializeField]
  private NPCAI _pod;
  [SerializeField]
  private NPCAI _topee;
  private Vector3 _dogStartPos;
  private Vector3 _podStartPos;
  private Vector3 _topeeStartPos;

  private void Start()
  {
    this._podStartPos = this._pod.transform.position;
    this._dogStartPos = this._dog.transform.position;
    this._topeeStartPos = this._topee.transform.position;
    this._podAndDog.SetActive(false);
    this._dog.gameObject.SetActive(false);
    this._pod.gameObject.SetActive(false);
    this._topee.gameObject.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    this.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(this.cinCamera.transform.position, 0.0f);
    this._podAndDog.SetActive(false);
    this._dog.gameObject.SetActive(false);
    this._pod.gameObject.SetActive(false);
    this._topee.gameObject.SetActive(false);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._pod);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._topee);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    TopiPodCutscene topiPodCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) topiPodCutscene).Continue));
    yield return (object) topiPodCutscene.WaitForContinue();
    topiPodCutscene.cinCamera.gameObject.SetActive(true);
    topiPodCutscene.cinCamera.CameraRoutine(new UnityAction(((Cutscene) topiPodCutscene).Continue));
    topiPodCutscene._pod = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Pod", topiPodCutscene._pod.transform.position);
    topiPodCutscene._topee = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Topi", topiPodCutscene._topee.transform.position);
    topiPodCutscene._pod._pathMoveSpeed = topiPodCutscene._dog._pathMoveSpeed;
    topiPodCutscene._topee._pathMoveSpeed = topiPodCutscene._dog._pathMoveSpeed;
    topiPodCutscene._pod.transform.position = topiPodCutscene._podStartPos;
    topiPodCutscene._dog.transform.position = topiPodCutscene._dogStartPos;
    topiPodCutscene._topee.transform.position = topiPodCutscene._topeeStartPos;
    topiPodCutscene._podAndDog.SetActive(false);
    topiPodCutscene._dog.gameObject.SetActive(true);
    topiPodCutscene._pod.gameObject.SetActive(true);
    topiPodCutscene._topee.gameObject.SetActive(true);
    // ISSUE: reference to a compiler-generated method
    topiPodCutscene._pod.SetFullPath(topiPodCutscene._paths, new UnityAction(topiPodCutscene.\u003CSceneRoutine\u003Eb__12_0), 0.0f, true);
    topiPodCutscene._dog.SetFullPath(topiPodCutscene._paths);
    List<PathDescription> list = topiPodCutscene._paths.Clone<PathDescription>().ToList<PathDescription>();
    PathDescription pathDescription = (PathDescription) list[1].Clone();
    pathDescription.location += new Vector2(0.0f, -1f);
    list.Add(pathDescription);
    list[4].location += new Vector2(1f, 0.0f);
    list.RemoveAt(0);
    // ISSUE: reference to a compiler-generated method
    topiPodCutscene._topee.SetFullPath(list, new UnityAction(topiPodCutscene.\u003CSceneRoutine\u003Eb__12_1), 0.0f, true);
    yield return (object) topiPodCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) topiPodCutscene).Continue));
    yield return (object) topiPodCutscene.WaitForContinue();
    topiPodCutscene.Complete();
  }
}
