
using UnityEngine;
using System.Collections;

public class EnemyKnockback : MonoBehaviour
{
    [SerializeField] private float knockbackDistance = 1.5f;
    [SerializeField] private float knockbackDuration = 0.15f;
    [SerializeField] private float impactDelay = 0.05f;

    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float collisionOffset = 0.05f;

    private bool isBeingKnockedBack = false;

    public void ApplyKnockback(Vector3 attackerPosition)
    {
        if (isBeingKnockedBack)
        {
            return;
        }

        Vector3 direction = transform.position - attackerPosition;
        direction.y = 0f;

        if (direction.sqrMagnitude == 0f)
        {
            return;
        }

        direction.Normalize();

        StartCoroutine(KnockbackRoutine(direction));
    }

    
    private IEnumerator KnockbackRoutine(Vector3 direction)
    {
        isBeingKnockedBack = true;

        yield return new WaitForSeconds(impactDelay);

        Vector3 startPosition = transform.position;
        float allowedDistance = knockbackDistance;

        Collider enemyCollider = GetComponent<Collider>();

        Vector3 rayOrigin = enemyCollider != null
            ? enemyCollider.bounds.center
            : transform.position;

        float enemyRadius = 0f;

        if (enemyCollider != null)
        {
            Vector3 extents = enemyCollider.bounds.extents;

            enemyRadius =
                Mathf.Abs(direction.x) * extents.x +
                Mathf.Abs(direction.z) * extents.z;
        }

        if (Physics.Raycast(
            rayOrigin,
            direction,
            out RaycastHit hit,
            knockbackDistance + enemyRadius,
            obstacleLayer,
            QueryTriggerInteraction.Ignore))
        {
            allowedDistance = Mathf.Max(
                0f,
                hit.distance - enemyRadius - collisionOffset
            );
        }

        Vector3 targetPosition =
            startPosition + direction * allowedDistance;

        float elapsedTime = 0f;

        while (elapsedTime < knockbackDuration)
        {
            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                elapsedTime / knockbackDuration
            );

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        transform.position = targetPosition;

        isBeingKnockedBack = false;
    }

}
