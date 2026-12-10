using UnityEngine;

public class HealthPowerUp : PowerUp
{
    private AudioSource soundEffect;
    public override void GiveEffect(Player player)
    {
        soundEffect = GetComponent<AudioSource>();
        player.health = player.maxHealth;
        soundEffect.Play();
        gameObject.GetComponentInChildren<Renderer>().enabled = false;
        Destroy(gameObject, 0.5f); 
    }
}
