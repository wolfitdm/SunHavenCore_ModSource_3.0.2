// Decompiled with JetBrains decompiler
// Type: Wish.FSM
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FSM
{
  private Stack<AIStateDescription> stack;
  public float timeInState;
  public float randomMultiplier = 1f;

  public FSM()
  {
    this.stack = new Stack<AIStateDescription>();
    this.timeInState = 0.0f;
    this.randomMultiplier = 1f;
  }

  public void Push(AIStateDescription action)
  {
    this.timeInState = 0.0f;
    this.stack.Push(action);
    this.randomMultiplier = Random.Range(0.85f, 1.15f);
  }

  public void Push(AIState state, UnityAction action)
  {
    this.stack.Push(new AIStateDescription()
    {
      aiState = state,
      action = action
    });
  }

  public void Pop()
  {
    this.timeInState = 0.0f;
    this.stack.Pop();
    this.randomMultiplier = Random.Range(0.85f, 1.15f);
  }

  public AIStateDescription Peek()
  {
    return this.stack == null || this.stack.Count <= 0 ? (AIStateDescription) null : this.stack.Peek();
  }

  public void Clear()
  {
    this.timeInState = 0.0f;
    this.stack.Clear();
  }
}
