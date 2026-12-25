using UnityEngine;

public enum PlayerMovementState
{
    Static,
    Moving,
    Disabled
}
/// <summary>
/// player physical behaviour and player tap system controller
/// </summary>
public class PlayerPhysicsController : MonoBehaviour
{
    // movement variables
    const int trailRotation = -45;
    int VerticalDirection = -1;
    int MovementInYAxis { get { return VerticalDirection * VerticalDirectionMultiplier; } }
    private int VerticalDirectionMultiplier { get { return PlayerTap ? 0 : 1; } }
    [SerializeField]private float TimeInTileBackup = 0.8f;
    public float TimeInTile
    {
        get { return TimeInTileBackup; }
        set
        {
            CancelInvoke(nameof(Move));
            TimeInTileBackup = value;
            InvokeRepeating(nameof(Move), value, value);
        }
    }
    [SerializeField] LayerMask limitLayer;
    public PlayerMovementState movementState;
    [SerializeField] AspectManager aspectManager;
    public bool PlayerTap { get; private set; }

    controller _controller;
    GameplayManager proceduralManagement
    {
        get { return controller.currentGameplayManager; }
    }
    SpriteRenderer MoveTrail;
    Rigidbody2D _rigidbody;
    AudioSource _moveAudio;
    Transform[] detectors;
    Animator _animator;
    BoxCollider2D Collider;
    void Awake()
    {
        // asignate values to components
        _controller = GetComponent<controller>();
        MoveTrail = transform.GetChild(1).GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _moveAudio = GetComponent<AudioSource>();
        _animator = GetComponent<Animator>();
        Collider = GetComponent<BoxCollider2D>();
        Transform detector1 = transform.GetChild(2);
        Transform detector2 = transform.GetChild(3);

        detectors = new Transform[2] { detector1, detector2 };
    }
    public void StartPlayerMovement()
    {
        _moveAudio.enabled = true;
        MoveTrail.color = aspectManager.currentColor;
        //StartCoroutine(nameof(diagonalMove));
        //TimeInTile -= Random.Range(0.05f, 0.01f);
        VerticalDirection = -1;
        InvokeRepeating(nameof(Move), TimeInTile, TimeInTile);
    }

    private void Move()
    {
        Debug.Log($"se llamó Move(); el tiempo a esperar es {TimeInTile}");
        movementState = PlayerMovementState.Moving;
        float rotation = trailRotation * MovementInYAxis * -1;
        MoveTrail.transform.rotation = Quaternion.Euler(0, 0, rotation);
        _moveAudio.Play();
        _animator.SetTrigger("PlayerMove");
        Invoke(nameof(ChangePlayerPosition), 2 * Time.deltaTime); // wait 2 frames and invoke the change position method
    }
    private void ChangePlayerPosition()
    {
        _rigidbody.position += new Vector2(1, MovementInYAxis);
        movementState = PlayerMovementState.Static;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // estableciendo límites
        if (Physics2D.OverlapCircle(detectors[0].position, 0, limitLayer))
            VerticalDirection = -1;
        else if (Physics2D.OverlapCircle(detectors[1].position, 0, limitLayer))
            VerticalDirection = 1;
    }

    // PlayerTap
    public void changeInputBool(bool b) => PlayerTap = b;
    public void StopMovement()
    {
        CancelInvoke(nameof(Move));
        PlayerTap = false;
        movementState = PlayerMovementState.Disabled;
    }
}
