// Decompiled with JetBrains decompiler
// Type: Wish.PetManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using Sirenix.Utilities;
using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class PetManager : SingletonBehaviour<PetManager>
{
  public void SpawnPet(Player player, PetItem item, Action<Pet> onSpawnedPet = null)
  {
    if (item.id == -1)
    {
      this.DespawnPet(player);
    }
    else
    {
      if (!Database.ValidID(item.id))
        return;
      Database.GetData<PetData>(item.id, (Action<PetData>) (data => this.SpawnPet(data.name, player, item, onSpawnedPet)));
    }
  }

  public void SpawnPet(string pet, Player player, PetItem item, Action<Pet> onSpawnedPet = null)
  {
    if (pet.IsNullOrWhitespace() || pet.Equals("none"))
    {
      this.DespawnPet(player);
    }
    else
    {
      if ((bool) (UnityEngine.Object) player.PlayerPet)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) player.PlayerPet.gameObject);
      Database.GetData<PetData>(item.id, (Action<PetData>) (data =>
      {
        Pet pet1 = UnityEngine.Object.Instantiate<Pet>(((PetSpawnItem) data.useItem).petToSpawn, player.transform.position + new Vector3(0.0f, -1f), Quaternion.identity);
        if (item == null)
          item = (PetItem) pet1.petItemData.GenerateItem();
        pet1.SetPetItem(item);
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) pet1.gameObject);
        pet1.Initialize(player, new Vector2?(new Vector2(item.petData.x, item.petData.y)));
        player.SetPet(pet1);
        if ((UnityEngine.Object) player == (UnityEngine.Object) Player.Instance)
        {
          Debug.Log((object) "Setting player pet");
          SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.pet = item;
        }
        Action<Pet> action = onSpawnedPet;
        if (action == null)
          return;
        action(pet1);
      }));
    }
  }

  public void DespawnPet(Player player)
  {
    if ((bool) (UnityEngine.Object) player.PlayerPet)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) player.PlayerPet.gameObject);
    player.SetPet((Pet) null);
    if (!((UnityEngine.Object) player == (UnityEngine.Object) Player.Instance))
      return;
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.pet = (PetItem) null;
  }
}
