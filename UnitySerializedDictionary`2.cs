// Decompiled with JetBrains decompiler
// Type: UnitySerializedDictionary`2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public abstract class UnitySerializedDictionary<TKey, TValue> : 
  Dictionary<TKey, TValue>,
  ISerializationCallbackReceiver
{
  [SerializeField]
  [HideInInspector]
  private List<TKey> keyData = new List<TKey>();
  [SerializeField]
  [HideInInspector]
  private List<TValue> valueData = new List<TValue>();

  void ISerializationCallbackReceiver.OnAfterDeserialize()
  {
    this.Clear();
    for (int index = 0; index < this.keyData.Count && index < this.valueData.Count; ++index)
      this[this.keyData[index]] = this.valueData[index];
  }

  void ISerializationCallbackReceiver.OnBeforeSerialize()
  {
    this.keyData.Clear();
    this.valueData.Clear();
    foreach (KeyValuePair<TKey, TValue> keyValuePair in (Dictionary<TKey, TValue>) this)
    {
      this.keyData.Add(keyValuePair.Key);
      this.valueData.Add(keyValuePair.Value);
    }
  }
}
