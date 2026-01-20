// Decompiled with JetBrains decompiler
// Type: Wish.Relationships
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Relationships : SerializedMonoBehaviour
{
  [SerializeField]
  private RelationshipPanel relationshipPanelPrefab;
  [SerializeField]
  private Transform panel;
  [SerializeField]
  private Sprite marriedIcon;
  [SerializeField]
  private Sprite datingIcon;
  [SerializeField]
  private Sprite[] keepsakeIcons;
  [SerializeField]
  private Sprite[] likeIcons;
  [SerializeField]
  private NavigationElement buttonNavElement;
  private Dictionary<string, RelationshipPanel> relationshipPanels = new Dictionary<string, RelationshipPanel>();

  private void OnEnable()
  {
    foreach (Component component in this.panel)
      DestroyUtilities.DestroyDebug((Object) component.gameObject);
    this.relationshipPanels.Clear();
    this.SetupRelationshipPanel();
  }

  private void Update()
  {
    if (!this.isActiveAndEnabled || Time.frameCount % 30 != 0)
      return;
    this.SetupRelationshipPanel();
  }

  private void SetupRelationshipPanel()
  {
    foreach (KeyValuePair<string, NPCAI> npc in SingletonBehaviour<NPCManager>.Instance._npcs)
    {
      if (npc.Value.Romanceable && !SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(npc.Key) && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TalkedTo" + npc.Key))
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[npc.Key] = 0.0f;
    }
    foreach (KeyValuePair<string, float> relationship in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships)
    {
      string key = relationship.Key;
      NPCAI npc = SingletonBehaviour<NPCManager>.Instance.GetNPC(key);
      Sprite sprite;
      if ((bool) (Object) npc && npc.Romanceable && SingletonBehaviour<NPCManager>.Instance.npcImages.TryGetValue(key, out sprite))
      {
        RelationshipPanel relationshipPanel1;
        RelationshipPanel relationshipPanel2;
        if (this.relationshipPanels.TryGetValue(key, out relationshipPanel1))
        {
          relationshipPanel2 = relationshipPanel1;
        }
        else
        {
          relationshipPanel2 = Object.Instantiate<RelationshipPanel>(this.relationshipPanelPrefab, this.panel);
          this.relationshipPanels[key] = relationshipPanel2;
        }
        relationshipPanel2.npcImage.sprite = sprite;
        relationshipPanel2.npcImage.SetNativeSize();
        relationshipPanel2.npcNameTMP.text = $"{npc.LocalizedActualNPCName}, {npc.LocalizedTitle}";
        float num = relationship.Value;
        bool progressBoolCharacter1 = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Dating" + key);
        bool progressBoolCharacter2 = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MarriedTo" + key);
        for (int index = 0; index < relationshipPanel2.hearts.Count; ++index)
        {
          Image heart = relationshipPanel2.hearts[index];
          heart.fillAmount = num / 5f - (float) index;
          if (progressBoolCharacter2)
            heart.transform.parent.GetChild(1).gameObject.SetActive(false);
          else if (progressBoolCharacter1)
            heart.transform.parent.GetChild(1).gameObject.SetActive(index >= 15);
          else
            heart.transform.parent.GetChild(1).gameObject.SetActive(index >= 10);
        }
        relationshipPanel2.SetGifted(npc.gaveGiftForDay);
        relationshipPanel2.SetGaveKeepsake(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(key + "Keepsake"), this.GetKeepsakeImage(key));
        relationshipPanel2.SetMagazine(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(key + "Magazine"), this.GetMagazineImage(key), npc.LocalizedActualNPCName, this.GetNPCLikesText(key));
        if (progressBoolCharacter2)
        {
          relationshipPanel2.marriedImage.gameObject.SetActive(true);
          relationshipPanel2.marriedImage.sprite = this.marriedIcon;
          relationshipPanel2.marriedImage.GetComponent<Popup>().text = $"{ScriptLocalization.YouAreMarriedTo} {npc.LocalizedActualNPCName}";
          relationshipPanel2.marriedCompleteImage.enabled = true;
        }
        else if (progressBoolCharacter1)
        {
          relationshipPanel2.marriedImage.gameObject.SetActive(true);
          relationshipPanel2.marriedImage.sprite = this.datingIcon;
          relationshipPanel2.marriedImage.GetComponent<Popup>().text = $"{ScriptLocalization.YouAreDating} {npc.LocalizedActualNPCName}";
          relationshipPanel2.marriedCompleteImage.enabled = true;
        }
        else
        {
          relationshipPanel2.marriedImage.gameObject.SetActive(false);
          relationshipPanel2.marriedCompleteImage.enabled = false;
        }
      }
    }
  }

  private Sprite GetKeepsakeImage(string npcName)
  {
    switch (npcName)
    {
      case "Anne":
        return this.keepsakeIcons[0];
      case "Catherine":
        return this.keepsakeIcons[8];
      case "Claude":
        return this.keepsakeIcons[9];
      case "Darius":
        return this.keepsakeIcons[12];
      case "Donovan":
        return this.keepsakeIcons[2];
      case "Elyssia":
        return this.keepsakeIcons[23];
      case "Iris":
        return this.keepsakeIcons[14];
      case "Jun":
        return this.keepsakeIcons[6];
      case "Kai":
        return this.keepsakeIcons[16 /*0x10*/];
      case "Karish":
        return this.keepsakeIcons[22];
      case "Kitty":
        return this.keepsakeIcons[10];
      case "Liam":
        return this.keepsakeIcons[7];
      case "Lucia":
        return this.keepsakeIcons[13];
      case "Lucius":
        return this.keepsakeIcons[20];
      case "Lynn":
        return this.keepsakeIcons[1];
      case "Miyeon":
        return this.keepsakeIcons[18];
      case "Nathaniel":
        return this.keepsakeIcons[5];
      case "Shang":
        return this.keepsakeIcons[19];
      case "Thorian":
        return this.keepsakeIcons[24];
      case "Vaan":
        return this.keepsakeIcons[3];
      case "Vivi":
        return this.keepsakeIcons[17];
      case "Wesley":
        return this.keepsakeIcons[15];
      case "Wornhardt":
        return this.keepsakeIcons[11];
      case "Xyla":
        return this.keepsakeIcons[4];
      case "Zaria":
        return this.keepsakeIcons[21];
      default:
        return (Sprite) null;
    }
  }

  private Sprite GetMagazineImage(string npcName)
  {
    switch (npcName)
    {
      case "Anne":
        return this.likeIcons[0];
      case "Catherine":
        return this.likeIcons[8];
      case "Claude":
        return this.likeIcons[9];
      case "Darius":
        return this.likeIcons[12];
      case "Donovan":
        return this.likeIcons[2];
      case "Elyssia":
        return this.likeIcons[23];
      case "Iris":
        return this.likeIcons[14];
      case "Jun":
        return this.likeIcons[6];
      case "Kai":
        return this.likeIcons[16 /*0x10*/];
      case "Karish":
        return this.likeIcons[22];
      case "Kitty":
        return this.likeIcons[10];
      case "Liam":
        return this.likeIcons[7];
      case "Lucia":
        return this.likeIcons[13];
      case "Lucius":
        return this.likeIcons[20];
      case "Lynn":
        return this.likeIcons[1];
      case "Miyeon":
        return this.likeIcons[18];
      case "Nathaniel":
        return this.likeIcons[5];
      case "Shang":
        return this.likeIcons[19];
      case "Thorian":
        return this.likeIcons[24];
      case "Vaan":
        return this.likeIcons[3];
      case "Vivi":
        return this.likeIcons[17];
      case "Wesley":
        return this.likeIcons[15];
      case "Wornhardt":
        return this.likeIcons[11];
      case "Xyla":
        return this.likeIcons[4];
      case "Zaria":
        return this.likeIcons[21];
      default:
        return (Sprite) null;
    }
  }

  private string GetNPCLikesText(string npcName)
  {
    switch (npcName)
    {
      case "Anne":
        return ScriptLocalization.RNPC_Anne_Likes;
      case "Catherine":
        return ScriptLocalization.RNPC_Catherine_Likes;
      case "Claude":
        return ScriptLocalization.RNPC_Claude_Likes;
      case "Darius":
        return ScriptLocalization.RNPC_Darius_Likes;
      case "Donovan":
        return ScriptLocalization.RNPC_Donovan_Likes;
      case "Elyssia":
        return ScriptLocalization.RNPC_Elyssia_Likes;
      case "Iris":
        return ScriptLocalization.RNPC_Iris_Likes;
      case "Jun":
        return ScriptLocalization.RNPC_Jun_Likes;
      case "Kai":
        return ScriptLocalization.RNPC_Kai_Likes;
      case "Karish":
        return ScriptLocalization.RNPC_Karish_Likes;
      case "Kitty":
        return ScriptLocalization.RNPC_Kitty_Likes;
      case "Liam":
        return ScriptLocalization.RNPC_Liam_Likes;
      case "Lucia":
        return ScriptLocalization.RNPC_Lucia_Likes;
      case "Lucius":
        return ScriptLocalization.RNPC_Lucius_Likes;
      case "Lynn":
        return ScriptLocalization.RNPC_Lynn_Likes;
      case "Miyeon":
        return ScriptLocalization.RNPC_Miyeon_Likes;
      case "Nathaniel":
        return ScriptLocalization.RNPC_Nathaniel_Likes;
      case "Shang":
        return ScriptLocalization.RNPC_Shang_Likes;
      case "Thorian":
        return ScriptLocalization.RNPC_Thorian_Likes;
      case "Vaan":
        return ScriptLocalization.RNPC_Vaan_Likes;
      case "Vivi":
        return ScriptLocalization.RNPC_Vivi_Likes;
      case "Wesley":
        return ScriptLocalization.RNPC_Wesley_Likes;
      case "Wornhardt":
        return ScriptLocalization.RNPC_Wornhardt_Likes;
      case "Xyla":
        return ScriptLocalization.RNPC_Xyla_Likes;
      case "Zaria":
        return ScriptLocalization.RNPC_Zaria_Likes;
      default:
        return (string) null;
    }
  }
}
