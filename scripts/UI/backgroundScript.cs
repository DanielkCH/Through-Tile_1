using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// this script controls the behavior of the background.
/// </summary>
public class backgroundScript : MonoBehaviour
{
    // public
    public float LerpTime;
    public Color[] RandomColors;
    public float PercentageCompleted;
    public Animator animator;

    // private
    Image _renderer;
    float _startingTime;
    Color InitialColor;
    Color FinalColor;
    private void Awake()
    {
        _renderer = GetComponent<Image>();
    }
    private void Start()
    {
        _startingTime = Time.time;
        NewColor();
    }
    private void Update()
    {

        float _TimeSinceStarted = Time.time - _startingTime;
        PercentageCompleted = _TimeSinceStarted / LerpTime;

        _renderer.color = Color.Lerp(InitialColor, FinalColor, PercentageCompleted);
        if(PercentageCompleted >= 1)
        {
            NewColor();
        }
    }
    private void NewColor()
    {
        // declaring color values
        InitialColor = _renderer.color;
        FinalColor = RandomColors[Random.Range(0, RandomColors.Length)];

        // float values
        PercentageCompleted = 0;
        _startingTime = Time.time;
    }
}
