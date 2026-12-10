using UnityEngine;

public class HealthPowerUp : PowerUp
{
    public override void GiveEffect(Player player)
    {
        player.health = player.maxHealth;
        Destroy(gameObject);
    }
}
