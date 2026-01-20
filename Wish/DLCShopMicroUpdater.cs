// Decompiled with JetBrains decompiler
// Type: Wish.DLCShopMicroUpdater
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Steamworks;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class DLCShopMicroUpdater : MonoBehaviour
{
  public static DLCShopMicroUpdater Instance;
  [SerializeField]
  private GameObject overlayWarning;

  private void Awake() => DLCShopMicroUpdater.Instance = this;

  private void Start()
  {
    this.StartCoroutine(this.CheckUnlockedItems());
    this.StartCoroutine(this.ProcessCallbacks());
  }

  private IEnumerator ProcessCallbacks()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(0.5f);
      SteamAPI.RunCallbacks();
    }
  }

  public void ShowOverlayWarning() => this.overlayWarning.SetActive(true);

  private IEnumerator CheckUnlockedItems()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(0.5f);
      SteamInventoryResult_t result = SteamInventoryResult_t.Invalid;
      if (SteamInventory.GetAllItems(out result))
      {
label_2:
        EResult resultStatus = SteamInventory.GetResultStatus(result);
        yield return (object) null;
        switch (resultStatus)
        {
          case EResult.k_EResultOK:
            uint punOutItemsArraySize = 0;
            SteamInventory.GetResultItems(result, (SteamItemDetails_t[]) null, ref punOutItemsArraySize);
            if (punOutItemsArraySize == 0U)
            {
              Debug.Log((object) "No items found in the player's inventory.");
              break;
            }
            SteamItemDetails_t[] pOutItemsArray = new SteamItemDetails_t[(int) punOutItemsArraySize];
            if (SteamInventory.GetResultItems(result, pOutItemsArray, ref punOutItemsArraySize))
            {
              for (int index = 0; (long) index < (long) punOutItemsArraySize; ++index)
                DLCShopMicroManager.Instance.MicroDLCsOwned.Add((int) pOutItemsArray[index].m_iDefinition);
              break;
            }
            Debug.LogError((object) "Failed to retrieve items.");
            break;
          case EResult.k_EResultPending:
            goto label_2;
          default:
            Debug.LogError((object) ("Error with inventory result status: " + resultStatus.ToString()));
            break;
        }
        SteamInventory.DestroyResult(result);
      }
      else
        Debug.LogError((object) "Failed to call GetAllItems. Ensure Steam is initialized.");
      result = new SteamInventoryResult_t();
    }
  }
}
