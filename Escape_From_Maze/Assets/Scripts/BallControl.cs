using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BallControl : MonoBehaviour
{
    





    //1
    Rigidbody rb;
    float timeRecorder = 60f;
    int healthRecorder = 3;

    void Start()
    {
        Debug.Log(healthRecorder);
        rb = GetComponent<Rigidbody>();     // topun uzerindeki rigidbody'e eri�tik
    }
    
    
    bool isContinue = true;
    bool isFinished = false;
    void Update()
    {
        if(isContinue == true && !isFinished)
        {
            timeRecorder -= Time.deltaTime;      // zaman sayac�n� saniyede 1 d���r�r
            Debug.Log((int)timeRecorder);
        }
        else if (isFinished == false)
        {

            // oyun bitti
        }
        
        if (timeRecorder < 0)
        {
            isContinue= false;
        }
    }
    



        
    float speed = 2.75f;
    private void FixedUpdate()
    {
        if((isContinue==true) && (isFinished != true)) // oyun devam ediyorsa oyuncu kontrol edebilsin
        {
            float yatay = Input.GetAxis("Horizontal");      // yatay input
            float dikey = Input.GetAxis("Vertical");        // dikey input

            Vector3 kuvvet = new Vector3(-dikey, 0, yatay);
            rb.AddForce(kuvvet * speed);    // rigidbody'e kuvvet (vektor dogrultusunda)
        }
        else
        {
            rb.linearVelocity = Vector3.zero;     // oyun bittiginde top dursun
            rb.angularVelocity= Vector3.zero;   // oyun bittiginde top donmesin
        }
    }
    


     
    private void OnCollisionEnter(Collision collision)      
    {
        string objName = collision.gameObject.name;
        if (objName.Equals("FloorFinish"))
        {
            //print("Oyun tamamlandı");
            isFinished= true;

            Debug.Log("Oyun tamamlandı");
        }

        if(collision.gameObject.tag == "Wall")
        {
            healthRecorder--;
            Debug.Log(healthRecorder);

            if(healthRecorder==0)
            {
                isContinue= false;
            }
        }
    }
    
}
