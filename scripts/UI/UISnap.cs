using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System;
/// <summary>
/// vaya maravilla de sistema hecho aqui
/// </summary>
public enum SnapFeatures
{
    NoFeaturesControlled,
    ColorInCanvasControlled,
    ColorInPhysicalSpaceControlled
}
public class UISnap : MonoBehaviour, IEndDragHandler, IBeginDragHandler
{
    public SnapFeatures FeatureControlled;// vamos a controlar algo?
    public RectTransform MyTransform;
    ScrollRect MyScrollRect { get { return GetComponent<ScrollRect>(); } }

    public float SpeedToSnap; // Minimum Scroll Rect Seed Needed For Snap
    public float SnapSpeed = 10f;         // velocidad a la que viajaremos a una unidad
    public float movementLimit = 0.1f;
    public GameObject[] ButtonParents;    // objeto padre de cada botón
    public Button[] ButtonComponents;     // componentes button

    [Header("If feature controlled")]
    [SerializeField] private Image ObjectControlled;// objeto al que cambiarle el color
    [SerializeField] private Color[] ColorsToChange;// colores que vamos a usar

    const float canvasXSize = 560;
    private Vector2 TargetPos;         // posición a la que nos moveremos
    private int CurrentUnitNumber = 1; // unidad en la que estamos
    private bool isMoving;             // nos estamos moviendo?
    int UnitsNumber { get { return Mathf.Abs((int)(MyTransform.sizeDelta.x / canvasXSize)); } }
    private int UnitNumberForArray { get { return CurrentUnitNumber - 1; } }
    public float ScrollSpeed { get { return Mathf.Abs(MyScrollRect.velocity.x); } }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isMoving = true;
        StopAllCoroutines();
    }
    void Update()
    {
        if (FeatureControlled == SnapFeatures.ColorInCanvasControlled && isMoving)
        {
            // encontrar la unidad mas cercana
            Vector2 vector = MyTransform.anchoredPosition;
            float index = Mathf.Abs(vector.x / canvasXSize);
            int indexint = (int)index;
            float PercentageCompleted = index - indexint;
            // con la informacion del bloque de código anterior, interpolar los colores
            try
            {
                ObjectControlled.color = Color.Lerp(ColorsToChange[indexint], ColorsToChange[indexint + 1], PercentageCompleted);
            }
            catch (IndexOutOfRangeException) { return; }
        }
    }
    public void OnEndDrag(PointerEventData e)
    {
        Debug.Log("se llamo onenddrag");
        StopAllCoroutines();// para asegurarse que una única corutina se haga cargo de la posición

        Vector2 vector = MyTransform.anchoredPosition;

        // para evitar que ocurra algo raro al salir de los límites
        bool OutOfBounds = vector.x > 0 || vector.x < (UnitsNumber - 1) * canvasXSize * -1;
        if (OutOfBounds)
            return;

        // fórmula para saber hacia donde moverse
        float index = Math.Abs(vector.x / canvasXSize);
        float diference = index - UnitNumberForArray;
        int direction = diference < 0 ? -1 : 1;

        // iniciar snap
        /*if (ScrollSpeed <= SpeedToSnap && diference <= movementLimit)
        {
            TargetPos = new Vector2(UnitNumberForArray * canvasXSize * -1, 0);
            StartCoroutine(nameof(SnapToTarget));
            return;
        }*/

        TargetPos = Math.Abs(diference) <= movementLimit ? new Vector2(UnitNumberForArray * canvasXSize * -1, 0) : new Vector2((UnitNumberForArray + direction) * canvasXSize * -1, 0);
        Debug.Log($"unidad actual {CurrentUnitNumber} diferencia de posicion {diference} proporcion {index}, direccion {direction}, moviendo a {TargetPos.x}");
        CurrentUnitNumber = Math.Abs(diference) <= movementLimit ? CurrentUnitNumber : CurrentUnitNumber + direction;

        StartCoroutine(nameof(SnapToTarget));
    }
    // para llamarse desde un botón
    public void MoveByButton(int dir)
    {
        CurrentUnitNumber += dir;
        TargetPos = new Vector2(UnitNumberForArray * canvasXSize * -1, 0);
        isMoving = true;

        StartCoroutine(nameof(SnapToTarget));
    }
    private IEnumerator SnapToTarget()
    {
        //Debug.Log("moviendo");
        foreach (GameObject myButton in ButtonParents) { myButton.SetActive(true); }
        if (CurrentUnitNumber == 1)
        {
            ButtonParents[0].SetActive(false);
        }
        else if (CurrentUnitNumber == UnitsNumber)
        {
            ButtonParents[1].SetActive(false);
        }

        while (Vector2.Distance(MyTransform.anchoredPosition, TargetPos) > 0.01f)
        {
            // Interpolamos la posición
            MyTransform.anchoredPosition = Vector2.Lerp(
                MyTransform.anchoredPosition,
                TargetPos,
                SnapSpeed * Time.deltaTime
            );
            // Espera un frame antes de continuar
            yield return null;
        }
        // Ajusta la posición final por precisión
        SetXPosition(CurrentUnitNumber);
        isMoving = false;
    }
    public void SetXPosition(int UnitToGo)
    {
        CurrentUnitNumber = UnitToGo;
        MyTransform.anchoredPosition = new Vector2(canvasXSize * UnitNumberForArray * -1, 0);
        if (FeatureControlled == SnapFeatures.ColorInCanvasControlled)
            ObjectControlled.color = ColorsToChange[UnitNumberForArray];
    }
}
