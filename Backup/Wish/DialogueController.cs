// Decompiled with JetBrains decompiler
// Type: Wish.DialogueController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-1000)]
public class DialogueController : SerializedMonoBehaviour, IPlayerOwnerInitialized
{
  public static DialogueController Instance;
  [Header("Dialogue Settings")]
  [SerializeField]
  private float _dialogueScrollSpeed = 1f;
  [Header("UI References")]
  [SerializeField]
  private GameObject _dialoguePanel;
  [SerializeField]
  private Image _dialogueBox;
  [SerializeField]
  private Image _bust;
  [SerializeField]
  private Image _bustEmoteImage;
  [SerializeField]
  private TextMeshProUGUI _bustTMP;
  [SerializeField]
  private TextMeshProUGUI _nameTMP;
  [SerializeField]
  private GameObject _namePlate;
  [SerializeField]
  private Image _wallpaperPreview;
  [SerializeField]
  private UnityEngine.UI.Button _datingButton;
  [SerializeField]
  private NavigationElement _dialogueNavigationElement;
  [Space]
  [SerializeField]
  private GameObject _optionPrefab;
  [SerializeField]
  private Color _optionNormalColor;
  [SerializeField]
  private Color _optionHighlightColor;
  [Header("Audio")]
  [SerializeField]
  private AudioClip dialogueOptionSound;
  [SerializeField]
  private AudioClip textScrollSound;
  [Space]
  [SerializeField]
  private Sprite _defaultDialogueBox;
  private Dictionary<string, List<Sprite>> _npcEmotes;
  private Dictionary<string, List<Sprite>> _npcSummerEmotes;
  private Dictionary<string, List<Sprite>> _npcFallEmotes;
  private Dictionary<string, List<Sprite>> _npcWinterEmotes;
  private Dictionary<string, List<Sprite>> _npcWeddingEmotes;
  private Dictionary<string, List<Sprite>> _npcSwimsuitEmotes;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcEmotes2;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcSummerEmotes2;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcFallEmotes2;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcWinterEmotes2;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcWeddingEmotes2;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcSwimsuitEmotes2;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcHalloweenEmotes2;
  [SerializeField]
  private Dictionary<string, AssetReferenceSprite[]> _npcWitherballEmotes2;
  private int count;
  private List<(TextMeshProUGUI, UnityAction, Image, string, bool)> _options = new List<(TextMeshProUGUI, UnityAction, Image, string, bool)>();
  private int _optionIndex;
  private bool _usingBust;
  private Coroutine _dialogueRoutine;
  private Coroutine _textScrollRoutine;
  private GameObject scrollAudio;
  private Tween emoteTween;
  private string npcName = "";
  private string prevNPCName = "";
  private AsyncOperationHandle loadBustHandle;
  private AsyncOperationHandle loadEmoteHandle;
  private Tween cancelTween;
  private int _dialogueIndex;
  private bool _next;
  private bool _previous;
  private bool _finishScroll;

  public bool Scrolling { get; private set; }

  public bool DialogueOnGoing { get; private set; }

  public bool CompleteLine { get; private set; }

  private void Awake()
  {
    this._dialoguePanel.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
    this._bustEmoteImage.gameObject.SetActive(false);
    this.HideWallpaperPreview();
  }

  protected void OnDisable() => PlayerInput.RemoveDisableButton("dialogue", Button.Swing);

  public void ResetMouseToOption()
  {
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    if (this._options.Count <= 0)
      return;
    EventSystem.current.SetSelectedGameObject(this._options[0].Item1.gameObject);
  }

  private void Update()
  {
    if (this.DialogueOnGoing && (PlayerInput.GetButtonDown(Button.Interact, true) || PlayerInput.GetButtonDown("Continue") || Input.GetKeyDown(KeyCode.Space)))
      this.Continue();
    PlayerInput.AllowArrowKeys = !this.DialogueOnGoing;
    if (!this.DialogueOnGoing)
      return;
    int count = this._options.Count;
  }

  private void LateUpdate()
  {
    if (this._options == null)
      return;
    for (int index = 0; index < this._options.Count; ++index)
    {
      this._options[index].Item1.color = index == this._optionIndex ? new Color(this._optionHighlightColor.r, this._optionHighlightColor.g, this._optionHighlightColor.b, this._options[index].Item1.color.a) : new Color(this._optionNormalColor.r, this._optionNormalColor.g, this._optionNormalColor.b, this._options[index].Item1.color.a);
      string str = this._options[index].Item5 ? this._options[index].Item4 : $"<color=\"red\">{this._options[index].Item4}</color>";
      this._options[index].Item1.text = index == this._optionIndex ? " > " + str : "  " + str;
      if ((UnityEngine.Object) this._options[index].Item3 != (UnityEngine.Object) null)
        this._options[index].Item3.enabled = index == this._optionIndex;
    }
  }

  private void OnDestroy()
  {
    if (!((UnityEngine.Object) DialogueController.Instance == (UnityEngine.Object) this))
      return;
    DialogueController.Instance = (DialogueController) null;
  }

  public void Emote(EmoteType emoteName, bool reset = true)
  {
    switch (emoteName)
    {
      case EmoteType.None:
        this.Emote("None", reset);
        break;
      case EmoteType.Romantic:
        this.Emote("Romantic", reset);
        break;
      case EmoteType.Happy:
        this.Emote("Happy", reset);
        break;
      case EmoteType.Mad:
        this.Emote("Mad", reset);
        break;
      case EmoteType.Embarrassed:
        this.Emote("Embarrassed", reset);
        break;
      case EmoteType.Sad:
        this.Emote("Sad", reset);
        break;
    }
  }

