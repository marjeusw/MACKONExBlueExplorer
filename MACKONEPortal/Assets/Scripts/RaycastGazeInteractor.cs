using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

//This script must go onto the player HMD (ideally as a child)
public class RaycastGazeInteractor : MonoBehaviour
{
    LayerMask layerMask;
    LayerMask portalMask;

    //for the 2 sec timer
    public float gazeTime = 2f;
    float Timer = 0f; //for how long user has been looking
    SignalReceiver currentDoor; //what door they're looking at

    bool doorActivated = false; //to keep the door from opening after being called


    [SerializeField] private SignalChannel Door1Channel;
    [SerializeField] private SignalChannel Door2Channel;
    [SerializeField] private SignalChannel Door3Channel;
    [SerializeField] private SignalChannel Door4Channel;


    //for just the final cracks sound
    [SerializeField] private SignalChannel FinalCracksChannel;

    [SerializeField] private SignalChannel MackOneLogoChannel;

    bool crackAudioCalled = false;

    bool logoAudioCalled = false;

    // --------- NEW KRISI ADDITION ----------

    [System.Serializable]
    public class PhotoFrames
    {
        public GameObject photoFrame;
        public GameObject photoText;

    }
    [SerializeField] private PhotoFrames[] photoFrames;

    // ------ END KRISI ADDITION ------



    void Awake()
    {
        layerMask = LayerMask.GetMask("Doors");
        portalMask = LayerMask.GetMask("PortalMask");
    }

     void FixedUpdate()
    {
        CheckRaycast();

        //--------NEW KRISI ADDITION---------
        CheckPhotoFrames();

        CheckForFinalCrack();

        CheckForMackLogo();
    }

    public void CheckRaycast() //made it public so we can reference it easier (no idea if we need to tho)
    {
        RaycastHit hit;
        // Does the ray intersect any objects excluding the player layer
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, layerMask))

        {
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * hit.distance, Color.red);
            //Debug.Log("Did Hit");

            //checks if hit object has signal receiver (for now if its a door since the table doesn't have one yet)
            SignalReceiver door = hit.collider.GetComponentInParent<SignalReceiver>();

            if (door != null)
            {

                if (door != currentDoor) //if they're still looking at current door
                {
                    currentDoor = door;

                    Timer = 0f;
                    doorActivated = false;
                }

                Timer += Time.deltaTime; //how long they've been gazing

                if (Timer >= gazeTime && !doorActivated)
                {
                    door.OnReceive(); //THIS door gets called
                    //Debug.Log("lookedDoor");
                    doorActivated = true;
                }

            }
            else
            {
                //not looking at door
                ResetGaze();
            }
        
        }
        else
        { 
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * 1000, Color.white); 
            //Debug.Log("Did not Hit");

            ResetGaze(); //not looking at anything
        }
    }

    void ResetGaze()
    {
        //resets everything when lookin away
        currentDoor = null;
        Timer = 0f;
        doorActivated = false;
        //Debug.Log("Gaze Cancelled"); //Gaze cancelled due to being less than 2 seconds
    }



    // --------- NEW KRISI ADDITION ----------

    void CheckPhotoFrames()
    {
        RaycastHit hit;

        bool hitSomething = Physics.Raycast(
            transform.position,
            transform.TransformDirection(Vector3.forward),
            out hit,
            Mathf.Infinity
            );

        //smol edit to make it work in prefab -> finds frame thats looked at
        FrameReveal activeFrame = null;

        //GameObject activeRevealObject = null;

        if (hitSomething)
        {
            //// Check whether the hit belongs to one of our picture frames
            //foreach (PhotoFrames frame in photoFrames)
            //{
            //    if (frame.photoFrame != null &&
            //        (hit.collider.transform == frame.photoFrame.transform ||
            //         hit.collider.transform.IsChildOf(frame.photoFrame.transform)))
            //    {
            //        activeRevealObject = frame.photoText;
            //        break;
            //    }
            //}
            activeFrame = hit.collider.GetComponentInParent<FrameReveal>();
        }

        //FrameReveal[] allFrames = FindObjectsByType<FrameReveal>(FindObjectsSortMode.None);
        FrameReveal[] allFrames = FindObjectsByType<FrameReveal>();

        foreach (FrameReveal frame in allFrames)
        {
            frame.SetVisible(frame == activeFrame);
        }

        /*
        // Activate the matching object and deactivate all others
        foreach (PhotoFrames frame in photoFrames)
        {
            if (frame.photoText != null)
            {
                frame.photoText.SetActive(
                    frame.photoText == activeRevealObject
                );
            }
        }
        */

        //foreach (PhotoFrames frame in photoFrames)
        //{
        //    if (frame.photoText != null)
        //    {
        //        TMPFade fade =
        //            frame.photoText.GetComponent<TMPFade>();

        //        if (fade != null)
        //        {
        //            fade.SetVisible(
        //                frame.photoText == activeRevealObject
        //            );
        //        }
        //    }
        //}
    }


    public void CheckForFinalCrack()
    {
        RaycastHit hithithit;
        //is the ray intersecting any objects excluding player layer
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hithithit, Mathf.Infinity, portalMask))
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * hithithit.distance, Color.red);


            //checks if hit object has signal receiver
            SignalReceiver crack = hithithit.collider.GetComponentInParent<SignalReceiver>();

            if (crack != null && crack.Channel == FinalCracksChannel)
            {
                if (!crackAudioCalled)
                {
                    //calls audio
                    crack.OnReceive();
                    crackAudioCalled = true;

                }
            }
            else
            {
                crackAudioCalled = false;
            }
        }
        else
        {
            //resets when looking away so can trigger again next time
            crackAudioCalled = false;
        }
        
        
    }

    public void CheckForMackLogo()
    {
        RaycastHit hithit;
        //is ray intersecting any objects excluding player layer
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hithit, Mathf.Infinity, portalMask))
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * hithit.distance, Color.red);


            //checks if hit object has signal receiver
            SignalReceiver logo = hithit.collider.GetComponentInParent<SignalReceiver>();

            if (logo != null && logo.Channel == MackOneLogoChannel)
            {
                if (!crackAudioCalled)
                {
                    //call audio (play)
                    logo.OnReceive();
                    logoAudioCalled = true;

                }
            }
            else
            {
                logoAudioCalled = false;
            }
        }
        else
        {
            //resets when looking away so can trigger again next time
            logoAudioCalled = false;
        }


    }
}




