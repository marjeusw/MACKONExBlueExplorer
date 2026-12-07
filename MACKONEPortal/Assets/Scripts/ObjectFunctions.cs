//handles all the functions that happen when each door is used
//mostly which studio should currently be visible

using JetBrains.Annotations;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Splines;
public class ObjectFunctions : MonoBehaviour
{
    //[SerializeField] private float closingSoundDelay = 0.5f;
    private bool windowIsOpen = false;
    private int openStudioNumber = -1;

    [SerializeField] private Animator animator;

    private int currentStudio = 1;

    [SerializeField] private GameObject firstOpenObject;
    [SerializeField] private float finalCracksDelay = 7f;
    private Coroutine finalCracksCoroutine; //so the final cracks tunring back on is not dependent on the glow anymore
    public GameObject CracksRollerCoaster; //for the spline restart stuff

    private bool[] windowsOpened = new bool[4]; //for all 4 windows to track for crack
    [SerializeField] private float openDelay = 1.5f;
    private int openedWindowCount = 0;
    private bool firstOpenObjectActivated = false; //for the coroutine

    private List<DoorGazeBehaviour> allWindows = new List<DoorGazeBehaviour>(); //for reset button

    public AudioSource audio1;
    public AudioSource audio2;
    public AudioSource audio3;
    public AudioSource audio4;

    public GameObject Studio1;
    public GameObject Studio2;
    public GameObject Studio3;
    public GameObject Studio4;

    public GameObject rcObject1; //roller coaster objects to turn on for animation after coroutine
    public GameObject rcObject2;
    public GameObject rcObject3;
    public GameObject rcObject4;

    public AudioClip sparkle;
    public bool isDisableingLogo;

    [SerializeField] private float rcDelay = 7.0f;

    private Coroutine rcDelayCoroutine; //for tracking the coroutine for stopping it when resetting

    //for the rollercoasters to trigger
    private List<RollerCoasterTrigger> allRollerCoasters = new List<RollerCoasterTrigger>();

    //for the spline
    private SplineAnimate spline;

    //for the animatic in mackstudio
    private CountDownScript countdown; //don't need anymore since firstcracks just loop

    //for last cracks appearing 
    [SerializeField] private Pointer pointerScript;

    public GameObject ambientAudio; //for turning off when windows open

    //to reset researcherspline
    private ResearcherBehaviour researcher;

    //for the mackOne thingy
    [SerializeField] private GameObject MackOneObject;



    private void Awake()
    {
        DoorGazeBehaviour.windowsLocked = false;
    }


    //registers the windows for the reset button (same idea as the registerstudio to get the reference of each window)
    public void RegisterWindow(DoorGazeBehaviour door)
    {
        if (door != null && !allWindows.Contains(door))
            {
                allWindows.Add(door);
            }
    }

    //registers all rollercoasters of the windows (besides final cracks) cause they do be prefab stuff
    public void RegisterRollerCoaster(RollerCoasterTrigger coaster)
    {
        if (coaster != null && !allRollerCoasters.Contains(coaster))
        {
            allRollerCoasters.Add(coaster);
        }
    }

    //stores refs to all 4 studios and their audio (since after being instantiated, prefabs forgor all references that aren't in the prefab so studios gotta be reffed like dis)
    public void RegisterStudio(int studioNumber, GameObject studio, GameObject rollerCoasterObject, /*GameObject splineObject,*/ AudioSource windowAudio)
    {
        switch (studioNumber)
        {
            case 1:
                Studio1 = studio;
                audio1 = windowAudio;
                rcObject1 = rollerCoasterObject;
                //rcObject1 = splineObject;
                break;

            case 2:
                Studio2 = studio;
                audio2 = windowAudio;
                rcObject2 = rollerCoasterObject;
                //sObject2 = splineObject;
                break;

            case 3:
                Studio3 = studio;
                audio3 = windowAudio;
                rcObject3 = rollerCoasterObject;
                //sObject3 = splineObject;
                break;

            case 4:
                Studio4 = studio;
                audio4 = windowAudio;
                rcObject4 = rollerCoasterObject;
                //sObject4 = splineObject;
                break;

            default:
                Debug.LogWarning("Invalid studio number: " + studioNumber);
                break;
        }

    }


