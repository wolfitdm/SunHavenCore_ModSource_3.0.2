// Decompiled with JetBrains decompiler
// Type: Wish.WitherballStealCrownController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WitherballStealCrownController : MonoBehaviour
{
  public static WitherballStealCrownController Instance;
  [SerializeField]
  private GameObject[] searchSpots;
  [SerializeField]
  private int crownLocation;
  [SerializeField]
  private int searchedAmt;
  [SerializeField]
  private WitherballStealCrownResultsCutscene resultCutscene;
  public bool StoleCrown;
  public bool FailedToFindCrown;
  public bool CaughtByDarius;
  public bool CaughtByXyla;
  private bool isSearching;
  private Coroutine dariusPathingCoroutine;
  private Coroutine xylaPathingCoroutine;
  [Header("Darius")]
  [SerializeField]
  private NPCAI darius;
  [SerializeField]
  private List<PathDescription> dariusPathOne;
  [SerializeField]
  private List<PathDescription> dariusPathTwo;
  [SerializeField]
  private List<PathDescription> dariusPathThree;
  [Header("Xyla")]
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private List<PathDescription> xylaPathOne;
  [SerializeField]
  private List<PathDescription> xylaPathTwo;
  [SerializeField]
  private List<PathDescription> xylaPathThree;

  public void Awake()
  {
    WitherballStealCrownController.Instance = this;
    this.isSearching = true;
    this.crownLocation = UnityEngine.Random.Range(2, this.searchSpots.Length);
    this.StartCoroutine(this.InitializeNPCs());
  }

  private IEnumerator InitializeNPCs()
  {
    WitherballStealCrownController stealCrownController = this;
    yield return (object) null;
    stealCrownController.darius._pathMoveSpeed = 1f;
    stealCrownController.xyla._pathMoveSpeed = 1f;
    if (stealCrownController.darius._talking)
    {
      // ISSUE: reference to a compiler-generated method
      yield return (object) new WaitUntil(new Func<bool>(stealCrownController.\u003CInitializeNPCs\u003Eb__21_0));
    }
    if (stealCrownController.xyla._talking)
    {
      // ISSUE: reference to a compiler-generated method
      yield return (object) new WaitUntil(new Func<bool>(stealCrownController.\u003CInitializeNPCs\u003Eb__21_1));
    }
    stealCrownController.StartNPCsWalking();
  }

  private void StartNPCsWalking()
  {
    if (this.dariusPathingCoroutine != null)
      this.StopCoroutine(this.dariusPathingCoroutine);
    if (this.xylaPathingCoroutine != null)
      this.StopCoroutine(this.xylaPathingCoroutine);
    this.dariusPathingCoroutine = this.StartCoroutine(this.DariusPathing());
    this.xylaPathingCoroutine = this.StartCoroutine(this.XylaPathing());
  }

  private void Dialogue(string text)
  {
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { text },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_SearchSpot_R2),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  public void SearchSucceed()
  {
    ++this.searchedAmt;
    if (this.crownLocation == this.searchedAmt)
    {
      this.StoleCrown = true;
      this.isSearching = false;
      if (this.dariusPathingCoroutine != null)
        this.StopCoroutine(this.dariusPathingCoroutine);
      if (this.xylaPathingCoroutine != null)
        this.StopCoroutine(this.xylaPathingCoroutine);
      this.resultCutscene.Begin();
    }
    else
    {
      DialogueController.Instance.SetDefaultBox((string) null);
      DOVirtual.DelayedCall(0.4f, (TweenCallback) (() => this.Dialogue(ScriptLocalization.Witherball_SearchSpot_D2)));
    }
  }

  public void GotCaught(string caughtBy)
  {
    this.isSearching = false;
    this.FailedToFindCrown = true;
    if (this.dariusPathingCoroutine != null)
      this.StopCoroutine(this.dariusPathingCoroutine);
    if (this.xylaPathingCoroutine != null)
      this.StopCoroutine(this.xylaPathingCoroutine);
    switch (caughtBy)
    {
      case "Darius":
        this.CaughtByDarius = true;
        this.resultCutscene.Begin();
        break;
      case "Xyla":
        this.CaughtByXyla = true;
        this.resultCutscene.Begin();
        break;
    }
  }

  private IEnumerator DariusPathing()
  {
    WitherballStealCrownController stealCrownController1 = this;
    while (stealCrownController1.isSearching)
    {
      WitherballStealCrownController stealCrownController = stealCrownController1;
      bool pathOneComplete = false;
      stealCrownController1.darius.SetFullPath(stealCrownController1.dariusPathOne, (UnityAction) (() => pathOneComplete = true), 0.0f, true);
      yield return (object) new WaitUntil((Func<bool>) (() => pathOneComplete || !stealCrownController.isSearching));
      if (!stealCrownController1.isSearching)
        break;
      yield return (object) new WaitForSeconds(5f);
      if (!stealCrownController1.isSearching)
        break;
      bool pathTwoComplete = false;
      stealCrownController1.darius.SetFullPath(stealCrownController1.dariusPathTwo, (UnityAction) (() => pathTwoComplete = true), 0.0f, true);
      yield return (object) new WaitUntil((Func<bool>) (() => pathTwoComplete || !stealCrownController.isSearching));
      if (!stealCrownController1.isSearching)
        break;
      yield return (object) new WaitForSeconds(5f);
      if (!stealCrownController1.isSearching)
        break;
      bool pathThreeComplete = false;
      stealCrownController1.darius.SetFullPath(stealCrownController1.dariusPathThree, (UnityAction) (() => pathThreeComplete = true), 0.0f, true);
      yield return (object) new WaitUntil((Func<bool>) (() => pathThreeComplete || !stealCrownController.isSearching));
      if (!stealCrownController1.isSearching)
        break;
      yield return (object) new WaitForSeconds(5f);
    }
  }

  private IEnumerator XylaPathing()
  {
    WitherballStealCrownController stealCrownController1 = this;
    while (stealCrownController1.isSearching)
    {
      WitherballStealCrownController stealCrownController = stealCrownController1;
      bool pathOneComplete = false;
      stealCrownController1.xyla.SetFullPath(stealCrownController1.xylaPathOne, (UnityAction) (() => pathOneComplete = true), 0.0f, true);
      yield return (object) new WaitUntil((Func<bool>) (() => pathOneComplete || !stealCrownController.isSearching));
      if (!stealCrownController1.isSearching)
        break;
      yield return (object) new WaitForSeconds(5f);
      if (!stealCrownController1.isSearching)
        break;
      bool pathTwoComplete = false;
      stealCrownController1.xyla.SetFullPath(stealCrownController1.xylaPathTwo, (UnityAction) (() => pathTwoComplete = true), 0.0f, true);
      yield return (object) new WaitUntil((Func<bool>) (() => pathTwoComplete || !stealCrownController.isSearching));
      if (!stealCrownController1.isSearching)
        break;
      yield return (object) new WaitForSeconds(5f);
      if (!stealCrownController1.isSearching)
        break;
      bool pathThreeComplete = false;
      stealCrownController1.xyla.SetFullPath(stealCrownController1.xylaPathThree, (UnityAction) (() => pathThreeComplete = true), 0.0f, true);
      yield return (object) new WaitUntil((Func<bool>) (() => pathThreeComplete || !stealCrownController.isSearching));
      if (!stealCrownController1.isSearching)
        break;
      yield return (object) new WaitForSeconds(5f);
    }
  }
}