  public void SetInitialBust(bool isMarriageBust = false, bool isSwimsuitBust = false)
  {
    if (this.npcName.IsNullOrWhitespace())
      return;
    List<Sprite> spriteList = (List<Sprite>) null;
    if (isMarriageBust)
    {
      if (!this._npcWeddingEmotes.TryGetValue(this.npcName, out spriteList) || spriteList == null)
        return;
      this._bust.sprite = spriteList[0];
    }
    else if (isSwimsuitBust)
    {
      if (!this._npcSwimsuitEmotes.TryGetValue(this.npcName, out spriteList) || spriteList == null)
        return;
      this._bust.sprite = spriteList[0];
    }
    else
    {
      switch (SingletonBehaviour<DayCycle>.Instance.Season)
      {
        case Season.Spring:
          if (!this._npcEmotes.TryGetValue(this.npcName, out spriteList))
            return;
          break;
        case Season.Summer:
          if (!this._npcSummerEmotes.TryGetValue(this.npcName, out spriteList))
            return;
          break;
        case Season.Fall:
          if (!this._npcFallEmotes.TryGetValue(this.npcName, out spriteList))
            return;
          break;
        case Season.Winter:
          if (!this._npcWinterEmotes.TryGetValue(this.npcName, out spriteList))
            return;
          break;
      }
      if (spriteList == null)
        return;
      this._bust.sprite = spriteList[0];
    }
  }

