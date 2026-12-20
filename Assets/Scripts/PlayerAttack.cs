using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public Animator Animator;

    public Collider2D HitboxCollider;
    
    public void OnAttack(InputValue value)
    {
        if (isAlreadyAttacking())
            return;
        Animator.SetBool("IsAttacking", true);
    }

    public bool isAlreadyAttacking()
    {
        return Animator.GetBool("IsAttacking");
    }

    public void FinishAttacking()
    {
        Animator.SetBool("IsAttacking", false);
    }
    
    public void EnableHitbox()
    {
        //print("EnableHitbox");
        HitboxCollider.enabled = true;
    }

    public void DisableHitbox()
    {
        //print("DisableHitbox");
        HitboxCollider.enabled = false;
    }
    
    public void OnHitboxCollidedWithEnemy(Collider2D enemyCollider)
    {
        DisableHitbox();
        EnemyHealth enemyHealth =  enemyCollider.gameObject.GetComponent<EnemyHealth>();
        enemyHealth.ChangeHealth(GameParameters.PlayerDamage);
    }
    
}
