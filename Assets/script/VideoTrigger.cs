using UnityEngine;
using UnityEngine.Video;

public class VideoTrigger : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            Debug.Log("ĐÃ NHẤN PHÍM V");
            videoPlayer.Play();
        }
    }
}
