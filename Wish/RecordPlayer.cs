// Decompiled with JetBrains decompiler
// Type: Wish.RecordPlayer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class RecordPlayer : Decoration, IInteractable
{
  [SerializeField]
  private AudioClip music;
  private float volume;
  private RecordPlayerData data;
  private Animator animator;

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.graphics.GetComponent<Animator>();
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || !(Player.Instance.ItemData is RecordData itemData))
      return;
    this.TurnOn(!this.data.on, (bool) (UnityEngine.Object) itemData ? itemData.id : this.data.recordID, true);
    this.SaveMeta();
    this.SendNewMeta(this.meta);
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
          this.data.on ? ScriptLocalization.Stop : ScriptLocalization.Play
        }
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
      if ((bool) (UnityEngine.Object) recordData)
      {
        recordData.LoadRecordMusic((UnityAction<AudioClip>) (x =>
        {
          this.music = x;
          this.volume = recordData.recordVolume;
          this.data.recordID = record;
          this.animator.SetInteger("Animation", on ? 1 : 0);
          this.data.on = on;
          if (on && (bool) (UnityEngine.Object) this.music)
          {
            foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
            {
              if (keyValuePair.Value is RecordPlayer recordPlayer2 && (UnityEngine.Object) recordPlayer2 != (UnityEngine.Object) this)
                recordPlayer2.TurnOn(false);
            }
            AudioManager.Instance.PlayRecord(this.music, this.volume);
          }
          else
            AudioManager.Instance.StopRecord();
        }));
      }
      else
      {
        if (!fromPlayer)
          return;
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.UI_Notifications_NoRecord);
      }
    }));
  }
}
