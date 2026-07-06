using UnityEngine;

public class GroundEnemySmart : GroundEnemy
{
    [SerializeField] float comfortDistance;
    protected override void MoveAlready(Vector2 dir, PlayerController player, float speed)
    {
        var dist = Vector2.Distance(player.transform.position, transform.position);
        bool canSee = true;
        if (TryGetComponent(out ShootingEnemy se))
        {
            canSee = se.CanAttack(PlayerController.Instance);
        }
        if (comfortDistance < dist || !canSee)
        {
            rb.linearVelocity = dir * speed;
        }
        else if (comfortDistance / 2 > dist)
        {
            rb.linearVelocity = -dir * speed;
        }
        else rb.linearVelocity = Vector2.zero;
    }
}
