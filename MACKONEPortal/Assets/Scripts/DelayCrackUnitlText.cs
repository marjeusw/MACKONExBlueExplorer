using UnityEngine;

public class DelayCrackUnitlText : MonoBehaviour
{
    public TMPScatteredReveal krisiTMPScatterReveal;
    public Animator thisCrackAnimator;
    void OnEnable()
    {
        thisCrackAnimator.SetBool("hasWaited", false);
        krisiTMPScatterReveal.OnEndOfAnimationCorountine.AddListener(EnableCrackAnimator);
    }

    private void EnableCrackAnimator()
    {
        thisCrackAnimator.SetBool("hasWaited", true);
    }

    void OnDisable()
    {
        krisiTMPScatterReveal.OnEndOfAnimationCorountine.RemoveListener(EnableCrackAnimator);
        thisCrackAnimator.SetBool("hasWaited", false);
    }
}
