using UnityEngine.Events;
using UnityEngine;

public class GeneralActionTrigger : SpecialTileBehavior
{
    public UnityEvent OnCollision;
    public override void ApplyEffect(GameObject player)
    {
        OnCollision?.Invoke();
    }
}
