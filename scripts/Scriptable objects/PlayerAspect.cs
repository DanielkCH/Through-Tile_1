using UnityEngine;
using UnityEngine.U2D;

[CreateAssetMenu(menuName = "ScriptableObject/Player Aspect SO")]
///<summary>
///this script is (temporarily) in charge of managing the colors of the main character and set in the scene
///Works from internal files
///</summary>
public class AspectManager : ScriptableObject
{
    //backup variables
    [SerializeField] private Sprite[] currentSpritesReference;
    const string currentColor_key = "currentPlayerColor";
    const string currentAspect_key = "currentPlayerAtlas";
    const string animatePlayer_key = "animatePlayer";
    private int currentAspectAtlasNumber
    {
        get { return PlayerPrefs.GetInt(currentAspect_key); }
        set
        {
            PlayerPrefs.SetInt(currentAspect_key, value);
            PlayerPrefs.Save();
        }
    }
    private int currentColorNumber
    {
        get { return PlayerPrefs.GetInt(currentColor_key); }
        set
        {
            PlayerPrefs.SetInt(currentColor_key, value);
            PlayerPrefs.Save();
        }
    }

    // class valuess
    public SpriteAtlas currentAspectAtlas
    {
        get { return avaliableAspects[currentAspectAtlasNumber]; }
    }
    /// <summary>
    /// Returns the sprites in the current aspect atlas
    /// </summary>
    public Sprite[] currentAnimationSprites
    {
        get
        {
            currentSpritesReference = new Sprite[currentAspectAtlas.spriteCount];
            currentAspectAtlas.GetSprites(currentSpritesReference);
            return currentSpritesReference;
        }
    }
    public Sprite currentPlayerSprite
    {
        get { return currentAnimationSprites[0]; }
    }
    public Color currentColor
    {
        get { return avaliableColors[currentColorNumber]; }
    }
    public static bool AnimatePlayer
    {
        get
        {
            int dataInt = PlayerPrefs.GetInt(animatePlayer_key);
            return dataInt > 0;
        }
        set
        {
            int IntToSet = value == true ? 1 : 0;
            PlayerAnimations.NotAnimate = !value;
            PlayerPrefs.SetInt(animatePlayer_key, IntToSet);
            PlayerPrefs.Save();
        }
    }

    [Header("Preferences")]
    [SerializeField] private SpriteAtlas[] avaliableAspects;
    [SerializeField] private Color[] avaliableColors;
    public void colorChanged(int selectedColor)
    {
        currentColorNumber = selectedColor;
    }
    public void AspectChanged(int selectedAspect)
    {
        currentAspectAtlasNumber = selectedAspect;
    }
    ///<summary>
    ///1,11010    1100,101   1001,10111      1101,10000
    ///1,11       11,1001    10110           10000
    ///</summary>
}
