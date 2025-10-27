using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public GameObject player;
    public GameObject camera;
    //public GameObject flash;
    //public GameObject hurtEff;
    //public GameObject healthbar;
    public GameObject tracer;
    private const int HPMAX = 4;
    private int health = 4;
    private float speed = 15.0f;
    private Vector3 vel; //less verbose rigidbody.linearVelocity
    //private float vel = 0;
    private float grav = 2.0f;
    private string state = "default";
    //private bool justshot = false;
    private int hitstunTimer = 50;
    private int shootTimer = 0;
    private Vector3 tracerScale;
    private Vector3 aimPoint;
    private RaycastHit hit;
    private Rigidbody rigidbody;
    private Collider collider;
    private bool[] input = {false,false,false,false,false,false,false};
    private bool touching = false;
    private Vector3 tdir;
    
    void Start()
    {
        //cameraPos = camera.transform;
        vel = new Vector3(0,0,0);
        tdir = new Vector3(0,0,0);
        aimPoint = new Vector3(0,0,0);
        tracerScale = new Vector3(1,1,1);
        rigidbody = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();
        tracer.transform.SetParent(null);
        //ninteyDegrees = new Vector3(0,-90,0);
    }

    void OnCollisionStay(Collision collision){
        touching = true;
        tdir = collision.contacts[0].normal;
    }

    void OnCollisionExit(){
        touching = false;
    }

    void FixedUpdate(){
        if (state == "hitstun"){
            rigidbody.linearVelocity = Vector3.zero;
            hitstunTimer --;
            return;
        }
        
        collider.isTrigger = false;
        //its super fair to advise moving these to the editors input manager thing
        //i personally like having things defined in code rather than the unity editor
        //it scares me :(
        input[0] = (Input.GetKey("w") || Input.GetKey("up") || Input.GetKey("i"));
        input[1] = (Input.GetKey("a") || Input.GetKey("left") || Input.GetKey("j"));
        input[2] = (Input.GetKey("s") || Input.GetKey("down") || Input.GetKey("k"));
        input[3] = (Input.GetKey("d") || Input.GetKey("right") || Input.GetKey("l"));

        input[4] = (Input.GetKey("space") || Input.GetKey("enter"));
        input[5] = (Input.GetKeyUp("space") || Input.GetKeyUp("enter"));

        input[6] = Input.GetMouseButton(0);
        
        vel = rigidbody.linearVelocity;
        
        if (touching && tdir.y > 0.5f)
            state = "default";
        
        if (input[4] && state != "inair"){
            vel.y = 30;
            state = "inair";
        }

        vel.y -= grav;

        if (!input[4] && vel.y > 0)
            vel.y *= 0.43f;

        float temp = 1;
        if ((input[0] ^ input[2]) && (input[1] ^ input[3]))
            temp = 0.70711f; //sqrt 0.5
        if (input[6] && state != "inair"){
            temp /= 2;
            state = "shooting";
        }
        vel = Vector3.up * vel.y;
        for (int i = 0; i < 4; i++){
            if (input[i]){
                vel += transform.forward * speed * temp;
                if (state != "inair")
                    state = "move";
            }
            transform.Rotate(-Vector3.up*90);
        }
        rigidbody.linearVelocity = vel;
        
        if (shootTimer <= 0){
            tracer.SetActive(false);
            shootTimer = 0;
        }else
            shootTimer --;
    }

    void Update()
    {
        input[4] = (Input.GetKey("space") || Input.GetKey("enter"));
        input[5] = (Input.GetKeyUp("space") || Input.GetKeyUp("enter"));
        // i know i know i should use a switch statement for my fsm but im lazy :)
        transform.Rotate(Vector3.up * Input.mousePositionDelta.x);
        if (state == "hitstun"){
            //if (health != 0)
            //    hurtEff.transform.localScale = Vector3.one * (hitstunTimer / 30);
            //if (hitstunTimer < 48)
            //    flash.SetActive(false);
            //bools are literally ints i miss C so much
            player.SetActive((hitstunTimer/2 % 2 == 0));
            if (hitstunTimer < 0){
                //hurtEff.SetActive(health == 0);
                //hurtEff.transform.localScale = Vector3.one;
                hitstunTimer = 50;
                state = "default";
                player.SetActive(true);
            }
            return;
        }
        if (transform.position.y < -5)
            DecrementHealth();
        
        if (health == 0)
            Destroy(gameObject);
        
        if (input[6] && !tracer.activeSelf){
            shootTimer = 20;
            tracer.SetActive(true);
        }
        if (shootTimer == 20){
            aimPoint = transform.position + camera.transform.forward * 25;
            tracerScale.z = 2;
            tracer.transform.localPosition = transform.localPosition + Vector3.down * 3 + transform.forward / 2;
            if (Physics.Raycast(transform.localPosition, camera.transform.forward, out hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore)
                && !hit.collider.gameObject.GetComponent<PlayerScript>())
                aimPoint = hit.point;
            tracer.transform.LookAt(aimPoint);
            if (Physics.Raycast(tracer.transform.position, tracer.transform.forward, out hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore)){
                tracerScale.z = hit.distance / 15;
                var enemy = hit.collider.gameObject.GetComponent<EnemyScript>();
                if (enemy)
                    enemy.DecrementHealth();
            }
            tracer.transform.localScale = tracerScale;
        }
    }

    public void DecrementHealth(){
        if (health <= 0 || state == "hitstun")
            return;
        health --;
        //flash.SetActive(true);
        //hurtEff.SetActive(true);
        state = "hitstun";
        collider.isTrigger = true;
        //healthbar.transform.GetChild(health).localScale *= 0.25f;
    }

    public void IncrementHealth(){
        if (health >= HPMAX)
            return;
        //healthbar.transform.GetChild(health).localScale = Vector3.one * 0.2f;
        health ++;
    }

    public string GetState(){
        return state;
    }
}
