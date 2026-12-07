using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class SplineRangeController : MonoBehaviour
{
    public SplineExtrude splineExtrude;
    public float rangeExtrudeSpeed;
    public float delay;
    private float currentTime;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        splineExtrude.Range = new Vector2(0, 0);
        splineExtrude.Rebuild();
    }

    void OnEnable()
    {
        StartCoroutine(Appear());
    }

    private IEnumerator Appear()
    {   
        float rangeProgress = 0;
        while (rangeProgress < 100)
        {
            rangeProgress = rangeProgress + rangeExtrudeSpeed * Time.deltaTime;
            splineExtrude.Range = new Vector2(0, rangeProgress / 100);
            splineExtrude.Rebuild();
            yield return null;
        }
        yield return new WaitForSeconds(delay);
        StartCoroutine(Disappear());
    }

    private IEnumerator Disappear()
    {
        float rangeProgress = 0;
        while (rangeProgress < 100)
        {
            rangeProgress = rangeProgress + rangeExtrudeSpeed * Time.deltaTime;
            splineExtrude.Range = new Vector2(rangeProgress / 100, 100);
            splineExtrude.Rebuild();
            yield return null;
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
        splineExtrude.Range = new Vector2(0, 0);
        splineExtrude.Rebuild();
    }
}
