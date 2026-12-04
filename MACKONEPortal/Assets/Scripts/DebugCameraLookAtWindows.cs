using UnityEngine;

public class DebugCameraLookAtWindows : MonoBehaviour
{
    public enum MackDepartments { Next, Emotioneers, Magic, Studios }

    public Transform next;
    public Transform emotioneers;
    public Transform magic;
    public Transform studios;

    public void LookAt(MackDepartments department)
    {
        Transform target;
        switch (department)
        {
            case MackDepartments.Next:
                target = next;
                break;
            case MackDepartments.Emotioneers:
                target = emotioneers;
                break;
            case MackDepartments.Magic:
                target = magic;
                break;
            case MackDepartments.Studios:
                target = studios;
                break;
            default:
                target = null;
                Debug.LogWarning($"Chosen department \"{department}\" is not covered by this script.");
                break;
        }
        LookAt(target);
    }

    private void LookAt(Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning($"Cannot look at window, because it is null.");
            return;
        }

        // Move camera to height of window (to make sure it triggers)

        // float yOffset = target.transform.position.y - this.transform.position.y; // There is no good reference transform for the camera at the correct height
        float yOffset = 1.4f - this.transform.position.y;   // Moves camera to height y=1.4f
        this.transform.position += Vector3.up * yOffset; 
        

        this.transform.LookAt(target);
    }

    public void LookAway()
    {
        this.transform.position -= Vector3.up * transform.position.y;  // Reset height to 0
    }
}
