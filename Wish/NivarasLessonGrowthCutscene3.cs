// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonGrowthCutscene3
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NivarasLessonGrowthCutscene3 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private GameObject crop;
  [SerializeField]
  protected List<Sprite> plantStages;
  [SerializeField]
  protected MeshGenerator plantMeshGen;
  [SerializeField]
  protected GameObject plantedObjects;
  private NPCAI vaan;
  private NPCAI iris;
  private NPCAI wesley;
  private bool fullyGrown;

  public void OnEnable()
  {
    if ((bool) (Object) Player.Instance)
      this.SetupCrop();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.SetupCrop);
  }

  private void OnDisable()
  {
    if ((bool) (Object) this.vaan)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.vaan);
    if ((bool) (Object) this.iris)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.iris);
    if (!(bool) (Object) this.wesley)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
  }

  private void SetupCrop()
  {
    if (Player.Instance.QuestList.HasQuest("NivarasLessonGrowth3Quest") || Player.Instance.QuestList.HasQuest("NivarasLessonGrowth4Quest"))
      this.crop.SetActive(true);
    else
      this.crop.SetActive(false);
  }

  public void ResetCrop()
  {
    this.fullyGrown = false;
    this.crop.SetActive(true);
    this.plantMeshGen.sprite = this.plantStages[1];
    this.plantMeshGen.SetDefault();
    this.SetInfusionParticles();
  }

  private void SetInfusionParticles()
  {
    Transform transform = this.transform.Find("ManaInfusionParticles");
    if ((bool) (Object) transform)
      DestroyUtilities.DestroyDebug((Object) transform.gameObject);
    if (this.fullyGrown)
    {
      ParticleSystem particleSystem = Object.Instantiate<ParticleSystem>(SingletonBehaviour<Prefabs>.Instance.infusedParticles, this.transform);
      particleSystem.transform.localPosition = new Vector3(0.5f, -0.33f, -0.75f);
      particleSystem.name = "ManaInfusionParticles";
    }
    this.StartCoroutine(this.DelaySetInfusionGraphics());
  }

  private IEnumerator DelaySetInfusionGraphics()
  {
    yield return (object) null;
    Renderer component = this.plantMeshGen.GetComponent<Renderer>();
    if (this.fullyGrown)
      component.material.SetFloat("_Saturation", 1.25f);
    else
      component.material.SetFloat("_Saturation", 0.5f);
  }

  public void GrowHalf()
  {
    this.fullyGrown = false;
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      this.plantMeshGen.sprite = this.plantStages[2];
      this.plantMeshGen.SetDefault();
      this.plantedObjects.transform.DOScale(new Vector3(1f, 1.15f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      this.SetInfusionParticles();
    }));
    DOVirtual.DelayedCall(2f, (TweenCallback) (() =>
    {
      this.plantMeshGen.sprite = this.plantStages[3];
      this.plantMeshGen.SetDefault();
      this.plantedObjects.transform.DOScale(new Vector3(1f, 1.15f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      this.SetInfusionParticles();
    }));
  }

  public void GrowAllTheWay()
  {
    this.fullyGrown = true;
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      this.plantMeshGen.sprite = this.plantStages[4];
      this.plantMeshGen.SetDefault();
      this.plantedObjects.transform.DOScale(new Vector3(1f, 1.15f, 1f), 0.4f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      this.SetInfusionParticles();
    }));
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PeaceWithWithergate8Cutscene"))
      Player.Instance.QuestList.StartQuest("FriendsToNelvari0Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWesley", true);
    this.wesley.AddRelationship(10f);
    if ((bool) (Object) this.vaan)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.vaan);
    if ((bool) (Object) this.iris)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.iris);
    if (!(bool) (Object) this.wesley)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonGrowthCutscene3 lessonGrowthCutscene3 = this;
    lessonGrowthCutscene3.ResetCrop();
    Player.Instance.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(98.33334f, 270.9398f, 0.0f)
      }
    }, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    lessonGrowthCutscene3.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    lessonGrowthCutscene3.cinCamera.cameraSpots[0].zoom = 11.25f;
    lessonGrowthCutscene3.cinCamera.gameObject.SetActive(true);
    lessonGrowthCutscene3.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(3f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) lessonGrowthCutscene3).Continue));
    yield return (object) lessonGrowthCutscene3.WaitForContinue();
    lessonGrowthCutscene3.iris = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Iris", new Vector3(100.375f, 272.8843f, 0.0f));
    lessonGrowthCutscene3.iris.FacingDirection = Direction.West;
    lessonGrowthCutscene3.vaan = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Vaan", new Vector3(97.25f, 272.8843f, 0.0f));
    lessonGrowthCutscene3.vaan.FacingDirection = Direction.East;
    lessonGrowthCutscene3.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(99.45834f, 252.496f, 0.0f));
    lessonGrowthCutscene3.wesley.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.75f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O01A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonGrowth3_O01B, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.vaan);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D03, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.iris);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O04A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonGrowth3_O04B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D05, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.vaan);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.iris);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O07A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonGrowth3_O07B, (UnityAction) null)
    }, true);
    lessonGrowthCutscene3.GrowHalf();
    yield return (object) new WaitForSeconds(4f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O08, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.iris);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O09A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonGrowth3_O09B, (UnityAction) null)
    }, true);
    lessonGrowthCutscene3.wesley._moveSpeedMultiplier = 1.7f;
    NPCAI wesley1 = lessonGrowthCutscene3.wesley;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = new Vector2(99.45834f, 252.496f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(99.45834f, 268.8184f)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) lessonGrowthCutscene3).Continue);
    wesley1.SetFullPath(path1, onComplete1, 0.0f, true);
    yield return (object) lessonGrowthCutscene3.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    lessonGrowthCutscene3.iris.FacingDirection = Direction.South;
    lessonGrowthCutscene3.vaan.FacingDirection = Direction.South;
    lessonGrowthCutscene3.wesley._moveSpeedMultiplier = 1f;
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.wesley);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O10A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonGrowth3_O10B, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D11, true);
    NPCAI wesley2 = lessonGrowthCutscene3.wesley;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = new Vector2(99.45834f, 268.8184f)
    });
    path2.Add(new PathDescription()
    {
      location = new Vector2(99.45834f, 270.9398f)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) lessonGrowthCutscene3).Continue);
    wesley2.SetFullPath(path2, onComplete2, 0.0f, true);
    yield return (object) lessonGrowthCutscene3.WaitForContinue();
    Player.Instance.facingDirection = Direction.North;
    lessonGrowthCutscene3.iris.FacingDirection = Direction.West;
    lessonGrowthCutscene3.vaan.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D12, true);
    lessonGrowthCutscene3.GrowAllTheWay();
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.vaan);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.wesley);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse("...", false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.wesley);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WelcomeWesley, (UnityAction) null),
      ("Don't mention it.", (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.iris);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D18, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.vaan);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D19, false);
    lessonGrowthCutscene3.iris._moveSpeedMultiplier = 1.3f;
    lessonGrowthCutscene3.vaan._moveSpeedMultiplier = 1.3f;
    lessonGrowthCutscene3.iris.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(100.375f, 272.8843f)
      },
      new PathDescription()
      {
        location = new Vector2(100.375f, 252.2603f)
      }
    });
    lessonGrowthCutscene3.vaan.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(97.25f, 272.8843f)
      },
      new PathDescription()
      {
        location = new Vector2(97.25f, 268.9363f)
      },
      new PathDescription()
      {
        location = new Vector2(98.66667f, 268.9363f)
      },
      new PathDescription()
      {
        location = new Vector2(98.66667f, 252.2603f)
      }
    });
    yield return (object) new WaitForSeconds(3.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O20, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.wesley);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(lessonGrowthCutscene3.wesley);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D24, true);
    lessonGrowthCutscene3.wesley.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(99.45834f, 270.9398f)
      },
      new PathDescription()
      {
        location = new Vector2(99.45834f, 252.2603f)
      }
    });
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O25A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonGrowth3_O25B, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene3.DialogueSingleNoResponse(ScriptLocalization.NivarasLessonGrowth3_D26, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, new UnityAction(((Cutscene) lessonGrowthCutscene3).Continue));
    yield return (object) lessonGrowthCutscene3.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) lessonGrowthCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonGrowth3_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth3_O27A, (UnityAction) null),
      (ScriptLocalization.ThankYouForBlessing, (UnityAction) null)
    }, true);
    lessonGrowthCutscene3.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(lessonGrowthCutscene3.cinCamera.transform.position, 1f);
    lessonGrowthCutscene3.iris._moveSpeedMultiplier = 1f;
    lessonGrowthCutscene3.vaan._moveSpeedMultiplier = 1f;
    Player.Instance.QuestList.CompleteQuest("NivarasLessonGrowth4Quest", new UnityAction(((Cutscene) lessonGrowthCutscene3).Continue));
    yield return (object) lessonGrowthCutscene3.WaitForContinue();
    lessonGrowthCutscene3.Complete();
  }
}
