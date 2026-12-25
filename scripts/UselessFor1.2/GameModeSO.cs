using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This script is an abstract class that declares an inheritance called GameModeSO for Programmable Objects that serve as data managers for each mode
/// (these objects are different from those inherited from Gameplay Manager, which control the gameplay and behavior of GameObjects in each level type, these objects only handle data in the internal system in each game mode)
/// </summary>
public abstract class GameModeSO : ScriptableObject
{
    protected List<float> QuickModeInfo;

    //public virtual void QuickSaveModeInfo(float )
}
