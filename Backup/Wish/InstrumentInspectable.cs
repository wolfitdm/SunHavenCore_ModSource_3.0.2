// Decompiled with JetBrains decompiler
// Type: Wish.InstrumentInspectable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class InstrumentInspectable : Decoration, IInteractable
{
  [SerializeField]
  private AudioClip music;
  [SerializeField]
  private AudioSource audioSource;
  [SerializeField]
  private AudioSource otherAudioSource;
  private int[] songList;
  [SerializeField]
  private bool isPlayable;
  private bool isPlaying;
  private float volume;
  private RecordPlayerData data;

  protected override void Awake() => base.Awake();

  private void Start()
  {
    this.songList = new int[2]{ 2211, 2200 };
    this.otherAudioSource = this.audioSource;
    this.TurnOn(false);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    Database.GetData<RecordData>(this.songList[UnityEngine.Random.Range(0, this.songList.Length)], (Action<RecordData>) (recordData =>
    {
      this.TurnOn(!this.data.on, (bool) (UnityEngine.Object) recordData ? recordData.id : this.data.recordID, true);
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }));
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.isPlaying ? "Stop" : "Play"
        },
        canInteract = this.isPlayable
      };
    }
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<RecordPlayerData>(decorationData.meta, ref this.data))
    {
      this.data.on = false;
      this.data.recordID = 0;
    }
    this.TurnOn(this.data.on, this.data.recordID);
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<RecordPlayerData>(this.data);
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    if (!Decoration.DeserializeMeta<RecordPlayerData>(newMeta, ref this.data))
    {
      this.data.on = false;
      this.data.recordID = 0;
    }
    this.SaveMeta();
    this.TurnOn(this.data.on, this.data.recordID);
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (GameManager.ApplicationQuitting || GameManager.SceneTransitioning || !(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance || !this.data.on)
      return;
    this.TurnOn(false);
  }

  private void TurnOn(bool on, int record = 0, bool fromPlayer = false)
  {
    if (record == 0)
      record = this.data.recordID;
    Database.GetData<RecordData>(record, (Action<RecordData>) (recordData =>
    {
      if (!(bool) (UnityEngine.Object) recordData)
        return;
      recordData.LoadRecordMusic((UnityAction<AudioClip>) (x =>
      {
        this.music = x;
        this.volume = recordData.recordVolume;
        this.data.recordID = record;
        this.data.on = on;
        if (on && (bool) (UnityEngine.Object) this.music)
        {
          foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
          {
            if (keyValuePair.Value is InstrumentInspectable instrumentInspectable2 && (UnityEngine.Object) instrumentInspectable2 != (UnityEngine.Object) this && instrumentInspectable2.isPlaying)
            {
              instrumentInspectable2.music = this.music;
              this.otherAudioSource = instrumentInspectable2.audioSource;
            }
          }
          MainMusic.Volume = 0.0f;
          this.isPlaying = true;
          this.audioSource.volume = this.volume;
          this.audioSource.clip = this.music;
          this.audioSource.timeSamples = this.otherAudioSource.timeSamples;
          this.audioSource.Play();
          this.Invoke("SongEnd", this.music.length);
        }
        else
        {
          this.isPlaying = false;
          if (!this.CheckIfPlaying())
            MainMusic.Volume = 1f;
          this.audioSource.volume = 0.0f;
        }
      }));
    }));
  }

  private void SongEnd() => this.TurnOn(false);

  private bool CheckIfPlaying()
  {
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
    {
      if (keyValuePair.Value is InstrumentInspectable instrumentInspectable && instrumentInspectable.isPlaying)
        return true;
    }
    return false;
  }
}
