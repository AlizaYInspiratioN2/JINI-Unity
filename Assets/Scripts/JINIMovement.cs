using UnityEngine;
using System.Collections;

public class JINIMovement : MonoBehaviour
{
    [Header("Movement Points")]
    public Transform summonPoint;
    public Transform flightPoint;
    public Transform landingPoint;

    [Header("Movement Settings")]
    public float movementSpeed = 2f;
    public float rotationSpeed = 3f;

    private Coroutine movementRoutine;

    public void Summon()
    {
        MoveTo(summonPoint);
    }

    public void Fly()
    {
        MoveTo(flightPoint);
    }

    public void Land()
    {
        MoveTo(landingPoint);
    }

    private void MoveTo(Transform target)
    {
        if (target == null) return;

        if (movementRoutine != null)
            StopCoroutine(movementRoutine);

        movementRoutine = StartCoroutine(MoveGenie(target));
    }

    private IEnumerator MoveGenie(Transform target)
    {
        while (Vector3.Distance(transform.position, target.position) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                movementSpeed * Time.deltaTime
            );

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                target.rotation,
                rotationSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target.position;
        transform.rotation = target.rotation;
        movementRoutine = null;
    }
}