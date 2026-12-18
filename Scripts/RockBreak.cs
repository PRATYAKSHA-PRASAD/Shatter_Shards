using UnityEngine;

public class RockBreak : MonoBehaviour
{
    
    void OnCollisionEnter(Collision collision)
    {
    
        if (collision.collider.CompareTag("Rock"))
        {
            Physics.IgnoreCollision(collision.collider,GetComponent<Collider>());
        }
    
        if (!collision.gameObject.CompareTag("Rock")) 
        {
        BreakRock();
        }
        
    }

    void BreakRock()
    {
        Destroy(gameObject,0f);

    }

}
