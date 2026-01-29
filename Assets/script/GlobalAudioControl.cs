using UnityEngine;

public class GlobalAudioControl : MonoBehaviour
{
    bool isMuted = false;
    bool isPaused = false;

    void Update()
    {
        // Phím M: Mute / Unmute
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;

            if (isMuted)
                AudioListener.volume = 0f;
            else
                AudioListener.volume = 1f;
        }

        // Phím P: Pause / Resume
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused;

            if (isPaused)
                AudioListener.pause = true;
            else
                AudioListener.pause = false;
        }
    }
}
