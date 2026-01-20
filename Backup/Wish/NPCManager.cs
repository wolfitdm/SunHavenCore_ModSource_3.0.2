// Decompiled with JetBrains decompiler
// Type: Wish.NPCManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Wish;

public class NPCManager : SingletonBehaviour<NPCManager>
{
  [SerializeField]
  private List<NPCAI> _npcPrefabs;
  public Dictionary<string, Sprite> npcImages = new Dictionary<string, Sprite>();
  public Dictionary<string, NPCAI> _npcs = new Dictionary<string, NPCAI>();
  public List<NPCAI> _npcsList = new List<NPCAI>();
  private Dictionary<string, NPCAI> _tempnpcs = new Dictionary<string, NPCAI>();
  public Dictionary<AnimalPositionData, Animal> animals = new Dictionary<AnimalPositionData, Animal>();
  public Dictionary<PetPositionData, Pet> pets = new Dictionary<PetPositionData, Pet>();
  public static UnityAction<AnimalPositionData> onDeleteAnimal;
  public static UnityAction<PetPositionData> onDeletePet;
  private bool initialized;
  private Queue<NPCAI> priorityNPCQueue = new Queue<NPCAI>();
  private int indexNormalNPC;

  public bool ShowNPCs { get; set; } = true;

  private new void Awake()
  {
    foreach (NPCAI npcPrefab in this._npcPrefabs)
      this.npcImages[npcPrefab.OriginalName] = npcPrefab.NPCImage;
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.Setup();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.Setup);
  }

  private void Setup()
  {
    this._npcs.Clear();
    this._npcsList.Clear();
    foreach (NPCAI npcPrefab in this._npcPrefabs)
    {
      NPCAI npcai = UnityEngine.Object.Instantiate<NPCAI>(npcPrefab, Vector3.zero, Quaternion.identity);
      this._npcs[npcai.OriginalName] = npcai;
      this._npcsList.Add(npcai);
      npcai.InstantiatedNPC = true;
      npcai.LoadAnimatorToStart = false;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) npcai.gameObject);
      npcai.FixDivorcedWalkPath();
    }
    this.GenerateNPCPaths();
    DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckForNPCPaths);
    this.GenerateNPCQuestsAndCycles(false);
    this.initialized = true;
    this.ManageGraphicsForAllNormalNPC();
  }

  private void Update() => this.ManageGraphicsForAllNPC();

  public void PrioritizeNPCUpdate(NPCAI npc)
  {
    if (!((UnityEngine.Object) npc != (UnityEngine.Object) null) || !this._npcsList.Contains(npc) || this.priorityNPCQueue.Contains(npc))
      return;
    this.priorityNPCQueue.Enqueue(npc);
  }

  private void ManageGraphicsForAllNPC()
  {
    if (SceneManager.sceneCount < 2 || !this.initialized || GameManager.ApplicationQuitting)
      return;
    this.ProcessPriorityNPCQueue();
    this.ManageGraphicsForAllNormalNPCIncremental();
    this.ManageGraphicsForAllTempNPC();
    this.ManageGraphicsForAllAnimalNPC();
    this.ManageGraphicsForAllPetNPC();
  }

  private void ProcessPriorityNPCQueue()
  {
    if (this.priorityNPCQueue.Count == 0)
      return;
    string marriedNpcFromHouse = HouseRomanceRooms.GetMarriedNPCFromHouse();
    string activeSceneName = ScenePortalManager.ActiveSceneName;
    int num = Mathf.Min(this.priorityNPCQueue.Count, 3);
    for (int index = 0; index < num; ++index)
    {
      NPCAI npc = this.priorityNPCQueue.Dequeue();
      if ((UnityEngine.Object) npc != (UnityEngine.Object) null)
        this.ManageGraphicsForNPC(npc, activeSceneName, marriedNpcFromHouse);
    }
  }

  private void ManageGraphicsForNPC(NPCAI npc, string activeSceneName, string marriedToNPC)
  {
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld == null)
      return;
    string sceneName = npc.Scene;
    if (!marriedToNPC.IsNullOrWhitespace() && marriedToNPC.Equals(npc.OriginalName) || npc.OriginalName == "Kid")
    {
      if (this.IsTier3House(activeSceneName))
        activeSceneName = "Tier3House0";
      if (this.IsTier3House(sceneName))
        sceneName = "Tier3House0";
    }
    bool flag = this.ShowNPCs & sceneName.Equals(activeSceneName) && !this._tempnpcs.ContainsKey(npc.OriginalName);
    if (flag && npc.ShopKeeper)
    {
      if ((DayCycle.MonthDay - 1) / 14 == 0)
      {
        if (npc.OriginalName.Equals("Romana") || npc.OriginalName.Equals("Kelsey"))
          flag = false;
      }
      else if (npc.OriginalName.Equals("Scott") || npc.OriginalName.Equals("Rex"))
        flag = false;
    }
    if (flag)
    {
      if (!((UnityEngine.Object) npc.Graphics != (UnityEngine.Object) null) || npc.Graphics.gameObject.activeSelf)
        return;
      npc.Graphics.gameObject.SetActive(true);
      npc.SetToOriginalLayer();
    }
    else
    {
      if (!((UnityEngine.Object) npc.Graphics != (UnityEngine.Object) null) || !npc.Graphics.gameObject.activeSelf)
        return;
      npc.Graphics.gameObject.SetActive(false);
    }
  }

  private bool IsTier3House(string sceneName) => sceneName.StartsWith("Tier3House");

  public void ManageGraphicsForAllNormalNPC()
  {
    if (SceneManager.sceneCount < 2 || !this.initialized || GameManager.ApplicationQuitting)
      return;
    string marriedNpcFromHouse = HouseRomanceRooms.GetMarriedNPCFromHouse();
    string activeSceneName = ScenePortalManager.ActiveSceneName;
    foreach (NPCAI npc in this._npcs.Values)
      this.ManageGraphicsForNPC(npc, activeSceneName, marriedNpcFromHouse);
    foreach (NPCAI npc in this._tempnpcs.Values)
      this.ManageGraphicsForNPC(npc, activeSceneName, marriedNpcFromHouse);
  }

  private void ManageGraphicsForAllNormalNPCIncremental()
  {
    if (this._npcsList == null || this._npcsList.Count == 0)
      return;
    string marriedNpcFromHouse = HouseRomanceRooms.GetMarriedNPCFromHouse();
    string activeSceneName = ScenePortalManager.ActiveSceneName;
    for (int index = 0; index < 2; ++index)
    {
      this.ManageGraphicsForNPC(this._npcsList[this.indexNormalNPC], activeSceneName, marriedNpcFromHouse);
      ++this.indexNormalNPC;
      if (this.indexNormalNPC >= this._npcsList.Count)
        this.indexNormalNPC = 0;
    }
  }

  private void ManageGraphicsForAllTempNPC()
  {
    foreach (NPCAI npcai in this._tempnpcs.Values)
    {
      if (npcai.Scene == ScenePortalManager.ActiveSceneName)
      {
        if (!npcai.Graphics.gameObject.activeSelf)
        {
          npcai.Graphics.gameObject.SetActive(true);
          npcai.SetToOriginalLayer();
        }
      }
      else if (npcai.Graphics.gameObject.activeSelf)
        npcai.Graphics.gameObject.SetActive(false);
    }
  }

  private void ManageGraphicsForAllAnimalNPC()
  {
    foreach (Animal animal in this.animals.Values)
    {
      if (animal.Scene == ScenePortalManager.ActiveSceneName)
      {
        animal.Graphics.gameObject.SetActive(true);
        animal.Active = true;
      }
      else
      {
        animal.Graphics.gameObject.SetActive(false);
        animal.Active = false;
      }
    }
  }

  private void ManageGraphicsForAllPetNPC()
  {
    foreach (Pet pet in this.pets.Values)
    {
      if (pet.Scene == ScenePortalManager.ActiveSceneName)
      {
        pet.Graphics.gameObject.SetActive(true);
        pet.Active = true;
      }
      else
      {
        pet.Graphics.gameObject.SetActive(false);
        pet.Active = false;
      }
    }
  }

  public void GenerateNPCQuestsAndCycles(bool fromNewDay)
  {
    List<NPCAI> list1 = this._npcs.Values.ToList<NPCAI>();
    List<int> list2 = Enumerable.Range(0, this._npcs.Values.Count).ToList<int>();
    list2.Shuffle<int>();
    int num1 = 3;
    if (DayCycle.Day <= 5)
      num1 = 1;
    else if (DayCycle.Day <= 13)
      num1 = 2;
    int num2 = 0;
    for (int index = 0; index < list2.Count; ++index)
    {
      NPCAI npcai = list1[list2[index]];
      if (num2 < num1)
        num2 += npcai.GenerateQuestAndCycle(fromNewDay: fromNewDay) ? 1 : 0;
      else
        npcai.GenerateCycleOnly(fromNewDay);
      npcai.GetDialogueTree();
    }
  }

  public void GenerateNPCSeasonSprite()
  {
    foreach (NPCAI npcai in this._npcs.Values)
      npcai.GetSeasonalControllers();
  }

  public void GenerateNPCPaths(bool setDayType = true)
  {
    if (setDayType)
    {
      if (DayCycle.Day % 2 == 0)
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", false);
      }
      else
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", false);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", true);
      }
    }
    if (DayCycle.MonthDay == 25)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("ScuzzySpawnDay", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("ScuzzyOffDay", false);
    }
    else
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("ScuzzySpawnDay", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("ScuzzyOffDay", true);
    }
    foreach (NPCAI npcai in this._npcs.Values)
      npcai.GeneratePath();
    this.GenerateNPCSeasonSprite();
    this.CheckForStartingNPCPaths();
  }

  public NPCAI InstantiateTemporaryNPC(string npcName)
  {
    return this.InstantiateTemporaryNPC(npcName, Vector3.zero);
  }

  public NPCAI InstantiateTemporaryNPC(
    string npcName,
    Vector3 position,
    string scene = "",
    bool dontDestroyOnLoad = true)
  {
    NPCAI npcai1;
    if (this._tempnpcs.TryGetValue(npcName, out npcai1) && (UnityEngine.Object) npcai1 != (UnityEngine.Object) null)
    {
      if (!npcai1.gameObject.activeInHierarchy)
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) npcai1.gameObject);
        this._tempnpcs.Remove(npcName);
        npcai1 = (NPCAI) null;
      }
      else
        npcai1.transform.position = position;
    }
    else
      npcai1 = (NPCAI) null;
    if ((UnityEngine.Object) npcai1 == (UnityEngine.Object) null)
    {
      npcai1 = UnityEngine.Object.Instantiate<NPCAI>(this._npcPrefabs.First<NPCAI>((Func<NPCAI, bool>) (npcai => npcai.name.Equals(npcName))), position, Quaternion.identity);
      this._tempnpcs[npcName] = npcai1;
      if (dontDestroyOnLoad)
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) npcai1.gameObject);
    }
    npcai1.transform.SetParent((Transform) null);
    if (!npcai1.gameObject.activeSelf)
      npcai1.gameObject.SetActive(true);
    if ((UnityEngine.Object) npcai1.Graphics != (UnityEngine.Object) null && !npcai1.Graphics.gameObject.activeSelf)
      npcai1.Graphics.gameObject.SetActive(true);
    npcai1.SetToOriginalLayer();
    npcai1.Scene = scene.IsNullOrWhitespace() ? SceneManager.GetSceneAt(1).name : scene;
    npcai1.SetOneLinersOnly();
    npcai1.FacingDirection = Direction.South;
    npcai1.watchingPlayer = false;
    npcai1.canInteract = true;
    npcai1.temporary = true;
    npcai1.CanTurnInQuests = false;
    npcai1.QuestNotReadyToTurnIn();
    npcai1.GetSeasonalControllers();
    npcai1.LoadSeasonAnimators();
    return npcai1;
  }

  public void DestroyTemporaryNPC(NPCAI npc)
  {
    if ((UnityEngine.Object) npc == (UnityEngine.Object) null)
      return;
    string originalName = npc.OriginalName;
    foreach (KeyValuePair<string, NPCAI> keyValuePair in this._tempnpcs.ToList<KeyValuePair<string, NPCAI>>())
    {
      if ((UnityEngine.Object) keyValuePair.Value == (UnityEngine.Object) npc)
      {
        this._tempnpcs.Remove(keyValuePair.Key);
        DestroyUtilities.DestroyDebug((UnityEngine.Object) npc.gameObject);
      }
    }
    this.GetRealNPCForQuest(originalName).QuestNotReadyToTurnIn();
  }

  public void DestroyTemporaryNPC(string npcName)
  {
    NPCAI npcai;
    if (!this._tempnpcs.TryGetValue(npcName, out npcai))
      return;
    this._tempnpcs.Remove(npcName);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) npcai.gameObject);
  }

  public NPCAI GetNPC(string npcName)
  {
    NPCAI npc;
    if (this._tempnpcs.TryGetValue(npcName, out npc))
    {
      if ((UnityEngine.Object) npc != (UnityEngine.Object) null)
        return npc;
      this._tempnpcs.Remove(npcName);
    }
    NPCAI npcai;
    return !this._npcs.TryGetValue(npcName, out npcai) ? (NPCAI) null : npcai;
  }

  public NPCAI GetRealNPC(string npcName)
  {
    NPCAI npcai;
    return !this._npcs.TryGetValue(npcName, out npcai) ? (NPCAI) null : npcai;
  }

  public NPCAI GetRealNPCForQuest(string npcName)
  {
    NPCAI realNpcForQuest;
    if (this._tempnpcs.TryGetValue(npcName, out realNpcForQuest) && realNpcForQuest.CanTurnInQuests)
      return realNpcForQuest;
    NPCAI npcai;
    return !this._npcs.TryGetValue(npcName, out npcai) ? (NPCAI) null : npcai;
  }

  public void RegisterAnimal(AnimalPositionData animalPositionData, Animal animal)
  {
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) animal.gameObject);
    animal.Scene = SceneSettingsManager.Instance.sceneDictionary[(int) animalPositionData.scene].sceneName;
    this.animals.Add(animalPositionData, animal);
  }

  public void DeleteAnimal(Animal animal, bool fromLocal = true)
  {
    foreach (KeyValuePair<AnimalPositionData, Animal> keyValuePair in this.animals.ToList<KeyValuePair<AnimalPositionData, Animal>>())
    {
      if ((UnityEngine.Object) keyValuePair.Value == (UnityEngine.Object) animal)
      {
        this.animals.Remove(keyValuePair.Key);
        DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.gameObject);
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.animals.Remove(keyValuePair.Key);
        if (fromLocal)
        {
          UnityAction<AnimalPositionData> onDeleteAnimal = NPCManager.onDeleteAnimal;
          if (onDeleteAnimal != null)
            onDeleteAnimal(keyValuePair.Key);
        }
      }
    }
  }

  public void DeleteAnimal(int uniquePetID, bool fromLocal = true)
  {
    foreach (KeyValuePair<AnimalPositionData, Animal> keyValuePair in this.animals.ToList<KeyValuePair<AnimalPositionData, Animal>>())
    {
      if (keyValuePair.Key.uniqueID == uniquePetID)
      {
        this.animals.Remove(keyValuePair.Key);
        DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.gameObject);
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.animals.Remove(keyValuePair.Key);
        if (fromLocal)
        {
          UnityAction<AnimalPositionData> onDeleteAnimal = NPCManager.onDeleteAnimal;
          if (onDeleteAnimal != null)
            onDeleteAnimal(keyValuePair.Key);
        }
      }
    }
  }

  public void DeleteAnimals()
  {
    foreach (KeyValuePair<AnimalPositionData, Animal> keyValuePair in this.animals.ToList<KeyValuePair<AnimalPositionData, Animal>>())
    {
      DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.gameObject);
      this.animals.Remove(keyValuePair.Key);
    }
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.animals.Clear();
  }

  public void RegisterPet(PetPositionData petPositionData, Pet pet)
  {
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) pet.gameObject);
    pet.Scene = SceneSettingsManager.Instance.sceneDictionary[(int) petPositionData.scene].sceneName;
    this.pets.Add(petPositionData, pet);
  }

  public Pet GetPet(int uniquePetID)
  {
    foreach (KeyValuePair<PetPositionData, Pet> keyValuePair in this.pets.ToList<KeyValuePair<PetPositionData, Pet>>())
    {
      if (keyValuePair.Key.uniqueID == uniquePetID)
        return keyValuePair.Value;
    }
    return (Pet) null;
  }

  public Animal GetAnimal(int uniquePetID)
  {
    foreach (KeyValuePair<AnimalPositionData, Animal> keyValuePair in this.animals.ToList<KeyValuePair<AnimalPositionData, Animal>>())
    {
      if (keyValuePair.Key.uniqueID == uniquePetID)
        return keyValuePair.Value;
    }
    return (Animal) null;
  }

  public void DeletePet(Pet pet, bool fromLocal = true)
  {
    foreach (KeyValuePair<PetPositionData, Pet> keyValuePair in this.pets.ToList<KeyValuePair<PetPositionData, Pet>>())
    {
      if ((UnityEngine.Object) keyValuePair.Value == (UnityEngine.Object) pet)
      {
        this.pets.Remove(keyValuePair.Key);
        DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.gameObject);
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.pets.Remove(keyValuePair.Key);
        Debug.Log((object) "Deleting Pet");
        if (fromLocal)
        {
          UnityAction<PetPositionData> onDeletePet = NPCManager.onDeletePet;
          if (onDeletePet != null)
            onDeletePet(keyValuePair.Key);
        }
      }
    }
  }

  public void DeletePet(int uniquePetID, bool fromLocal = true)
  {
    foreach (KeyValuePair<PetPositionData, Pet> keyValuePair in this.pets.ToList<KeyValuePair<PetPositionData, Pet>>())
    {
      if (keyValuePair.Key.uniqueID == uniquePetID)
      {
        this.pets.Remove(keyValuePair.Key);
        DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.gameObject);
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.pets.Remove(keyValuePair.Key);
        Debug.Log((object) "Deleting Pet");
        if (fromLocal)
        {
          UnityAction<PetPositionData> onDeletePet = NPCManager.onDeletePet;
          if (onDeletePet != null)
            onDeletePet(keyValuePair.Key);
        }
      }
    }
  }

  public void DeletePets()
  {
    foreach (KeyValuePair<PetPositionData, Pet> keyValuePair in this.pets.ToList<KeyValuePair<PetPositionData, Pet>>())
    {
      DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.gameObject);
      this.pets.Remove(keyValuePair.Key);
    }
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.pets.Clear();
  }

  public void CheckForStartingNPCPaths()
  {
    foreach (NPCAI npc in this._npcs.Values)
      this.StartNPCPath(npc);
  }

  public void StartNPCPath(NPCAI npc)
  {
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    double hour = (double) time.Hour;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    double num1 = (double) time.Minute / 60.0;
    float num2 = (float) (hour + num1);
    if (!(bool) (UnityEngine.Object) npc.NPCPath || npc.NPCPath.paths == null || npc.NPCPath.paths.Count <= 0)
      return;
    NPCPathDescription path1 = npc.NPCPath.paths[0];
    foreach (NPCPathDescription path2 in npc.NPCPath.paths)
    {
      if ((double) path2.hour <= (double) num2)
        path1 = path2;
    }
    this.SetNPCPath(npc, path1, (float) (((double) num2 - (double) path1.hour) * 60.0));
  }

  private void CheckForNPCPaths(int hour, int minute)
  {
    foreach (NPCAI npc in this._npcs.Values)
    {
      if ((bool) (UnityEngine.Object) npc.NPCPath)
      {
        NPCPathDescription path1 = (NPCPathDescription) null;
        foreach (NPCPathDescription path2 in npc.NPCPath.paths)
        {
          float num = (float) (((double) path2.hour - (double) (int) path2.hour) * 60.0);
          if (Mathf.Approximately((float) (int) path2.hour, (float) hour) && (double) Mathf.Abs(num - (float) minute) < 0.02500000037252903)
            path1 = path2;
        }
        if (path1 != null)
          this.SetNPCPath(npc, path1, (float) (((double) hour + (double) minute / 60.0 - (double) path1.hour) * 60.0));
        npc.GetSeasonalControllers();
      }
    }
  }

  private void SetNPCPath(NPCAI npc, NPCPathDescription path, float secondsIntoPath = 0.0f)
  {
    if (!(bool) (UnityEngine.Object) npc || path.path.Count <= 0)
      return;
    if (npc._talking && npc.AIState != AIState.Pathing)
      npc.onEndTalking = (UnityAction) (() =>
      {
        npc.transform.position = (Vector3) path.path[0].location;
        npc.SetFullPath(path.path, (UnityAction) (() =>
        {
          npc.FacingDirection = path.endFacingDirection;
          npc.SetLayer(path.endAnimatorLayer, true);
        }), secondsIntoPath, true);
      });
    else
      npc.SetFullPath(path.path, (UnityAction) (() =>
      {
        npc.FacingDirection = path.endFacingDirection;
        npc.SetLayer(path.endAnimatorLayer, true);
      }), secondsIntoPath, true);
  }

  private void UpdateTravelingMerchants()
  {
  }

  public void UpdateAnimalsOvernight()
  {
    HashSet<string> stringSet = new HashSet<string>();
    foreach (KeyValuePair<AnimalPositionData, Animal> animal in this.animals)
    {
      if (animal.Value.AnimalName.Contains("Pig"))
        stringSet.Add(animal.Value.Scene);
    }
    foreach (KeyValuePair<AnimalPositionData, Animal> animal in this.animals)
    {
      float num = 1f;
      switch (animal.Value.AnimalName)
      {
        case "Chicken":
          if (animal.Value.Scene.Contains("Coop"))
          {
            num = 0.0f;
            break;
          }
          break;
        case "Silk Moth":
          if (animal.Value.Scene.Contains("Garden"))
          {
            num = 0.0f;
            break;
          }
          break;
      }
      if (stringSet.Contains(animal.Value.Scene))
        num = 0.0f;
      animal.Value.animalItem.animalData.relationship = Mathf.Clamp(animal.Value.animalItem.animalData.relationship - (float) (1 - (int) animal.Value.animalItem.animalData.hunger / 2) * num, 0.0f, (float) Animal.MaxRelationship);
      animal.Value.animalItem.animalData.hunger = (byte) Mathf.Clamp((int) animal.Value.animalItem.animalData.hunger - 1, 0, 2);
    }
  }

  public void UpdateAnimalDrops()
  {
    foreach (KeyValuePair<AnimalPositionData, Animal> animal in this.animals)
    {
      animal.Value.animalItem.animalData.droppedItem = animal.Value.animalItem.animalData.hunger <= (byte) 0;
      animal.Value.animalItem.animalData.hasPetted = false;
      animal.Value.UpdateAnimal();
      animal.Value.SetupAnimalCanvas();
    }
  }
}
