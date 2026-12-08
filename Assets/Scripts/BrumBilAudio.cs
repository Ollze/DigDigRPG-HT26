using UnityEngine;

public class BrumBilAudio : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioSource Tuta;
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
        if (Input.GetKey(KeyCode.E))
        {
            Tuta.Play();
        }
        audioSource.pitch = Mathf.Clamp(rb.linearVelocity.magnitude / 10f, 0.5f, 1.5f);
    }
}
