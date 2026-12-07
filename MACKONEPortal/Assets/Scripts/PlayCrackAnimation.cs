using UnityEngine;
using UnityEngine.Splines;

public class PlayCrackAnimation : MonoBehaviour
{
    public SplineAnimate rollercoasterSplineAnimate;
    public Animator thisAnimator;
    private bool hasBeenTriggered = false;
    private float halfwayPoint;

    /// <summary>
    /// This function is called when the object becomes enabled and active.
    /// </summary>
    private void OnEnable()
    {
        hasBeenTriggered = false;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        halfwayPoint = rollercoasterSplineAnimate.Duration / 2;
    }

    // Update is called once per frame
    void Update()
    {
        if(hasBeenTriggered == false)
        {
            float timeInCurrentLoop = rollercoasterSplineAnimate.ElapsedTime % rollercoasterSplineAnimate.Duration; //modulo (rest) to find out where in the loop of 7 seconds we are independant of elapsed time
            if(timeInCurrentLoop > halfwayPoint)
            {
                thisAnimator.SetTrigger("isScaled");
                hasBeenTriggered = true;
            }
        }
    }
}
