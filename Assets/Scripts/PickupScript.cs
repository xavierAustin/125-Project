using UnityEngine;
using System.Collections;

public class PickupScript : MonoBehaviour
{
    void OnEnable(){
        StartCoroutine(LiveFor());
    }

    IEnumerator LiveFor(){
        for (int i = 0; i < 500; i ++)
        {
            transform.position += Mathf.Sin(i*Mathf.PI/50) * Vector3.up / 80;
            if (i > 350)
                transform.localScale = Vector3.one * ((i/10) % 2);
            yield return new WaitForSeconds(0.01f);
        }
        transform.localScale = Vector3.one;
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider c){
        var player = c.gameObject.GetComponent<PlayerScript>();
        if (player){
            player.IncrementHealth();
            gameObject.SetActive(false);
        }
    }
}
