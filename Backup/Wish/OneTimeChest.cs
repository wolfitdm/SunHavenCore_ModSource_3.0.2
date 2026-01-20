// Decompiled with JetBrains decompiler
// Type: Wish.OneTimeChest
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
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class OneTimeChest : Decoration, IInteractable
{
  [SerializeField]
  protected Animator animator;
  [SerializeField]
  protected Progress progress;
  [SerializeField]
  protected List<ItemInfo> drops;
  [SerializeField]
  protected float explorationEXP;
  [SerializeField]
  protected ItemData requiredKey;
  [SerializeField]
  protected Image keyImage;
  [SerializeField]
  protected bool dropOnPlayer;
  protected bool opening;
  [SerializeField]
  private GameObject chatBubble;
  private Tween enableTween;
  private Tween disableTween;
  private Tween enlargeTween;
  [SerializeField]
  private bool hasWinterGraphics;
  [SerializeField]
  private GameObject graphics_Winter;
  [SerializeField]
  private Animator animator_Winter;

  protected bool CanOpen
  {
    get
    {
      return !((Object) this.requiredKey != (Object) null) || Player.Instance.Inventory.HasEnough(this.requiredKey.id, 1);
    }
  }

  protected void Update()
  {
    if (!(bool) (Object) this.chatBubble || !(bool) (Object) Player.Instance)
      return;
    float magnitude = (this.transform.position - Player.Instance.transform.position).magnitude;
    if (!this.chatBubble.activeSelf && (double) magnitude < 6.0 && this.enableTween == null)
    {
      this.chatBubble.gameObject.SetActive(false);
      this.enableTween = DOVirtual.DelayedCall(0.25f, new TweenCallback(this.EnableChatBubble));
      Tween disableTween = this.disableTween;
      if (disableTween != null)
        disableTween.Kill();
      this.disableTween = (Tween) null;
    }
    if (!this.chatBubble.activeSelf || (double) magnitude <= 6.0)
      return;
    Tween enableTween = this.enableTween;
    if (enableTween != null)
      enableTween.Kill();
    this.enableTween = (Tween) null;
    if (this.enlargeTween != null && this.enlargeTween.IsActive())
      this.enlargeTween.onComplete += (TweenCallback) (() => this.DisableChatBubble());
    else
      this.DisableChatBubble();
  }

  protected override void Awake()
  {
    base.Awake();
    if ((bool) (Object) this.chatBubble)
      this.chatBubble.gameObject.SetActive(false);
    if ((bool) (Object) this.keyImage && (bool) (Object) this.requiredKey)
      this.keyImage.sprite = this.requiredKey.icon;
    if (!this.hasWinterGraphics || !((Object) SingletonBehaviour<DayCycle>.Instance != (Object) null))
      return;
    if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Winter)
    {
      this.graphics_Winter.SetActive(true);
      this.graphics.gameObject.SetActive(false);
      this.animator = this.animator_Winter;
    }
    else
    {
      this.graphics_Winter.SetActive(false);
      this.graphics.gameObject.SetActive(true);
      this.animator = this.GetComponentInChildren<Animator>();
    }
  }

  public void Open()
  {
    if (this.opening)
      return;
    if ((Object) this.animator != (Object) null)
      this.animator.SetBool(nameof (Open), true);
    this.StartCoroutine(this.OpenRoutine());
  }

  public void Close() => this.animator?.SetBool("Open", false);

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    this.opening = false;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      this.gameObject.SetActive(false);
    else
      this.gameObject.SetActive(true);
  }

  protected IEnumerator OpenRoutine()
  {
    OneTimeChest oneTimeChest = this;
    oneTimeChest.opening = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(oneTimeChest.progress.progressID, true);
    if ((double) oneTimeChest.explorationEXP > 0.0)
      Player.Instance.AddEXP(ProfessionType.Exploration, oneTimeChest.explorationEXP);
    for (int i = 0; i < oneTimeChest.drops.Count; ++i)
    {
      ItemInfo drop = oneTimeChest.drops[i];
      ItemData itemData = drop.item;
      int amount = drop.amount;
      if (oneTimeChest.dropOnPlayer)
        Pickup.Spawn((Vector3) Player.Instance.GraphicsPosition, itemData.id, amount, pickupTime: (float) (0.30000001192092896 + (double) (oneTimeChest.drops.Count - i) * 0.15000000596046448), spawnForce: 350f);
      else
        Pickup.Spawn((float) ((double) oneTimeChest.transform.position.x + (double) oneTimeChest.Size.x / 2.0 / 6.0 - 0.5), oneTimeChest.transform.position.y, oneTimeChest.transform.position.z, itemData.id, amount, pickupTime: (float) (0.30000001192092896 + (double) (oneTimeChest.drops.Count - i) * 0.15000000596046448), spawnForce: 350f);
      yield return (object) new WaitForSeconds(0.15f);
    }
    if (GameSave.Exploration.GetNode("Exploration2c"))
    {
      if (oneTimeChest.dropOnPlayer)
        Pickup.Spawn((Vector3) Player.Instance.GraphicsPosition, 60000, 40 + GameSave.Exploration.GetNodeAmount("Exploration2c") * 40, spawnForce: 350f);
      else
        Pickup.Spawn((float) ((double) oneTimeChest.transform.position.x + (double) oneTimeChest.Size.x / 2.0 / 6.0 - 0.5), oneTimeChest.transform.position.y, oneTimeChest.transform.position.z, 60000, 40 + GameSave.Exploration.GetNodeAmount("Exploration2c") * 40, spawnForce: 350f);
    }
    if (GameSave.Mining.GetNode("Mining10d"))
      GameSave.CurrentCharacter.AddStatBonus(StatType.Health, 1f);
    oneTimeChest.opening = false;
    if ((Object) oneTimeChest.animator == (Object) null)
    {
      oneTimeChest.gameObject.SetActive(false);
    }
    else
    {
      // ISSUE: reference to a compiler-generated method
      DOVirtual.DelayedCall(1.2f, new TweenCallback(oneTimeChest.\u003COpenRoutine\u003Eb__22_0), false);
    }
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this.CanOpen)
    {
      this.Open();
      if (!((Object) this.requiredKey != (Object) null))
        return;
      Player.Instance.Inventory.RemoveItem(this.requiredKey.id, 1);
    }
    else
    {
      string dialogue = ScriptLocalization.RequiresKeyToOpen.Replace("1111", this.requiredKey.FormattedName);
      Player.Instance.PausePlayerWithDialogue("one_time_chest", dialogue);
    }
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  public new InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.CanOpen ? ScriptLocalization.Open : ScriptLocalization.Locked
        },
        canInteract = !this.opening
      };
    }
  }

  private void EnableChatBubble()
  {
    this.chatBubble.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
    this.enlargeTween = (Tween) this.chatBubble.transform.DOScale(Vector3.one, 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
    this.chatBubble.gameObject.SetActive(true);
  }

  private void DisableChatBubble()
  {
    if (this.disableTween != null)
      return;
    this.disableTween = (Tween) this.chatBubble.transform.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.25f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.chatBubble.gameObject.SetActive(false)));
  }
}
