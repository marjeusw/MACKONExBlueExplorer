using UnityEngine;

public class LookAtUser : MonoBehaviour
{
    
        public Transform playerCamera;

        void LateUpdate()
        {
            if (playerCamera == null) return;

            transform.LookAt(playerCamera.position);
        }
    

}
