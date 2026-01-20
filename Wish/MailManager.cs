// Decompiled with JetBrains decompiler
// Type: Wish.MailManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MailManager : SingletonBehaviour<MailManager>
{
  public MailAsset[] AllMail;
  private Dictionary<string, MailAsset> mailDictionary = new Dictionary<string, MailAsset>();

  private new void Awake()
  {
    foreach (MailAsset mailAsset in this.AllMail)
      this.mailDictionary[mailAsset.name] = mailAsset;
    if ((bool) (Object) Player.Instance)
      this.UpdateMailForDay();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.UpdateMailForDay);
  }

  public MailAsset GetMail(string name)
  {
    MailAsset mailAsset;
    return !this.mailDictionary.TryGetValue(name, out mailAsset) ? (MailAsset) null : mailAsset;
  }

  public void UpdateMailForDay()
  {
    MailAsset[] allMail = this.AllMail;
label_15:
    for (int index = 0; index < allMail.Length; ++index)
    {
      MailAsset mail = allMail[index];
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(mail.name) && (!mail.hasRelationshipRequirement || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(mail.npcRelationship.NPCname) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[mail.npcRelationship.NPCname] >= (double) mail.npcRelationship.relationship))
      {
        foreach (Progress characterProgressId in mail.characterProgressIDs)
        {
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressId.progressID))
            goto label_15;
        }
        foreach (Progress worldProgressId in mail.worldProgressIDs)
        {
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressId.progressID))
            goto label_15;
        }
        Player.Instance.SendMail(mail);
      }
    }
  }
}
