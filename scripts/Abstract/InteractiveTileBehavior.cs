using UnityEngine;

public enum SpecialTileType
{
    AutomaticExcecution, // excecute Immediately
    ManualExcecution // must tap to excecute
}

public abstract class SpecialTileBehavior : MonoBehaviour
{
    [SerializeField]
    protected SpecialTileType tileType;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerPhysicsController playerController = collision.GetComponent<PlayerPhysicsController>();
            playerController.StopCoroutine("diagonalMove");
            int ConditionInt = (int)tileType;
            switch (ConditionInt)
            {
                case 0:
                    ApplyEffect(collision.gameObject);
                    break;

                case 1:
                    if (playerController.PlayerTap)
                    {
                        ApplyEffect(collision.gameObject);
                    }
                    else
                    {
                        Debug.Log("El jugador debe tocar la pantalla para aplicar el efecto");
                    }
                    break;
            }
        }
    }
    public abstract void ApplyEffect(GameObject player);
}
