using UnityEngine;

public class MeleeEnemyScript : EnemyScript
{
    //public GameObject player;
    public GameObject particles;
    public GameObject glow;
    public GameObject hurtEff;
    //private PlayerScript playerObject;
    //private string state;
    //private string previousState = "default";
    private int swapDirTimer = 30;
    private int attackTimer = 321;
    private int hitstunTimer = 15;
    //private int health = 4;
    private Vector3 rotateDir;
    private Vector3 vel;
    private Rigidbody rigidbody;
    private float grav = 2.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = "default";
        rotateDir = new Vector3(0,3,0);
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
                transform.Rotate(rotateDir);
                //transform.Translate(Vector3.forward * 0.02f);
                vel = transform.forward * 15;
                attackTimer --;
                swapDirTimer --;
            break;
            case "ready":
                vel = Vector3.zero;
                attackTimer --;
            break;
            case "attack":
                particles.transform.localScale *= 0.8f;
                vel = transform.forward * 52;
                //transform.Translate(Vector3.forward * 0.07f);
                attackTimer --;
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
                //id do !swapDirTimer if C# was a good language (dont @ me)
                if (swapDirTimer < 0){
                    swapDirTimer = 60;
                    if (Mathf.RoundToInt(Random.value) == 0)
                        rotateDir *= -1;
                }
                if (attackTimer < 0 || Mathf.Abs(ep.x - pp.x) + Mathf.Abs(ep.z - pp.z) < 12){
                    attackTimer = 110;
                    state = "ready";
                    particles.SetActive(true);
                }
            break;
            case "ready":
                transform.LookAt(Vector3.right * pp.x + Vector3.forward * pp.z + Vector3.up * ep.y);
                if (attackTimer < 0){
                    attackTimer = 40;
                    state = "attack";
                    glow.SetActive(true);
                }
            break;
            case "attack":
                if (attackTimer < 0){
                    attackTimer = 321;
                    state = "roam";
                    particles.SetActive(false);
                    glow.SetActive(false);
                    particles.transform.localScale = Vector3.one/2;
                }
                if (Mathf.Abs(ep.x - pp.x) < 1.5 && Mathf.Abs(ep.y - pp.y + 3) < 1.5 && Mathf.Abs(ep.z - pp.z) < 1.5 && playerObject)
                    playerObject.DecrementHealth();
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
