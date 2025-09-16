using UnityEngine;

public static class ItemEffectHelper
{
    public static void PlayPickupEffect(GameObject player, string particleName)
    {
        ParticleSystem ps = player.transform.Find(particleName)?.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.Play();
        }
        else
        {
            Debug.LogWarning("Particle " + particleName + " not found on " + player.name);
        }
    }
}
