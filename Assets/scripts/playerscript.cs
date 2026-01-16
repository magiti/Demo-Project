using UnityEngine;
using UnityEngine.InputSystem;

public class playerscript : MonoBehaviour
{
    public Rigidbody rb;


    public float ForwardForce = 2000f;
    public float sideWaysForce = 500f;

    void FixedUpdate ()
    {
        //add a forward force
        rb.AddForce(0, 0, ForwardForce * Time.deltaTime);

        if (Keyboard.current.aKey.isPressed)
        {
         // only excuted when a condition is met   
         rb.AddForce(sideWaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }


        if (Keyboard.current.dKey.isPressed)
        {
         // only excuted when a condition is met   
         rb.AddForce(-sideWaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        
    }
 
}
