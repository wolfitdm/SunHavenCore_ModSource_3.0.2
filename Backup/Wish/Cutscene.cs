// Decompiled with JetBrains decompiler
// Type: Wish.Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Cutscene : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  protected Progress _cutsceneProgress;
  [SerializeField]
  protected bool hideTimeUI = true;
  [SerializeField]
  protected bool canPlayDuringNight;
  [SerializeField]
  protected bool triggered;
  [SerializeField]
  protected bool _playOnStart;
  [SerializeField]
  protected bool _checkProgressOnSceneInitialize;
  [SerializeField]
  protected bool _pollForProgress;
  [SerializeField]
  protected List<Progress> _progressCompleteTriggers;
  [SerializeField]
  protected List<Progress> _progressCompleteWorldTriggers;
  [SerializeField]
  protected List<Progress> _progessIncompleteTriggers;
  [SerializeField]
  protected QuestAsset hasQuest;
  [SerializeField]
  protected QuestAsset completeQuest;
  protected Coroutine _cutSceneRoutine;
  protected uint _continue;

  public static bool Active { get; set; }

  public static bool DelayedStart { get; set; }

  public static bool WithinMultipartCutscene { get; set; }

  public static bool InInstancedCustcene { get; set; }

  public static bool UseCutsceneMusic { get; set; }

  public static event Action<bool> OnCutsceneStateChanged;

  public Progress Progress => this._cutsceneProgress;

  protected virtual void Update()
  {
    if (!this._pollForProgress || Cutscene.Active || this.triggered || !this.CheckProgress())
      return;
    this.Begin();
  }

  public virtual void Initialize()
  {
    if (!this._checkProgressOnSceneInitialize || this.triggered || !this._playOnStart && !this.CheckProgress())
      return;
    this.Begin();
  }

  public int Order => 1000;

  public virtual void Begin()
  {
    if (Cutscene.Active || SingletonBehaviour<DayCycle>.Instance.MiddleOfNight && !this.canPlayDuringNight)
      return;
    Cutscene.Active = true;
    Action<bool> cutsceneStateChanged = Cutscene.OnCutsceneStateChanged;
    if (cutsceneStateChanged != null)
      cutsceneStateChanged(true);
    ControlGuide.Instance.CloseControlGuide(false);
    Player.Instance?.UnMount();
    Player.Instance?.HidePetGraphics();
    this.transform.SetParent((Transform) null);
    if (!this._playOnStart)
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    DialogueController.Instance?.CancelDialogue(false);
    UIHandler.Instance?.HideAllUI(gameManagerUI: this.hideTimeUI);
    this._cutSceneRoutine = this.StartCoroutine(this.SceneRoutine());
  }

  public virtual IEnumerator BeginRoutine()
  {
    Cutscene cutscene = this;
    if (!Cutscene.Active)
    {
      Cutscene.Active = true;
      Action<bool> cutsceneStateChanged = Cutscene.OnCutsceneStateChanged;
      if (cutsceneStateChanged != null)
        cutsceneStateChanged(true);
      Player.Instance?.UnMount();
      cutscene.transform.SetParent((Transform) null);
      if (!cutscene._playOnStart)
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) cutscene.gameObject);
      DialogueController.Instance?.CancelDialogue(false);
      UIHandler.Instance?.HideAllUI(gameManagerUI: cutscene.hideTimeUI);
      yield return (object) cutscene.SceneRoutine();
    }
  }

  public virtual void Complete()
  {
    Player.Instance.ShowPetGraphics();
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
    if (!(bool) (UnityEngine.Object) this._cutsceneProgress)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
  }

  protected void ExitCutscene()
  {
    Player.Instance.ShowPetGraphics();
    DialogueController.Instance.CancelDialogue();
    Cutscene.Active = false;
    Cutscene.UseCutsceneMusic = false;
    Action<bool> cutsceneStateChanged = Cutscene.OnCutsceneStateChanged;
    if (cutsceneStateChanged == null)
      return;
    cutsceneStateChanged(false);
  }

  protected virtual IEnumerator WaitForContinue()
  {
    while (this._continue <= 0U)
      yield return (object) null;
    --this._continue;
  }

  public static IEnumerator WaitForAllPlayersToBeReady(int requiredBossState)
  {
    if (GameManager.Multiplayer)
    {
      Action otherPlayersStart = GlobalEvents.OnWaitingForOtherPlayersStart;
      if (otherPlayersStart != null)
        otherPlayersStart();
      while (NetworkLobbyManager.Instance.GamePlayers.Any<KeyValuePair<int, NetworkGamePlayer>>((Func<KeyValuePair<int, NetworkGamePlayer>, bool>) (pair => pair.Value.partyState != (sbyte) 0 && (int) pair.Value.partyState != requiredBossState)))
        yield return (object) null;
      Action forOtherPlayersEnd = GlobalEvents.OnWaitingForOtherPlayersEnd;
      if (forOtherPlayersEnd != null)
        forOtherPlayersEnd();
    }
  }

  public static Player GetFirstPlayerInState(int requiredBossState)
  {
    if (GameManager.Multiplayer)
    {
      foreach (KeyValuePair<int, NetworkGamePlayer> gamePlayer in NetworkLobbyManager.Instance.GamePlayers)
      {
        if (gamePlayer.Value.partyState != (sbyte) 0 && (int) gamePlayer.Value.partyState == requiredBossState)
          return gamePlayer.Value.player;
      }
    }
    return Player.Instance;
  }

  protected virtual bool AnyOtherPlayersInThisCutscene(int requiredBossState)
  {
    return NetworkLobbyManager.Instance.GamePlayers.Any<KeyValuePair<int, NetworkGamePlayer>>((Func<KeyValuePair<int, NetworkGamePlayer>, bool>) (pair =>
    {
      if (!((UnityEngine.Object) pair.Value.player != (UnityEngine.Object) Player.Instance))
        return false;
      return (int) pair.Value.partyState == -requiredBossState || (int) pair.Value.partyState == requiredBossState;
    }));
  }

  protected virtual void Continue() => ++this._continue;

  protected virtual IEnumerator SceneRoutine()
  {
    yield return (object) null;
  }

  protected virtual void Skip()
  {
  }

  public void SkipCutScene()
  {
    if (this._cutSceneRoutine == null)
      return;
    this.StopCoroutine(this._cutSceneRoutine);
    this.Complete();
    this.Skip();
  }

  public bool CheckProgress()
  {
    foreach (Progress progressCompleteTrigger in this._progressCompleteTriggers)
    {
      bool flag;
      if (!SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(progressCompleteTrigger.progressID, out flag) || !flag)
        return false;
    }
    foreach (Progress completeWorldTrigger in this._progressCompleteWorldTriggers)
    {
      bool flag;
      if (!SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolWorld(completeWorldTrigger.progressID, out flag) || !flag)
        return false;
    }
    foreach (Progress incompleteTrigger in this._progessIncompleteTriggers)
    {
      bool flag;
      if (SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(incompleteTrigger.progressID, out flag) & flag)
        return false;
    }
    bool flag1;
    return ((!(bool) (UnityEngine.Object) this.Progress ? 0 : (SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(this._cutsceneProgress.progressID, out flag1) ? 1 : 0)) & (flag1 ? 1 : 0)) == 0 && (!((UnityEngine.Object) this.hasQuest != (UnityEngine.Object) null) || Player.Instance.QuestList.HasQuestOrCompletedQuest(this.hasQuest.name)) && (!((UnityEngine.Object) this.completeQuest != (UnityEngine.Object) null) || Player.Instance.QuestList.HasQuestAndCompletedQuest(this.completeQuest.name));
  }

  protected IEnumerator DialogueTreeChain(
    string opener,
    List<(string, UnityAction)> options,
    List<string> responses,
    List<List<(string, UnityAction)>> options1,
    List<List<string>> closingResponses1,
    bool animateOnComplete)
  {
    Cutscene cutscene = this;
    Dictionary<int, Response> dictionary1 = new Dictionary<int, Response>();
    int responseIndex = 0;
    for (int index1 = 0; index1 < options.Count; ++index1)
    {
      int index = index1;
      dictionary1.Add(index, new Response()
      {
        responseText = (StringFunction) (() => options[index].Item1),
        action = (UnityAction) (() =>
        {
          UnityAction unityAction = options[index].Item2;
          if (unityAction != null)
            unityAction();
          responseIndex = index;
          this.Continue();
        })
      });
    }
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { opener },
      responses = dictionary1
    }, animateOnComplete: false, ignoreDialogueOnGoing: true);
    yield return (object) cutscene.WaitForContinue();
    Dictionary<int, Response> dictionary2 = new Dictionary<int, Response>();
    List<(string, UnityAction)> closingOptions = options1[responseIndex];
    List<string> closingResponses = closingResponses1[responseIndex];
    for (int index2 = 0; index2 < closingOptions.Count; ++index2)
    {
      int index = index2;
      dictionary2.Add(index, new Response()
      {
        responseText = (StringFunction) (() => closingOptions[index].Item1),
        action = (UnityAction) (() =>
        {
          UnityAction unityAction = closingOptions[index].Item2;
          if (unityAction != null)
            unityAction();
          responseIndex = index;
          this.Continue();
        })
      });
    }
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        responses[responseIndex]
      },
      responses = dictionary2
    }, animateOnComplete: false, ignoreDialogueOnGoing: true);
    yield return (object) cutscene.WaitForContinue();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      closingResponses[responseIndex]
    };
    UnityAction onComplete = new UnityAction(cutscene.Continue);
    int num = animateOnComplete ? 1 : 0;
    instance.PushDialogue(dialogue, onComplete, num != 0, true);
    yield return (object) cutscene.WaitForContinue();
  }

  protected IEnumerator DialogueTreeNormal(
    string opener,
    List<(string, UnityAction)> options,
    List<string> responses,
    List<List<(string, UnityAction)>> options1,
    bool animateOnComplete)
  {
    Dictionary<int, Response> dictionary1 = new Dictionary<int, Response>();
    int responseIndex = 0;
    for (int index1 = 0; index1 < options.Count; ++index1)
    {
      int index = index1;
      dictionary1.Add(index, new Response()
      {
        responseText = (StringFunction) (() => options[index].Item1),
        action = (UnityAction) (() =>
        {
          UnityAction unityAction = options[index].Item2;
          if (unityAction != null)
            unityAction();
          responseIndex = index;
          this.Continue();
        })
      });
    }
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { opener },
      responses = dictionary1
    }, animateOnComplete: false, ignoreDialogueOnGoing: true);
    yield return (object) this.WaitForContinue();
    Dictionary<int, Response> dictionary2 = new Dictionary<int, Response>();
    List<(string, UnityAction)> closingOptions = options1[responseIndex];
    for (int index2 = 0; index2 < closingOptions.Count; ++index2)
    {
      int index = index2;
      dictionary2.Add(index, new Response()
      {
        responseText = (StringFunction) (() => closingOptions[index].Item1),
        action = (UnityAction) (() =>
        {
          UnityAction unityAction = closingOptions[index].Item2;
          if (unityAction != null)
            unityAction();
          responseIndex = index;
          this.Continue();
        })
      });
    }
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      responses[responseIndex]
    };
    dialogue.responses = dictionary2;
    int num = animateOnComplete ? 1 : 0;
    instance.PushDialogue(dialogue, animateOnComplete: num != 0, ignoreDialogueOnGoing: true);
    yield return (object) this.WaitForContinue();
  }

  protected IEnumerator DialogueSingleNoResponse(string opener, bool animateOnComplete)
  {
    // ISSUE: reference to a compiler-generated field
    int num1 = this.\u003C\u003E1__state;
    Cutscene cutscene = this;
    if (num1 != 0)
    {
      if (num1 != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>() { opener };
    UnityAction onComplete = new UnityAction(cutscene.Continue);
    int num2 = animateOnComplete ? 1 : 0;
    instance.PushDialogue(dialogue, onComplete, num2 != 0, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  protected IEnumerator DialogueSingle(
    string opener,
    List<(string, UnityAction)> options,
    bool animateOnComplete)
  {
    Cutscene cutscene = this;
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    for (int index1 = 0; index1 < options.Count; ++index1)
    {
      int index = index1;
      dictionary.Add(index, new Response()
      {
        responseText = (StringFunction) (() => options[index].Item1),
        action = (UnityAction) (() =>
        {
          UnityAction unityAction = options[index].Item2;
          if (unityAction == null)
            return;
          unityAction();
        })
      });
    }
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>() { opener };
    dialogue.responses = dictionary;
    UnityAction onComplete = new UnityAction(cutscene.Continue);
    int num = animateOnComplete ? 1 : 0;
    instance.PushDialogue(dialogue, onComplete, num != 0, true);
    yield return (object) cutscene.WaitForContinue();
  }

  protected IEnumerator DialogueSingleWithResponse(
    string opener,
    List<(string, UnityAction)> options,
    List<string> responses,
    bool animateOnComplete)
  {
    Cutscene cutscene = this;
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    int responseIndex = 0;
    for (int index1 = 0; index1 < options.Count; ++index1)
    {
      int index = index1;
      dictionary.Add(index, new Response()
      {
        responseText = (StringFunction) (() => options[index].Item1),
        action = (UnityAction) (() =>
        {
          UnityAction unityAction = options[index].Item2;
          if (unityAction != null)
            unityAction();
          responseIndex = index;
          this.Continue();
        })
      });
    }
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { opener },
      responses = dictionary
    }, animateOnComplete: false, ignoreDialogueOnGoing: true);
    yield return (object) cutscene.WaitForContinue();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      responses[responseIndex]
    };
    UnityAction onComplete = new UnityAction(cutscene.Continue);
    int num = animateOnComplete ? 1 : 0;
    instance.PushDialogue(dialogue, onComplete, num != 0, true);
    yield return (object) cutscene.WaitForContinue();
  }
}
