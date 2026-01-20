// Decompiled with JetBrains decompiler
// Type: Wish.SpellSelectionHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SpellSelectionHandler : MonoBehaviour
{
  public TextMeshProUGUI spell1TMP;
  public TextMeshProUGUI spell2TMP;
  public TextMeshProUGUI spell3TMP;
  public TextMeshProUGUI spell4TMP;
  public GameObject spell1;
  public GameObject spell2;
  public GameObject spell3;
  public GameObject spell4;
  public Transform spellSlot1;
  public Transform spellSlot2;

  private void Start()
  {
    if ((bool) (Object) Player.Instance)
    {
      Player.Instance.onSetSpell1 += (UnityAction<ushort>) (x => this.DisableNotification1());
      Player.Instance.onSetSpell2 += (UnityAction<ushort>) (x => this.DisableNotification2());
    }
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() =>
      {
        Player.Instance.onSetSpell1 += (UnityAction<ushort>) (x => this.DisableNotification1());
        Player.Instance.onSetSpell2 += (UnityAction<ushort>) (x => this.DisableNotification2());
      });
  }

  private void DisableNotification1()
  {
    SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(26);
  }

  private void DisableNotification2()
  {
    SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(27);
  }

  private void Update()
  {
    if (!(bool) (Object) Player.Instance || Cutscene.Active)
      return;
    this.spell1TMP.text = PlayerInput.GetKeybind("Spell1");
    this.spell2TMP.text = PlayerInput.GetKeybind("Spell2");
    this.spell3TMP.text = PlayerInput.GetKeybind("Spell3");
    this.spell4TMP.text = PlayerInput.GetKeybind("Spell4");
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("intro"))
      return;
    if ((Object) Player.Instance.Spell1 != (Object) null)
      this.DisableNotification1();
    if ((Object) Player.Instance.Spell2 != (Object) null)
      this.DisableNotification2();
    int num = 0;
    if (GameSave.Combat.GetNode("Combat1a"))
      ++num;
    if (GameSave.Combat.GetNode("Combat5a"))
      ++num;
    if (GameSave.Combat.GetNode("Combat7a"))
      ++num;
    if (GameSave.Combat.GetNode("Combat10a"))
      ++num;
    if (GameSave.Farming.GetNode("Farming7a"))
      ++num;
    if (GameSave.Farming.GetNode("Farming5a"))
      ++num;
    if (GameSave.Mining.GetNode("Mining4a"))
      ++num;
    if (GameSave.Combat.GetNode("Combat10d"))
      ++num;
    if (GameSave.Exploration.GetNode("Exploration5b"))
      ++num;
    if (GameSave.Fishing.GetNode("Fishing7a"))
      ++num;
    if (GameSave.CurrentCharacter.race == (byte) 6 || GameSave.CurrentCharacter.race == (byte) 5 || GameSave.CurrentCharacter.race == (byte) 4)
      ++num;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedSHTeleport") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedBSDTeleport"))
      ++num;
    if (num > 0 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("LearnedSpell"))
    {
      string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Spell1");
      string text;
      if (!MouseVisualManager.UsingController)
        text = $"{ScriptLocalization.Tooltips_Spells_Text05}\n\n <style=\"KeyPress\">Left-click</style> {ScriptLocalization.Tooltips_Spells_Text01} <style=\"KeyPress\">left-click</style> {ScriptLocalization.Tooltips_Spells_Text02} <style=\"KeyPress\"> {controllerGlyph}</style> {ScriptLocalization.Tooltips_Spells_Text03}";
      else
        text = $"{ScriptLocalization.Tooltips_Spells_Text05}\n\n {ScriptLocalization.Tooltips_Spells_Text04} <style=\"KeyPress\">' {controllerGlyph}'</style> {ScriptLocalization.Tooltips_Spells_Text03}";
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Spells_Title, text, new List<(Transform, Vector3, Direction)>()
      {
        (this.spellSlot1, new Vector3(0.0f, 65f, 0.0f), Direction.South)
      }, 26, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LearnedSpell", true)));
    }
    if (num > 1 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("LearnedSpell2"))
    {
      string controllerGlyph = JoystickGlyphs.GetControllerGlyph("Spell2");
      string text;
      if (!MouseVisualManager.UsingController)
        text = $"{ScriptLocalization.Tooltips_Spells_Text05}\n\n <style=\"KeyPress\">Left-click</style> {ScriptLocalization.Tooltips_Spells_Text01} <style=\"KeyPress\">left-click</style> {ScriptLocalization.Tooltips_Spells_Text02} <style=\"KeyPress\">' {controllerGlyph}'</style> {ScriptLocalization.Tooltips_Spells_Text03}";
      else
        text = $"{ScriptLocalization.Tooltips_Spells_Text05}\n\n {ScriptLocalization.Tooltips_Spells_Text04} <style=\"KeyPress\">' {controllerGlyph}'</style> {ScriptLocalization.Tooltips_Spells_Text03}";
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Spells_Title, text, new List<(Transform, Vector3, Direction)>()
      {
        (this.spellSlot2, new Vector3(0.0f, 65f, 0.0f), Direction.South)
      }, 27, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LearnedSpell2", true)));
    }
    this.spell1.SetActive(num >= 1);
    this.spell2.SetActive(num >= 2);
    this.spell3.SetActive(num >= 3);
    this.spell4.SetActive(num >= 4);
  }

  private class PreviousValues
  {
    public KeyCode spell1;
    public KeyCode spell2;
    public KeyCode spell3;
    public KeyCode spell4;
  }
}
