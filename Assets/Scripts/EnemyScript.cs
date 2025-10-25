using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public GameObject player;
    protected PlayerScript playerObject;
    protected string state;
    protected string previousState = "default";
    protected int health = 4;

    public void DecrementHealth(){
        if (health <= 0)
            return;
        previousState = state;
        state = "hitstun";
        health --;
    }
    protected void OnDestroy(){
        GameManager.i.score ++;
        if (transform.position.y < -5 || Random.Range(0,100) < 85)
            return;
        var p = GameManager.MakeHealthPickup();
        p.transform.position = new Vector3(transform.position.x, 2, transform.position.z);
    }
}