   public void RegisterResearcher(ResearcherBehaviour newResearcher)
    {
        researcher = newResearcher;
    }

    private void ResetResearcher()
    {
      if (researcher != null && researcher.gameObject.activeInHierarchy)
        {
            researcher.ResetToTeleportState();
        }
    }


    public void ShowStudio(int studioNumber, AudioSource windowAudio)
    {
        //no other studio opens while other window is still open
        if (windowIsOpen && openStudioNumber != studioNumber)
        {
            return;
        }
        //stops roollercoaster coroutine
        if (rcDelayCoroutine != null)
        {
            StopCoroutine(rcDelayCoroutine);
        }

        //locks studio switching until window closes
        windowIsOpen = true;
        openStudioNumber = studioNumber;

        //remembers which studio was last
        int previousStudio = currentStudio;

        
        if (windowAudio != null)
        {
            //Debug.Log("[ObjectFunctions] OPENING AUDIO: " + windowAudio.name + " | Parent: " + windowAudio.transform.parent.name + " | Position: " + windowAudio.transform.position);
            StartCoroutine(OpeningWindowSoundDelay(windowAudio)); //gotta delay sound so it doesn't drive me mad
            
        }

        ResetResearcher(); //resets the researcher right before turning off the studios

        //turns off all studios first
        if (Studio1 != null) Studio1.SetActive(false);
        if (Studio2 != null) Studio2.SetActive(false);
        if (Studio3 != null) Studio3.SetActive(false);
        if (Studio4 != null) Studio4.SetActive(false);

        //turns on selected studio
        switch (studioNumber)
        {
            case 1:
                if (Studio1 != null) Studio1.SetActive(true);
                //startcoroutine for rollercoasterobj
                rcDelayCoroutine = StartCoroutine(RollerCoasterDelay(rcObject1 /*,sObject1*/));

                break;
            case 2:
                if (Studio2 != null) Studio2.SetActive(true);
                rcDelayCoroutine = StartCoroutine(RollerCoasterDelay(rcObject2 /*,sObject2*/));
                break;
            case 3:
                if (Studio3 != null) Studio3.SetActive(true);
                rcDelayCoroutine = StartCoroutine(RollerCoasterDelay(rcObject3 /*,sObject3*/)); //calling the coroutine and also making rcDelayCoroutine not null (for ref in reset function)
                break;
            case 4:
                if (Studio4 != null) Studio4.SetActive(true);
                rcDelayCoroutine = StartCoroutine(RollerCoasterDelay(rcObject4 /*,sObject4*/));
                break;
            default:
                Debug.LogWarning("Invalid studio numbrr: " + studioNumber);
                break;
        }

        //remembers current studio numbrr
        currentStudio = studioNumber;

        //plays closing sound
        //StartCoroutine(PlayClosingSound(previousStudio));
    }

    private IEnumerator OpeningWindowSoundDelay(AudioSource windowAudio) //delays the sound cause it plays too quickly normally
    {
        yield return new WaitForSeconds(openDelay);
        windowAudio.Play();
        //disable ambient audio source
        ambientAudio.SetActive(false);
    } 

    //unlocks studio switching when window closes
    public void UnlockWindow(int studioNumber)
    {
        if (openStudioNumber == studioNumber)
        {
            windowIsOpen = false;
            openStudioNumber = -1;
        }
    }

