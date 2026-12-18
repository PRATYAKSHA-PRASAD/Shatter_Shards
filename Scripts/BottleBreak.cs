using UnityEngine;

public class BottleBreak : MonoBehaviour
{
    public AudioClip breakSound;           
    public AudioClip wrongBottleSound;     
    private AudioSource audioSource;
    private bool isBroken = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Rock") && !isBroken)
        {
            string mytag = gameObject.tag;
            if (mytag == "Danger")
            {
                    audioSource.PlayOneShot(wrongBottleSound);
                    GameManager.instance.GameOver();
            }
           
            else 
            {
                Debug.Log("Regular Bottle Hit");
                isBroken = true;
                    audioSource.PlayOneShot(breakSound);
                
                BreakBottle();
                    GameManager.instance.BottleBroken();
            }
        }
    }

    void BreakBottle()
    {
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        Destroy(gameObject, 1f);
    }
}