// Decompiled with JetBrains decompiler
// Type: TestActivatior
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using Wish;

#nullable disable
public class TestActivatior : MonoBehaviour
{
  [SerializeField]
  private GameObject kidUI;
  private Player player;

  private void Start()
  {
    this.kidUI.SetActive(false);
    this.player = Object.FindObjectOfType<Player>();
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Semicolon))
      this.ToggleUI();
    if (!Input.GetKeyDown(KeyCode.BackQuote))
      return;
    Debug.Log((object) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.KidClothingDatas);
  }

  private void ToggleUI() => this.kidUI.SetActive(!this.kidUI.activeSelf);
}
