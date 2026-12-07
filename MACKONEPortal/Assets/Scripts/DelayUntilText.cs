using UnityEngine;

public class DelayUntilText : MonoBehaviour
{
    public TMPScatteredReveal krisiTMPScatterReveal;
    public SplineRangeController mySplineRangeController;

    void OnEnable()
    {
        mySplineRangeController.enabled = false;
        krisiTMPScatterReveal.OnEndOfAnimationCorountine.AddListener(EnableSplineRangeController);
    }

    private void EnableSplineRangeController()
    {
        mySplineRangeController.enabled = true;
    }

    void OnDisable()
    {
        krisiTMPScatterReveal.OnEndOfAnimationCorountine.RemoveListener(EnableSplineRangeController);
    }
}
