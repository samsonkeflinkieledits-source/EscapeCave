using UnityEngine;

public class Torch : MonoBehaviour
{
    public Light torchLight;
    public ParticleSystem fireParticles;


   public void OnCollisionEnter(Collision collision)


    {
        Debug.Log("Torch touched water!");
        if (collision.gameObject.CompareTag("Water"))
        {
            torchLight.enabled = false;
            fireParticles.Stop();
        }
    }
}
