using System.Collections;
using UnityEngine;

/// <summary>
/// control of the movement of objects that move within the scene, mainly decoration.
/// </summary>
public class OneDimensionMovement : MonoBehaviour
{
    [Header("movement settings")]
    public bool StartMovementOnAwake;
    public bool RestartMovementAutomatically;

    [Header("Parameters")]
    public Vector2 startPosition;
    public float speed;
    public Vector2 endPosition;

    Rigidbody2D _rigidbody;
    private GameObject target;
    private const float SpeedMultiplier = 10;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        if (StartMovementOnAwake)
        {
            StartMovement();
        }
    }
    public void StartMovement()
    {
        Debug.Log("se llamó start movement");

        transform.position = startPosition;
        target = new GameObject("target");
        target.transform.position = endPosition;
        StartCoroutine("patrolToTarget");
    }
    private IEnumerator patrolToTarget()
    {
        // sacar la direccion normalizada hacia el objetivo
        Vector2 direction = target.transform.position - transform.position;
        float Magnitude = direction.magnitude;
        Debug.Log("magnitud = " + Magnitude);
        Vector2 Ndirection = direction / Magnitude;

        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = speed * SpeedMultiplier * Time.deltaTime * Ndirection;
        }
        while (true)
        {
            yield return null;
            if (Vector2.Distance(transform.position, target.transform.position) < 1)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                transform.position = endPosition;
                Destroy(target);
                break;
            }
        }
        // Debug.Log("alcancé el target");
        if (!RestartMovementAutomatically) yield break;
        transform.position = startPosition;
        StartMovement();
    }
}
