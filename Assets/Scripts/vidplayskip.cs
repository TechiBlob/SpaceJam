using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class vidplayskip : MonoBehaviour
{
    public int nextScene;
    public VideoPlayer videoPlayer;
    private float skipdelay = 1f;
    private float startTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        videoPlayer.Play();
        startTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        // if video done or K pressed, load next scene
        if (Input.GetKeyDown(KeyCode.K) || (videoPlayer != null && !videoPlayer.isPlaying))
        {
            if (Time.time < startTime + skipdelay)
                return;
            SceneManager.LoadScene(nextScene);
        }
    }
}
