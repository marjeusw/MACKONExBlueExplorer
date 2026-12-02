using UnityEngine;
using UnityEngine.Video;

public class CountDownScript : MonoBehaviour
{
    [Header("References")]
    public GameObject videoObject; //object with vid player on it

    public GameObject objectToActivate; //the text
    public GameObject objectToDisable; //the plane

    private VideoPlayer videoPlayer;

    void Awake()
    {
        if (videoObject != null)
        {
            videoPlayer = videoObject.GetComponent<VideoPlayer>();
        }

    }

    private void OnEnable() 
    {
        ResetUI();

        if (videoObject != null)
        {
            //just so it doesn't call it twice
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.loopPointReached += OnVideoFinished;

            //restarts animatic from beginning
            videoPlayer.Stop();
            videoPlayer.Play();
        }
        else
        {
            Debug.LogWarning("nothin found on " + videoObject.name);
        }
    }

    private void OnDisable()
    {
        //event listener cleanup (after studio3 turns off)
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        if (objectToActivate != null)
        {
            //if (objectToDisable != null) objectToDisable.SetActive(false);
            if (objectToActivate != null) objectToActivate.SetActive(true); //text appears
        }
    }

    public void ResetUI()
    {
        //if (objectToDisable != null) objectToDisable.SetActive(true);
        if (objectToActivate != null) objectToActivate.SetActive(false);
    }


}