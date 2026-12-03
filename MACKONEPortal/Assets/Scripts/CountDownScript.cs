using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class CountDownScript : MonoBehaviour
{
    [Header("References")]
    public GameObject videoObject; //object with vid player on it

    public GameObject objectToActivate; //the text
    public GameObject objectToDisable; //the plane

    private VideoPlayer videoPlayer;
    private Coroutine textCoroutine;

    [SerializeField] private float textDelay = 9.0f;

    void Awake()
    {
        if (videoObject != null)
        {
            videoPlayer = videoObject.GetComponent<VideoPlayer>();
        }

    }

    private void OnEnable() 
    {
        //always resets to text on video stuff off
        ResetUI();


        //starts 9 sec coroutine for text to finish and read
        if (textCoroutine != null) StopCoroutine(textCoroutine);

        textCoroutine = StartCoroutine(TextFinish());

        //if (videoObject != null)
        //{
        //    //just so it doesn't call it twice
        //    videoPlayer.loopPointReached -= OnVideoFinished;
        //    videoPlayer.loopPointReached += OnVideoFinished;

        //    //restarts animatic from beginning
        //    videoPlayer.Stop();
        //    videoPlayer.Play();
        //}
        //else
        //{
        //    Debug.LogWarning("nothin found on " + videoObject.name);
        //}
    }

    private void OnDisable()
    {
        
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
            textCoroutine = null;
        }


        //stops vid and resets ui
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }

        ResetUI();
    }

    //void OnVideoFinished(VideoPlayer vp)
    //{
    //    //do this after text is done (5 sec + 4 for finish reading)
    //    if (objectToActivate != null)
    //    {
    //        if (objectToDisable != null) objectToDisable.SetActive(true);
    //        if (objectToActivate != null) objectToActivate.SetActive(false); //text appears
    //    }
    //}

    public void ResetUI()
    {
        //resets to text on, video stuff off
        if (objectToDisable != null) objectToDisable.SetActive(false);
        if (objectToActivate != null) objectToActivate.SetActive(true);
        if (videoObject != null) videoObject.SetActive(false);
    }

    private IEnumerator TextFinish()
    {
        yield return new WaitForSeconds(textDelay);

        //hides text, shows video stuff and plays from start
        if (objectToActivate != null) objectToActivate.SetActive(false); //text disappears
        if (objectToDisable != null) objectToDisable.SetActive(true); //vid enabled

        if (videoObject != null) videoObject.SetActive(true);

        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.Play();
        }

        textCoroutine = null;
    }


}