using UnityEngine;
using UnityEngine.InputSystem; // Use this if using the New Input System

public class GlobalScreenClick : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickClip;

    void Update()
    {
        // For New Input System:
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            audioSource.PlayOneShot(clickClip);
        }

        // Or for Legacy Input Manager:
        // if (Input.GetMouseButtonDown(0)) audioSource.PlayOneShot(clickClip);
    }
}