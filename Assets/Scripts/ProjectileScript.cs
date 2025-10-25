using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    void OnTriggerStay(Collider collision){
        var player = collision.gameObject.GetComponent<PlayerScript>();
        if (player){
            player.DecrementHealth();
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        transform.Translate(Vector3.forward * 0.2f);
    }

    void Update()
    {
        if (Mathf.Abs(transform.position.x) > 50 || Mathf.Abs(transform.position.z) > 50)
            Destroy(gameObject);
    }
}
