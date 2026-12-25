using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class nonAbstracBaseClass : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void NormalMethod()
    {
        Debug.Log("Se llamó normal method desde la clase base");
    }
    public static void StaticMethod()
    {
        Debug.Log("se llamó staatic method desde la clase base");
    }
}
