using UnityEngine;
using UnityEngine.Splines;
using System.Collections;

[SelectionBase]
public class ResearcherBehaviour : MonoBehaviour
{
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    public float idleDuration = 3f;
    public Animator researcherAnimator;
    public Transform researcherIdleStart;
    public Transform researcherJumpStart;
    public Transform crackBottom;
    public Transform portalCrackOnPath;
    public SplineContainer pathSpline;
    public SplineAnimate splineAnimate;
    public GameObject [] LineRenderers;
    private bool firstTimeBlocker = true;

    //marje smol edit
    private bool hasStarted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = this.transform.position;
        originalRotation = this.transform.rotation;
        // researcherAnimator.SetBool("isInStartPosition", true);
        hasStarted = true;

        IdleBehaviour();
    }

    public void IdleBehaviour()
    {
        // TODO: Needs a blocker to not trigger the first time when loading into the scene. Because the researcher already starts by jumping and this method cancels that mid-jump
        splineAnimate.Container = null;
        researcherAnimator.SetBool("hasBeenTeleported", false);
        StartCoroutine(IdleCoroutine());
    }

    public void JumpBehaviour()
    {
        // this.transform.position = researcherJumpStart.position;
        researcherAnimator.SetBool("isInStartPosition", true);
        StartCoroutine(JumpCoroutine());
    }

    public void TeleportBehaviour()
    {
        researcherAnimator.SetBool("isInStartPosition", false);
        researcherAnimator.SetBool("hasHitBottom", true);
        this.transform.position = portalCrackOnPath.position;
        splineAnimate.Container = pathSpline;
        splineAnimate.Restart(true);
        splineAnimate.Play();
        firstTimeBlocker = false;
    }

    public void WalkBehaviour()
    {
        researcherAnimator.SetBool("hasHitBottom", false);
        researcherAnimator.SetBool("hasBeenTeleported", true);
    }

    IEnumerator IdleCoroutine()
    {
        // Transition from Walking (which ends at the location where researcher comes in contact with cube1) to Idle. During this position, they are moved from that beginning location to the target location
        
        Vector3 contactLocation = this.transform.position;
        Quaternion contactRotation = this.transform.rotation;
        Vector3 targetLocation = originalPosition;
        Quaternion targetRotation = originalRotation;
        float timer = 0f;
        float transitionDuration = idleDuration;
        while (timer < transitionDuration)
        {
           if(timer >= 0.5)
            {
                LineRenderers[0].GetComponent<LineRenderer>().enabled = true;

                if(timer >= 1.5)
                {
                    LineRenderers[1].GetComponent<LineRenderer>().enabled = true;
                    LineRenderers[2].GetComponent<LineRenderer>().enabled = true;

                    if(timer >= 2.5)
                    {
                        LineRenderers[3].GetComponent<LineRenderer>().enabled = true;
                        LineRenderers[4].GetComponent<LineRenderer>().enabled = true;
                    }
                }

            }
            
            this.transform.position = Vector3.Lerp(contactLocation, targetLocation, timer / transitionDuration);
            this.transform.rotation = Quaternion.Lerp(contactRotation, targetRotation, timer);
            timer += Time.deltaTime;

            yield return null;
        }
        this.transform.position = targetLocation;
        this.transform.rotation = targetRotation;

        JumpBehaviour();
    }

    IEnumerator JumpCoroutine()
    {
        // If animation is configured to have exit time, put that duration here.
        // yield return new WaitForSeconds(1.0f);
        float idleToJumpAnimationTransitionDuration = 0.25f;
        Vector3 enterPosition = this.transform.position;
        Vector3 endPosition = enterPosition + Vector3.down;

        float timer = 0f;
        while (timer < idleToJumpAnimationTransitionDuration)
        {
            LineRenderers[0].GetComponent<LineRenderer>().enabled = false;
            LineRenderers[1].GetComponent<LineRenderer>().enabled = false;
            LineRenderers[2].GetComponent<LineRenderer>().enabled = false;
            LineRenderers[3].GetComponent<LineRenderer>().enabled = false;
            LineRenderers[4].GetComponent<LineRenderer>().enabled = false;
            
            this.transform.position = Vector3.Lerp(enterPosition, endPosition, timer / idleToJumpAnimationTransitionDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        this.transform.position = endPosition;
    }

   
    //marje smol edit so it works after resetting
    public void ResetToTeleportState() //cause it works again right after the researcher teleports
    {
        StopAllCoroutines();

        if (researcherAnimator != null)
        {
            researcherAnimator.Rebind();

            //to go into walking state
            researcherAnimator.SetBool("isInStartPosition", false);
            researcherAnimator.SetBool("hasHitBottom", false);
            researcherAnimator.SetBool("hasBeenTeleported", true);

            researcherAnimator.Play("Researcher_Walking1", 0, 0f);
            researcherAnimator.Update(0f);
        }

        //starts spline movement
        this.transform.position = portalCrackOnPath.position;
        splineAnimate.Container = pathSpline;
        splineAnimate.Restart(true);
        splineAnimate.Play();
        firstTimeBlocker = false;

    }

    private void OnEnable()
    {
        if (hasStarted)
        {
            ResetToTeleportState();
        }
    }

}
