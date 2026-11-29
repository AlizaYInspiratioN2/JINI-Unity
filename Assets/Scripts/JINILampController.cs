using UnityEngine;
using System.Collections;

public class JINILampController : MonoBehaviour
{
    [Header("Lamp Effects")]
    public ParticleSystem magicSmoke;
    public Light magicGlow;
    public AudioSource lampSound;

    [Header("JINI Controller")]
    public JINIController jiniController;

    public float glowDuration = 2f;

    private bool activated;

    public void ActivateLamp()
    {
        if (activated) return;

        activated = true;

        if (magicSmoke != null)
            magicSmoke.Play();

        if (lampSound != null)
            lampSound.Play();

        if (magicGlow != null)
            StartCoroutine(GlowLamp());

        if (jiniController != null)
            jiniController.SummonJINI();
    }

    private IEnumerator GlowLamp()
    {
        magicGlow.enabled = true;

        yield return new WaitForSeconds(glowDuration);

        magicGlow.enabled = false;
    }

    public void ResetLamp()
    {
        activated = false;

        if (magicSmoke != null)
            magicSmoke.Stop();
    }
}