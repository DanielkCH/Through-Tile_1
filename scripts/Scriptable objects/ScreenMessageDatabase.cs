using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "ScriptableObject/ScreenMessageObject")]
public class ScreenMessageDatabase : ScriptableObject
{
    public List<string> Messages;
    [SerializeField] private Text ObjectToInstantiate;
    public GameObject MessageObject { get { return ObjectToInstantiate.gameObject; } }
}