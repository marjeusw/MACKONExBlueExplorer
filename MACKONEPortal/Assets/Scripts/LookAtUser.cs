using UnityEngine;

public class LookAtUser : MonoBehaviour
{
    
        public Transform playerCamera;

        void LateUpdate()
        {
            if (playerCamera == null) return;

            transform.LookAt(transform.position + playerCamera.rotation * Vector3.forward, playerCamera.rotation * Vector3.up);
        }
    

}
