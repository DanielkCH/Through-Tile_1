using UnityEngine;

public class SpeedTile : SpecialTileBehavior
{
    enum ExcecuteBehavior
    {
        ExcecuteImmediately,
        WaitOneMovement
    }
    [SerializeField] private ExcecuteBehavior excecuteBehavior;
    PlayerPhysicsController playerScript;
    public float multipleOf = 2;
    public bool SpeedUp;
    public override void ApplyEffect(GameObject player)
    {       
        playerScript = player.GetComponent<PlayerPhysicsController>();
        switch(excecuteBehavior)
        {
            case ExcecuteBehavior.ExcecuteImmediately:
                RealApplyEfect(); break;
            case ExcecuteBehavior.WaitOneMovement:
                Invoke(nameof(RealApplyEfect), playerScript.TimeInTile);
                break;
        }
    }
    private void RealApplyEfect()
    {
        //playerScript.CancelInvoke("Move");
        //Debug.Log("se desactivo la corutina");
        if (SpeedUp)
        {
            playerScript.TimeInTile /= multipleOf;
        }
        else
        {
            playerScript.TimeInTile *= multipleOf;
        }
    }
}
