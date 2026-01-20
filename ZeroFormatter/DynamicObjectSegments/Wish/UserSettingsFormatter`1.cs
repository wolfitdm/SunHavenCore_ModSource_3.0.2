// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.UserSettingsFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;
using ZeroFormatter.Segments;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class UserSettingsFormatter<TTypeResolver> : Formatter<TTypeResolver, UserSettings> where TTypeResolver : ITypeResolver, new()
{
  public virtual int? GetLength() => new int?();

  public override int Serialize(ref byte[] bytes, int offset, UserSettings value)
  {
    if (value is IZeroFormatterSegment formatterSegment)
      return formatterSegment.Serialize(ref bytes, offset);
    if (value == null)
    {
      BinaryUtil.WriteInt32(ref bytes, offset, -1);
      return 4;
    }
    int startOffset = offset;
    offset += 96 /*0x60*/;
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, float>(ref bytes, startOffset, offset, 0, value.MasterAudioLevel);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, float>(ref bytes, startOffset, offset, 1, value.MusicAudioLevel);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, float>(ref bytes, startOffset, offset, 2, value.SoundEffectsAudioLevel);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, float>(ref bytes, startOffset, offset, 3, value.AmbientSoundAudioLevel);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, SerializedVector4Int>(ref bytes, startOffset, offset, 4, value.Resolution);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 5, value.Zoom);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 6, value.PauseDuringDialogue);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 7, value.PauseDuringCutscenes);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 8, value.EnableCheats);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 9, value.DaySpeed);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<Button, ButtonData>>(ref bytes, startOffset, offset, 10, value.keyBinds);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 11, value.SkipTutorials);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 12, value.DisableShadows);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 13, value.DisableSeasonalPests);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 14, value.DisableSeasonalCropEffects);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 15, value.DisableSeasonalBosses);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 16 /*0x10*/, value.Invincible);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 17, value.WeatherOverlays);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 18, value.DisableSeasonalParticleEffects);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 19, value.DisableCropDoneParticles);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 20, value.RunInBackground);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, float>(ref bytes, startOffset, offset, 21, value.UIZoom);
    return ObjectSegmentHelper.WriteSize(ref bytes, startOffset, offset, 21);
  }

  public override UserSettings Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = BinaryUtil.ReadInt32(ref bytes, offset);
    if (byteSize != -1)
      return (UserSettings) new UserSettingsObjectSegment<TTypeResolver>(tracker, new ArraySegment<byte>(bytes, offset, byteSize));
    byteSize = 4;
    return (UserSettings) null;
  }
}