    public void ActivateFirstOpenObject(int studioNumber)
    {
        //studios 1-4 into index array �-3
        int index = studioNumber - 1;

        //checks if the studio number is valid
        if (index < 0 || index >= windowsOpened.Length)
        {
            Debug.LogWarning("Invalid studio number: " + studioNumber);
            return;
        }

        //only counts each window once
        if (!windowsOpened[index])
        {
            windowsOpened[index] = true;
            openedWindowCount++;

            //Debug.Log("Window " + studioNumber + " opened for the first time! Total: " + openedWindowCount);
            if (openedWindowCount >= 4 && !firstOpenObjectActivated && finalCracksCoroutine == null)
            {
                finalCracksCoroutine = StartCoroutine(ActivateFirstOpenObjectDelayed());
            }
        }

        //activates object only after all four windows have been opened
        //if (openedWindowCount == 4 && firstOpenObject != null)
        //{
        //    firstOpenObject.SetActive(true);
        //    Debug.Log("All windows have been opened wee");
        //}

        
    }

    private IEnumerator ActivateFirstOpenObjectDelayed()
    {
        yield return new WaitForSeconds(finalCracksDelay);

        


        if (firstOpenObject == null)
        {
            //in case its missing the references
            finalCracksCoroutine = null;
            yield break;

        }

        //enables pointer script automatically instead of waiting for press enter
        if (pointerScript != null)
        {
            pointerScript.enabled = true;
        }

        //if (confirmSpline.hasConfirmedAnchorPos == false)
        //{
        //    Debug.LogError("Gotta press ENter firsttt");

        //}

        ////waits until Enter is Pressed (OnCOnfirmExecute is executed so the bool in it is set to true)
        //yield return new WaitUntil(() => confirmSpline.hasConfirmedAnchorPos);


        //prevents splineanimate from running and throwing nan errors (cause tracks don't exist yet)
        if (CracksRollerCoaster != null)
        {
            CracksRollerCoaster.SetActive(false);
        }

        firstOpenObject.SetActive(true); //turns on last cracks -> wakes up pointer obj so it can generate spline
        DoorGazeBehaviour.windowsLocked = true; //locks all windows from opening

        foreach (DoorGazeBehaviour door in allWindows) //for the animation grow thingy of the windows
        {
            if (door != null)
            {
                //uncomment if we want the windows to be disabled when cracks appear
                door.ShrinkAndDisableWindow();
            }
        }
        
        firstOpenObjectActivated = true;
        finalCracksCoroutine = null;


        if (CracksRollerCoaster != null)
        {
            spline = CracksRollerCoaster.GetComponent<SplineAnimate>();
            if (spline != null && spline.Container != null)
            {
                //waits until spline has length so track valid before going to splineanimate (otherwise error)
                yield return new WaitUntil(() => spline.Container.Spline != null && spline.Container.Spline.Count >= 2 && spline.Container.CalculateLength() > 0.01f);
                
            }

            CracksRollerCoaster.SetActive(true); 
            yield return null;

            if (spline != null)
            {
                spline.NormalizedTime = 0f; //these 2 because this rollercoaster in final cracks is looping instead of being turned off
                spline.Play();
            }
        } //was for when it didn't loop

        //Debug.Log("cracks show up wee");
    }

    private IEnumerator RollerCoasterDelay(GameObject targetRcObject/*, GameObject splineObject*/) //to turn on the rollercoaster after delay so it starts movin
    {
        //targetRcObject.GetComponent<SplineAnimate>().Restart(true); //SplineAnimate.Restart(true);
                                                                        //SplineAnimate.Play();
                                                                        //if you want an offset you gotta do a float and then SplineAnimate.StartOffset = thenewfloat; and then play again 
        
        
        if (targetRcObject == null) yield break;
      
        spline = targetRcObject.GetComponent<SplineAnimate>();
        spline.Restart(true);
        //Debug.Log("rc goin RESTART");
        //gotta turn it off at the start just in case
        targetRcObject.SetActive(false);

        yield return new WaitForSeconds(rcDelay);

        targetRcObject.SetActive(true);
        spline.Play();
        //Debug.Log("rc goin after" + rcDelay + "secs");
        

    }

