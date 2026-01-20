// Decompiled with JetBrains decompiler
// Type: BeardedManStudios.Forge.Networking.Unity.MainThreadManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using BeardedManStudios.Source.Threading;
using BeardedManStudios.Threading;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

#nullable disable
namespace BeardedManStudios.Forge.Networking.Unity;

public class MainThreadManager : MonoBehaviour, IThreadRunner
{
  public static MainThreadManager.UpdateEvent unityFixedUpdate = (MainThreadManager.UpdateEvent) null;
  public static MainThreadManager.UpdateEvent unityUpdate = (MainThreadManager.UpdateEvent) null;
  public static MainThreadManager.UpdateEvent unityLateUpdate = (MainThreadManager.UpdateEvent) null;
  private static MainThreadManager _instance;
  private static Dictionary<MainThreadManager.UpdateType, Queue<Action>> actionQueueDict = new Dictionary<MainThreadManager.UpdateType, Queue<Action>>();
  private static Dictionary<MainThreadManager.UpdateType, Queue<Action>> actionRunnerDict = new Dictionary<MainThreadManager.UpdateType, Queue<Action>>();

  public static MainThreadManager Instance
  {
    get
    {
      if ((UnityEngine.Object) MainThreadManager._instance == (UnityEngine.Object) null)
        MainThreadManager.Create();
      return MainThreadManager._instance;
    }
  }

  public static void Create()
  {
    if ((UnityEngine.Object) MainThreadManager._instance != (UnityEngine.Object) null)
      return;
    ThreadManagement.Initialize();
    if (MainThreadManager._instance != null)
      return;
    new GameObject("Main Thread Manager").AddComponent<MainThreadManager>();
  }

  private void Awake()
  {
    if ((UnityEngine.Object) MainThreadManager._instance != (UnityEngine.Object) null)
    {
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
    }
    else
    {
      MainThreadManager._instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    }
  }

  public void Execute(Action action) => MainThreadManager.Run(action);

  public static void Run(Action action, MainThreadManager.UpdateType updateType = MainThreadManager.UpdateType.FixedUpdate)
  {
    if (MainThreadManager.Instance == null && ThreadManagement.IsMainThread)
      MainThreadManager.Create();
    if (!MainThreadManager.actionQueueDict.ContainsKey(updateType))
    {
      MainThreadManager.actionQueueDict.Add(updateType, new Queue<Action>());
      MainThreadManager.actionRunnerDict.Add(updateType, new Queue<Action>());
    }
    Queue<Action> actionQueue = MainThreadManager.actionQueueDict[updateType];
    lock (actionQueue)
      actionQueue.Enqueue(action);
  }

  private void HandleActions(MainThreadManager.UpdateType updateType)
  {
    if (!MainThreadManager.actionQueueDict.ContainsKey(updateType))
    {
      MainThreadManager.actionQueueDict.Add(updateType, new Queue<Action>());
      MainThreadManager.actionRunnerDict.Add(updateType, new Queue<Action>());
    }
    Queue<Action> actionQueue1 = MainThreadManager.actionQueueDict[updateType];
    Queue<Action> actionQueue2 = MainThreadManager.actionRunnerDict[updateType];
    lock (actionQueue1)
    {
      if (actionQueue1.Count > 0)
      {
        while (actionQueue1.Count > 0)
          actionQueue2.Enqueue(actionQueue1.Dequeue());
      }
    }
    if (actionQueue2.Count <= 0)
      return;
    while (actionQueue2.Count > 0)
      actionQueue2.Dequeue()();
  }

  private void FixedUpdate()
  {
    this.HandleActions(MainThreadManager.UpdateType.FixedUpdate);
    if (MainThreadManager.unityFixedUpdate == null)
      return;
    MainThreadManager.unityFixedUpdate();
  }

  private void Update()
  {
    this.HandleActions(MainThreadManager.UpdateType.Update);
    if (MainThreadManager.unityUpdate == null)
      return;
    MainThreadManager.unityUpdate();
  }

  private void LateUpdate()
  {
    this.HandleActions(MainThreadManager.UpdateType.LateUpdate);
    if (MainThreadManager.unityLateUpdate == null)
      return;
    MainThreadManager.unityLateUpdate();
  }

  public static void ThreadSleep(int length) => Thread.Sleep(length);

  public enum UpdateType
  {
    FixedUpdate,
    Update,
    LateUpdate,
  }

  public delegate void UpdateEvent();
}
