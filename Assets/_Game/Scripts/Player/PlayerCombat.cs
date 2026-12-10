using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{

    [SerializeField] AttackHitBoxArea attackHitBoxArea;
    [SerializeField] Transform visualBody;
    private PlayerInputActions inputActions;
    private bool isAttacking = false;
    private PlayerMovement playerMovement;
    public float attackDuration = 0.2f;
    public float attackDamage = 10f;

    private Vector3 originalPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();

        inputActions = new PlayerInputActions();
        inputActions.Player.Enable();

        originalPosition = visualBody.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        CheckAttack();
    }

    private void CheckAttack()
    {
        if (inputActions.Player.Attack.WasPressedThisFrame())
        {
            StartCoroutine(AttackDuration());
        }
    }

    
    private IEnumerator AttackDuration()
    {
        isAttacking = true;

        Vector3 attackDirection = playerMovement.LastMoveDirection;
        Vector3 localDirection = transform.InverseTransformDirection(attackDirection);
        attackHitBoxArea.SetAttackDirection(localDirection);

        yield return StartCoroutine(
            MoveVisual(originalPosition - localDirection * 0.1f, 0.08f)
        );

        yield return StartCoroutine(
            MoveVisual(originalPosition + localDirection * 0.3f, 0.05f)
        );

        attackHitBoxArea.BeginAttack();
        attackHitBoxArea.SetDamage(attackDamage);
        attackHitBoxArea.EnableObject();

        yield return new WaitForSeconds(attackDuration);

        attackHitBoxArea.DisableObject();

        yield return StartCoroutine(
            MoveVisual(originalPosition, 0.12f)
        );

        isAttacking = false;
    }


    private IEnumerator MoveVisual(Vector3 targetPosition, float duration) {
        Vector3 startPosition = visualBody.localPosition;
        float elapsedTime = 0f;

        while(elapsedTime < duration) {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / duration;
            visualBody.localPosition = Vector3.Lerp(startPosition, targetPosition, t);

            yield return null;
        }

        visualBody.localPosition = targetPosition;
    }
}
