using UnityEngine;
using TMPro;

public class RockSpawner : MonoBehaviour
{
    public GameObject rockPrefab;
    public float throwForce = 700f;
    public int numberRock = 11;
    public bool canThrow = true;
    public TMP_Text rockCountText;
    void Start()
    {
        UpdateRockCount();
    }
    void Update()
    {
        if (!canThrow) return;



        if (Input.GetMouseButtonDown(0))
        {
            if (numberRock > 0)
            {
                numberRock--;   
                UpdateRockCount();
                Vector3 spawnPos = Camera.main.transform.position + Camera.main.transform.forward;
                GameObject rock = Instantiate(rockPrefab, spawnPos, Quaternion.identity);
                Rigidbody rb = rock.GetComponent<Rigidbody>();
                rb.AddForce(Camera.main.transform.forward * throwForce, ForceMode.Impulse);
                Destroy(rock, 40f);
            }
            else
                {
                    canThrow = false;
                    GameManager.instance.GameOver();
    
                }
            
        }
    }

    void UpdateRockCount()
    {
        if (rockCountText != null)
        {
            rockCountText.text = "Rocks: " + numberRock;
        }
    }

    public void StopThrowing()
    {
        canThrow = false;
    }

}