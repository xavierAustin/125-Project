using UnityEngine;

public class RangedEnemyScript : EnemyScript
{
    //public GameObject player;
    public GameObject hurtEff;
    public GameObject projectile;
    //private PlayerScript playerObject;
    //private string state;
    //private string previousState = "default";
    private int swapDirTimer = 30;
    private int fleeTimer = 20;
    private int attackTimer = 80;
    private int hitstunTimer = 15;
    //private int health = 4;
    private Vector3 vel;
    private Rigidbody rigidbody;
    private float grav = 2.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = "default";
        vel = new Vector3(0,0,0);
        attackTimer -= Mathf.RoundToInt(Random.Range(0,100));
        health -= Mathf.RoundToInt(Random.Range(1,2));
        rigidbody = GetComponent<Rigidbody>();
        if (player)
            playerObject = player.GetComponent<PlayerScript>();
        else
            playerObject = null;
    }

    void FixedUpdate(){
        if (health <= 0 && state != "hitstun"){
            transform.localScale *= 0.8f;
            return;
        }
        
        vel = rigidbody.linearVelocity;

        switch (state){
            default:
                vel = transform.forward * 6;
                attackTimer --;
                swapDirTimer --;
            break;
            case "ready":
                vel = Vector3.zero;
                attackTimer --;
            break;
            case "flee":
                fleeTimer --;
                vel = -transform.forward * 20;
            break;
            case "hitstun":
                vel = Vector3.zero;
                hitstunTimer --;
            break;
        }

        vel.y = rigidbody.linearVelocity.y;
        vel.y -= grav;

        rigidbody.linearVelocity = vel;
    }

    void Update(){
        if (previousState == "hitstun")
            previousState = "default";
        
        if (transform.localScale.x < 0.001)
            Destroy(gameObject);

        if (health <= 0 && state != "hitstun")
            return;
        
        if (transform.position.y < -5)
            DecrementHealth();

        var pp = transform.position;
        if (player)
            pp = player.transform.position;
        else
            pp = transform.position + Vector3.left * 13;
        var ep = transform.position;

        switch (state){
            default:
                if (swapDirTimer < 0){
                    swapDirTimer = 30;
                    transform.Rotate(Vector3.up * Random.Range(0,360));
                }
                if (Mathf.Abs(ep.x - pp.x) + Mathf.Abs(ep.z - pp.z) < 15){
                    state = "flee";
                    fleeTimer = 20;
                    transform.LookAt(Vector3.right * pp.x + Vector3.forward * pp.z + Vector3.up * ep.y);
                    transform.Rotate(Vector3.up * Mathf.Round(Random.Range(-3,3)) * 10);
                }
                if (attackTimer < 0){
                    attackTimer = 40;
                    state = "ready";
                }
            break;
            case "ready":
                transform.LookAt(Vector3.right * pp.x + Vector3.forward * pp.z + Vector3.up * ep.y);
                if (attackTimer < 0){
                    attackTimer = 80;
                    state = "default";
                    if (!projectile)
                        return;
                    var myProj = Instantiate(projectile);
                    var myProjS = myProj.GetComponent<ProjectileScript>();
                    if (myProjS){
                        myProjS.transform.position = transform.position;
                        myProjS.transform.rotation = transform.rotation;
                    }
                }
            break;
            case "flee":
                if (fleeTimer < 0)
                    state = "default";
            break;
            case "hitstun":
                hurtEff.SetActive((hitstunTimer / 4 % 2 == 0));
                if (hitstunTimer < 0){
                    hitstunTimer = 30;
                    state = previousState;
                    hurtEff.SetActive(false);
                }
            break;
        }
    }
}
