using UnityEngine;
using UnityEngine.Events;
using System.Collections;

/// <summary>
/// experimental script (i think)
/// </summary>
public class EventManager : MonoBehaviour
{
    public delegate void ClickAction();
    public static ClickAction OnClicked;
    public static ClickAction myEvent;

    private void Start()
    {
        myEvent = a;
    }
    public void a()
    {
        Debug.Log("se llamo a");
    }
    public void bb()
    {

        myEvent();
    }
}