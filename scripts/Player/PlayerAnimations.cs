using System.Collections;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    public float AnimInterval = 0.75f;
    public AspectManager AspectData;
    public static bool NotAnimate;

    SpriteRenderer spriteRenderer;
    Sprite[] AnimSprites
    {
        get { return AspectData.currentAnimationSprites; }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GameplayManager.AddPlayerWinAction(StopAnimation);
        GameplayManager.AddGameOverAction(StopAnimation);
    }
    public void StartAnimationSequence()
    {
        //Debug.Log("se inició la secuencia de animación en el jugador");
        spriteRenderer.color = AspectData.currentColor;
        StartCoroutine(PlayerAnimation(0));
    }
    IEnumerator PlayerAnimation(int AnimNumber)
    {
        Debug.Log($"{NotAnimate} no se va a animar, {AnimNumber} numero del sprite leido, {AnimSprites.Length} sprites en el array");
        spriteRenderer.sprite = AnimSprites[AnimNumber];
        yield return new WaitForSeconds(AnimInterval);
        if (!NotAnimate)
        {
            int NextAnimNumber = AnimNumber + 1;
            if(AnimSprites.Length > NextAnimNumber)
            {
                StartCoroutine(PlayerAnimation(NextAnimNumber));
            }
            else
            {
                StartCoroutine(PlayerAnimation(0));
            }
        }
    }
    void StopAnimation() => StopAllCoroutines();
}
