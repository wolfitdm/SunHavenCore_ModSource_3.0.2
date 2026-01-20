// Decompiled with JetBrains decompiler
// Type: Wish.HouseRomanceRooms
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class HouseRomanceRooms : SerializedMonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private Dictionary<string, GameObject> npcRoomObjects = new Dictionary<string, GameObject>();
  [SerializeField]
  private GameObject notMarriedObjects;
  [SerializeField]
  private GameObject marriageOvernightCutsceneCam;

  public int Order => 5;

  private void OnDisable()
  {
    Player.Instance.OnSleeping -= new UnityAction(this.TurnOffMarriageOvernightCutsceneCam);
  }

  public void Initialize()
  {
    foreach (KeyValuePair<string, GameObject> npcRoomObject in this.npcRoomObjects)
      npcRoomObject.Value.SetActive(false);
    string marriedNpcFromHouse = HouseRomanceRooms.GetMarriedNPCFromHouse();
    if (marriedNpcFromHouse.IsNullOrWhitespace())
    {
      this.notMarriedObjects.SetActive(true);
    }
    else
    {
      GameObject gameObject;
      if (this.npcRoomObjects.TryGetValue(marriedNpcFromHouse, out gameObject))
      {
        this.notMarriedObjects.SetActive(false);
        gameObject.SetActive(true);
      }
      Player.Instance.OnSleeping += new UnityAction(this.TurnOffMarriageOvernightCutsceneCam);
    }
  }

  public static string GetMarriedNPCFromHouse()
  {
    return PlayerHouse.currentHouseData == null ? SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith") : PlayerHouse.currentHouseData.marriedNPC;
  }

  private void TurnOffMarriageOvernightCutsceneCam()
  {
    if (!((Object) this.marriageOvernightCutsceneCam != (Object) null))
      return;
    this.marriageOvernightCutsceneCam.SetActive(false);
  }
}
