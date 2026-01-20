// Decompiled with JetBrains decompiler
// Type: TMPro.SunHavenInputField
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace TMPro;

public class SunHavenInputField : 
  Selectable,
  IUpdateSelectedHandler,
  IEventSystemHandler,
  IBeginDragHandler,
  IDragHandler,
  IEndDragHandler,
  IPointerClickHandler,
  ISubmitHandler,
  ICanvasElement,
  ILayoutElement,
  IScrollHandler,
  ICancelHandler
{
  protected TouchScreenKeyboard m_SoftKeyboard;
  private static readonly char[] kSeparators = new char[6]
  {
    ' ',
    '.',
    ',',
    '\t',
    '\r',
    '\n'
  };
  protected RectTransform m_RectTransform;
  [SerializeField]
  protected RectTransform m_TextViewport;
  protected RectMask2D m_TextComponentRectMask;
  protected RectMask2D m_TextViewportRectMask;
  private Rect m_CachedViewportRect;
  [SerializeField]
  protected TMP_Text m_TextComponent;
  protected RectTransform m_TextComponentRectTransform;
  [SerializeField]
  protected Graphic m_Placeholder;
  [SerializeField]
  protected Scrollbar m_VerticalScrollbar;
  [SerializeField]
  protected TMP_ScrollbarEventHandler m_VerticalScrollbarEventHandler;
  private bool m_IsDrivenByLayoutComponents;
  [SerializeField]
  private LayoutGroup m_LayoutGroup;
  private IScrollHandler m_IScrollHandlerParent;
  private float m_ScrollPosition;
  [SerializeField]
  protected float m_ScrollSensitivity = 1f;
  [SerializeField]
  private SunHavenInputField.ContentType m_ContentType;
  [SerializeField]
  private SunHavenInputField.InputType m_InputType;
  [SerializeField]
  private char m_AsteriskChar = '*';
  [SerializeField]
  private TouchScreenKeyboardType m_KeyboardType;
  [SerializeField]
  private SunHavenInputField.LineType m_LineType;
  [SerializeField]
  private bool m_HideMobileInput;
  [SerializeField]
  private bool m_HideSoftKeyboard;
  [SerializeField]
  private SunHavenInputField.CharacterValidation m_CharacterValidation;
  [SerializeField]
  private string m_RegexValue = string.Empty;
  [SerializeField]
  private float m_GlobalPointSize = 14f;
  [SerializeField]
  private int m_CharacterLimit;
  [SerializeField]
  private SunHavenInputField.SubmitEvent m_OnEndEdit = new SunHavenInputField.SubmitEvent();
  [SerializeField]
  private SunHavenInputField.SubmitEvent m_OnSubmit = new SunHavenInputField.SubmitEvent();
  [SerializeField]
  private SunHavenInputField.SelectionEvent m_OnSelect = new SunHavenInputField.SelectionEvent();
  [SerializeField]
  private SunHavenInputField.SelectionEvent m_OnDeselect = new SunHavenInputField.SelectionEvent();
  [SerializeField]
  private SunHavenInputField.TextSelectionEvent m_OnTextSelection = new SunHavenInputField.TextSelectionEvent();
  [SerializeField]
  private SunHavenInputField.TextSelectionEvent m_OnEndTextSelection = new SunHavenInputField.TextSelectionEvent();
  [SerializeField]
  private SunHavenInputField.OnChangeEvent m_OnValueChanged = new SunHavenInputField.OnChangeEvent();
  [SerializeField]
  private SunHavenInputField.TouchScreenKeyboardEvent m_OnTouchScreenKeyboardStatusChanged = new SunHavenInputField.TouchScreenKeyboardEvent();
  [SerializeField]
  private SunHavenInputField.OnValidateInput m_OnValidateInput;
  [SerializeField]
  private Color m_CaretColor = new Color(0.196078435f, 0.196078435f, 0.196078435f, 1f);
  [SerializeField]
  private bool m_CustomCaretColor;
  [SerializeField]
  private Color m_SelectionColor = new Color(0.65882355f, 0.807843149f, 1f, 0.7529412f);
  [SerializeField]
  [TextArea(5, 10)]
  protected string m_Text = string.Empty;
  [SerializeField]
  [Range(0.0f, 4f)]
  private float m_CaretBlinkRate = 0.85f;
  [SerializeField]
  [Range(1f, 5f)]
  private int m_CaretWidth = 1;
  [SerializeField]
  private bool m_ReadOnly;
  [SerializeField]
  private bool m_RichText = true;
  protected int m_StringPosition;
  protected int m_StringSelectPosition;
  protected int m_CaretPosition;
  protected int m_CaretSelectPosition;
  private RectTransform caretRectTrans;
  protected UIVertex[] m_CursorVerts;
  private CanvasRenderer m_CachedInputRenderer;
  private Vector2 m_LastPosition;
  [NonSerialized]
  protected Mesh m_Mesh;
  private bool m_AllowInput;
  private bool m_ShouldActivateNextUpdate;
  private bool m_UpdateDrag;
  private bool m_DragPositionOutOfBounds;
  private const float kHScrollSpeed = 0.05f;
  private const float kVScrollSpeed = 0.1f;
  protected bool m_CaretVisible;
  private Coroutine m_BlinkCoroutine;
  private float m_BlinkStartTime;
  private Coroutine m_DragCoroutine;
  private string m_OriginalText = "";
  private bool m_WasCanceled;
  private bool m_HasDoneFocusTransition;
  private WaitForSecondsRealtime m_WaitForSecondsRealtime;
  private bool m_PreventCallback;
  private bool m_TouchKeyboardAllowsInPlaceEditing;
  private bool m_IsTextComponentUpdateRequired;
  private bool m_isLastKeyBackspace;
  private float m_PointerDownClickStartTime;
  private float m_KeyDownStartTime;
  private float m_DoubleClickDelay = 0.5f;
  private const string kEmailSpecialCharacters = "!#$%&'*+-/=?^_`{|}~";
  private bool m_IsCompositionActive;
  private bool m_ShouldUpdateIMEWindowPosition;
  private int m_PreviousIMEInsertionLine;
  [SerializeField]
  protected TMP_FontAsset m_GlobalFontAsset;
  [SerializeField]
  protected bool m_OnFocusSelectAll = true;
  protected bool m_isSelectAll;
  [SerializeField]
  protected bool m_ResetOnDeActivation = true;
  private bool m_SelectionStillActive;
  private bool m_ReleaseSelection;
  private GameObject m_PreviouslySelectedObject;
  [SerializeField]
  private bool m_RestoreOriginalTextOnEscape = true;
  [SerializeField]
  protected bool m_isRichTextEditingAllowed;
  [SerializeField]
  protected int m_LineLimit;
  [SerializeField]
  protected TMP_InputValidator m_InputValidator;
  private bool m_isSelected;
  private bool m_IsStringPositionDirty;
  private bool m_IsCaretPositionDirty;
  private bool m_forceRectTransformAdjustment;
  private Event m_ProcessingEvent = new Event();

  private BaseInput inputSystem
  {
    get
    {
      return (bool) (UnityEngine.Object) EventSystem.current && (bool) (UnityEngine.Object) EventSystem.current.currentInputModule ? EventSystem.current.currentInputModule.input : (BaseInput) null;
    }
  }

  private string compositionString
  {
    get
    {
      return !((UnityEngine.Object) this.inputSystem != (UnityEngine.Object) null) ? Input.compositionString : this.inputSystem.compositionString;
    }
  }

  private int compositionLength => this.m_ReadOnly ? 0 : this.compositionString.Length;

  protected SunHavenInputField() => this.SetTextComponentWrapMode();

  protected Mesh mesh
  {
    get
    {
      if ((UnityEngine.Object) this.m_Mesh == (UnityEngine.Object) null)
        this.m_Mesh = new Mesh();
      return this.m_Mesh;
    }
  }

  public bool shouldHideMobileInput
  {
    get
    {
      switch (Application.platform)
      {
        case RuntimePlatform.IPhonePlayer:
        case RuntimePlatform.Android:
        case RuntimePlatform.tvOS:
          return this.m_HideMobileInput;
        default:
          return true;
      }
    }
    set
    {
      switch (Application.platform)
      {
        case RuntimePlatform.IPhonePlayer:
        case RuntimePlatform.Android:
        case RuntimePlatform.tvOS:
          SetPropertyUtility.SetStruct<bool>(ref this.m_HideMobileInput, value);
          break;
        default:
          this.m_HideMobileInput = true;
          break;
      }
    }
  }

  public bool shouldHideSoftKeyboard
  {
    get
    {
      switch (Application.platform)
      {
        case RuntimePlatform.IPhonePlayer:
        case RuntimePlatform.Android:
        case RuntimePlatform.MetroPlayerX86:
        case RuntimePlatform.MetroPlayerX64:
        case RuntimePlatform.MetroPlayerARM:
        case RuntimePlatform.tvOS:
        case RuntimePlatform.Switch:
        case RuntimePlatform.Stadia:
          return this.m_HideSoftKeyboard;
        default:
          return true;
      }
    }
    set
    {
      switch (Application.platform)
      {
        case RuntimePlatform.IPhonePlayer:
        case RuntimePlatform.Android:
        case RuntimePlatform.MetroPlayerX86:
        case RuntimePlatform.MetroPlayerX64:
        case RuntimePlatform.MetroPlayerARM:
        case RuntimePlatform.tvOS:
        case RuntimePlatform.Switch:
        case RuntimePlatform.Stadia:
          SetPropertyUtility.SetStruct<bool>(ref this.m_HideSoftKeyboard, value);
          break;
        default:
          this.m_HideSoftKeyboard = true;
          break;
      }
      if (!this.m_HideSoftKeyboard || this.m_SoftKeyboard == null || !TouchScreenKeyboard.isSupported || !this.m_SoftKeyboard.active)
        return;
      this.m_SoftKeyboard.active = false;
      this.m_SoftKeyboard = (TouchScreenKeyboard) null;
    }
  }

  private bool isKeyboardUsingEvents()
  {
    switch (Application.platform)
    {
      case RuntimePlatform.IPhonePlayer:
      case RuntimePlatform.Android:
      case RuntimePlatform.tvOS:
      case RuntimePlatform.Switch:
        return false;
      default:
        return true;
    }
  }

  public string text
  {
    get => this.m_Text;
    set => this.SetText(value);
  }

  public void SetTextWithoutNotify(string input) => this.SetText(input, false);

  private void SetText(string value, bool sendCallback = true)
  {
    if (this.text == value)
      return;
    if (value == null)
      value = "";
    value = value.Replace("\0", string.Empty);
    this.m_Text = value;
    if (this.m_SoftKeyboard != null)
      this.m_SoftKeyboard.text = this.m_Text;
    if (this.m_StringPosition > this.m_Text.Length)
      this.m_StringPosition = this.m_StringSelectPosition = this.m_Text.Length;
    else if (this.m_StringSelectPosition > this.m_Text.Length)
      this.m_StringSelectPosition = this.m_Text.Length;
    this.m_forceRectTransformAdjustment = true;
    this.m_IsTextComponentUpdateRequired = true;
    this.UpdateLabel();
    if (!sendCallback)
      return;
    this.SendOnValueChanged();
  }

  public bool isFocused => this.m_AllowInput;

  public float caretBlinkRate
  {
    get => this.m_CaretBlinkRate;
    set
    {
      if (!SetPropertyUtility.SetStruct<float>(ref this.m_CaretBlinkRate, value) || !this.m_AllowInput)
        return;
      this.SetCaretActive();
    }
  }

  public int caretWidth
  {
    get => this.m_CaretWidth;
    set
    {
      if (!SetPropertyUtility.SetStruct<int>(ref this.m_CaretWidth, value))
        return;
      this.MarkGeometryAsDirty();
    }
  }

  public RectTransform textViewport
  {
    get => this.m_TextViewport;
    set => SetPropertyUtility.SetClass<RectTransform>(ref this.m_TextViewport, value);
  }

  public TMP_Text textComponent
  {
    get => this.m_TextComponent;
    set
    {
      if (!SetPropertyUtility.SetClass<TMP_Text>(ref this.m_TextComponent, value))
        return;
      this.SetTextComponentWrapMode();
    }
  }

  public Graphic placeholder
  {
    get => this.m_Placeholder;
    set => SetPropertyUtility.SetClass<Graphic>(ref this.m_Placeholder, value);
  }

  public Scrollbar verticalScrollbar
  {
    get => this.m_VerticalScrollbar;
    set
    {
      if ((UnityEngine.Object) this.m_VerticalScrollbar != (UnityEngine.Object) null)
        this.m_VerticalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.OnScrollbarValueChange));
      SetPropertyUtility.SetClass<Scrollbar>(ref this.m_VerticalScrollbar, value);
      if (!(bool) (UnityEngine.Object) this.m_VerticalScrollbar)
        return;
      this.m_VerticalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.OnScrollbarValueChange));
    }
  }

  public float scrollSensitivity
  {
    get => this.m_ScrollSensitivity;
    set
    {
      if (!SetPropertyUtility.SetStruct<float>(ref this.m_ScrollSensitivity, value))
        return;
      this.MarkGeometryAsDirty();
    }
  }

  public Color caretColor
  {
    get => !this.customCaretColor ? this.textComponent.color : this.m_CaretColor;
    set
    {
      if (!SetPropertyUtility.SetColor(ref this.m_CaretColor, value))
        return;
      this.MarkGeometryAsDirty();
    }
  }

  public bool customCaretColor
  {
    get => this.m_CustomCaretColor;
    set
    {
      if (this.m_CustomCaretColor == value)
        return;
      this.m_CustomCaretColor = value;
      this.MarkGeometryAsDirty();
    }
  }

  public Color selectionColor
  {
    get => this.m_SelectionColor;
    set
    {
      if (!SetPropertyUtility.SetColor(ref this.m_SelectionColor, value))
        return;
      this.MarkGeometryAsDirty();
    }
  }

  public SunHavenInputField.SubmitEvent onEndEdit
  {
    get => this.m_OnEndEdit;
    set => SetPropertyUtility.SetClass<SunHavenInputField.SubmitEvent>(ref this.m_OnEndEdit, value);
  }

  public SunHavenInputField.SubmitEvent onSubmit
  {
    get => this.m_OnSubmit;
    set => SetPropertyUtility.SetClass<SunHavenInputField.SubmitEvent>(ref this.m_OnSubmit, value);
  }

  public SunHavenInputField.SelectionEvent onSelect
  {
    get => this.m_OnSelect;
    set
    {
      SetPropertyUtility.SetClass<SunHavenInputField.SelectionEvent>(ref this.m_OnSelect, value);
    }
  }

  public SunHavenInputField.SelectionEvent onDeselect
  {
    get => this.m_OnDeselect;
    set
    {
      SetPropertyUtility.SetClass<SunHavenInputField.SelectionEvent>(ref this.m_OnDeselect, value);
    }
  }

  public SunHavenInputField.TextSelectionEvent onTextSelection
  {
    get => this.m_OnTextSelection;
    set
    {
      SetPropertyUtility.SetClass<SunHavenInputField.TextSelectionEvent>(ref this.m_OnTextSelection, value);
    }
  }

  public SunHavenInputField.TextSelectionEvent onEndTextSelection
  {
    get => this.m_OnEndTextSelection;
    set
    {
      SetPropertyUtility.SetClass<SunHavenInputField.TextSelectionEvent>(ref this.m_OnEndTextSelection, value);
    }
  }

  public SunHavenInputField.OnChangeEvent onValueChanged
  {
    get => this.m_OnValueChanged;
    set
    {
      SetPropertyUtility.SetClass<SunHavenInputField.OnChangeEvent>(ref this.m_OnValueChanged, value);
    }
  }

  public SunHavenInputField.TouchScreenKeyboardEvent onTouchScreenKeyboardStatusChanged
  {
    get => this.m_OnTouchScreenKeyboardStatusChanged;
    set
    {
      SetPropertyUtility.SetClass<SunHavenInputField.TouchScreenKeyboardEvent>(ref this.m_OnTouchScreenKeyboardStatusChanged, value);
    }
  }

  public SunHavenInputField.OnValidateInput onValidateInput
  {
    get => this.m_OnValidateInput;
    set
    {
      SetPropertyUtility.SetClass<SunHavenInputField.OnValidateInput>(ref this.m_OnValidateInput, value);
    }
  }

  public int characterLimit
  {
    get => this.m_CharacterLimit;
    set
    {
      if (!SetPropertyUtility.SetStruct<int>(ref this.m_CharacterLimit, Math.Max(0, value)))
        return;
      this.UpdateLabel();
      if (this.m_SoftKeyboard == null)
        return;
      this.m_SoftKeyboard.characterLimit = value;
    }
  }

  public float pointSize
  {
    get => this.m_GlobalPointSize;
    set
    {
      if (!SetPropertyUtility.SetStruct<float>(ref this.m_GlobalPointSize, Math.Max(0.0f, value)))
        return;
      this.SetGlobalPointSize(this.m_GlobalPointSize);
      this.UpdateLabel();
    }
  }

  public TMP_FontAsset fontAsset
  {
    get => this.m_GlobalFontAsset;
    set
    {
      if (!SetPropertyUtility.SetClass<TMP_FontAsset>(ref this.m_GlobalFontAsset, value))
        return;
      this.SetGlobalFontAsset(this.m_GlobalFontAsset);
      this.UpdateLabel();
    }
  }

  public bool onFocusSelectAll
  {
    get => this.m_OnFocusSelectAll;
    set => this.m_OnFocusSelectAll = value;
  }

  public bool resetOnDeActivation
  {
    get => this.m_ResetOnDeActivation;
    set => this.m_ResetOnDeActivation = value;
  }

  public bool restoreOriginalTextOnEscape
  {
    get => this.m_RestoreOriginalTextOnEscape;
    set => this.m_RestoreOriginalTextOnEscape = value;
  }

  public bool isRichTextEditingAllowed
  {
    get => this.m_isRichTextEditingAllowed;
    set => this.m_isRichTextEditingAllowed = value;
  }

  public SunHavenInputField.ContentType contentType
  {
    get => this.m_ContentType;
    set
    {
      if (!SetPropertyUtility.SetStruct<SunHavenInputField.ContentType>(ref this.m_ContentType, value))
        return;
      this.EnforceContentType();
    }
  }

  public SunHavenInputField.LineType lineType
  {
    get => this.m_LineType;
    set
    {
      if (!SetPropertyUtility.SetStruct<SunHavenInputField.LineType>(ref this.m_LineType, value))
        return;
      this.SetToCustomIfContentTypeIsNot(SunHavenInputField.ContentType.Standard, SunHavenInputField.ContentType.Autocorrected);
      this.SetTextComponentWrapMode();
    }
  }

  public int lineLimit
  {
    get => this.m_LineLimit;
    set
    {
      if (this.m_LineType == SunHavenInputField.LineType.SingleLine)
        this.m_LineLimit = 1;
      else
        SetPropertyUtility.SetStruct<int>(ref this.m_LineLimit, value);
    }
  }

  public SunHavenInputField.InputType inputType
  {
    get => this.m_InputType;
    set
    {
      if (!SetPropertyUtility.SetStruct<SunHavenInputField.InputType>(ref this.m_InputType, value))
        return;
      this.SetToCustom();
    }
  }

  public TouchScreenKeyboardType keyboardType
  {
    get => this.m_KeyboardType;
    set
    {
      if (!SetPropertyUtility.SetStruct<TouchScreenKeyboardType>(ref this.m_KeyboardType, value))
        return;
      this.SetToCustom();
    }
  }

  public SunHavenInputField.CharacterValidation characterValidation
  {
    get => this.m_CharacterValidation;
    set
    {
      if (!SetPropertyUtility.SetStruct<SunHavenInputField.CharacterValidation>(ref this.m_CharacterValidation, value))
        return;
      this.SetToCustom();
    }
  }

  public TMP_InputValidator inputValidator
  {
    get => this.m_InputValidator;
    set
    {
      if (!SetPropertyUtility.SetClass<TMP_InputValidator>(ref this.m_InputValidator, value))
        return;
      this.SetToCustom(SunHavenInputField.CharacterValidation.CustomValidator);
    }
  }

  public bool readOnly
  {
    get => this.m_ReadOnly;
    set => this.m_ReadOnly = value;
  }

  public bool richText
  {
    get => this.m_RichText;
    set
    {
      this.m_RichText = value;
      this.SetTextComponentRichTextMode();
    }
  }

  public bool multiLine
  {
    get
    {
      return this.m_LineType == SunHavenInputField.LineType.MultiLineNewline || this.lineType == SunHavenInputField.LineType.MultiLineSubmit;
    }
  }

  public char asteriskChar
  {
    get => this.m_AsteriskChar;
    set
    {
      if (!SetPropertyUtility.SetStruct<char>(ref this.m_AsteriskChar, value))
        return;
      this.UpdateLabel();
    }
  }

  public bool wasCanceled => this.m_WasCanceled;

  protected void ClampStringPos(ref int pos)
  {
    if (pos < 0)
    {
      pos = 0;
    }
    else
    {
      if (pos <= this.text.Length)
        return;
      pos = this.text.Length;
    }
  }

  protected void ClampCaretPos(ref int pos)
  {
    if (pos < 0)
    {
      pos = 0;
    }
    else
    {
      if (pos <= this.m_TextComponent.textInfo.characterCount - 1)
        return;
      pos = this.m_TextComponent.textInfo.characterCount - 1;
    }
  }

  protected int caretPositionInternal
  {
    get => this.m_CaretPosition + this.compositionLength;
    set
    {
      this.m_CaretPosition = value;
      this.ClampCaretPos(ref this.m_CaretPosition);
    }
  }

  protected int stringPositionInternal
  {
    get => this.m_StringPosition + this.compositionLength;
    set
    {
      this.m_StringPosition = value;
      this.ClampStringPos(ref this.m_StringPosition);
    }
  }

  protected int caretSelectPositionInternal
  {
    get => this.m_CaretSelectPosition + this.compositionLength;
    set
    {
      this.m_CaretSelectPosition = value;
      this.ClampCaretPos(ref this.m_CaretSelectPosition);
    }
  }

  protected int stringSelectPositionInternal
  {
    get => this.m_StringSelectPosition + this.compositionLength;
    set
    {
      this.m_StringSelectPosition = value;
      this.ClampStringPos(ref this.m_StringSelectPosition);
    }
  }

  private bool hasSelection => this.stringPositionInternal != this.stringSelectPositionInternal;

  public int caretPosition
  {
    get => this.caretSelectPositionInternal;
    set
    {
      this.selectionAnchorPosition = value;
      this.selectionFocusPosition = value;
      this.m_IsStringPositionDirty = true;
    }
  }

  public int selectionAnchorPosition
  {
    get => this.caretPositionInternal;
    set
    {
      if (this.compositionLength != 0)
        return;
      this.caretPositionInternal = value;
      this.m_IsStringPositionDirty = true;
    }
  }

  public int selectionFocusPosition
  {
    get => this.caretSelectPositionInternal;
    set
    {
      if (this.compositionLength != 0)
        return;
      this.caretSelectPositionInternal = value;
      this.m_IsStringPositionDirty = true;
    }
  }

  public int stringPosition
  {
    get => this.stringSelectPositionInternal;
    set
    {
      this.selectionStringAnchorPosition = value;
      this.selectionStringFocusPosition = value;
      this.m_IsCaretPositionDirty = true;
    }
  }

  public int selectionStringAnchorPosition
  {
    get => this.stringPositionInternal;
    set
    {
      if (this.compositionLength != 0)
        return;
      this.stringPositionInternal = value;
      this.m_IsCaretPositionDirty = true;
    }
  }

  public int selectionStringFocusPosition
  {
    get => this.stringSelectPositionInternal;
    set
    {
      if (this.compositionLength != 0)
        return;
      this.stringSelectPositionInternal = value;
      this.m_IsCaretPositionDirty = true;
    }
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    if (this.m_Text == null)
      this.m_Text = string.Empty;
    if (this.GetComponent<ILayoutController>() != null)
    {
      this.m_IsDrivenByLayoutComponents = true;
      this.m_LayoutGroup = this.GetComponent<LayoutGroup>();
    }
    else
      this.m_IsDrivenByLayoutComponents = false;
    if (Application.isPlaying && (UnityEngine.Object) this.m_CachedInputRenderer == (UnityEngine.Object) null && (UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null)
    {
      GameObject gameObject = new GameObject("Caret", new System.Type[1]
      {
        typeof (TMP_SelectionCaret)
      });
      gameObject.hideFlags = HideFlags.DontSave;
      gameObject.transform.SetParent(this.m_TextComponent.transform.parent);
      gameObject.transform.SetAsFirstSibling();
      gameObject.layer = this.gameObject.layer;
      this.caretRectTrans = gameObject.GetComponent<RectTransform>();
      this.m_CachedInputRenderer = gameObject.GetComponent<CanvasRenderer>();
      this.m_CachedInputRenderer.SetMaterial(Graphic.defaultGraphicMaterial, (Texture) Texture2D.whiteTexture);
      gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
      this.AssignPositioningIfNeeded();
    }
    this.m_RectTransform = this.GetComponent<RectTransform>();
    IScrollHandler[] componentsInParent = this.GetComponentsInParent<IScrollHandler>();
    if (componentsInParent.Length > 1)
      this.m_IScrollHandlerParent = (IScrollHandler) (componentsInParent[1] as ScrollRect);
    if ((UnityEngine.Object) this.m_TextViewport != (UnityEngine.Object) null)
    {
      this.m_TextViewportRectMask = this.m_TextViewport.GetComponent<RectMask2D>();
      this.UpdateMaskRegions();
    }
    if ((UnityEngine.Object) this.m_CachedInputRenderer != (UnityEngine.Object) null)
      this.m_CachedInputRenderer.SetMaterial(Graphic.defaultGraphicMaterial, (Texture) Texture2D.whiteTexture);
    if ((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null)
    {
      this.m_TextComponent.RegisterDirtyVerticesCallback(new UnityAction(this.MarkGeometryAsDirty));
      this.m_TextComponent.RegisterDirtyVerticesCallback(new UnityAction(this.UpdateLabel));
      if ((UnityEngine.Object) this.m_VerticalScrollbar != (UnityEngine.Object) null)
        this.m_VerticalScrollbar.onValueChanged.AddListener(new UnityAction<float>(this.OnScrollbarValueChange));
      this.UpdateLabel();
    }
    TMPro_EventManager.TEXT_CHANGED_EVENT.Add(new Action<UnityEngine.Object>(this.ON_TEXT_CHANGED));
  }

  protected override void OnDisable()
  {
    this.m_BlinkCoroutine = (Coroutine) null;
    this.DeactivateInputField();
    if ((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null)
    {
      this.m_TextComponent.UnregisterDirtyVerticesCallback(new UnityAction(this.MarkGeometryAsDirty));
      this.m_TextComponent.UnregisterDirtyVerticesCallback(new UnityAction(this.UpdateLabel));
      if ((UnityEngine.Object) this.m_VerticalScrollbar != (UnityEngine.Object) null)
        this.m_VerticalScrollbar.onValueChanged.RemoveListener(new UnityAction<float>(this.OnScrollbarValueChange));
    }
    CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild((ICanvasElement) this);
    if ((UnityEngine.Object) this.m_CachedInputRenderer != (UnityEngine.Object) null)
      this.m_CachedInputRenderer.Clear();
    if ((UnityEngine.Object) this.m_Mesh != (UnityEngine.Object) null)
      UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.m_Mesh);
    this.m_Mesh = (Mesh) null;
    TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(new Action<UnityEngine.Object>(this.ON_TEXT_CHANGED));
    base.OnDisable();
  }

  private void ON_TEXT_CHANGED(UnityEngine.Object obj)
  {
    if (!(obj == (UnityEngine.Object) this.m_TextComponent))
      return;
    if (Application.isPlaying && this.compositionLength == 0)
    {
      this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
      this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    }
    if (!(bool) (UnityEngine.Object) this.m_VerticalScrollbar)
      return;
    this.UpdateScrollbar();
  }

  private IEnumerator CaretBlink()
  {
    this.m_CaretVisible = true;
    yield return (object) null;
    while ((this.isFocused || this.m_SelectionStillActive) && (double) this.m_CaretBlinkRate > 0.0)
    {
      float num = 1f / this.m_CaretBlinkRate;
      bool flag = ((double) Time.unscaledTime - (double) this.m_BlinkStartTime) % (double) num < (double) num / 2.0;
      if (this.m_CaretVisible != flag)
      {
        this.m_CaretVisible = flag;
        if (!this.hasSelection)
          this.MarkGeometryAsDirty();
      }
      yield return (object) null;
    }
    this.m_BlinkCoroutine = (Coroutine) null;
  }

  private void SetCaretVisible()
  {
    if (!this.m_AllowInput)
      return;
    this.m_CaretVisible = true;
    this.m_BlinkStartTime = Time.unscaledTime;
    this.SetCaretActive();
  }

  private void SetCaretActive()
  {
    if (!this.m_AllowInput)
      return;
    if ((double) this.m_CaretBlinkRate > 0.0)
    {
      if (this.m_BlinkCoroutine != null)
        return;
      this.m_BlinkCoroutine = this.StartCoroutine(this.CaretBlink());
    }
    else
      this.m_CaretVisible = true;
  }

  protected void OnFocus()
  {
    if (!this.m_OnFocusSelectAll)
      return;
    this.SelectAll();
  }

  protected void SelectAll()
  {
    this.m_isSelectAll = true;
    this.stringPositionInternal = this.text.Length;
    this.stringSelectPositionInternal = 0;
  }

  public void MoveTextEnd(bool shift)
  {
    if (this.m_isRichTextEditingAllowed)
    {
      int length = this.text.Length;
      if (shift)
      {
        this.stringSelectPositionInternal = length;
      }
      else
      {
        this.stringPositionInternal = length;
        this.stringSelectPositionInternal = this.stringPositionInternal;
      }
    }
    else
    {
      int caretPosition = this.m_TextComponent.textInfo.characterCount - 1;
      if (shift)
      {
        this.caretSelectPositionInternal = caretPosition;
        this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(caretPosition);
      }
      else
      {
        this.caretPositionInternal = this.caretSelectPositionInternal = caretPosition;
        this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(caretPosition);
      }
    }
    this.UpdateLabel();
  }

  public void MoveTextStart(bool shift)
  {
    if (this.m_isRichTextEditingAllowed)
    {
      int num = 0;
      if (shift)
      {
        this.stringSelectPositionInternal = num;
      }
      else
      {
        this.stringPositionInternal = num;
        this.stringSelectPositionInternal = this.stringPositionInternal;
      }
    }
    else
    {
      int caretPosition = 0;
      if (shift)
      {
        this.caretSelectPositionInternal = caretPosition;
        this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(caretPosition);
      }
      else
      {
        this.caretPositionInternal = this.caretSelectPositionInternal = caretPosition;
        this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(caretPosition);
      }
    }
    this.UpdateLabel();
  }

  public void MoveToEndOfLine(bool shift, bool ctrl)
  {
    int lineNumber = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].lineNumber;
    int index1 = ctrl ? this.m_TextComponent.textInfo.characterCount - 1 : this.m_TextComponent.textInfo.lineInfo[lineNumber].lastCharacterIndex;
    int index2 = this.m_TextComponent.textInfo.characterInfo[index1].index;
    if (shift)
    {
      this.stringSelectPositionInternal = index2;
      this.caretSelectPositionInternal = index1;
    }
    else
    {
      this.stringPositionInternal = index2;
      this.stringSelectPositionInternal = this.stringPositionInternal;
      this.caretSelectPositionInternal = this.caretPositionInternal = index1;
    }
    this.UpdateLabel();
  }

  public void MoveToStartOfLine(bool shift, bool ctrl)
  {
    int lineNumber = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].lineNumber;
    int firstCharacterIndex = ctrl ? 0 : this.m_TextComponent.textInfo.lineInfo[lineNumber].firstCharacterIndex;
    int num = 0;
    if (firstCharacterIndex > 0)
      num = this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex - 1].index + this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex - 1].stringLength;
    if (shift)
    {
      this.stringSelectPositionInternal = num;
      this.caretSelectPositionInternal = firstCharacterIndex;
    }
    else
    {
      this.stringPositionInternal = num;
      this.stringSelectPositionInternal = this.stringPositionInternal;
      this.caretSelectPositionInternal = this.caretPositionInternal = firstCharacterIndex;
    }
    this.UpdateLabel();
  }

  private static string clipboard
  {
    get => GUIUtility.systemCopyBuffer;
    set => GUIUtility.systemCopyBuffer = value;
  }

  private bool InPlaceEditing()
  {
    return this.m_TouchKeyboardAllowsInPlaceEditing || TouchScreenKeyboard.isSupported && (Application.platform == RuntimePlatform.MetroPlayerX86 || Application.platform == RuntimePlatform.MetroPlayerX64 || Application.platform == RuntimePlatform.MetroPlayerARM) || TouchScreenKeyboard.isSupported && this.shouldHideSoftKeyboard || !TouchScreenKeyboard.isSupported || this.shouldHideSoftKeyboard || this.shouldHideMobileInput;
  }

  private void UpdateStringPositionFromKeyboard()
  {
    RangeInt selection = this.m_SoftKeyboard.selection;
    int start = selection.start;
    int end = selection.end;
    bool flag = false;
    if (this.stringPositionInternal != start)
    {
      flag = true;
      this.stringPositionInternal = start;
      this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
    }
    if (this.stringSelectPositionInternal != end)
    {
      this.stringSelectPositionInternal = end;
      flag = true;
      this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    }
    if (!flag)
      return;
    this.m_BlinkStartTime = Time.unscaledTime;
    this.UpdateLabel();
  }

  protected virtual void LateUpdate()
  {
    if (this.m_ShouldActivateNextUpdate)
    {
      if (!this.isFocused)
      {
        this.ActivateInputFieldInternal();
        this.m_ShouldActivateNextUpdate = false;
        return;
      }
      this.m_ShouldActivateNextUpdate = false;
    }
    if (!this.isFocused && this.m_SelectionStillActive)
    {
      GameObject selectedGameObject = (UnityEngine.Object) EventSystem.current != (UnityEngine.Object) null ? EventSystem.current.currentSelectedGameObject : (GameObject) null;
      if ((UnityEngine.Object) selectedGameObject == (UnityEngine.Object) null && this.m_ResetOnDeActivation)
      {
        this.ReleaseSelection();
        return;
      }
      if ((UnityEngine.Object) selectedGameObject != (UnityEngine.Object) null && (UnityEngine.Object) selectedGameObject != (UnityEngine.Object) this.gameObject)
      {
        if ((UnityEngine.Object) selectedGameObject == (UnityEngine.Object) this.m_PreviouslySelectedObject)
          return;
        this.m_PreviouslySelectedObject = selectedGameObject;
        if ((bool) (UnityEngine.Object) this.m_VerticalScrollbar && (UnityEngine.Object) selectedGameObject == (UnityEngine.Object) this.m_VerticalScrollbar.gameObject)
          return;
        if (this.m_ResetOnDeActivation)
        {
          this.ReleaseSelection();
          return;
        }
        if (!((UnityEngine.Object) selectedGameObject.GetComponent<TMP_InputField>() != (UnityEngine.Object) null))
          return;
        this.ReleaseSelection();
        return;
      }
      if (Input.GetKeyDown(KeyCode.Mouse0))
      {
        bool flag = false;
        float unscaledTime = Time.unscaledTime;
        if ((double) this.m_KeyDownStartTime + (double) this.m_DoubleClickDelay > (double) unscaledTime)
          flag = true;
        this.m_KeyDownStartTime = unscaledTime;
        if (flag)
        {
          this.ReleaseSelection();
          return;
        }
      }
    }
    this.UpdateMaskRegions();
    if (this.InPlaceEditing() && this.isKeyboardUsingEvents() || !this.isFocused)
      return;
    this.AssignPositioningIfNeeded();
    if (this.m_SoftKeyboard == null || this.m_SoftKeyboard.status != TouchScreenKeyboard.Status.Visible)
    {
      if (this.m_SoftKeyboard != null)
      {
        if (!this.m_ReadOnly)
          this.text = this.m_SoftKeyboard.text;
        if (this.m_SoftKeyboard.status == TouchScreenKeyboard.Status.LostFocus)
          this.SendTouchScreenKeyboardStatusChanged();
        if (this.m_SoftKeyboard.status == TouchScreenKeyboard.Status.Canceled)
        {
          this.m_ReleaseSelection = true;
          this.m_WasCanceled = true;
          this.SendTouchScreenKeyboardStatusChanged();
        }
        if (this.m_SoftKeyboard.status == TouchScreenKeyboard.Status.Done)
        {
          this.m_ReleaseSelection = true;
          this.OnSubmit((BaseEventData) null);
          this.SendTouchScreenKeyboardStatusChanged();
        }
      }
      this.OnDeselect((BaseEventData) null);
    }
    else
    {
      string text = this.m_SoftKeyboard.text;
      if (this.m_Text != text)
      {
        if (this.m_ReadOnly)
        {
          this.m_SoftKeyboard.text = this.m_Text;
        }
        else
        {
          this.m_Text = "";
          for (int index = 0; index < text.Length; ++index)
          {
            char ch = text[index];
            switch (ch)
            {
              case '\u0003':
              case '\r':
                ch = '\n';
                break;
            }
            if (this.onValidateInput != null)
              ch = this.onValidateInput(this.m_Text, this.m_Text.Length, ch);
            else if (this.characterValidation != SunHavenInputField.CharacterValidation.None)
              ch = this.Validate(this.m_Text, this.m_Text.Length, ch);
            if (this.lineType == SunHavenInputField.LineType.MultiLineSubmit && ch == '\n')
            {
              this.m_SoftKeyboard.text = this.m_Text;
              this.OnSubmit((BaseEventData) null);
              this.OnDeselect((BaseEventData) null);
              return;
            }
            if (ch != char.MinValue)
              this.m_Text += ch.ToString();
          }
          if (this.characterLimit > 0 && this.m_Text.Length > this.characterLimit)
            this.m_Text = this.m_Text.Substring(0, this.characterLimit);
          this.UpdateStringPositionFromKeyboard();
          if (this.m_Text != text)
            this.m_SoftKeyboard.text = this.m_Text;
          this.SendOnValueChangedAndUpdateLabel();
        }
      }
      else if (this.m_HideMobileInput && Application.platform == RuntimePlatform.Android)
        this.UpdateStringPositionFromKeyboard();
      if (this.m_SoftKeyboard == null || this.m_SoftKeyboard.status == TouchScreenKeyboard.Status.Visible)
        return;
      if (this.m_SoftKeyboard.status == TouchScreenKeyboard.Status.Canceled)
        this.m_WasCanceled = true;
      this.OnDeselect((BaseEventData) null);
    }
  }

  private bool MayDrag(PointerEventData eventData)
  {
    if (!this.IsActive() || !this.IsInteractable() || eventData.button != PointerEventData.InputButton.Left || !((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null))
      return false;
    return this.m_SoftKeyboard == null || this.shouldHideSoftKeyboard || this.shouldHideMobileInput;
  }

  public virtual void OnBeginDrag(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    this.m_UpdateDrag = true;
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    CaretPosition cursor;
    int indexFromPosition = TMP_TextUtilities.GetCursorIndexFromPosition(this.m_TextComponent, (Vector3) eventData.position, eventData.pressEventCamera, out cursor);
    if (this.m_isRichTextEditingAllowed)
    {
      switch (cursor)
      {
        case CaretPosition.Left:
          this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index;
          break;
        case CaretPosition.Right:
          this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition].stringLength;
          break;
      }
    }
    else
    {
      switch (cursor)
      {
        case CaretPosition.Left:
          this.stringSelectPositionInternal = indexFromPosition == 0 ? this.m_TextComponent.textInfo.characterInfo[0].index : this.m_TextComponent.textInfo.characterInfo[indexFromPosition - 1].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition - 1].stringLength;
          break;
        case CaretPosition.Right:
          this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition].stringLength;
          break;
      }
    }
    this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    this.MarkGeometryAsDirty();
    this.m_DragPositionOutOfBounds = !RectTransformUtility.RectangleContainsScreenPoint(this.textViewport, eventData.position, eventData.pressEventCamera);
    if (this.m_DragPositionOutOfBounds && this.m_DragCoroutine == null)
      this.m_DragCoroutine = this.StartCoroutine(this.MouseDragOutsideRect(eventData));
    eventData.Use();
  }

  private IEnumerator MouseDragOutsideRect(PointerEventData eventData)
  {
    while (this.m_UpdateDrag && this.m_DragPositionOutOfBounds)
    {
      Vector2 localPoint;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(this.textViewport, eventData.position, eventData.pressEventCamera, out localPoint);
      Rect rect = this.textViewport.rect;
      if (this.multiLine)
      {
        if ((double) localPoint.y > (double) rect.yMax)
          this.MoveUp(true, true);
        else if ((double) localPoint.y < (double) rect.yMin)
          this.MoveDown(true, true);
      }
      else if ((double) localPoint.x < (double) rect.xMin)
        this.MoveLeft(true, false);
      else if ((double) localPoint.x > (double) rect.xMax)
        this.MoveRight(true, false);
      this.UpdateLabel();
      float time = this.multiLine ? 0.1f : 0.05f;
      if (this.m_WaitForSecondsRealtime == null)
        this.m_WaitForSecondsRealtime = new WaitForSecondsRealtime(time);
      else
        this.m_WaitForSecondsRealtime.waitTime = time;
      yield return (object) this.m_WaitForSecondsRealtime;
    }
    this.m_DragCoroutine = (Coroutine) null;
  }

  public virtual void OnEndDrag(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    this.m_UpdateDrag = false;
  }

  public override void OnPointerDown(PointerEventData eventData)
  {
    if (!this.MayDrag(eventData))
      return;
    EventSystem.current.SetSelectedGameObject(this.gameObject, (BaseEventData) eventData);
    bool allowInput = this.m_AllowInput;
    base.OnPointerDown(eventData);
    if (!this.InPlaceEditing() && (this.m_SoftKeyboard == null || !this.m_SoftKeyboard.active))
    {
      this.OnSelect((BaseEventData) eventData);
    }
    else
    {
      bool flag1 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
      bool flag2 = false;
      float unscaledTime = Time.unscaledTime;
      if ((double) this.m_PointerDownClickStartTime + (double) this.m_DoubleClickDelay > (double) unscaledTime)
        flag2 = true;
      this.m_PointerDownClickStartTime = unscaledTime;
      if (allowInput || !this.m_OnFocusSelectAll)
      {
        CaretPosition cursor;
        int indexFromPosition = TMP_TextUtilities.GetCursorIndexFromPosition(this.m_TextComponent, (Vector3) eventData.position, eventData.pressEventCamera, out cursor);
        if (flag1)
        {
          if (this.m_isRichTextEditingAllowed)
          {
            switch (cursor)
            {
              case CaretPosition.Left:
                this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index;
                break;
              case CaretPosition.Right:
                this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition].stringLength;
                break;
            }
          }
          else
          {
            switch (cursor)
            {
              case CaretPosition.Left:
                this.stringSelectPositionInternal = indexFromPosition == 0 ? this.m_TextComponent.textInfo.characterInfo[0].index : this.m_TextComponent.textInfo.characterInfo[indexFromPosition - 1].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition - 1].stringLength;
                break;
              case CaretPosition.Right:
                this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition].stringLength;
                break;
            }
          }
        }
        else if (this.m_isRichTextEditingAllowed)
        {
          switch (cursor)
          {
            case CaretPosition.Left:
              this.stringPositionInternal = this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index;
              break;
            case CaretPosition.Right:
              this.stringPositionInternal = this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition].stringLength;
              break;
          }
        }
        else
        {
          switch (cursor)
          {
            case CaretPosition.Left:
              this.stringPositionInternal = this.stringSelectPositionInternal = indexFromPosition == 0 ? this.m_TextComponent.textInfo.characterInfo[0].index : this.m_TextComponent.textInfo.characterInfo[indexFromPosition - 1].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition - 1].stringLength;
              break;
            case CaretPosition.Right:
              this.stringPositionInternal = this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index + this.m_TextComponent.textInfo.characterInfo[indexFromPosition].stringLength;
              break;
          }
        }
        if (flag2)
        {
          int intersectingWord = TMP_TextUtilities.FindIntersectingWord(this.m_TextComponent, (Vector3) eventData.position, eventData.pressEventCamera);
          if (intersectingWord != -1)
          {
            this.caretPositionInternal = this.m_TextComponent.textInfo.wordInfo[intersectingWord].firstCharacterIndex;
            this.caretSelectPositionInternal = this.m_TextComponent.textInfo.wordInfo[intersectingWord].lastCharacterIndex + 1;
            this.stringPositionInternal = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].index;
            this.stringSelectPositionInternal = this.m_TextComponent.textInfo.characterInfo[this.caretSelectPositionInternal - 1].index + this.m_TextComponent.textInfo.characterInfo[this.caretSelectPositionInternal - 1].stringLength;
          }
          else
          {
            this.caretPositionInternal = indexFromPosition;
            this.caretSelectPositionInternal = this.caretPositionInternal + 1;
            this.stringPositionInternal = this.m_TextComponent.textInfo.characterInfo[indexFromPosition].index;
            this.stringSelectPositionInternal = this.stringPositionInternal + this.m_TextComponent.textInfo.characterInfo[indexFromPosition].stringLength;
          }
        }
        else
          this.caretPositionInternal = this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
        this.m_isSelectAll = false;
      }
      this.UpdateLabel();
      eventData.Use();
    }
  }

  protected SunHavenInputField.EditState KeyPressed(Event evt)
  {
    EventModifiers modifiers = evt.modifiers;
    bool ctrl = SystemInfo.operatingSystemFamily == OperatingSystemFamily.MacOSX ? (modifiers & EventModifiers.Command) != 0 : (modifiers & EventModifiers.Control) != 0;
    bool shift = (modifiers & EventModifiers.Shift) != 0;
    bool flag1 = (modifiers & EventModifiers.Alt) != 0;
    bool flag2 = ctrl && !flag1 && !shift;
    switch (evt.keyCode)
    {
      case KeyCode.Backspace:
        this.Backspace();
        return SunHavenInputField.EditState.Continue;
      case KeyCode.Return:
      case KeyCode.KeypadEnter:
        if (this.lineType != SunHavenInputField.LineType.MultiLineNewline)
        {
          this.m_ReleaseSelection = true;
          return SunHavenInputField.EditState.Finish;
        }
        break;
      case KeyCode.Escape:
        this.m_ReleaseSelection = true;
        this.m_WasCanceled = true;
        return SunHavenInputField.EditState.Finish;
      case KeyCode.A:
        if (flag2)
        {
          this.SelectAll();
          return SunHavenInputField.EditState.Continue;
        }
        break;
      case KeyCode.C:
        if (flag2)
        {
          SunHavenInputField.clipboard = this.inputType == SunHavenInputField.InputType.Password ? "" : this.GetSelectedString();
          return SunHavenInputField.EditState.Continue;
        }
        break;
      case KeyCode.V:
        if (flag2)
        {
          this.Append(SunHavenInputField.clipboard);
          return SunHavenInputField.EditState.Continue;
        }
        break;
      case KeyCode.X:
        if (flag2)
        {
          SunHavenInputField.clipboard = this.inputType == SunHavenInputField.InputType.Password ? "" : this.GetSelectedString();
          this.Delete();
          this.UpdateTouchKeyboardFromEditChanges();
          this.SendOnValueChangedAndUpdateLabel();
          return SunHavenInputField.EditState.Continue;
        }
        break;
      case KeyCode.Delete:
        this.DeleteKey();
        return SunHavenInputField.EditState.Continue;
      case KeyCode.UpArrow:
        this.MoveUp(shift);
        return SunHavenInputField.EditState.Continue;
      case KeyCode.DownArrow:
        this.MoveDown(shift);
        return SunHavenInputField.EditState.Continue;
      case KeyCode.RightArrow:
        this.MoveRight(shift, ctrl);
        return SunHavenInputField.EditState.Continue;
      case KeyCode.LeftArrow:
        this.MoveLeft(shift, ctrl);
        return SunHavenInputField.EditState.Continue;
      case KeyCode.Home:
        this.MoveToStartOfLine(shift, ctrl);
        return SunHavenInputField.EditState.Continue;
      case KeyCode.End:
        this.MoveToEndOfLine(shift, ctrl);
        return SunHavenInputField.EditState.Continue;
      case KeyCode.PageUp:
        this.MovePageUp(shift);
        return SunHavenInputField.EditState.Continue;
      case KeyCode.PageDown:
        this.MovePageDown(shift);
        return SunHavenInputField.EditState.Continue;
    }
    char ch = evt.character;
    if (!this.multiLine && (ch == '\t' || ch == '\r' || ch == '\n'))
      return SunHavenInputField.EditState.Continue;
    if (ch == '\r' || ch == '\u0003')
      ch = '\n';
    if (shift && ch == '\n')
      ch = '\v';
    if (this.IsValidChar(ch))
      this.Append(ch);
    if (ch == char.MinValue && this.compositionLength > 0)
      this.UpdateLabel();
    return SunHavenInputField.EditState.Continue;
  }

  protected virtual bool IsValidChar(char c)
  {
    if (c == char.MinValue || c == '\u007F')
      return false;
    if (c != '\t')
      ;
    return true;
  }

  public void ProcessEvent(Event e)
  {
    int num = (int) this.KeyPressed(e);
  }

  public virtual void OnUpdateSelected(BaseEventData eventData)
  {
    if (!this.isFocused)
      return;
    bool flag = false;
    while (Event.PopEvent(this.m_ProcessingEvent))
    {
      switch (this.m_ProcessingEvent.rawType)
      {
        case EventType.KeyDown:
          flag = true;
          if (!this.m_IsCompositionActive || this.compositionLength != 0 || this.m_ProcessingEvent.character != char.MinValue || this.m_ProcessingEvent.modifiers != EventModifiers.None)
          {
            if (this.KeyPressed(this.m_ProcessingEvent) == SunHavenInputField.EditState.Finish)
            {
              if (!this.m_WasCanceled)
                this.SendOnSubmit();
              this.DeactivateInputField();
              continue;
            }
            this.m_IsTextComponentUpdateRequired = true;
            this.UpdateLabel();
            continue;
          }
          continue;
        case EventType.ValidateCommand:
        case EventType.ExecuteCommand:
          if (this.m_ProcessingEvent.commandName == "SelectAll")
          {
            this.SelectAll();
            flag = true;
            continue;
          }
          continue;
        default:
          continue;
      }
    }
    if (flag)
      this.UpdateLabel();
    eventData.Use();
  }

  public virtual void OnScroll(PointerEventData eventData)
  {
    if (this.m_LineType == SunHavenInputField.LineType.SingleLine)
    {
      if (this.m_IScrollHandlerParent == null)
        return;
      this.m_IScrollHandlerParent.OnScroll(eventData);
    }
    else
    {
      if ((double) this.m_TextComponent.preferredHeight < (double) this.m_TextViewport.rect.height)
        return;
      float num = -eventData.scrollDelta.y;
      this.m_ScrollPosition = this.GetScrollPositionRelativeToViewport();
      this.m_ScrollPosition += 1f / (float) this.m_TextComponent.textInfo.lineCount * num * this.m_ScrollSensitivity;
      this.m_ScrollPosition = Mathf.Clamp01(this.m_ScrollPosition);
      this.AdjustTextPositionRelativeToViewport(this.m_ScrollPosition);
      if (!(bool) (UnityEngine.Object) this.m_VerticalScrollbar)
        return;
      this.m_VerticalScrollbar.value = this.m_ScrollPosition;
    }
  }

  private float GetScrollPositionRelativeToViewport()
  {
    Rect rect = this.m_TextViewport.rect;
    return (float) (int) (((double) this.m_TextComponent.textInfo.lineInfo[0].ascender - (double) rect.yMax + (double) this.m_TextComponent.rectTransform.anchoredPosition.y) / ((double) this.m_TextComponent.preferredHeight - (double) rect.height) * 1000.0 + 0.5) / 1000f;
  }

  private string GetSelectedString()
  {
    if (!this.hasSelection)
      return "";
    int startIndex = this.stringPositionInternal;
    int num1 = this.stringSelectPositionInternal;
    if (startIndex > num1)
    {
      int num2 = startIndex;
      startIndex = num1;
      num1 = num2;
    }
    return this.text.Substring(startIndex, num1 - startIndex);
  }

  private int FindNextWordBegin()
  {
    if (this.stringSelectPositionInternal + 1 >= this.text.Length)
      return this.text.Length;
    int num = this.text.IndexOfAny(SunHavenInputField.kSeparators, this.stringSelectPositionInternal + 1);
    return num != -1 ? num + 1 : this.text.Length;
  }

  private void MoveRight(bool shift, bool ctrl)
  {
    if (this.hasSelection && !shift)
    {
      this.stringPositionInternal = this.stringSelectPositionInternal = Mathf.Max(this.stringPositionInternal, this.stringSelectPositionInternal);
      this.caretPositionInternal = this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    }
    else
    {
      int num = !ctrl ? (!this.m_isRichTextEditingAllowed ? this.m_TextComponent.textInfo.characterInfo[this.caretSelectPositionInternal].index + this.m_TextComponent.textInfo.characterInfo[this.caretSelectPositionInternal].stringLength : (this.stringSelectPositionInternal >= this.text.Length || !char.IsHighSurrogate(this.text[this.stringSelectPositionInternal]) ? this.stringSelectPositionInternal + 1 : this.stringSelectPositionInternal + 2)) : this.FindNextWordBegin();
      if (shift)
      {
        this.stringSelectPositionInternal = num;
        this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
      else
      {
        this.stringSelectPositionInternal = this.stringPositionInternal = num;
        if (this.stringPositionInternal < this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].index + this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].stringLength)
          return;
        this.caretSelectPositionInternal = this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
    }
  }

  private int FindPrevWordBegin()
  {
    if (this.stringSelectPositionInternal - 2 < 0)
      return 0;
    int num = this.text.LastIndexOfAny(SunHavenInputField.kSeparators, this.stringSelectPositionInternal - 2);
    return num != -1 ? num + 1 : 0;
  }

  private void MoveLeft(bool shift, bool ctrl)
  {
    if (this.hasSelection && !shift)
    {
      this.stringPositionInternal = this.stringSelectPositionInternal = Mathf.Min(this.stringPositionInternal, this.stringSelectPositionInternal);
      this.caretPositionInternal = this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    }
    else
    {
      int num = !ctrl ? (!this.m_isRichTextEditingAllowed ? (this.caretSelectPositionInternal < 1 ? this.m_TextComponent.textInfo.characterInfo[0].index : this.m_TextComponent.textInfo.characterInfo[this.caretSelectPositionInternal - 1].index) : (this.stringSelectPositionInternal <= 0 || !char.IsLowSurrogate(this.text[this.stringSelectPositionInternal - 1]) ? this.stringSelectPositionInternal - 1 : this.stringSelectPositionInternal - 2)) : this.FindPrevWordBegin();
      if (shift)
      {
        this.stringSelectPositionInternal = num;
        this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
      else
      {
        this.stringSelectPositionInternal = this.stringPositionInternal = num;
        if (this.caretPositionInternal <= 0 || this.stringPositionInternal > this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal - 1].index)
          return;
        this.caretSelectPositionInternal = this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
      }
    }
  }

  private int LineUpCharacterPosition(int originalPos, bool goToFirstChar)
  {
    if (originalPos >= this.m_TextComponent.textInfo.characterCount)
      --originalPos;
    TMP_CharacterInfo tmpCharacterInfo1 = this.m_TextComponent.textInfo.characterInfo[originalPos];
    int lineNumber = tmpCharacterInfo1.lineNumber;
    if (lineNumber - 1 < 0)
      return !goToFirstChar ? originalPos : 0;
    int num1 = this.m_TextComponent.textInfo.lineInfo[lineNumber].firstCharacterIndex - 1;
    int num2 = -1;
    float num3 = (float) short.MaxValue;
    float num4 = 0.0f;
    for (int firstCharacterIndex = this.m_TextComponent.textInfo.lineInfo[lineNumber - 1].firstCharacterIndex; firstCharacterIndex < num1; ++firstCharacterIndex)
    {
      TMP_CharacterInfo tmpCharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex];
      float f = tmpCharacterInfo1.origin - tmpCharacterInfo2.origin;
      float num5 = f / (tmpCharacterInfo2.xAdvance - tmpCharacterInfo2.origin);
      if ((double) num5 >= 0.0 && (double) num5 <= 1.0)
        return (double) num5 < 0.5 ? firstCharacterIndex : firstCharacterIndex + 1;
      float num6 = Mathf.Abs(f);
      if ((double) num6 < (double) num3)
      {
        num2 = firstCharacterIndex;
        num3 = num6;
        num4 = num5;
      }
    }
    if (num2 == -1)
      return num1;
    return (double) num4 < 0.5 ? num2 : num2 + 1;
  }

  private int LineDownCharacterPosition(int originalPos, bool goToLastChar)
  {
    if (originalPos >= this.m_TextComponent.textInfo.characterCount)
      return this.m_TextComponent.textInfo.characterCount - 1;
    TMP_CharacterInfo tmpCharacterInfo1 = this.m_TextComponent.textInfo.characterInfo[originalPos];
    int lineNumber = tmpCharacterInfo1.lineNumber;
    if (lineNumber + 1 >= this.m_TextComponent.textInfo.lineCount)
      return !goToLastChar ? originalPos : this.m_TextComponent.textInfo.characterCount - 1;
    int lastCharacterIndex = this.m_TextComponent.textInfo.lineInfo[lineNumber + 1].lastCharacterIndex;
    int num1 = -1;
    float num2 = (float) short.MaxValue;
    float num3 = 0.0f;
    for (int firstCharacterIndex = this.m_TextComponent.textInfo.lineInfo[lineNumber + 1].firstCharacterIndex; firstCharacterIndex < lastCharacterIndex; ++firstCharacterIndex)
    {
      TMP_CharacterInfo tmpCharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex];
      float f = tmpCharacterInfo1.origin - tmpCharacterInfo2.origin;
      float num4 = f / (tmpCharacterInfo2.xAdvance - tmpCharacterInfo2.origin);
      if ((double) num4 >= 0.0 && (double) num4 <= 1.0)
        return (double) num4 < 0.5 ? firstCharacterIndex : firstCharacterIndex + 1;
      float num5 = Mathf.Abs(f);
      if ((double) num5 < (double) num2)
      {
        num1 = firstCharacterIndex;
        num2 = num5;
        num3 = num4;
      }
    }
    if (num1 == -1)
      return lastCharacterIndex;
    return (double) num3 < 0.5 ? num1 : num1 + 1;
  }

  private int PageUpCharacterPosition(int originalPos, bool goToFirstChar)
  {
    if (originalPos >= this.m_TextComponent.textInfo.characterCount)
      --originalPos;
    TMP_CharacterInfo tmpCharacterInfo1 = this.m_TextComponent.textInfo.characterInfo[originalPos];
    int lineNumber = tmpCharacterInfo1.lineNumber;
    if (lineNumber - 1 < 0)
      return !goToFirstChar ? originalPos : 0;
    float height = this.m_TextViewport.rect.height;
    int index = lineNumber - 1;
    while (index > 0 && (double) this.m_TextComponent.textInfo.lineInfo[index].baseline <= (double) this.m_TextComponent.textInfo.lineInfo[lineNumber].baseline + (double) height)
      --index;
    int lastCharacterIndex = this.m_TextComponent.textInfo.lineInfo[index].lastCharacterIndex;
    int num1 = -1;
    float num2 = (float) short.MaxValue;
    float num3 = 0.0f;
    for (int firstCharacterIndex = this.m_TextComponent.textInfo.lineInfo[index].firstCharacterIndex; firstCharacterIndex < lastCharacterIndex; ++firstCharacterIndex)
    {
      TMP_CharacterInfo tmpCharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex];
      float f = tmpCharacterInfo1.origin - tmpCharacterInfo2.origin;
      float num4 = f / (tmpCharacterInfo2.xAdvance - tmpCharacterInfo2.origin);
      if ((double) num4 >= 0.0 && (double) num4 <= 1.0)
        return (double) num4 < 0.5 ? firstCharacterIndex : firstCharacterIndex + 1;
      float num5 = Mathf.Abs(f);
      if ((double) num5 < (double) num2)
      {
        num1 = firstCharacterIndex;
        num2 = num5;
        num3 = num4;
      }
    }
    if (num1 == -1)
      return lastCharacterIndex;
    return (double) num3 < 0.5 ? num1 : num1 + 1;
  }

  private int PageDownCharacterPosition(int originalPos, bool goToLastChar)
  {
    if (originalPos >= this.m_TextComponent.textInfo.characterCount)
      return this.m_TextComponent.textInfo.characterCount - 1;
    TMP_CharacterInfo tmpCharacterInfo1 = this.m_TextComponent.textInfo.characterInfo[originalPos];
    int lineNumber = tmpCharacterInfo1.lineNumber;
    if (lineNumber + 1 >= this.m_TextComponent.textInfo.lineCount)
      return !goToLastChar ? originalPos : this.m_TextComponent.textInfo.characterCount - 1;
    float height = this.m_TextViewport.rect.height;
    int index = lineNumber + 1;
    while (index < this.m_TextComponent.textInfo.lineCount - 1 && (double) this.m_TextComponent.textInfo.lineInfo[index].baseline >= (double) this.m_TextComponent.textInfo.lineInfo[lineNumber].baseline - (double) height)
      ++index;
    int lastCharacterIndex = this.m_TextComponent.textInfo.lineInfo[index].lastCharacterIndex;
    int num1 = -1;
    float num2 = (float) short.MaxValue;
    float num3 = 0.0f;
    for (int firstCharacterIndex = this.m_TextComponent.textInfo.lineInfo[index].firstCharacterIndex; firstCharacterIndex < lastCharacterIndex; ++firstCharacterIndex)
    {
      TMP_CharacterInfo tmpCharacterInfo2 = this.m_TextComponent.textInfo.characterInfo[firstCharacterIndex];
      float f = tmpCharacterInfo1.origin - tmpCharacterInfo2.origin;
      float num4 = f / (tmpCharacterInfo2.xAdvance - tmpCharacterInfo2.origin);
      if ((double) num4 >= 0.0 && (double) num4 <= 1.0)
        return (double) num4 < 0.5 ? firstCharacterIndex : firstCharacterIndex + 1;
      float num5 = Mathf.Abs(f);
      if ((double) num5 < (double) num2)
      {
        num1 = firstCharacterIndex;
        num2 = num5;
        num3 = num4;
      }
    }
    if (num1 == -1)
      return lastCharacterIndex;
    return (double) num3 < 0.5 ? num1 : num1 + 1;
  }

  private void MoveDown(bool shift) => this.MoveDown(shift, true);

  private void MoveDown(bool shift, bool goToLastChar)
  {
    if (this.hasSelection && !shift)
      this.caretPositionInternal = this.caretSelectPositionInternal = Mathf.Max(this.caretPositionInternal, this.caretSelectPositionInternal);
    int num = this.multiLine ? this.LineDownCharacterPosition(this.caretSelectPositionInternal, goToLastChar) : this.m_TextComponent.textInfo.characterCount - 1;
    if (shift)
    {
      this.caretSelectPositionInternal = num;
      this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    else
    {
      this.caretSelectPositionInternal = this.caretPositionInternal = num;
      this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
  }

  private void MoveUp(bool shift) => this.MoveUp(shift, true);

  private void MoveUp(bool shift, bool goToFirstChar)
  {
    if (this.hasSelection && !shift)
      this.caretPositionInternal = this.caretSelectPositionInternal = Mathf.Min(this.caretPositionInternal, this.caretSelectPositionInternal);
    int num = this.multiLine ? this.LineUpCharacterPosition(this.caretSelectPositionInternal, goToFirstChar) : 0;
    if (shift)
    {
      this.caretSelectPositionInternal = num;
      this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    else
    {
      this.caretSelectPositionInternal = this.caretPositionInternal = num;
      this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
  }

  private void MovePageUp(bool shift) => this.MovePageUp(shift, true);

  private void MovePageUp(bool shift, bool goToFirstChar)
  {
    if (this.hasSelection && !shift)
      this.caretPositionInternal = this.caretSelectPositionInternal = Mathf.Min(this.caretPositionInternal, this.caretSelectPositionInternal);
    int num1 = this.multiLine ? this.PageUpCharacterPosition(this.caretSelectPositionInternal, goToFirstChar) : 0;
    if (shift)
    {
      this.caretSelectPositionInternal = num1;
      this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    else
    {
      this.caretSelectPositionInternal = this.caretPositionInternal = num1;
      this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    if (this.m_LineType == SunHavenInputField.LineType.SingleLine)
      return;
    Rect rect = this.m_TextViewport.rect;
    float height = rect.height;
    float num2 = this.m_TextComponent.rectTransform.position.y + this.m_TextComponent.textBounds.max.y;
    double y = (double) this.m_TextViewport.position.y;
    rect = this.m_TextViewport.rect;
    double yMax = (double) rect.yMax;
    float num3 = (float) (y + yMax);
    this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(0.0f, (double) num3 > (double) num2 + (double) height ? height : num3 - num2);
    this.AssignPositioningIfNeeded();
  }

  private void MovePageDown(bool shift) => this.MovePageDown(shift, true);

  private void MovePageDown(bool shift, bool goToLastChar)
  {
    if (this.hasSelection && !shift)
      this.caretPositionInternal = this.caretSelectPositionInternal = Mathf.Max(this.caretPositionInternal, this.caretSelectPositionInternal);
    int num1 = this.multiLine ? this.PageDownCharacterPosition(this.caretSelectPositionInternal, goToLastChar) : this.m_TextComponent.textInfo.characterCount - 1;
    if (shift)
    {
      this.caretSelectPositionInternal = num1;
      this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    else
    {
      this.caretSelectPositionInternal = this.caretPositionInternal = num1;
      this.stringSelectPositionInternal = this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.caretSelectPositionInternal);
    }
    if (this.m_LineType == SunHavenInputField.LineType.SingleLine)
      return;
    Rect rect = this.m_TextViewport.rect;
    float height = rect.height;
    float num2 = this.m_TextComponent.rectTransform.position.y + this.m_TextComponent.textBounds.min.y;
    double y = (double) this.m_TextViewport.position.y;
    rect = this.m_TextViewport.rect;
    double yMin = (double) rect.yMin;
    float num3 = (float) (y + yMin);
    this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(0.0f, (double) num3 > (double) num2 + (double) height ? height : num3 - num2);
    this.AssignPositioningIfNeeded();
  }

  private void Delete()
  {
    if (this.m_ReadOnly || this.m_StringPosition == this.m_StringSelectPosition)
      return;
    if (this.m_isRichTextEditingAllowed || this.m_isSelectAll)
    {
      if (this.m_StringPosition < this.m_StringSelectPosition)
      {
        this.m_Text = this.text.Remove(this.m_StringPosition, this.m_StringSelectPosition - this.m_StringPosition);
        this.m_StringSelectPosition = this.m_StringPosition;
      }
      else
      {
        this.m_Text = this.text.Remove(this.m_StringSelectPosition, this.m_StringPosition - this.m_StringSelectPosition);
        this.m_StringPosition = this.m_StringSelectPosition;
      }
      if (!this.m_isSelectAll)
        return;
      this.m_CaretPosition = this.m_CaretSelectPosition = 0;
      this.m_isSelectAll = false;
    }
    else if (this.m_CaretPosition < this.m_CaretSelectPosition)
    {
      this.m_StringPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretPosition].index;
      this.m_StringSelectPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretSelectPosition - 1].index + this.m_TextComponent.textInfo.characterInfo[this.m_CaretSelectPosition - 1].stringLength;
      this.m_Text = this.text.Remove(this.m_StringPosition, this.m_StringSelectPosition - this.m_StringPosition);
      this.m_StringSelectPosition = this.m_StringPosition;
      this.m_CaretSelectPosition = this.m_CaretPosition;
    }
    else
    {
      this.m_StringPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretPosition - 1].index + this.m_TextComponent.textInfo.characterInfo[this.m_CaretPosition - 1].stringLength;
      this.m_StringSelectPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretSelectPosition].index;
      this.m_Text = this.text.Remove(this.m_StringSelectPosition, this.m_StringPosition - this.m_StringSelectPosition);
      this.m_StringPosition = this.m_StringSelectPosition;
      this.m_CaretPosition = this.m_CaretSelectPosition;
    }
  }

  private void DeleteKey()
  {
    if (this.m_ReadOnly)
      return;
    if (this.hasSelection)
    {
      this.m_isLastKeyBackspace = true;
      this.Delete();
      this.UpdateTouchKeyboardFromEditChanges();
      this.SendOnValueChangedAndUpdateLabel();
    }
    else if (this.m_isRichTextEditingAllowed)
    {
      if (this.stringPositionInternal >= this.text.Length)
        return;
      this.m_Text = !char.IsHighSurrogate(this.text[this.stringPositionInternal]) ? this.text.Remove(this.stringPositionInternal, 1) : this.text.Remove(this.stringPositionInternal, 2);
      this.m_isLastKeyBackspace = true;
      this.UpdateTouchKeyboardFromEditChanges();
      this.SendOnValueChangedAndUpdateLabel();
    }
    else
    {
      if (this.caretPositionInternal >= this.m_TextComponent.textInfo.characterCount - 1)
        return;
      this.m_Text = this.text.Remove(this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].index, this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].stringLength);
      this.m_isLastKeyBackspace = true;
      this.SendOnValueChangedAndUpdateLabel();
    }
  }

  private void Backspace()
  {
    if (this.m_ReadOnly)
      return;
    if (this.hasSelection)
    {
      this.m_isLastKeyBackspace = true;
      this.Delete();
      this.UpdateTouchKeyboardFromEditChanges();
      this.SendOnValueChangedAndUpdateLabel();
    }
    else if (this.m_isRichTextEditingAllowed)
    {
      if (this.stringPositionInternal <= 0)
        return;
      int count = 1;
      if (char.IsLowSurrogate(this.text[this.stringPositionInternal - 1]))
        count = 2;
      this.stringSelectPositionInternal = (this.stringPositionInternal -= count);
      this.m_Text = this.text.Remove(this.stringPositionInternal, count);
      this.caretSelectPositionInternal = --this.caretPositionInternal;
      this.m_isLastKeyBackspace = true;
      this.UpdateTouchKeyboardFromEditChanges();
      this.SendOnValueChangedAndUpdateLabel();
    }
    else
    {
      if (this.caretPositionInternal > 0)
      {
        this.m_Text = this.text.Remove(this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal - 1].index, this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal - 1].stringLength);
        this.stringSelectPositionInternal = this.stringPositionInternal = this.caretPositionInternal < 1 ? this.m_TextComponent.textInfo.characterInfo[0].index : this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal - 1].index;
        this.caretSelectPositionInternal = --this.caretPositionInternal;
      }
      this.m_isLastKeyBackspace = true;
      this.UpdateTouchKeyboardFromEditChanges();
      this.SendOnValueChangedAndUpdateLabel();
    }
  }

  protected virtual void Append(string input)
  {
    if (this.m_ReadOnly || !this.InPlaceEditing())
      return;
    int index = 0;
    for (int length = input.Length; index < length; ++index)
    {
      char input1 = input[index];
      if (input1 >= ' ' || input1 == '\t' || input1 == '\r' || input1 == '\n' || input1 == '\n')
        this.Append(input1);
    }
  }

  protected virtual void Append(char input)
  {
    if (this.m_ReadOnly || !this.InPlaceEditing())
      return;
    int num = Mathf.Min(this.stringPositionInternal, this.stringSelectPositionInternal);
    string text = this.text;
    if (this.selectionFocusPosition != this.selectionAnchorPosition)
    {
      if (this.m_isRichTextEditingAllowed || this.m_isSelectAll)
        text = this.m_StringPosition >= this.m_StringSelectPosition ? this.text.Remove(this.m_StringSelectPosition, this.m_StringPosition - this.m_StringSelectPosition) : this.text.Remove(this.m_StringPosition, this.m_StringSelectPosition - this.m_StringPosition);
      else if (this.m_CaretPosition < this.m_CaretSelectPosition)
      {
        this.m_StringPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretPosition].index;
        this.m_StringSelectPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretSelectPosition - 1].index + this.m_TextComponent.textInfo.characterInfo[this.m_CaretSelectPosition - 1].stringLength;
        text = this.text.Remove(this.m_StringPosition, this.m_StringSelectPosition - this.m_StringPosition);
      }
      else
      {
        this.m_StringPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretPosition - 1].index + this.m_TextComponent.textInfo.characterInfo[this.m_CaretPosition - 1].stringLength;
        this.m_StringSelectPosition = this.m_TextComponent.textInfo.characterInfo[this.m_CaretSelectPosition].index;
        text = this.text.Remove(this.m_StringSelectPosition, this.m_StringPosition - this.m_StringSelectPosition);
      }
    }
    if (this.onValidateInput != null)
    {
      input = this.onValidateInput(text, num, input);
    }
    else
    {
      if (this.characterValidation == SunHavenInputField.CharacterValidation.CustomValidator)
      {
        input = this.Validate(text, num, input);
        if (input == char.MinValue)
          return;
        this.SendOnValueChanged();
        this.UpdateLabel();
        return;
      }
      if (this.characterValidation != SunHavenInputField.CharacterValidation.None)
        input = this.Validate(text, num, input);
    }
    if (input == char.MinValue)
      return;
    this.Insert(input);
  }

  private void Insert(char c)
  {
    if (this.m_ReadOnly)
      return;
    string str = c.ToString();
    this.Delete();
    if (this.characterLimit > 0 && this.text.Length >= this.characterLimit)
      return;
    this.m_Text = this.text.Insert(this.m_StringPosition, str);
    if (!char.IsHighSurrogate(c))
      this.m_CaretSelectPosition = ++this.m_CaretPosition;
    this.m_StringSelectPosition = ++this.m_StringPosition;
    this.UpdateTouchKeyboardFromEditChanges();
    this.SendOnValueChanged();
  }

  private void UpdateTouchKeyboardFromEditChanges()
  {
    if (this.m_SoftKeyboard == null || !this.InPlaceEditing())
      return;
    this.m_SoftKeyboard.text = this.m_Text;
  }

  private void SendOnValueChangedAndUpdateLabel()
  {
    this.UpdateLabel();
    this.SendOnValueChanged();
  }

  private void SendOnValueChanged()
  {
    if (this.onValueChanged == null)
      return;
    this.onValueChanged.Invoke(this.text);
  }

  protected void SendOnEndEdit()
  {
    if (this.onEndEdit == null)
      return;
    this.onEndEdit.Invoke(this.m_Text);
  }

  protected void SendOnSubmit()
  {
    if (this.onSubmit == null)
      return;
    this.onSubmit.Invoke(this.m_Text);
  }

  protected void SendOnFocus()
  {
    if (this.onSelect == null)
      return;
    this.onSelect.Invoke(this.m_Text);
  }

  protected void SendOnFocusLost()
  {
    if (this.onDeselect == null)
      return;
    this.onDeselect.Invoke(this.m_Text);
  }

  protected void SendOnTextSelection()
  {
    this.m_isSelected = true;
    if (this.onTextSelection == null)
      return;
    this.onTextSelection.Invoke(this.m_Text, this.stringPositionInternal, this.stringSelectPositionInternal);
  }

  protected void SendOnEndTextSelection()
  {
    if (!this.m_isSelected)
      return;
    if (this.onEndTextSelection != null)
      this.onEndTextSelection.Invoke(this.m_Text, this.stringPositionInternal, this.stringSelectPositionInternal);
    this.m_isSelected = false;
  }

  protected void SendTouchScreenKeyboardStatusChanged()
  {
    if (this.onTouchScreenKeyboardStatusChanged == null)
      return;
    this.onTouchScreenKeyboardStatusChanged.Invoke(this.m_SoftKeyboard.status);
  }

  protected void UpdateLabel()
  {
    if (!((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null) || !((UnityEngine.Object) this.m_TextComponent.font != (UnityEngine.Object) null) || this.m_PreventCallback)
      return;
    this.m_PreventCallback = true;
    string str1;
    if (this.compositionLength > 0 && !this.m_ReadOnly)
    {
      this.Delete();
      if (this.m_RichText)
        str1 = $"{this.text.Substring(0, this.m_StringPosition)}<u>{this.compositionString}</u>{this.text.Substring(this.m_StringPosition)}";
      else
        str1 = this.text.Substring(0, this.m_StringPosition) + this.compositionString + this.text.Substring(this.m_StringPosition);
      this.m_IsCompositionActive = true;
    }
    else
    {
      str1 = this.text;
      this.m_IsCompositionActive = false;
      this.m_ShouldUpdateIMEWindowPosition = true;
    }
    string str2 = this.inputType != SunHavenInputField.InputType.Password ? str1 : new string(this.asteriskChar, str1.Length);
    bool flag = string.IsNullOrEmpty(str1);
    if ((UnityEngine.Object) this.m_Placeholder != (UnityEngine.Object) null)
      this.m_Placeholder.enabled = flag;
    if (!flag && !this.m_ReadOnly)
      this.SetCaretVisible();
    this.m_TextComponent.text = str2 + "\u200B";
    if (this.m_IsDrivenByLayoutComponents)
      LayoutRebuilder.MarkLayoutForRebuild(this.m_RectTransform);
    if (this.m_LineLimit > 0)
    {
      this.m_TextComponent.ForceMeshUpdate();
      TMP_TextInfo textInfo = this.m_TextComponent.textInfo;
      if (textInfo != null && textInfo.lineCount > this.m_LineLimit)
      {
        int lastCharacterIndex = textInfo.lineInfo[this.m_LineLimit - 1].lastCharacterIndex;
        int startIndex = textInfo.characterInfo[lastCharacterIndex].index + textInfo.characterInfo[lastCharacterIndex].stringLength;
        this.text = str2.Remove(startIndex, str2.Length - startIndex);
        this.m_TextComponent.text = this.text + "\u200B";
      }
    }
    if (this.m_IsTextComponentUpdateRequired || (bool) (UnityEngine.Object) this.m_VerticalScrollbar)
    {
      this.m_IsTextComponentUpdateRequired = false;
      this.m_TextComponent.ForceMeshUpdate();
    }
    this.MarkGeometryAsDirty();
    this.m_PreventCallback = false;
  }

  private void UpdateScrollbar()
  {
    if (!(bool) (UnityEngine.Object) this.m_VerticalScrollbar)
      return;
    this.m_VerticalScrollbar.size = this.m_TextViewport.rect.height / this.m_TextComponent.preferredHeight;
    this.m_VerticalScrollbar.value = this.GetScrollPositionRelativeToViewport();
  }

  private void OnScrollbarValueChange(float value)
  {
    if ((double) value < 0.0 || (double) value > 1.0)
      return;
    this.AdjustTextPositionRelativeToViewport(value);
    this.m_ScrollPosition = value;
  }

  private void UpdateMaskRegions()
  {
  }

  private void AdjustTextPositionRelativeToViewport(float relativePosition)
  {
    if ((UnityEngine.Object) this.m_TextViewport == (UnityEngine.Object) null)
      return;
    TMP_TextInfo textInfo = this.m_TextComponent.textInfo;
    if (textInfo == null || textInfo.lineInfo == null || textInfo.lineCount == 0 || textInfo.lineCount > textInfo.lineInfo.Length)
      return;
    float num1 = 0.0f;
    float num2 = this.m_TextComponent.preferredHeight;
    switch (this.m_TextComponent.verticalAlignment)
    {
      case VerticalAlignmentOptions.Top:
        num1 = 0.0f;
        break;
      case VerticalAlignmentOptions.Middle:
        num1 = 0.5f;
        break;
      case VerticalAlignmentOptions.Bottom:
        num1 = 1f;
        break;
      case VerticalAlignmentOptions.Geometry:
        num1 = 0.5f;
        num2 = this.m_TextComponent.bounds.size.y;
        break;
      case VerticalAlignmentOptions.Capline:
        num1 = 0.5f;
        break;
    }
    this.m_TextComponent.rectTransform.anchoredPosition = new Vector2(this.m_TextComponent.rectTransform.anchoredPosition.x, (float) (((double) num2 - (double) this.m_TextViewport.rect.height) * ((double) relativePosition - (double) num1)));
    this.AssignPositioningIfNeeded();
  }

  private int GetCaretPositionFromStringIndex(int stringIndex)
  {
    int characterCount = this.m_TextComponent.textInfo.characterCount;
    for (int positionFromStringIndex = 0; positionFromStringIndex < characterCount; ++positionFromStringIndex)
    {
      if (this.m_TextComponent.textInfo.characterInfo[positionFromStringIndex].index >= stringIndex)
        return positionFromStringIndex;
    }
    return characterCount;
  }

  private int GetMinCaretPositionFromStringIndex(int stringIndex)
  {
    int characterCount = this.m_TextComponent.textInfo.characterCount;
    for (int positionFromStringIndex = 0; positionFromStringIndex < characterCount; ++positionFromStringIndex)
    {
      if (stringIndex < this.m_TextComponent.textInfo.characterInfo[positionFromStringIndex].index + this.m_TextComponent.textInfo.characterInfo[positionFromStringIndex].stringLength)
        return positionFromStringIndex;
    }
    return characterCount;
  }

  private int GetMaxCaretPositionFromStringIndex(int stringIndex)
  {
    int characterCount = this.m_TextComponent.textInfo.characterCount;
    for (int positionFromStringIndex = 0; positionFromStringIndex < characterCount; ++positionFromStringIndex)
    {
      if (this.m_TextComponent.textInfo.characterInfo[positionFromStringIndex].index >= stringIndex)
        return positionFromStringIndex;
    }
    return characterCount;
  }

  private int GetStringIndexFromCaretPosition(int caretPosition)
  {
    this.ClampCaretPos(ref caretPosition);
    return this.m_TextComponent.textInfo.characterInfo[caretPosition].index;
  }

  public void ForceLabelUpdate() => this.UpdateLabel();

  private void MarkGeometryAsDirty()
  {
    CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild((ICanvasElement) this);
  }

  public virtual void Rebuild(CanvasUpdate update)
  {
    if (update != CanvasUpdate.LatePreRender)
      return;
    this.UpdateGeometry();
  }

  public virtual void LayoutComplete()
  {
  }

  public virtual void GraphicUpdateComplete()
  {
  }

  private void UpdateGeometry()
  {
    if (!this.InPlaceEditing() || (UnityEngine.Object) this.m_CachedInputRenderer == (UnityEngine.Object) null)
      return;
    this.OnFillVBO(this.mesh);
    this.m_CachedInputRenderer.SetMesh(this.mesh);
  }

  private void AssignPositioningIfNeeded()
  {
    if (!((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null) || !((UnityEngine.Object) this.caretRectTrans != (UnityEngine.Object) null) || !(this.caretRectTrans.localPosition != this.m_TextComponent.rectTransform.localPosition) && !(this.caretRectTrans.localRotation != this.m_TextComponent.rectTransform.localRotation) && !(this.caretRectTrans.localScale != this.m_TextComponent.rectTransform.localScale) && !(this.caretRectTrans.anchorMin != this.m_TextComponent.rectTransform.anchorMin) && !(this.caretRectTrans.anchorMax != this.m_TextComponent.rectTransform.anchorMax) && !(this.caretRectTrans.anchoredPosition != this.m_TextComponent.rectTransform.anchoredPosition) && !(this.caretRectTrans.sizeDelta != this.m_TextComponent.rectTransform.sizeDelta) && !(this.caretRectTrans.pivot != this.m_TextComponent.rectTransform.pivot))
      return;
    this.caretRectTrans.localPosition = this.m_TextComponent.rectTransform.localPosition;
    this.caretRectTrans.localRotation = this.m_TextComponent.rectTransform.localRotation;
    this.caretRectTrans.localScale = this.m_TextComponent.rectTransform.localScale;
    this.caretRectTrans.anchorMin = this.m_TextComponent.rectTransform.anchorMin;
    this.caretRectTrans.anchorMax = this.m_TextComponent.rectTransform.anchorMax;
    this.caretRectTrans.anchoredPosition = this.m_TextComponent.rectTransform.anchoredPosition;
    this.caretRectTrans.sizeDelta = this.m_TextComponent.rectTransform.sizeDelta;
    this.caretRectTrans.pivot = this.m_TextComponent.rectTransform.pivot;
  }

  private void OnFillVBO(Mesh vbo)
  {
    using (VertexHelper vbo1 = new VertexHelper())
    {
      if (!this.isFocused && !this.m_SelectionStillActive)
      {
        vbo1.FillMesh(vbo);
      }
      else
      {
        if (this.m_IsStringPositionDirty)
        {
          this.stringPositionInternal = this.GetStringIndexFromCaretPosition(this.m_CaretPosition);
          this.stringSelectPositionInternal = this.GetStringIndexFromCaretPosition(this.m_CaretSelectPosition);
          this.m_IsStringPositionDirty = false;
        }
        if (this.m_IsCaretPositionDirty)
        {
          this.caretPositionInternal = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
          this.caretSelectPositionInternal = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
          this.m_IsCaretPositionDirty = false;
        }
        if (!this.hasSelection)
        {
          this.GenerateCaret(vbo1, Vector2.zero);
          this.SendOnEndTextSelection();
        }
        else
        {
          this.GenerateHightlight(vbo1, Vector2.zero);
          this.SendOnTextSelection();
        }
        vbo1.FillMesh(vbo);
      }
    }
  }

  private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset)
  {
    if (!this.m_CaretVisible || (UnityEngine.Object) this.m_TextComponent.canvas == (UnityEngine.Object) null || this.m_ReadOnly)
      return;
    if (this.m_CursorVerts == null)
      this.CreateCursorVerts();
    float caretWidth = (float) this.m_CaretWidth;
    Vector2 startPosition = Vector2.zero;
    if (this.caretPositionInternal >= this.m_TextComponent.textInfo.characterInfo.Length)
      return;
    int lineNumber = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal].lineNumber;
    TMP_CharacterInfo tmpCharacterInfo;
    float height;
    if (this.caretPositionInternal == this.m_TextComponent.textInfo.lineInfo[lineNumber].firstCharacterIndex)
    {
      tmpCharacterInfo = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal];
      height = tmpCharacterInfo.ascender - tmpCharacterInfo.descender;
      startPosition = this.m_TextComponent.verticalAlignment != VerticalAlignmentOptions.Geometry ? new Vector2(tmpCharacterInfo.origin, tmpCharacterInfo.descender) : new Vector2(tmpCharacterInfo.origin, (float) (0.0 - (double) height / 2.0));
    }
    else
    {
      tmpCharacterInfo = this.m_TextComponent.textInfo.characterInfo[this.caretPositionInternal - 1];
      height = tmpCharacterInfo.ascender - tmpCharacterInfo.descender;
      startPosition = this.m_TextComponent.verticalAlignment != VerticalAlignmentOptions.Geometry ? new Vector2(tmpCharacterInfo.xAdvance, tmpCharacterInfo.descender) : new Vector2(tmpCharacterInfo.xAdvance, (float) (0.0 - (double) height / 2.0));
    }
    if (this.m_SoftKeyboard != null)
    {
      int start = this.m_StringPosition;
      int length = this.m_SoftKeyboard.text == null ? 0 : this.m_SoftKeyboard.text.Length;
      if (start < 0)
        start = 0;
      if (start > length)
        start = length;
      this.m_SoftKeyboard.selection = new RangeInt(start, 0);
    }
    if (this.isFocused && startPosition != this.m_LastPosition || this.m_forceRectTransformAdjustment || this.m_isLastKeyBackspace)
      this.AdjustRectTransformRelativeToViewport(startPosition, height, tmpCharacterInfo.isVisible);
    this.m_LastPosition = startPosition;
    float y1 = startPosition.y + height;
    float y2 = y1 - height;
    double scaleFactor = (double) this.m_TextComponent.canvas.scaleFactor;
    this.m_CursorVerts[0].position = new Vector3(startPosition.x, y2, 0.0f);
    this.m_CursorVerts[1].position = new Vector3(startPosition.x, y1, 0.0f);
    this.m_CursorVerts[2].position = new Vector3(startPosition.x + caretWidth, y1, 0.0f);
    this.m_CursorVerts[3].position = new Vector3(startPosition.x + caretWidth, y2, 0.0f);
    this.m_CursorVerts[0].color = (Color32) this.caretColor;
    this.m_CursorVerts[1].color = (Color32) this.caretColor;
    this.m_CursorVerts[2].color = (Color32) this.caretColor;
    this.m_CursorVerts[3].color = (Color32) this.caretColor;
    vbo.AddUIVertexQuad(this.m_CursorVerts);
    if (!this.m_ShouldUpdateIMEWindowPosition && lineNumber == this.m_PreviousIMEInsertionLine)
      return;
    this.m_ShouldUpdateIMEWindowPosition = false;
    this.m_PreviousIMEInsertionLine = lineNumber;
    Camera cam;
    if (this.m_TextComponent.canvas.renderMode == RenderMode.ScreenSpaceOverlay)
    {
      cam = (Camera) null;
    }
    else
    {
      cam = this.m_TextComponent.canvas.worldCamera;
      if ((UnityEngine.Object) cam == (UnityEngine.Object) null)
        cam = Camera.current;
    }
    Vector3 worldPoint = this.m_CachedInputRenderer.gameObject.transform.TransformPoint(this.m_CursorVerts[0].position);
    Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPoint);
    screenPoint.y = (float) Screen.height - screenPoint.y;
    if (!((UnityEngine.Object) this.inputSystem != (UnityEngine.Object) null))
      return;
    this.inputSystem.compositionCursorPos = screenPoint;
  }

  private void CreateCursorVerts()
  {
    this.m_CursorVerts = new UIVertex[4];
    for (int index = 0; index < this.m_CursorVerts.Length; ++index)
    {
      this.m_CursorVerts[index] = UIVertex.simpleVert;
      this.m_CursorVerts[index].uv0 = (Vector4) Vector2.zero;
    }
  }

  private void GenerateHightlight(VertexHelper vbo, Vector2 roundingOffset)
  {
    this.UpdateMaskRegions();
    TMP_TextInfo textInfo = this.m_TextComponent.textInfo;
    this.m_CaretPosition = this.GetCaretPositionFromStringIndex(this.stringPositionInternal);
    this.m_CaretSelectPosition = this.GetCaretPositionFromStringIndex(this.stringSelectPositionInternal);
    if (this.m_SoftKeyboard != null)
    {
      int start = this.m_CaretPosition < this.m_CaretSelectPosition ? textInfo.characterInfo[this.m_CaretPosition].index : textInfo.characterInfo[this.m_CaretSelectPosition].index;
      int length = this.m_CaretPosition < this.m_CaretSelectPosition ? this.stringSelectPositionInternal - start : this.stringPositionInternal - start;
      this.m_SoftKeyboard.selection = new RangeInt(start, length);
    }
    Vector2 startPosition;
    float height;
    if (this.m_CaretSelectPosition < textInfo.characterCount)
    {
      startPosition = new Vector2(textInfo.characterInfo[this.m_CaretSelectPosition].origin, textInfo.characterInfo[this.m_CaretSelectPosition].descender);
      height = textInfo.characterInfo[this.m_CaretSelectPosition].ascender - textInfo.characterInfo[this.m_CaretSelectPosition].descender;
    }
    else
    {
      startPosition = new Vector2(textInfo.characterInfo[this.m_CaretSelectPosition - 1].xAdvance, textInfo.characterInfo[this.m_CaretSelectPosition - 1].descender);
      height = textInfo.characterInfo[this.m_CaretSelectPosition - 1].ascender - textInfo.characterInfo[this.m_CaretSelectPosition - 1].descender;
    }
    this.AdjustRectTransformRelativeToViewport(startPosition, height, true);
    int index1 = Mathf.Max(0, this.m_CaretPosition);
    int num1 = Mathf.Max(0, this.m_CaretSelectPosition);
    if (index1 > num1)
    {
      int num2 = index1;
      index1 = num1;
      num1 = num2;
    }
    int num3 = num1 - 1;
    int lineNumber = textInfo.characterInfo[index1].lineNumber;
    int lastCharacterIndex = textInfo.lineInfo[lineNumber].lastCharacterIndex;
    UIVertex simpleVert = UIVertex.simpleVert with
    {
      uv0 = (Vector4) Vector2.zero,
      color = (Color32) this.selectionColor
    };
    for (int index2 = index1; index2 <= num3 && index2 < textInfo.characterCount; ++index2)
    {
      if (index2 == lastCharacterIndex || index2 == num3)
      {
        TMP_CharacterInfo tmpCharacterInfo1 = textInfo.characterInfo[index1];
        TMP_CharacterInfo tmpCharacterInfo2 = textInfo.characterInfo[index2];
        if (index2 > 0 && tmpCharacterInfo2.character == '\n' && textInfo.characterInfo[index2 - 1].character == '\r')
          tmpCharacterInfo2 = textInfo.characterInfo[index2 - 1];
        Vector2 vector2_1 = new Vector2(tmpCharacterInfo1.origin, textInfo.lineInfo[lineNumber].ascender);
        Vector2 vector2_2 = new Vector2(tmpCharacterInfo2.xAdvance, textInfo.lineInfo[lineNumber].descender);
        int currentVertCount = vbo.currentVertCount;
        simpleVert.position = new Vector3(vector2_1.x, vector2_2.y, 0.0f);
        vbo.AddVert(simpleVert);
        simpleVert.position = new Vector3(vector2_2.x, vector2_2.y, 0.0f);
        vbo.AddVert(simpleVert);
        simpleVert.position = new Vector3(vector2_2.x, vector2_1.y, 0.0f);
        vbo.AddVert(simpleVert);
        simpleVert.position = new Vector3(vector2_1.x, vector2_1.y, 0.0f);
        vbo.AddVert(simpleVert);
        vbo.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
        vbo.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
        index1 = index2 + 1;
        ++lineNumber;
        if (lineNumber < textInfo.lineCount)
          lastCharacterIndex = textInfo.lineInfo[lineNumber].lastCharacterIndex;
      }
    }
  }

  private void AdjustRectTransformRelativeToViewport(
    Vector2 startPosition,
    float height,
    bool isCharVisible)
  {
    if ((UnityEngine.Object) this.m_TextViewport == (UnityEngine.Object) null)
      return;
    Vector3 localPosition1 = this.transform.localPosition;
    Vector3 localPosition2 = this.m_TextComponent.rectTransform.localPosition;
    Vector3 localPosition3 = this.m_TextViewport.localPosition;
    Rect rect1 = this.m_TextViewport.rect;
    Vector2 vector2 = new Vector2(startPosition.x + localPosition2.x + localPosition3.x + localPosition1.x, startPosition.y + localPosition2.y + localPosition3.y + localPosition1.y);
    Rect rect2 = new Rect(localPosition1.x + localPosition3.x + rect1.x, localPosition1.y + localPosition3.y + rect1.y, rect1.width, rect1.height);
    float x1 = rect2.xMax - (vector2.x + this.m_TextComponent.margin.z + (float) this.m_CaretWidth);
    if ((double) x1 < 0.0 && (!this.multiLine || this.multiLine & isCharVisible))
    {
      this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(x1, 0.0f);
      this.AssignPositioningIfNeeded();
    }
    float num1 = vector2.x - this.m_TextComponent.margin.x - rect2.xMin;
    if ((double) num1 < 0.0)
    {
      this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(-num1, 0.0f);
      this.AssignPositioningIfNeeded();
    }
    if (this.m_LineType != SunHavenInputField.LineType.SingleLine)
    {
      float y1 = rect2.yMax - (vector2.y + height);
      if ((double) y1 < -9.9999997473787516E-05)
      {
        this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(0.0f, y1);
        this.AssignPositioningIfNeeded();
      }
      float y2 = vector2.y - rect2.yMin;
      if ((double) y2 < 0.0)
      {
        this.m_TextComponent.rectTransform.anchoredPosition -= new Vector2(0.0f, y2);
        this.AssignPositioningIfNeeded();
      }
    }
    if (this.m_isLastKeyBackspace)
    {
      float x2 = this.m_TextComponent.rectTransform.anchoredPosition.x;
      float num2 = localPosition1.x + localPosition3.x + localPosition2.x + this.m_TextComponent.textInfo.characterInfo[0].origin - this.m_TextComponent.margin.x;
      float num3 = localPosition1.x + localPosition3.x + localPosition2.x + this.m_TextComponent.textInfo.characterInfo[this.m_TextComponent.textInfo.characterCount - 1].origin + this.m_TextComponent.margin.z + (float) this.m_CaretWidth;
      if ((double) x2 > 9.9999997473787516E-05 && (double) num2 > (double) rect2.xMin)
      {
        float x3 = rect2.xMin - num2;
        if ((double) x2 < -(double) x3)
          x3 = -x2;
        this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(x3, 0.0f);
        this.AssignPositioningIfNeeded();
      }
      else if ((double) x2 < -9.9999997473787516E-05 && (double) num3 < (double) rect2.xMax)
      {
        float x4 = rect2.xMax - num3;
        if (-(double) x2 < (double) x4)
          x4 = -x2;
        this.m_TextComponent.rectTransform.anchoredPosition += new Vector2(x4, 0.0f);
        this.AssignPositioningIfNeeded();
      }
      this.m_isLastKeyBackspace = false;
    }
    this.m_forceRectTransformAdjustment = false;
  }

  protected char Validate(string text, int pos, char ch)
  {
    if (this.characterValidation == SunHavenInputField.CharacterValidation.None || !this.enabled)
      return ch;
    if (this.characterValidation == SunHavenInputField.CharacterValidation.Integer || this.characterValidation == SunHavenInputField.CharacterValidation.Decimal)
    {
      int num = pos != 0 || text.Length <= 0 ? 0 : (text[0] == '-' ? 1 : 0);
      bool flag = this.stringPositionInternal == 0 || this.stringSelectPositionInternal == 0;
      if (num == 0)
      {
        if (ch >= '0' && ch <= '9' || ch == '-' && pos == 0 | flag)
          return ch;
        string decimalSeparator = Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        if ((int) ch == (int) Convert.ToChar(decimalSeparator) && this.characterValidation == SunHavenInputField.CharacterValidation.Decimal && !text.Contains(decimalSeparator))
          return ch;
      }
    }
    else if (this.characterValidation == SunHavenInputField.CharacterValidation.Digit)
    {
      if (ch >= '0' && ch <= '9')
        return ch;
    }
    else if (this.characterValidation == SunHavenInputField.CharacterValidation.Alphanumeric)
    {
      if (ch >= 'A' && ch <= 'Z' || ch >= 'a' && ch <= 'z' || ch >= '0' && ch <= '9')
        return ch;
    }
    else if (this.characterValidation == SunHavenInputField.CharacterValidation.Name)
    {
      char c1 = text.Length > 0 ? text[Mathf.Clamp(pos - 1, 0, text.Length - 1)] : ' ';
      char c2 = text.Length > 0 ? text[Mathf.Clamp(pos, 0, text.Length - 1)] : ' ';
      char ch1 = text.Length > 0 ? text[Mathf.Clamp(pos + 1, 0, text.Length - 1)] : '\n';
      if (char.IsLetter(ch))
      {
        if (char.IsLower(ch) && pos == 0 || char.IsLower(ch) && (c1 == ' ' || c1 == '-'))
          return char.ToUpper(ch);
        if (char.IsUpper(ch) && pos > 0 && c1 != ' ' && c1 != '\'' && c1 != '-' && !char.IsLower(c1))
          return char.ToLower(ch);
        return char.IsUpper(ch) && char.IsUpper(c2) ? char.MinValue : ch;
      }
      if (ch == '\'' && c2 != ' ' && c2 != '\'' && ch1 != '\'' && !text.Contains("'") || char.IsLetter(c1) && ch == '-' && c2 != '-' || (ch == ' ' || ch == '-') && pos != 0 && c1 != ' ' && c1 != '\'' && c1 != '-' && c2 != ' ' && c2 != '\'' && c2 != '-' && ch1 != ' ' && ch1 != '\'' && ch1 != '-')
        return ch;
    }
    else if (this.characterValidation == SunHavenInputField.CharacterValidation.EmailAddress)
    {
      if (ch >= 'A' && ch <= 'Z' || ch >= 'a' && ch <= 'z' || ch >= '0' && ch <= '9' || ch == '@' && text.IndexOf('@') == -1 || "!#$%&'*+-/=?^_`{|}~".IndexOf(ch) != -1)
        return ch;
      if (ch == '.')
      {
        int num = text.Length > 0 ? (int) text[Mathf.Clamp(pos, 0, text.Length - 1)] : 32 /*0x20*/;
        char ch2 = text.Length > 0 ? text[Mathf.Clamp(pos + 1, 0, text.Length - 1)] : '\n';
        if (num != 46 && ch2 != '.')
          return ch;
      }
    }
    else if (this.characterValidation == SunHavenInputField.CharacterValidation.Regex)
    {
      if (Regex.IsMatch(ch.ToString(), this.m_RegexValue))
        return ch;
    }
    else if (this.characterValidation == SunHavenInputField.CharacterValidation.CustomValidator && (UnityEngine.Object) this.m_InputValidator != (UnityEngine.Object) null)
    {
      int num = (int) this.m_InputValidator.Validate(ref text, ref pos, ch);
      this.m_Text = text;
      this.stringSelectPositionInternal = this.stringPositionInternal = pos;
      return (char) num;
    }
    return char.MinValue;
  }

  public void ActivateInputField()
  {
    if ((UnityEngine.Object) this.m_TextComponent == (UnityEngine.Object) null || (UnityEngine.Object) this.m_TextComponent.font == (UnityEngine.Object) null || !this.IsActive() || !this.IsInteractable())
      return;
    if (this.isFocused && this.m_SoftKeyboard != null && !this.m_SoftKeyboard.active)
    {
      this.m_SoftKeyboard.active = true;
      this.m_SoftKeyboard.text = this.m_Text;
    }
    this.m_ShouldActivateNextUpdate = true;
  }

  private void ActivateInputFieldInternal()
  {
    if ((UnityEngine.Object) EventSystem.current == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) this.gameObject)
      EventSystem.current.SetSelectedGameObject(this.gameObject);
    if (TouchScreenKeyboard.isSupported && !this.shouldHideSoftKeyboard)
    {
      if ((UnityEngine.Object) this.inputSystem != (UnityEngine.Object) null && this.inputSystem.touchSupported)
        TouchScreenKeyboard.hideInput = this.shouldHideMobileInput;
      if (!this.shouldHideSoftKeyboard && !this.m_ReadOnly)
      {
        this.m_SoftKeyboard = this.inputType == SunHavenInputField.InputType.Password ? TouchScreenKeyboard.Open(this.m_Text, this.keyboardType, false, this.multiLine, true, false, "", this.characterLimit) : TouchScreenKeyboard.Open(this.m_Text, this.keyboardType, this.inputType == SunHavenInputField.InputType.AutoCorrect, this.multiLine, false, false, "", this.characterLimit);
        this.OnFocus();
        if (this.m_SoftKeyboard != null)
        {
          int length = this.stringPositionInternal < this.stringSelectPositionInternal ? this.stringSelectPositionInternal - this.stringPositionInternal : this.stringPositionInternal - this.stringSelectPositionInternal;
          this.m_SoftKeyboard.selection = new RangeInt(this.stringPositionInternal < this.stringSelectPositionInternal ? this.stringPositionInternal : this.stringSelectPositionInternal, length);
        }
      }
      this.m_TouchKeyboardAllowsInPlaceEditing = TouchScreenKeyboard.isInPlaceEditingAllowed;
    }
    else
    {
      if (!TouchScreenKeyboard.isSupported && !this.m_ReadOnly && (UnityEngine.Object) this.inputSystem != (UnityEngine.Object) null)
        this.inputSystem.imeCompositionMode = IMECompositionMode.On;
      this.OnFocus();
    }
    this.m_AllowInput = true;
    this.m_OriginalText = this.text;
    this.m_WasCanceled = false;
    this.SetCaretVisible();
    this.UpdateLabel();
  }

  public override void OnSelect(BaseEventData eventData)
  {
    base.OnSelect(eventData);
    this.SendOnFocus();
  }

  public virtual void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.ActivateInputField();
  }

  public void OnControlClick()
  {
  }

  public void ReleaseSelection()
  {
    this.m_SelectionStillActive = false;
    this.m_ReleaseSelection = false;
    this.m_PreviouslySelectedObject = (GameObject) null;
    this.MarkGeometryAsDirty();
    this.SendOnEndEdit();
    this.SendOnEndTextSelection();
  }

  public void DeactivateInputField(bool clearSelection = false)
  {
    if (!this.m_AllowInput)
      return;
    this.m_HasDoneFocusTransition = false;
    this.m_AllowInput = false;
    if ((UnityEngine.Object) this.m_Placeholder != (UnityEngine.Object) null)
      this.m_Placeholder.enabled = string.IsNullOrEmpty(this.m_Text);
    if ((UnityEngine.Object) this.m_TextComponent != (UnityEngine.Object) null && this.IsInteractable())
    {
      if (this.m_WasCanceled && this.m_RestoreOriginalTextOnEscape)
        this.text = this.m_OriginalText;
      if (this.m_SoftKeyboard != null)
      {
        this.m_SoftKeyboard.active = false;
        this.m_SoftKeyboard = (TouchScreenKeyboard) null;
      }
      this.m_SelectionStillActive = true;
      if ((this.m_ResetOnDeActivation || this.m_ReleaseSelection) && (UnityEngine.Object) this.m_VerticalScrollbar == (UnityEngine.Object) null)
        this.ReleaseSelection();
      if ((UnityEngine.Object) this.inputSystem != (UnityEngine.Object) null)
        this.inputSystem.imeCompositionMode = IMECompositionMode.Auto;
    }
    this.MarkGeometryAsDirty();
  }

  public override void OnDeselect(BaseEventData eventData)
  {
    this.DeactivateInputField();
    base.OnDeselect(eventData);
    this.SendOnFocusLost();
  }

  public virtual void OnSubmit(BaseEventData eventData)
  {
    if (!this.IsActive() || !this.IsInteractable())
      return;
    if (!this.isFocused)
      this.m_ShouldActivateNextUpdate = true;
    this.SendOnSubmit();
  }

  private void EnforceContentType()
  {
    switch (this.contentType)
    {
      case SunHavenInputField.ContentType.Standard:
        this.m_InputType = SunHavenInputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.None;
        break;
      case SunHavenInputField.ContentType.Autocorrected:
        this.m_InputType = SunHavenInputField.InputType.AutoCorrect;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.None;
        break;
      case SunHavenInputField.ContentType.IntegerNumber:
        this.m_LineType = SunHavenInputField.LineType.SingleLine;
        this.m_InputType = SunHavenInputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.NumberPad;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.Integer;
        break;
      case SunHavenInputField.ContentType.DecimalNumber:
        this.m_LineType = SunHavenInputField.LineType.SingleLine;
        this.m_InputType = SunHavenInputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.NumbersAndPunctuation;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.Decimal;
        break;
      case SunHavenInputField.ContentType.Alphanumeric:
        this.m_LineType = SunHavenInputField.LineType.SingleLine;
        this.m_InputType = SunHavenInputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.ASCIICapable;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.Alphanumeric;
        break;
      case SunHavenInputField.ContentType.Name:
        this.m_LineType = SunHavenInputField.LineType.SingleLine;
        this.m_InputType = SunHavenInputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.Name;
        break;
      case SunHavenInputField.ContentType.EmailAddress:
        this.m_LineType = SunHavenInputField.LineType.SingleLine;
        this.m_InputType = SunHavenInputField.InputType.Standard;
        this.m_KeyboardType = TouchScreenKeyboardType.EmailAddress;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.EmailAddress;
        break;
      case SunHavenInputField.ContentType.Password:
        this.m_LineType = SunHavenInputField.LineType.SingleLine;
        this.m_InputType = SunHavenInputField.InputType.Password;
        this.m_KeyboardType = TouchScreenKeyboardType.Default;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.None;
        break;
      case SunHavenInputField.ContentType.Pin:
        this.m_LineType = SunHavenInputField.LineType.SingleLine;
        this.m_InputType = SunHavenInputField.InputType.Password;
        this.m_KeyboardType = TouchScreenKeyboardType.NumberPad;
        this.m_CharacterValidation = SunHavenInputField.CharacterValidation.Digit;
        break;
    }
    this.SetTextComponentWrapMode();
  }

  private void SetTextComponentWrapMode()
  {
    if ((UnityEngine.Object) this.m_TextComponent == (UnityEngine.Object) null)
      return;
    if (this.multiLine)
      this.m_TextComponent.enableWordWrapping = true;
    else
      this.m_TextComponent.enableWordWrapping = false;
  }

  private void SetTextComponentRichTextMode()
  {
    if ((UnityEngine.Object) this.m_TextComponent == (UnityEngine.Object) null)
      return;
    this.m_TextComponent.richText = this.m_RichText;
  }

  private void SetToCustomIfContentTypeIsNot(
    params SunHavenInputField.ContentType[] allowedContentTypes)
  {
    if (this.contentType == SunHavenInputField.ContentType.Custom)
      return;
    for (int index = 0; index < allowedContentTypes.Length; ++index)
    {
      if (this.contentType == allowedContentTypes[index])
        return;
    }
    this.contentType = SunHavenInputField.ContentType.Custom;
  }

  private void SetToCustom()
  {
    if (this.contentType == SunHavenInputField.ContentType.Custom)
      return;
    this.contentType = SunHavenInputField.ContentType.Custom;
  }

  private void SetToCustom(
    SunHavenInputField.CharacterValidation characterValidation)
  {
    if (this.contentType == SunHavenInputField.ContentType.Custom)
    {
      characterValidation = SunHavenInputField.CharacterValidation.CustomValidator;
    }
    else
    {
      this.contentType = SunHavenInputField.ContentType.Custom;
      characterValidation = SunHavenInputField.CharacterValidation.CustomValidator;
    }
  }

  protected override void DoStateTransition(Selectable.SelectionState state, bool instant)
  {
    if (this.m_HasDoneFocusTransition)
      state = Selectable.SelectionState.Selected;
    else if (state == Selectable.SelectionState.Pressed)
      this.m_HasDoneFocusTransition = true;
    base.DoStateTransition(state, instant);
  }

  public virtual void CalculateLayoutInputHorizontal()
  {
  }

  public virtual void CalculateLayoutInputVertical()
  {
  }

  public virtual float minWidth => 0.0f;

  public virtual float preferredWidth
  {
    get
    {
      if ((UnityEngine.Object) this.textComponent == (UnityEngine.Object) null)
        return 0.0f;
      float num = 0.0f;
      if ((UnityEngine.Object) this.m_LayoutGroup != (UnityEngine.Object) null)
        num = (float) this.m_LayoutGroup.padding.horizontal;
      if ((UnityEngine.Object) this.m_TextViewport != (UnityEngine.Object) null)
        num += this.m_TextViewport.offsetMin.x - this.m_TextViewport.offsetMax.x;
      return this.m_TextComponent.preferredWidth + num;
    }
  }

  public virtual float flexibleWidth => -1f;

  public virtual float minHeight => 0.0f;

  public virtual float preferredHeight
  {
    get
    {
      if ((UnityEngine.Object) this.textComponent == (UnityEngine.Object) null)
        return 0.0f;
      float num = 0.0f;
      if ((UnityEngine.Object) this.m_LayoutGroup != (UnityEngine.Object) null)
        num = (float) this.m_LayoutGroup.padding.vertical;
      if ((UnityEngine.Object) this.m_TextViewport != (UnityEngine.Object) null)
        num += this.m_TextViewport.offsetMin.y - this.m_TextViewport.offsetMax.y;
      return this.m_TextComponent.preferredHeight + num;
    }
  }

  public virtual float flexibleHeight => -1f;

  public virtual int layoutPriority => 1;

  public void SetGlobalPointSize(float pointSize)
  {
    TMP_Text placeholder = this.m_Placeholder as TMP_Text;
    if ((UnityEngine.Object) placeholder != (UnityEngine.Object) null)
      placeholder.fontSize = pointSize;
    this.textComponent.fontSize = pointSize;
  }

  public void SetGlobalFontAsset(TMP_FontAsset fontAsset)
  {
    TMP_Text placeholder = this.m_Placeholder as TMP_Text;
    if ((UnityEngine.Object) placeholder != (UnityEngine.Object) null)
      placeholder.font = fontAsset;
    this.textComponent.font = fontAsset;
  }

  public void OnCancel(BaseEventData eventData)
  {
    Debug.Log((object) "On Cancel");
    this.DeactivateInputField();
  }

  Transform ICanvasElement.get_transform() => this.transform;

  public enum ContentType
  {
    Standard,
    Autocorrected,
    IntegerNumber,
    DecimalNumber,
    Alphanumeric,
    Name,
    EmailAddress,
    Password,
    Pin,
    Custom,
  }

  public enum InputType
  {
    Standard,
    AutoCorrect,
    Password,
  }

  public enum CharacterValidation
  {
    None,
    Digit,
    Integer,
    Decimal,
    Alphanumeric,
    Name,
    Regex,
    EmailAddress,
    CustomValidator,
  }

  public enum LineType
  {
    SingleLine,
    MultiLineSubmit,
    MultiLineNewline,
  }

  public delegate char OnValidateInput(string text, int charIndex, char addedChar);

  [Serializable]
  public class SubmitEvent : UnityEvent<string>
  {
  }

  [Serializable]
  public class OnChangeEvent : UnityEvent<string>
  {
  }

  [Serializable]
  public class SelectionEvent : UnityEvent<string>
  {
  }

  [Serializable]
  public class TextSelectionEvent : UnityEvent<string, int, int>
  {
  }

  [Serializable]
  public class TouchScreenKeyboardEvent : UnityEvent<TouchScreenKeyboard.Status>
  {
  }

  protected enum EditState
  {
    Continue,
    Finish,
  }
}