    //public void TryActivateFirstOpenObject()
    //{
    //    if (openedWindowCount >= 4 && !firstOpenObjectActivated)
    //    {
    //        firstOpenObject.SetActive(true);
    //        firstOpenObjectActivated = true;

    //        Debug.Log("All windows have been opened after glow finished wee");
    //    }
    //}

   
    public void DisableMackOne()
    {
        if (!isDisableingLogo)
        {
            StartCoroutine(DelayMackOneDisappearance());
            isDisableingLogo = true;
        }
        //waits til it plays audio
        
    }

    private IEnumerator DelayMackOneDisappearance()
    {
        yield return new WaitForSeconds(2f);
        AudioSource.PlayClipAtPoint(sparkle,MackOneObject.transform.position);
        animator.Play("mackClose");
        yield return new WaitForSeconds(4f);

        MackOneObject.SetActive(false);

        foreach (DoorGazeBehaviour door in allWindows)
        {
            if (door != null)
            {
                door.ResetWindowState();
            }
        }
        isDisableingLogo = false;
    }


    public void ResetRollerCoaster()
    {
        StartCoroutine(ResetRollerCoasterCoroutine()); 
        
    }

    private IEnumerator ResetRollerCoasterCoroutine() //cause otherwise it immediately despawns after colliding with the cube again
    {
        yield return null; //waits for current frame to be done

        foreach (RollerCoasterTrigger coaster in allRollerCoasters)
        {
            if (coaster != null)
            {
                coaster.ResetThisRollerCoaster();
            }
        }
    }

    


    //reset TOIMEEE
    public void ResetEverything() //cept the window pos of course
    {
        //Debug.Log("resetting everything");

        //studio switching reset
        windowIsOpen = false;
        openStudioNumber = -1;
        currentStudio = 1;
        isDisableingLogo = false;
        ResetResearcher(); //gotta reset him here so animation works again when turning on the window


        //all studios turn off
        if (Studio1 != null) Studio1.SetActive(false);
        if (Studio2 != null) Studio2.SetActive(false);
        if (Studio3 != null) Studio3.SetActive(false);
        if (Studio4 != null) Studio4.SetActive(false);

        //stops active rollercoaster delays
        if (rcDelayCoroutine != null)
        {
            StopCoroutine(rcDelayCoroutine);
            rcDelayCoroutine = null;
        }


        //turns off all the rollercoasters in the windows so they wait for delay after reset
        if (rcObject1 != null) rcObject1.SetActive(false);
        if (rcObject2 != null) rcObject2.SetActive(false);
        if (rcObject3 != null) rcObject3.SetActive(false);
        if (rcObject4 != null) rcObject4.SetActive(false);


        //progress of opening windows reset
        windowsOpened = new bool[4];
        openedWindowCount = 0;

        if (finalCracksCoroutine != null)
        {
            StopCoroutine(finalCracksCoroutine);
            finalCracksCoroutine = null;
        }

        firstOpenObjectActivated = false;

        //first open object (CRACKS) tunred off
        if (firstOpenObject != null)
        {
            //right here reset spline
            //spline = CracksRollerCoaster.GetComponent<SplineAnimate>(); //this would be better on before its setactive false
            //spline.Restart(true);
            //spline.Play();
            firstOpenObject.SetActive(false);
        }

        //RESET all windows
        foreach (DoorGazeBehaviour door in allWindows)
        {
            if (door != null)
            {
                //door.ResetWindowState();
                door.ShrinkAndDisableWindow();
            }
        }

        //resets rollercoastzer
        ResetRollerCoaster();
        // and finálcracks ENter condition
        if (pointerScript != null)
        {
            pointerScript.enabled = false;
        }

        //set amient back to true
        ambientAudio.SetActive(true);

        //Debug.Log("Everythings Resettt");

        //reset mackonelogo
        MackOneObject.SetActive(true);
    }

}