  public AssetReferenceSprite GetInitialBust(
    bool isMarriageBust = false,
    bool isSwimsuitBust = false,
    bool isHalloweenBust = false,
    bool isWitherballBust = false)
  {
    if (this.npcName.IsNullOrWhitespace())
      return (AssetReferenceSprite) null;
    AssetReferenceSprite[] assetReferenceSpriteArray = (AssetReferenceSprite[]) null;
    if (isMarriageBust)
    {
      if (!this._npcWeddingEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
        return (AssetReferenceSprite) null;
      return assetReferenceSpriteArray == null || assetReferenceSpriteArray.Length == 0 ? (AssetReferenceSprite) null : assetReferenceSpriteArray[0];
    }
    if (isSwimsuitBust)
    {
      if (!this._npcSwimsuitEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
        return (AssetReferenceSprite) null;
      return assetReferenceSpriteArray == null || assetReferenceSpriteArray.Length == 0 ? (AssetReferenceSprite) null : assetReferenceSpriteArray[0];
    }
    if (isHalloweenBust)
    {
      if (!this._npcHalloweenEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
        return (AssetReferenceSprite) null;
      return assetReferenceSpriteArray == null || assetReferenceSpriteArray.Length == 0 ? (AssetReferenceSprite) null : assetReferenceSpriteArray[0];
    }
    if (isWitherballBust)
    {
      if (!this._npcWitherballEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
        return (AssetReferenceSprite) null;
      return assetReferenceSpriteArray == null || assetReferenceSpriteArray.Length == 0 ? (AssetReferenceSprite) null : assetReferenceSpriteArray[0];
    }
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        if (!this._npcEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
          return (AssetReferenceSprite) null;
        break;
      case Season.Summer:
        if (!this._npcSummerEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
          return (AssetReferenceSprite) null;
        break;
      case Season.Fall:
        if (!this._npcFallEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
          return (AssetReferenceSprite) null;
        break;
      case Season.Winter:
        if (!this._npcWinterEmotes2.TryGetValue(this.npcName, out assetReferenceSpriteArray))
          return (AssetReferenceSprite) null;
        break;
    }
    return assetReferenceSpriteArray == null || assetReferenceSpriteArray.Length == 0 ? (AssetReferenceSprite) null : assetReferenceSpriteArray[0];
  }

  public void Emote(string emoteName, bool reset = true)
  {
    this.StartCoroutine(this.DelayEmoteOptimized(emoteName, reset));
  }

  private IEnumerator DelayEmote(string emoteName, bool reset = true)
  {
    if (!this.npcName.IsNullOrWhitespace())
    {
      emoteName = emoteName.ToLower();
      List<Sprite> emoteSprites = (List<Sprite>) null;
      yield return (object) new WaitForSeconds(0.1f);
      switch (SingletonBehaviour<DayCycle>.Instance.Season)
      {
        case Season.Spring:
          if (!this._npcEmotes.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
        case Season.Summer:
          if (!this._npcSummerEmotes.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
        case Season.Fall:
          if (!this._npcFallEmotes.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
        case Season.Winter:
          if (!this._npcWinterEmotes.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
      }
      if (emoteSprites != null)
      {
        Sprite sprite = (Sprite) null;
        Sprite originalBust = emoteSprites[0];
        switch (emoteName)
        {
          case "romantic":
            sprite = emoteSprites[1];
            break;
          case "happy":
            sprite = emoteSprites[2];
            break;
          case "mad":
            sprite = emoteSprites[3];
            break;
          case "embarrassed":
            sprite = emoteSprites[4];
            break;
          case "sad":
            sprite = emoteSprites[5];
            break;
        }
        if ((UnityEngine.Object) sprite != (UnityEngine.Object) null)
        {
          this._bust.sprite = sprite;
          Tween emoteTween = this.emoteTween;
          if (emoteTween != null)
            emoteTween.Kill();
          if (reset)
            this.emoteTween = DOVirtual.DelayedCall(4.2f, (TweenCallback) (() => { }), false).OnComplete<Tween>((TweenCallback) (() => this._bust.sprite = originalBust));
        }
      }
    }
  }

  private IEnumerator DelayEmoteOptimized(string emoteName, bool reset = true)
  {
    if (!this.npcName.IsNullOrWhitespace())
    {
      emoteName = emoteName.ToLower();
      AssetReferenceSprite[] emoteSprites = (AssetReferenceSprite[]) null;
      yield return (object) new WaitForSeconds(0.1f);
      switch (SingletonBehaviour<DayCycle>.Instance.Season)
      {
        case Season.Spring:
          if (!this._npcEmotes2.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
        case Season.Summer:
          if (!this._npcSummerEmotes2.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
        case Season.Fall:
          if (!this._npcFallEmotes2.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
        case Season.Winter:
          if (!this._npcWinterEmotes2.TryGetValue(this.npcName, out emoteSprites))
            yield break;
          break;
      }
      if (emoteSprites != null)
      {
        int index = 0;
        switch (emoteName.ToLower())
        {
          case "romantic":
            index = 1;
            break;
          case "happy":
            index = 2;
            break;
          case "mad":
            index = 3;
            break;
          case "embarrassed":
            index = 4;
            break;
          case "sad":
            index = 5;
            break;
          case "none":
            index = 0;
            break;
        }
        AssetReferenceSprite assetReferenceSprite = emoteSprites[index];
        if (assetReferenceSprite != null)
        {
          Sprite sprite = this._bust.sprite;
          if (this.loadEmoteHandle.IsValid())
            Addressables.Release(this.loadEmoteHandle);
          this.loadEmoteHandle = assetReferenceSprite.OperationHandle.IsValid() ? assetReferenceSprite.OperationHandle : (AsyncOperationHandle) assetReferenceSprite.LoadAssetAsync<Sprite>();
          if (this.loadEmoteHandle.Result != null)
          {
            this._bust.sprite = this.loadEmoteHandle.Result as Sprite;
            Tween emoteTween = this.emoteTween;
            if (emoteTween != null)
              emoteTween.Kill();
            if (reset)
              this.emoteTween = DOVirtual.DelayedCall(4.2f, (TweenCallback) (() => { }), false).OnComplete<Tween>((TweenCallback) (() => this.StartCoroutine(this.LoadBust(false, false, false, false))));
          }
          else
            this.loadEmoteHandle.Completed += (Action<AsyncOperationHandle>) (handle =>
            {
              this._bust.sprite = handle.Result as Sprite;
              Tween emoteTween = this.emoteTween;
              if (emoteTween != null)
                emoteTween.Kill();
              if (!reset)
                return;
              this.emoteTween = DOVirtual.DelayedCall(4.2f, (TweenCallback) (() => { }), false).OnComplete<Tween>((TweenCallback) (() => this.StartCoroutine(this.LoadBust(false, false, false, false))));
            });
        }
      }
    }
  }

  public void SetDefaultBox(string name = "") => this.SetDialogueBustVisuals((Sprite) null, name);

  public void SetDialogueBustVisuals(
    Sprite bust,
    string name = "",
    bool small = false,
    bool isMarriageBust = false,
    bool isSwimsuitBust = false,
    bool hideName = false,
    bool isRefreshBust = true,
    bool isHalloweenBust = false,
    bool isWitherballBust = false)
  {
    this.SetDialogueBustVisualsOptimized(name, small, isMarriageBust, isSwimsuitBust, hideName, isRefreshBust, isHalloweenBust, isWitherballBust);
  }

  public void SetDialogueBustVisualsOptimized(
    Vector2 offset,
    string name = "",
    bool small = false,
    bool isMarriageBust = false,
    bool isSwimsuitBust = false,
    bool hideName = false,
    bool isRefreshBust = true,
    bool isHalloweenBust = false,
    bool isWitherballBust = false)
  {
    this.SetDialogueBustVisualsOptimized(name, small, isMarriageBust, isSwimsuitBust, hideName, isRefreshBust, isHalloweenBust, isWitherballBust);
    this._bust.GetComponent<RectTransform>().anchoredPosition = new Vector2(512f + offset.x, 0.0f + offset.y);
  }

  public void SetDialogueBustVisualsOptimized(
    string name = "",
    bool small = false,
    bool isMarriageBust = false,
    bool isSwimsuitBust = false,
    bool hideName = false,
    bool isRefreshBust = true,
    bool isHalloweenBust = false,
    bool isWitherballBust = false)
  {
    this.StartCoroutine(this.SetDialogueBustRoutine(name, small, isMarriageBust, isSwimsuitBust, hideName, isRefreshBust, isHalloweenBust, isWitherballBust));
  }

  private IEnumerator SetDialogueBustRoutine(
    string name,
    bool small,
    bool isMarriageBust,
    bool isSwimsuitBust,
    bool hideName,
    bool isRefreshBust,
    bool isHalloweenBust,
    bool isWitherballBust)
  {
    if (name.IsNullOrWhitespace())
      name = string.Empty;
    if (name == "Kid")
      name = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("PlayerKidName");
    string[] strArray = name.Split('+', StringSplitOptions.None);
    if (strArray.Length > 1 && !strArray[1].IsNullOrWhitespace())
    {
      this.npcName = strArray[1];
      name = strArray[0];
    }
    else
      this.npcName = name;
    if (isRefreshBust && this.npcName != this.prevNPCName || isRefreshBust && this.npcName.IsNullOrWhitespace())
      this._bust.gameObject.SetActive(false);
    this._nameTMP.text = name;
    this._bust.GetComponent<RectTransform>().anchoredPosition = new Vector2(512f, 0.0f);
    yield return (object) this.LoadBust(isMarriageBust, isSwimsuitBust, isHalloweenBust, isWitherballBust);
    if (!hideName)
      this._namePlate.SetActive(!name.IsNullOrWhitespace());
    else
      this._namePlate.SetActive(false);
    this._usingBust = true;
    this._dialoguePanel.GetComponent<RectTransform>().sizeDelta = small ? new Vector2(540f, 150f) : new Vector2(540f, 225f);
    this.prevNPCName = this.npcName;
  }

  private IEnumerator LoadBust(
    bool isMarriageBust,
    bool isSwimsuitBust,
    bool isHalloweenBust,
    bool isWitherballBust)
  {
    DialogueController dialogueController = this;
    AssetReferenceSprite bust = dialogueController.GetInitialBust(isMarriageBust, isSwimsuitBust, isHalloweenBust, isWitherballBust);
    if (bust != null)
    {
      if (dialogueController.loadBustHandle.IsValid())
        Addressables.Release(dialogueController.loadBustHandle);
      yield return (object) null;
      dialogueController.loadBustHandle = bust.OperationHandle.IsValid() ? bust.OperationHandle : (AsyncOperationHandle) bust.LoadAssetAsync<Sprite>();
      if (dialogueController.loadBustHandle.Result != null)
      {
        object result = dialogueController.loadBustHandle.Result;
        dialogueController._bust.sprite = result as Sprite;
        dialogueController._bust.SetNativeSize();
        dialogueController.StartCoroutine(dialogueController.ActivateBustsNextFrame());
      }
      else
      {
        // ISSUE: reference to a compiler-generated method
        dialogueController.loadBustHandle.Completed += new Action<AsyncOperationHandle>(dialogueController.\u003CLoadBust\u003Eb__73_0);
      }
    }
  }

  private IEnumerator ActivateBustsNextFrame()
  {
    yield return (object) null;
    yield return (object) null;
    this._bust.gameObject.SetActive(true);
  }

  public void SetDialogueBustVisuals(NPCAI npc)
  {
    this.SetDialogueBustVisuals(npc.Bust, npc._bustOffset, npc.NPCName);
  }

  public void SetDialogueBustVisuals(
    Sprite bust,
    Vector2 offset,
    string name = "",
    bool small = false,
    bool isMarriageBust = false,
    bool isSwimsuitBust = false,
    bool hideName = false,
    bool isRefreshBust = true)
  {
    this.SetDialogueBustVisuals(bust, name, small, isMarriageBust, isSwimsuitBust, hideName, isRefreshBust);
    this._bust.GetComponent<RectTransform>().anchoredPosition = new Vector2(512f + offset.x, 0.0f + offset.y);
  }

  public void RefreshDialogue(DialogueNode dialogue)
  {
    Tween cancelTween = this.cancelTween;
    if (cancelTween != null)
      cancelTween.Kill();
    if (this._dialogueRoutine != null)
      this.StopCoroutine(this._dialogueRoutine);
    if (this._textScrollRoutine != null)
      this.StopCoroutine(this._textScrollRoutine);
    this._textScrollRoutine = this.StartCoroutine(this.TextScroll(dialogue.dialogueText[this._dialogueIndex], this._dialogueIndex == dialogue.dialogueText.Count - 1 ? dialogue.responses : (Dictionary<int, Response>) null, 1f / this._dialogueScrollSpeed, true));
  }

  public void PushDialogue(
    DialogueNode dialogue,
    UnityAction onComplete = null,
    bool animateOnComplete = true,
    bool ignoreDialogueOnGoing = false)
  {
    if (!ignoreDialogueOnGoing && this.DialogueOnGoing)
      return;
    Tween cancelTween = this.cancelTween;
    if (cancelTween != null)
      cancelTween.Kill();
    Tween emoteTween = this.emoteTween;
    if (emoteTween != null)
      emoteTween.Kill(true);
    this.StopScrollAudio();
    if (this._dialogueRoutine != null)
      this.StopCoroutine(this._dialogueRoutine);
    this._dialogueRoutine = this.StartCoroutine(this.ScrollRoutine(dialogue, onComplete, animateOnComplete));
  }

  public void StopCurrentDialogue() => this.StopAllCoroutines();

  public void CancelDialogue() => this.CancelDialogue(true, (UnityAction) null, true);

  public void CancelDialogue(bool animate = true, UnityAction onComplete = null, bool showActionBar = true)
  {
    this.HideWallpaperPreview();
    this.StopScrollAudio();
    Tween emoteTween = this.emoteTween;
    if (emoteTween != null)
      emoteTween.Kill(true);
    this.ClearOptions();
    this._datingButton.gameObject.SetActive(false);
    if (animate)
    {
      this.cancelTween = (Tween) this._dialoguePanel.transform.DOScale(0.05f, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.CancelDialogue(false, onComplete, false))).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
      if (!showActionBar)
        return;
      UIHandler.Instance.ShowActionBar(true);
    }
    else
    {
      if (this._dialogueRoutine != null)
        this.StopCoroutine(this._dialogueRoutine);
      if (this._textScrollRoutine != null)
        this.StopCoroutine(this._textScrollRoutine);
      this.Scrolling = false;
      this.DialogueOnGoing = false;
      this._finishScroll = false;
      this._next = false;
      Tween cancelTween = this.cancelTween;
      if (cancelTween != null)
        cancelTween.Kill();
      this.cancelTween = DOVirtual.DelayedCall(0.02f, (TweenCallback) (() =>
      {
        this._dialoguePanel.SetActive(false);
        if (!Cutscene.Active)
          this._bust.gameObject.SetActive(false);
        MouseVisualManager.Instance.SetMouseToMiddleOfScreen();
      }));
      PlayerInput.AllowChangeActionBarItem = true;
      PlayerInput.RemoveDisableButton("dialogue", Button.SwapActionbar);
      PlayerInput.AllowMovement = true;
      PlayerInput.AllowArrowKeys = true;
      Player.Instance.RemovePauseObject("dialogue");
      UnityAction unityAction = onComplete;
      if (unityAction == null)
        return;
      unityAction();
    }
  }

  public void ResetDialogueData()
  {
    this.HideWallpaperPreview();
    this._datingButton.gameObject.SetActive(false);
    this.StopScrollAudio();
    Tween emoteTween = this.emoteTween;
    if (emoteTween != null)
      emoteTween.Kill(true);
    if (this._dialogueRoutine != null)
      this.StopCoroutine(this._dialogueRoutine);
    if (this._textScrollRoutine != null)
      this.StopCoroutine(this._textScrollRoutine);
    this.Scrolling = false;
    this.DialogueOnGoing = false;
    this._finishScroll = false;
    this._next = false;
  }

  public void ResetDialogue()
  {
    this._dialoguePanel.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
  }

  private IEnumerator TextScroll(
    string text,
    Dictionary<int, Response> options,
    float timePerCharacter,
    bool fast = false)
  {
    DialogueController dialogueController1 = this;
    dialogueController1.ClearOptions();
    List<Response> responseList = new List<Response>();
    if (options != null)
    {
      foreach (KeyValuePair<int, Response> keyValuePair in (IEnumerable<KeyValuePair<int, Response>>) options.ToList<KeyValuePair<int, Response>>().OrderBy<KeyValuePair<int, Response>, int>((Func<KeyValuePair<int, Response>, int>) (pair => pair.Key)))
        responseList.Add(keyValuePair.Value);
    }
    if (!fast)
      dialogueController1._optionIndex = 0;
    dialogueController1.scrollAudio = AudioManager.Instance.PlayAudioDontDestroy(dialogueController1.textScrollSound, 1.2f);
    dialogueController1.DialogueOnGoing = true;
    dialogueController1.CompleteLine = false;
    dialogueController1.Scrolling = true;
    dialogueController1._next = fast;
    dialogueController1._finishScroll = fast;
    text = DialogueHelper.Replace(text);
    text = DialogueHelper.ReplaceParent(text);
    int textLength = text.Length;
    float characterTimer = 0.0f;
    int i = 0;
    if (!fast)
    {
      i = DialogueController.GetNextCharacter(text, i, textLength);
      while (i <= textLength)
      {
        characterTimer -= Time.deltaTime * (dialogueController1._next || dialogueController1._finishScroll ? (PlaySettingsManager.PlaySettings.fastDialogue ? 100f : 14f) : 1.15f);
        while ((double) characterTimer <= 0.0)
        {
          i = DialogueController.GetNextCharacter(text, i, textLength);
          dialogueController1._bustTMP.text = $"{text.Substring(0, i)}<alpha=#00 id = \"a\">{Regex.Replace(text.Substring(i, Mathf.Max(textLength - i, 0)), "<.*?>", string.Empty)}...";
          characterTimer += timePerCharacter;
          ++i;
        }
        yield return (object) null;
      }
    }
    else
      dialogueController1._bustTMP.text = text;
    if (options != null)
    {
      GameObject gameObject = (GameObject) null;
      for (int index = 0; index < responseList.Count; ++index)
      {
        DialogueController dialogueController = dialogueController1;
        Response response = responseList[index];
        GameObject optionGO = UnityEngine.Object.Instantiate<GameObject>(dialogueController1._optionPrefab, dialogueController1._bustTMP.transform);
        Selectable component1 = optionGO.GetComponent<Selectable>();
        Navigation navigation1 = component1.navigation;
        if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
        {
          Selectable component2 = gameObject.GetComponent<Selectable>();
          Navigation navigation2 = component2.navigation with
          {
            selectOnDown = component1
          };
          component2.navigation = navigation2;
          navigation1.selectOnUp = component2;
        }
        navigation1.selectOnLeft = (Selectable) dialogueController1._datingButton;
        component1.navigation = navigation1;
        if (index == 0)
        {
          DOVirtual.DelayedCall(0.05f, (TweenCallback) (() =>
          {
            EventSystem.current.SetSelectedGameObject((GameObject) null);
            EventSystem.current.SetSelectedGameObject(optionGO);
          })).SetUpdate<Tween>(true);
          Navigation navigation3 = dialogueController1._datingButton.navigation with
          {
            selectOnRight = component1
          };
          dialogueController1._datingButton.navigation = navigation3;
        }
        TextMeshProUGUI optionsTMP = optionGO.GetComponent<TextMeshProUGUI>();
        optionsTMP.color = new Color(dialogueController1._optionNormalColor.r, dialogueController1._optionNormalColor.g, dialogueController1._optionNormalColor.b, fast ? 1f : 0.0f);
        int num = index;
        DOTween.ToAlpha((DOGetter<Color>) (() => optionsTMP.color), (DOSetter<Color>) (x => optionsTMP.color = x), 1f, 0.5f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.OutQuad).SetDelay<TweenerCore<Color, Color, ColorOptions>>(dialogueController1._finishScroll ? 0.05f : 0.15f * (float) num).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
        EventTrigger component3 = optionGO.GetComponent<EventTrigger>();
        optionsTMP.text = " " + DialogueHelper.Replace(response.responseText());
        optionsTMP.text = " " + DialogueHelper.ReplaceParent(response.responseText());
        int currentOptionIndex = index;
        // ISSUE: reference to a compiler-generated method
        component3.triggers[0].callback.AddListener(new UnityAction<BaseEventData>(dialogueController1.\u003CTextScroll\u003Eb__85_3));
        component3.triggers[1].callback.AddListener((UnityAction<BaseEventData>) (arg0 =>
        {
          dialogueController._optionIndex = currentOptionIndex;
          AudioManager.Instance.PlayAudio(dialogueController.dialogueOptionSound);
        }));
        component3.triggers[2].callback.AddListener((UnityAction<BaseEventData>) (arg0 =>
        {
          if (dialogueController._optionIndex != currentOptionIndex)
            return;
          dialogueController._optionIndex = -1;
        }));
        dialogueController1._options.Add((optionsTMP, response.action, optionsTMP.GetComponentInChildren<Image>(), DialogueHelper.Replace(response.responseText()), response.enabled));
        gameObject = optionGO;
      }
    }
    dialogueController1.StopScrollAudio();
    if (!PlaySettingsManager.PlaySettings.fastDialogue)
      yield return (object) new WaitForSeconds(0.4f);
    else
      yield return (object) new WaitForSeconds(0.125f);
    if (responseList.Count > 0 && dialogueController1._optionIndex < responseList.Count && dialogueController1._optionIndex >= 0 && !responseList[dialogueController1._optionIndex].enabled)
      dialogueController1._next = false;
    dialogueController1._finishScroll = false;
    dialogueController1.Scrolling = false;
    while (!dialogueController1._next)
    {
      yield return (object) null;
      if (dialogueController1._next && responseList.Count > 0 && (dialogueController1._optionIndex >= responseList.Count || dialogueController1._optionIndex < 0))
      {
        dialogueController1._optionIndex = 0;
        dialogueController1._next = false;
      }
      if (responseList.Count > 0 && dialogueController1._optionIndex < responseList.Count && dialogueController1._optionIndex >= 0 && !responseList[dialogueController1._optionIndex].enabled)
        dialogueController1._next = false;
    }
    dialogueController1.CompleteLine = true;
    if (responseList.Count > 0 && dialogueController1._optionIndex < responseList.Count && dialogueController1._optionIndex >= 0)
    {
      UnityAction action = responseList[dialogueController1._optionIndex].action;
      if (action != null)
        action();
    }
    dialogueController1._finishScroll = false;
    dialogueController1._next = false;
  }

  private void ClearOptions()
  {
    foreach ((TextMeshProUGUI, UnityAction, Image, string, bool) option in this._options)
    {
      if ((UnityEngine.Object) option.Item1 != (UnityEngine.Object) null && (UnityEngine.Object) option.Item1.gameObject != (UnityEngine.Object) null)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) option.Item1.gameObject);
    }
    this._options.Clear();
  }

  private static int GetNextCharacter(string text, int i, int textLength)
  {
    if (i < textLength)
    {
      for (bool flag = text[i].Equals('<'); flag && i < textLength; ++i)
        flag = !text[i].Equals('>');
    }
    i = Mathf.Clamp(i, 0, textLength);
    return i;
  }

  private IEnumerator ScrollRoutine(
    DialogueNode dialogue,
    UnityAction onComplete = null,
    bool animateOnComplete = true)
  {
    DialogueController dialogueController = this;
    dialogueController.StopScrollAudio();
    dialogueController._dialoguePanel.SetActive(true);
    Player.Instance.AddPauseObject(nameof (dialogue));
    PlayerInput.AddDisableButton(nameof (dialogue), Button.SwapActionbar);
    PlayerInput.AllowArrowKeys = false;
    PlayerInput.AllowMovement = false;
    PlayerInput.AllowChangeActionBarItem = false;
    UIHandler.Instance.HideActionBar(true);
    dialogueController._bustTMP.text = "";
    dialogueController.DialogueOnGoing = true;
    dialogue.ProcessText();
    dialogueController._dialogueIndex = 0;
    foreach ((TextMeshProUGUI, UnityAction, Image, string, bool) option in dialogueController._options)
    {
      if ((bool) (UnityEngine.Object) option.Item1 && (bool) (UnityEngine.Object) option.Item1.gameObject)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) option.Item1.gameObject);
    }
    if ((double) dialogueController._dialoguePanel.transform.localScale.x < 0.5)
    {
      dialogueController._dialoguePanel.transform.DOScale(1f, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine).From(0.05f).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
      yield return (object) new WaitForSeconds(0.3f);
    }
    for (; dialogueController._dialogueIndex < dialogue.dialogueText.Count; ++dialogueController._dialogueIndex)
    {
      dialogueController._textScrollRoutine = dialogueController.StartCoroutine(dialogueController.TextScroll(dialogue.dialogueText[dialogueController._dialogueIndex], dialogueController._dialogueIndex == dialogue.dialogueText.Count - 1 ? dialogue.responses : (Dictionary<int, Response>) null, 1f / dialogueController._dialogueScrollSpeed));
      dialogueController.CompleteLine = false;
      while (!dialogueController.CompleteLine)
      {
        if (dialogueController._previous)
        {
          dialogueController._dialogueIndex = Mathf.Max(0, dialogueController._dialogueIndex - 1);
          dialogueController.StopCoroutine(dialogueController._textScrollRoutine);
          dialogueController._textScrollRoutine = dialogueController.StartCoroutine(dialogueController.TextScroll(dialogue.dialogueText[dialogueController._dialogueIndex], dialogueController._dialogueIndex == dialogue.dialogueText.Count - 1 ? dialogue.responses : (Dictionary<int, Response>) null, 1f / dialogueController._dialogueScrollSpeed));
          dialogueController._previous = false;
        }
        yield return (object) null;
      }
    }
    dialogueController.CancelDialogue(animateOnComplete, onComplete);
  }

  public void FinishScroll() => this._finishScroll = true;

  public void Next() => this._next = true;

  public void Continue()
  {
    if (this.Scrolling)
      this.FinishScroll();
    else
      this.Next();
  }

  public void Previous() => this._previous = true;

  private void StopScrollAudio()
  {
    if (!(bool) (UnityEngine.Object) this.scrollAudio || !(bool) (UnityEngine.Object) this.scrollAudio.gameObject)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.scrollAudio.gameObject);
    this.scrollAudio = (GameObject) null;
  }

  public void Initialize()
  {
    if ((UnityEngine.Object) DialogueController.Instance != (UnityEngine.Object) null)
      return;
    DialogueController.Instance = this;
    this._dialoguePanel.SetActive(false);
  }

  public void SetWallpaperPreview(WallpaperData wallpaperData)
  {
    this._wallpaperPreview.gameObject.SetActive(true);
    this._wallpaperPreview.sprite = wallpaperData.wallpaper;
  }

  public void HideWallpaperPreview() => this._wallpaperPreview.gameObject.SetActive(false);

  public void SetFloorpaperPreview(FloorpaperData floorpaperData)
  {
    this._wallpaperPreview.gameObject.SetActive(true);
    this._wallpaperPreview.sprite = floorpaperData.floorpaperPreview;
  }

  public void ConsiderDatingButton(NPCAI npc, UnityAction OnEnd)
  {
    float hearts;
    if (npc.Romanceable && !npc.IsDatingPlayer() && !npc.IsMarriedToPlayer() && SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.TryGetValue(npc.OriginalName, out hearts) && (double) hearts >= 40.0 && !Cutscene.Active)
    {
      this._datingButton.gameObject.SetActive(true);
      this._datingButton.onClick.RemoveAllListeners();
      this._datingButton.onClick.AddListener((UnityAction) (() =>
      {
        string str1 = $"{ScriptLocalization.AskRNPCToDateYou01} {npc.LocalizedActualNPCName} {ScriptLocalization.AskRNPCToDateYou02}";
        this.StopCurrentDialogue();
        this.CancelDialogue();
        this.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>() { str1 },
          responses = new Dictionary<int, Response>()
          {
            {
              1,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.IWould),
                action = (UnityAction) (() =>
                {
                  if ((double) hearts >= 50.0)
                  {
                    string str2;
                    switch (npc.OriginalName)
                    {
                      case "Catherine":
                        str2 = ScriptLocalization.RNPC_Catherine_Dating_Accept;
                        break;
                      case "Claude":
                        str2 = ScriptLocalization.RNPC_Claude_Dating_Accept;
                        break;
                      case "Darius":
                        str2 = ScriptLocalization.RNPC_Darius_Dating_Accept;
                        break;
                      case "Donovan":
                        str2 = ScriptLocalization.RNPC_Donovan_Dating_Accept;
                        break;
                      case "Elyssia":
                        str2 = ScriptLocalization.RNPC_Elyssia_Dating_Accept;
                        break;
                      case "Iris":
                        str2 = ScriptLocalization.RNPC_Iris_Dating_Accept;
                        break;
                      case "Jun":
                        str2 = ScriptLocalization.RNPC_Jun_Dating_Accept;
                        break;
                      case "Kai":
                        str2 = ScriptLocalization.RNPC_Kai_Dating_Accept;
                        break;
                      case "Karish":
                        str2 = ScriptLocalization.RNPC_Karish_Dating_Accept;
                        break;
                      case "Kitty":
                        str2 = ScriptLocalization.RNPC_Kitty_Dating_Accept;
                        break;
                      case "Liam":
                        str2 = ScriptLocalization.RNPC_Liam_Dating_Accept;
                        break;
                      case "Lucia":
                        str2 = ScriptLocalization.RNPC_Lucia_Dating_Accept;
                        break;
                      case "Lucius":
                        str2 = ScriptLocalization.RNPC_Lucius_Dating_Accept;
                        break;
                      case "Lynn":
                        str2 = ScriptLocalization.RNPC_Lynn_Dating_Accept;
                        break;
                      case "Miyeon":
                        str2 = ScriptLocalization.RNPC_Miyeon_Dating_Accept;
                        break;
                      case "Nathaniel":
                        str2 = ScriptLocalization.RNPC_Nathaniel_Dating_Accept;
                        break;
                      case "Shang":
                        str2 = ScriptLocalization.RNPC_Shang_Dating_Accept;
                        break;
                      case "Thorian":
                        str2 = ScriptLocalization.RNPC_Thorian_Dating_Accept;
                        break;
                      case "Vaan":
                        str2 = ScriptLocalization.RNPC_Vaan_Dating_Accept;
                        break;
                      case "Vivi":
                        str2 = ScriptLocalization.RNPC_Vivi_Dating_Accept;
                        break;
                      case "Wesley":
                        str2 = ScriptLocalization.RNPC_Wesley_Dating_Accept;
                        break;
                      case "Wornhardt":
                        str2 = ScriptLocalization.RNPC_Wornhardt_Dating_Accept;
                        break;
                      case "Xyla":
                        str2 = ScriptLocalization.RNPC_Xyla_Dating_Accept;
                        break;
                      case "Zaria":
                        str2 = ScriptLocalization.RNPC_Zaria_Dating_Accept;
                        break;
                      default:
                        str2 = ScriptLocalization.RNPC_Anne_Dating_Accept;
                        break;
                    }
                    this.CancelDialogue(false);
                    this.PushDialogue(new DialogueNode()
                    {
                      dialogueText = new List<string>()
                      {
                        str2
                      },
                      responses = new Dictionary<int, Response>()
                      {
                        {
                          1,
                          new Response()
                          {
                            responseText = (StringFunction) (() => ScriptLocalization.Hurray),
                            action = (UnityAction) (() =>
                            {
                              UnityAction unityAction = OnEnd;
                              if (unityAction == null)
                                return;
                              unityAction();
                            })
                          }
                        }
                      }
                    });
                    npc.DatePlayer();
                  }
                  else
                  {
                    string str3;
                    switch (npc.OriginalName)
                    {
                      case "Catherine":
                        str3 = ScriptLocalization.RNPC_Catherine_Dating_Decline;
                        break;
                      case "Claude":
                        str3 = ScriptLocalization.RNPC_Claude_Dating_Decline;
                        break;
                      case "Darius":
                        str3 = ScriptLocalization.RNPC_Darius_Dating_Decline;
                        break;
                      case "Donovan":
                        str3 = ScriptLocalization.RNPC_Donovan_Dating_Decline;
                        break;
                      case "Elyssia":
                        str3 = ScriptLocalization.RNPC_Elyssia_Dating_Decline;
                        break;
                      case "Iris":
                        str3 = ScriptLocalization.RNPC_Iris_Dating_Decline;
                        break;
                      case "Jun":
                        str3 = ScriptLocalization.RNPC_Jun_Dating_Decline;
                        break;
                      case "Kai":
                        str3 = ScriptLocalization.RNPC_Kai_Dating_Decline;
                        break;
                      case "Karish":
                        str3 = ScriptLocalization.RNPC_Karish_Dating_Decline;
                        break;
                      case "Kitty":
                        str3 = ScriptLocalization.RNPC_Kitty_Dating_Decline;
                        break;
                      case "Liam":
                        str3 = ScriptLocalization.RNPC_Liam_Dating_Decline;
                        break;
                      case "Lucia":
                        str3 = ScriptLocalization.RNPC_Lucia_Dating_Decline;
                        break;
                      case "Lucius":
                        str3 = ScriptLocalization.RNPC_Lucius_Dating_Decline;
                        break;
                      case "Lynn":
                        str3 = ScriptLocalization.RNPC_Lynn_Dating_Decline;
                        break;
                      case "Miyeon":
                        str3 = ScriptLocalization.RNPC_Miyeon_Dating_Decline;
                        break;
                      case "Nathaniel":
                        str3 = ScriptLocalization.RNPC_Nathaniel_Dating_Decline;
                        break;
                      case "Shang":
                        str3 = ScriptLocalization.RNPC_Shang_Dating_Decline;
                        break;
                      case "Thorian":
                        str3 = ScriptLocalization.RNPC_Thorian_Dating_Decline;
                        break;
                      case "Vaan":
                        str3 = ScriptLocalization.RNPC_Vaan_Dating_Decline;
                        break;
                      case "Vivi":
                        str3 = ScriptLocalization.RNPC_Vivi_Dating_Decline;
                        break;
                      case "Wesley":
                        str3 = ScriptLocalization.RNPC_Wesley_Dating_Decline;
                        break;
                      case "Wornhardt":
                        str3 = ScriptLocalization.RNPC_Wornhardt_Dating_Decline;
                        break;
                      case "Xyla":
                        str3 = ScriptLocalization.RNPC_Xyla_Dating_Decline;
                        break;
                      case "Zaria":
                        str3 = ScriptLocalization.RNPC_Zaria_Dating_Decline;
                        break;
                      default:
                        str3 = ScriptLocalization.RNPC_Anne_Dating_Decline;
                        break;
                    }
                    this.CancelDialogue(false);
                    this.PushDialogue(new DialogueNode()
                    {
                      dialogueText = new List<string>()
                      {
                        str3
                      },
                      responses = new Dictionary<int, Response>()
                      {
                        {
                          1,
                          new Response()
                          {
                            responseText = (StringFunction) (() => ScriptLocalization.IUnderstand),
                            action = (UnityAction) (() =>
                            {
                              UnityAction unityAction = OnEnd;
                              if (unityAction == null)
                                return;
                              unityAction();
                            })
                          }
                        }
                      }
                    });
                  }
                })
              }
            },
            {
              2,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.ActuallyNeverMind01),
                action = (UnityAction) (() =>
                {
                  UnityAction unityAction = OnEnd;
                  if (unityAction == null)
                    return;
                  unityAction();
                })
              }
            }
          }
        }, ignoreDialogueOnGoing: true);
      }));
    }
    else
      this._datingButton.gameObject.SetActive(false);
  }
}
