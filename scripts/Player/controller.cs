using System.Collections;
using UnityEngine;

/// <summary>
/// This script is the internal control system of the player,
/// what it does is to take the progress data and send it to the preferences system, 
/// works directly at the scene.
/// </summary>

public class /*player*/controller : MonoBehaviour
{
    [Header("audio")]
    public AudioSource loseAudio;
    public AudioSource winAudio;
    [Header("Levels")]
    public Transform startingPoint;
    [Header("particles")]
    public SpriteRenderer MovePartcles;
    public GameObject OnLoseParticles;
    [Header("AspectManager")]
    public AspectManager colorObject;
    public GameObject SpriteObject;
    /*[Header("win and lose")]
    public GameObject WinMenu;
    public GameObject InputButton;
    public GameObject loseMenu;*/
    [Header("Gameplay Management system")]
    public static GameplayManager currentGameplayManager;

    // component refences
    private SpriteRenderer _renderer;
    PlayerPhysicsController PhysicsController;
    PlayerAnimations _animations;
    Animator _animator;

    private void Awake()
    {
        // Set Components
        PhysicsController = GetComponent<PlayerPhysicsController>();
        _renderer = SpriteObject.GetComponent<SpriteRenderer>(); 
        _animations = SpriteObject.GetComponent<PlayerAnimations>();
        _animator = GetComponent<Animator>();
    }
    // OnEnable is called when physicsController script is enabled
    public void StartGameplaySequence()
    {
        Debug.Log("se llamó StartGameplaySequence");
        PhysicsController.enabled = true;
        _animations.enabled = true;
        PhysicsController.StartPlayerMovement();
        _animations.StartAnimationSequence();
        OnLoseParticles.SetActive(false);

        transform.position = startingPoint.position;
    }

    // corrutina para controlar la secuancia game over
    public IEnumerator OnLose()
    {
        yield return new WaitForFixedUpdate();
        loseAudio.Play();
        // coroutine to lose
        Debug.Log("se llamó lose");
        // first active the particle emissor and change color to red
        OnLoseParticles.SetActive(true);
        Color respawnColor = _renderer.color;
        _renderer.color = Color.red;
        // disable the PhysicsComtroller
        PhysicsController.StopMovement();
        // waiting for a time to set the color to its normal state
        yield return new WaitForSeconds(0.5f); 
        _renderer.color = respawnColor;
        OnLoseParticles.SetActive(false);
    }
    private bool AnimationEnded;// bandera para saber si proseguimos con la secuencia win cuando el jugador gana
    public IEnumerator OnWin()
    {
        _animator.SetTrigger("Win");
        PhysicsController.StopMovement();
        winAudio.Play();

        yield return new WaitWhile(() => !AnimationEnded); // esperar a que la animacion indique que termino

        //disable some components and game object
        currentGameplayManager.WinMenu.SetActive(true);
        this.gameObject.SetActive(false);
        this.enabled = false;
    }
    public void EndWinCoroutine() => AnimationEnded = true; // funcion a llamarse desde el clip de animacion como evento
}
