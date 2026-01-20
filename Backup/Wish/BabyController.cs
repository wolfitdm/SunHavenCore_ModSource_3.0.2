// Decompiled with JetBrains decompiler
// Type: Wish.BabyController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BabyController : SerializedMonoBehaviour, IInitializeOnSceneLoad
{
  private string playerRace;
  [SerializeField]
  private Dictionary<string, GameObject> babyObjects = new Dictionary<string, GameObject>();

  private void OnEnable()
  {
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.AssignBaby();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.AssignBaby);
  }

  public int Order => 600;

  public void Initialize() => this.AssignBaby();

  private void AssignBaby()
  {
    this.DelayOneFrame((Action) (() =>
    {
      foreach (KeyValuePair<string, GameObject> babyObject in this.babyObjects)
        babyObject.Value.SetActive(false);
      switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
      {
        case 0:
          this.playerRace = "Human " + Player.Instance.CheckSkinTone();
          break;
        case 1:
          this.playerRace = "Elf " + Player.Instance.CheckSkinTone();
          break;
        case 2:
          this.playerRace = Player.Instance.CheckAmariType();
          break;
        case 3:
          this.playerRace = "Naga";
          break;
        case 4:
          this.playerRace = "Elemental " + Player.Instance.CheckElementalType();
          break;
        case 5:
          this.playerRace = "Angel " + Player.Instance.CheckSkinTone();
          break;
        case 6:
          this.playerRace = "Demon";
          break;
      }
      GameObject gameObject;
      if (this.babyObjects.TryGetValue(this.playerRace, out gameObject))
        gameObject.SetActive(true);
      Debug.Log((object) ("Assigned Baby " + this.playerRace));
      Debug.Log((object) ("Has Toddler: " + SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasToddler").ToString()));
    }));
  }
}
