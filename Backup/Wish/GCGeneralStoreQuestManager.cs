// Decompiled with JetBrains decompiler
// Type: Wish.GCGeneralStoreQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GCGeneralStoreQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  private NPCAI curioShopmaster;
  [SerializeField]
  private GameObject merchantTablesGO;

  public void Initialize()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCGeneralStore"))
      this.UpdateCurioShopmasterDialogue();
    this.merchantTablesGO.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedGCGeneralStore"));
  }

  public int Order => 1000;

  private void UpdateCurioShopmasterDialogue()
  {
    this.curioShopmaster = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(ScriptLocalization.NPCName_CurioShopmaster);
    this.curioShopmaster.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.TheCurioBazaar_D01
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NoProblem),
            action = (UnityAction) (() => this.curioShopmaster.EndInteract(0))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.curioShopmaster.EndInteract(0))
          }
        }
      }
    });
  }

  public void CancelCurioShopmasterDialogueOverride()
  {
    this.curioShopmaster.CancelDialogueOverride();
  }
}
