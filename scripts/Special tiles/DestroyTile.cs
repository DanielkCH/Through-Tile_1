using UnityEngine;

public class DestroyTile : SpecialTileBehavior
{
    public override void ApplyEffect(GameObject player)
    {
        GameplayManager manager = controller.currentGameplayManager;
        manager.PlayerLose();
    }
}
