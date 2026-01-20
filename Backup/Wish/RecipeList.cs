// Decompiled with JetBrains decompiler
// Type: Wish.RecipeList
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "RecipeList", menuName = "Recipes/RecipeList", order = 1)]
[Serializable]
public class RecipeList : SerializedScriptableObject
{
  [SerializeField]
  public List<Recipe> craftingRecipes = new List<Recipe>();
}
