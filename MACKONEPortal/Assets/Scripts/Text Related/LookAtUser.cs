using UnityEngine;

public class LookAtUser : MonoBehaviour
{
    
        public Transform playerCamera;

        void LateUpdate()
        {
            if (playerCamera == null) return;

        transform.forward = (playerCamera.transform.position - this.transform.position)*-1; 
        }
    

}
