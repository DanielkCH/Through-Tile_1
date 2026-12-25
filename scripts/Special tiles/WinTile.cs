using UnityEngine;
using System.Collections;

public class WinTile : SpecialTileBehavior
{
    [Header("animation")]
    public float MaxWaitingTime;
    public float MinWaitingTime;

    private SpriteRenderer _renderer;
    private void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();
        StartCoroutine(nameof(Animation));
    }
    public override void ApplyEffect(GameObject player)
    {
        GameplayManager manager = controller.currentGameplayManager;
        if (manager != null)
        {
            manager.StartWinSequence();
        }
    }
    IEnumerator Animation()
    {
        yield return new WaitForSecondsRealtime(Random.Range(MinWaitingTime, MaxWaitingTime));
        _renderer.flipX = true;
        StartCoroutine(nameof(Animation));  
    }
}
