// Decompiled with JetBrains decompiler
// Type: Wish.BernardSecretSantaIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BernardSecretSantaIntroCutscene : Cutscene
{
  public NPCAI bernard;
  private string secretSantaQuest;
  private string[] rnpcs = new string[25]
  {
    "Anne",
    "Lynn",
    "Donovan",
    "Vaan",
    "Xyla",
    "Nathaniel",
    "Jun",
    "Liam",
    "Catherine",
    "Claude",
    "Kitty",
    "Wornhardt",
    "Darius",
    "Lucia",
    "Iris",
    "Wesley",
    "Kai",
    "Vivi",
    "Miyeon",
    "Shang",
    "Lucius",
    "Karish",
    "Zaria",
    "Elyssia",
    "Thorian"
  };
  private string santaPick;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.bernard.EndInteract(0);
    this.bernard.canInteract = false;
    NPCAI bernard = this.bernard;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(368.5f, 126.3953f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(370.5f, 126.3953f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(370.5f, 124.3953f, 0.0f)
    });
    path.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(384.5f, 124.3953f, 0.0f)
    });
    UnityAction onComplete = (UnityAction) (() =>
    {
      this.bernard.onInteract = (UnityAction) null;
      this.bernard.canInteract = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernard);
    });
    bernard.SetFullPath(path, onComplete, 0.0f, true);
  }

  protected override IEnumerator SceneRoutine()
  {
    BernardSecretSantaIntroCutscene santaIntroCutscene = this;
    santaIntroCutscene.PickSecretSanta();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) santaIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_ExplainSecertSanta_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O1A, (UnityAction) null),
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O1B, (UnityAction) null)
    }, false);
    yield return (object) santaIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_ExplainSecertSanta_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O2, (UnityAction) null)
    }, false);
    yield return (object) santaIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_ExplainSecertSanta_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O3, (UnityAction) null)
    }, false);
    yield return (object) santaIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_ExplainSecertSanta_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O4, (UnityAction) null)
    }, false);
    yield return (object) santaIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_ExplainSecertSanta_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O5, (UnityAction) null)
    }, false);
    yield return (object) santaIntroCutscene.DialogueSingle($"{ScriptLocalization.WinterFest_ExplainSecertSanta_D6}<color=#39CCFF>{santaIntroCutscene.santaPick}</color>!", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O6, (UnityAction) null)
    }, false);
    int reponse = 0;
    yield return (object) santaIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_ExplainSecertSanta_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O7A, (UnityAction) (() => reponse = 0)),
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O7B, (UnityAction) (() => reponse = 1))
    }, false);
    if (reponse == 0)
      santaIntroCutscene.StartCoroutine(santaIntroCutscene.ExplainAgain());
    else
      santaIntroCutscene.StartCoroutine(santaIntroCutscene.Understood());
  }

  private IEnumerator ExplainAgain()
  {
    BernardSecretSantaIntroCutscene santaIntroCutscene = this;
    int reponse = 0;
    yield return (object) santaIntroCutscene.DialogueSingle(ScriptLocalization.WinterFest_ExplainSecertSanta_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O7A, (UnityAction) (() => reponse = 0)),
      (ScriptLocalization.WinterFest_ExplainSecertSanta_O7B, (UnityAction) (() => reponse = 1))
    }, false);
    if (reponse == 0)
      santaIntroCutscene.StartCoroutine(santaIntroCutscene.ExplainAgain());
    else
      santaIntroCutscene.StartCoroutine(santaIntroCutscene.Understood());
  }

  private IEnumerator Understood()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    BernardSecretSantaIntroCutscene santaIntroCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      Player.Instance.QuestList.StartQuest(santaIntroCutscene.secretSantaQuest);
      santaIntroCutscene.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) santaIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.WinterFest_ExplainSecertSanta_D9, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void PickSecretSanta()
  {
    this.santaPick = this.rnpcs[Random.Range(0, this.rnpcs.Length)];
    this.AssignSecretSanta();
  }

  private void AssignSecretSanta()
  {
    if (this.santaPick == "Vivi" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedVivi"))
      this.PickSecretSanta();
    else if (this.santaPick == "Kai" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKai"))
      this.PickSecretSanta();
    else if (this.santaPick == "Miyeon" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedMiyeon"))
      this.PickSecretSanta();
    else if (this.santaPick == "Shang" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedShang"))
      this.PickSecretSanta();
    else if (this.santaPick == "Zaria" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CuredZaria"))
      this.PickSecretSanta();
    else if (this.santaPick == "Karish" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedKarish"))
      this.PickSecretSanta();
    else if (this.santaPick == "Elyissa" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia"))
      this.PickSecretSanta();
    else if (this.santaPick == "Thorian" && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedElyssia"))
    {
      this.PickSecretSanta();
    }
    else
    {
      string santaPick = this.santaPick;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(santaPick))
      {
        case 82695728:
          if (!(santaPick == "Zaria"))
            break;
          this.secretSantaQuest = "SecretSantaZaria";
          break;
        case 212006823:
          if (!(santaPick == "Elyssia"))
            break;
          this.secretSantaQuest = "SecretSantaElyssia";
          break;
        case 240145946:
          if (!(santaPick == "Wornhardt"))
            break;
          this.secretSantaQuest = "SecretSantaWornhardt";
          break;
        case 672137015:
          if (!(santaPick == "Claude"))
            break;
          this.secretSantaQuest = "SecretSantaClaude";
          break;
        case 722107267:
          if (!(santaPick == "Karish"))
            break;
          this.secretSantaQuest = "SecretSantaKarish";
          break;
        case 901107324:
          if (!(santaPick == "Donovan"))
            break;
          this.secretSantaQuest = "SecretSantaDonovan";
          break;
        case 1095679858:
          if (!(santaPick == "Lynn"))
            break;
          this.secretSantaQuest = "SecretSantaLynn";
          break;
        case 1148609073:
          if (!(santaPick == "Vivi"))
            break;
          this.secretSantaQuest = "SecretSantaVivi";
          break;
        case 1187066338:
          if (!(santaPick == "Jun"))
            break;
          this.secretSantaQuest = "SecretSantaJun";
          break;
        case 1193249308:
          if (!(santaPick == "Miyeon"))
            break;
          this.secretSantaQuest = "SecretSantaMiyeon";
          break;
        case 1304169048:
          if (!(santaPick == "Thorian"))
            break;
          this.secretSantaQuest = "SecretSantaThorian";
          break;
        case 1349754343:
          if (!(santaPick == "Anne"))
            break;
          this.secretSantaQuest = "SecretSantaAnne";
          break;
        case 1879472056:
          if (!(santaPick == "Liam"))
            break;
          this.secretSantaQuest = "SecretSantaLiam";
          break;
        case 1900052186:
          if (!(santaPick == "Shang"))
            break;
          this.secretSantaQuest = "SecretSantaShang";
          break;
        case 2047713598:
          if (!(santaPick == "Lucius"))
            break;
          this.secretSantaQuest = "SecretSantaLucius";
          break;
        case 2187006880:
          if (!(santaPick == "Kitty"))
            break;
          this.secretSantaQuest = "SecretSantaKitty";
          break;
        case 2420441721:
          if (!(santaPick == "Xyla"))
            break;
          this.secretSantaQuest = "SecretSantaXyla";
          break;
        case 2566288759:
          if (!(santaPick == "Darius"))
            break;
          this.secretSantaQuest = "SecretSantaDarius";
          break;
        case 2770332896:
          if (!(santaPick == "Wesley"))
            break;
          this.secretSantaQuest = "SecretSantaWesley";
          break;
        case 2933351366:
          if (!(santaPick == "Iris"))
            break;
          this.secretSantaQuest = "SecretSantaIris";
          break;
        case 2967287925:
          if (!(santaPick == "Lucia"))
            break;
          this.secretSantaQuest = "SecretSantaLucia";
          break;
        case 2997951036:
          if (!(santaPick == "Catherine"))
            break;
          this.secretSantaQuest = "SecretSantaCatherine";
          break;
        case 3156368639:
          if (!(santaPick == "Nathaniel"))
            break;
          this.secretSantaQuest = "SecretSantaNathaniel";
          break;
        case 3463935375:
          if (!(santaPick == "Vaan"))
            break;
          this.secretSantaQuest = "SecretSantaVaan";
          break;
        case 3574614088:
          if (!(santaPick == "Kai"))
            break;
          this.secretSantaQuest = "SecretSantaKai";
          break;
      }
    }
  }
}
