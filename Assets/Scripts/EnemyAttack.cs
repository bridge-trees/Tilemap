using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public Collider2D HitboxCollider;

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

    public void OnHitboxCollidedWithPlayer(Collider2D playerCollider)
    {
        DisableHitbox();
        PlayerHealth playerHealth =  playerCollider.gameObject.GetComponent<PlayerHealth>();
        playerHealth.ChangeHealth(GameParameters.EnemyDamage);
    }
}
