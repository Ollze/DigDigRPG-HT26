using UnityEngine;

public class BrumBilAudio : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private AudioSource audioSource;
    private Rigidbody rb;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        audioSource.pitch = Mathf.Clamp(rb.linearVelocity.magnitude / 10f, 0.5f, 2f);
    }
}
