using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// this script takes care of saving all the flags of the tiletrail, 
/// it also changes some data when the tiletrail is instantiated according with these flags
/// </summary>
public class TiletrailFlags : MonoBehaviour
{
    [Header("flags")]
    public Color LevelThemeColor;
    public int tiletrailNumber; // tiletrail number in level order from 0 to 3
    public bool LastTiletrail;
    
    [Header("Dependencies")]
    GameObject ProgressMenu;
    // Start is called before the first frame update
    /*void Start()
    {
        ProgressMenu = GameObject.Find("progress Menu");
        ProgressMenu.GetComponent<Image>().color = LevelThemeColor + new Color(0.5f, 0.5f, 0.5f);
    }*/
}
