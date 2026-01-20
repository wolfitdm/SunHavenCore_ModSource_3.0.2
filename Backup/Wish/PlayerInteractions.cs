// Decompiled with JetBrains decompiler
// Type: Wish.PlayerInteractions
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Wish;

public class PlayerInteractions : MonoBehaviour
{
  private List<Interaction> toBeRemovedFromInteractables = new List<Interaction>();
  public Dictionary<IInteractable, int> interactionCount = new Dictionary<IInteractable, int>();
  private WorldInteraction worldInteraction;
  private MeshGenerator outline;
  private Interaction currentTarget;
  private Tween fadeTween;
  private CanvasGroup canvasGroup;
  private bool mainTargetIsMouseInteractable;
  private int interactionIndex;
  [SerializeField]
  private Material shader;

  public List<Interaction> Interactables { get; private set; } = new List<Interaction>();

  public IInteractable FirstInteractable => this.GetMainTarget();

  private void Start()
  {
    this.worldInteraction = UnityEngine.Object.Instantiate<WorldInteraction>(SingletonBehaviour<Prefabs>.Instance.interaction, new Vector3(-1000f, 0.0f, 0.0f), Quaternion.identity);
    this.canvasGroup = this.worldInteraction.transform.GetChild(0).GetComponent<CanvasGroup>();
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.worldInteraction.gameObject);
    this.worldInteraction.gameObject.SetActive(false);
    GameObject target = new GameObject("Outline");
    target.transform.parent = (Transform) null;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
    this.outline = target.AddComponent<MeshGenerator>();
    this.outline.shader = this.shader;
  }

  private void OnEnable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.ClearInteractables);
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.ClearInteractables);
    if ((bool) (UnityEngine.Object) this.outline)
      this.outline.gameObject.SetActive(false);
    if (!(bool) (UnityEngine.Object) this.worldInteraction)
      return;
    this.worldInteraction.gameObject.SetActive(false);
  }

  private void ClearInteractables(Scene scene) => this.Interactables.Clear();

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    this.toBeRemovedFromInteractables.Clear();
    foreach (Interaction interactable in this.Interactables)
    {
      if (interactable.interactable == null || interactable.interactable.Equals((object) null))
      {
        this.toBeRemovedFromInteractables.Add(interactable);
      }
      else
      {
        InteractionInfo interactionPoint = interactable.interactable.InteractionPoint;
        if (!(bool) (UnityEngine.Object) interactionPoint.transform || !(bool) (UnityEngine.Object) interactionPoint.transform.gameObject || !interactionPoint.canInteract || interactionPoint.interactionType == InteractionType.MouseOnly)
          this.toBeRemovedFromInteractables.Add(interactable);
        else if (interactable != this.currentTarget)
          interactable.interactable.UnTarget();
      }
    }
    foreach (Interaction fromInteractable in this.toBeRemovedFromInteractables)
      this.RemoveInteractable(fromInteractable.interactable);
    this.Interactables = this.Interactables.OrderBy<Interaction, float>((Func<Interaction, float>) (x => Vector2.Distance((Vector2) (Player.Instance.transform.position + Wish.Utilities.OffsetFromDirection(Player.Instance.facingDirection) * 0.33f), (Vector2) (x.interactable.InteractionPoint.transform.position + new Vector3(0.5f, 0.5f))))).ToList<Interaction>();
  }

  private void LateUpdate()
  {
    bool activeInHierarchy = this.worldInteraction.gameObject.activeInHierarchy;
    this.worldInteraction.gameObject.SetActive(false);
    if (this.Interactables.Count <= 0)
    {
      this.outline.gameObject.SetActive(false);
    }
    else
    {
      if (!activeInHierarchy)
      {
        this.canvasGroup.transform.DOKill(true);
        this.canvasGroup.transform.DOLocalMoveZ(0.35f, 0.3f).From<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
        this.canvasGroup.alpha = 0.1f;
        this.canvasGroup.DOFade(1f, 0.35f);
      }
      this.worldInteraction.gameObject.SetActive(true);
      this.interactionIndex = 0;
      this.interactionIndex = Mathf.Clamp(this.interactionIndex, 0, this.Interactables.Count - 1);
      this.worldInteraction.SetInteractionImage(this.interactionIndex);
      this.currentTarget = this.Interactables[0];
      InteractionInfo interactionPoint = this.currentTarget.interactable.InteractionPoint;
      this.currentTarget.interactable.Target();
      if (interactionPoint.interactionText[this.currentTarget.interactionType].IsNullOrWhitespace())
      {
        this.worldInteraction.transform.position = interactionPoint.interactionPoint + new Vector3(1000f, -0.05f, -0.05f);
        this.worldInteraction.SetInteractionText((List<string>) null);
        this.outline.gameObject.SetActive(false);
      }
      else
      {
        if (!this.mainTargetIsMouseInteractable)
        {
          this.worldInteraction.interactionObject.SetActive(true);
          this.worldInteraction.transform.position = interactionPoint.interactionPoint + new Vector3(0.125f, (float) ((double) (this.Interactables.Count - 1) * 0.27500000596046448 - 1.0499999523162842 - 10.0), (float) ((double) (this.Interactables.Count - 1) * 0.27500000596046448 - 1.0499999523162842 - 10.0));
          if (this.Interactables.Count > 1)
            ;
        }
        else
        {
          this.worldInteraction.interactionObject.SetActive(false);
          Vector2 vector2 = Wish.Utilities.MousePositionExact();
          this.worldInteraction.transform.position = new Vector3(vector2.x, vector2.y, 0.0f) + new Vector3(0.05f, -10.05f, -9.9f);
        }
        List<string> stringList = new List<string>();
        foreach (Interaction interactable in this.Interactables)
          ;
        stringList.Add(this.Interactables[0].interactable.InteractionPoint.interactionText[0]);
        this.worldInteraction.SetInteractionText(this.Interactables[0].interactable.InteractionPoint.interactionText);
        MeshGenerator componentInChildren = interactionPoint.transform.GetComponentInChildren<MeshGenerator>();
        if ((bool) (UnityEngine.Object) componentInChildren)
        {
          this.outline.gameObject.SetActive(true);
          this.outline.enabled = true;
          this.outline.transform.position = componentInChildren.transform.position + new Vector3(0.0f, -0.005f, -0.005f);
          this.outline.sprite = componentInChildren.sprite;
          this.outline.flip = componentInChildren.flip;
          this.outline.Squares = componentInChildren.Squares;
          this.outline.GenerateMesh();
        }
        else
          this.outline.gameObject.SetActive(false);
      }
    }
  }

  private void OnTriggerEnter2D(Collider2D collider)
  {
    if (!this.isActiveAndEnabled)
      return;
    IInteractable interactable = (bool) (UnityEngine.Object) collider.attachedRigidbody ? collider.attachedRigidbody.GetComponent<IInteractable>() : collider.GetComponent<IInteractable>();
    if (interactable == null || interactable.InteractionPoint.interactionType == InteractionType.MouseOnly)
      return;
    if (interactable.InteractionPoint.canInteract)
      this.AddInteractable(interactable);
    else
      this.RemoveInteractable(interactable);
  }

  private void OnTriggerStay2D(Collider2D collider)
  {
  }

  private void OnTriggerExit2D(Collider2D collider)
  {
    IInteractable interactable = (bool) (UnityEngine.Object) collider.attachedRigidbody ? collider.attachedRigidbody.GetComponent<IInteractable>() : collider.GetComponent<IInteractable>();
    if (interactable == null || interactable.InteractionPoint.interactionType == InteractionType.MouseOnly || !this.RemoveInteractable(interactable))
      return;
    interactable.UnTarget();
    interactable.EndInteract(0);
  }

  public void AddInteractable(IInteractable interactable)
  {
    for (int index = 0; index < interactable.InteractionPoint.interactionText.Count; ++index)
      this.AddInteractable(new Interaction()
      {
        interactable = interactable,
        interactionType = index
      });
    if (this.interactionCount.ContainsKey(interactable))
      ++this.interactionCount[interactable];
    else
      this.interactionCount[interactable] = 1;
  }

  public void AddInteractable(Interaction interactable)
  {
    if (this.Interactables.Any<Interaction>((Func<Interaction, bool>) (x => x.interactable == interactable.interactable && x.interactionType == interactable.interactionType)))
      return;
    this.Interactables.Add(interactable);
  }

  public bool RemoveInteractable(IInteractable interactable)
  {
    if (this.interactionCount.ContainsKey(interactable))
    {
      --this.interactionCount[interactable];
      if (this.interactionCount[interactable] <= 0)
      {
        this.interactionCount.Remove(interactable);
        return this.Interactables.RemoveAll((Predicate<Interaction>) (x => x.interactable == interactable)) > 0;
      }
    }
    return false;
  }

  public void ClearInteractables() => this.Interactables.Clear();

  private IInteractable GetMainTarget()
  {
    return this.Interactables.Count <= 0 ? (IInteractable) null : this.Interactables[0].interactable;
  }

  public int GetInteractionType()
  {
    List<Interaction> interactables = this.Interactables;
    // ISSUE: explicit non-virtual call
    return (interactables != null ? (__nonvirtual (interactables.Count) > 0 ? 1 : 0) : 0) == 0 ? 0 : this.currentTarget.interactionType;
  }
}
