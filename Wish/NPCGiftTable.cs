// Decompiled with JetBrains decompiler
// Type: Wish.NPCGiftTable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "NPCGiftTable", menuName = "NPCGiftTable", order = 13)]
[Serializable]
public class NPCGiftTable : ScriptableObject
{
  [Header("Love (+4)")]
  public List<SerializedItemData> love2;
  public List<GiftResponses> loveGiftResponses;
  [Header("Like (+3)")]
  public List<SerializedItemData> like2;
  public List<GiftResponses> likeGiftResponses;
  [Header("Good (+1)")]
  public List<SerializedItemData> good2;
  public List<GiftResponses> goodGiftResponses;
  [Header("Dislike (-1)")]
  public List<SerializedItemData> dislike2;
  public List<GiftResponses> dislikeGiftResponses;
  [Header("Unique Gifts")]
  public List<UniqueGiftResponses2> uniqueGifts2;
  private Dictionary<int, int> increaseDictionary = new Dictionary<int, int>();
  [Header("Birthday")]
  public int birthDay;
  public Season birthMonth;
  public List<GiftResponses> birthdayGiftResponses;

  public void SetupNPCGiftTable()
  {
    foreach (SerializedItemData serializedItemData in this.love2)
      this.increaseDictionary[serializedItemData.id] = 4;
    foreach (SerializedItemData serializedItemData in this.like2)
      this.increaseDictionary[serializedItemData.id] = 3;
    foreach (SerializedItemData serializedItemData in this.good2)
      this.increaseDictionary[serializedItemData.id] = 1;
    foreach (SerializedItemData serializedItemData in this.dislike2)
      this.increaseDictionary[serializedItemData.id] = -1;
  }

  public int GetGiftIncrease(int id, int originalHearts)
  {
    int num;
    return this.increaseDictionary.TryGetValue(id, out num) ? num : originalHearts;
  }
}
