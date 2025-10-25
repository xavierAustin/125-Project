using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    public GameObject enemy;
    public GameObject ranged;
    public GameObject cube;
    public GameObject player;
    private Vector3 pOfRot;
    private int timer = 450;
    private int randomNum = 0;

    void Start()
    {
        pOfRot = transform.position;
    }

    void FixedUpdate(){
        transform.position = pOfRot;
        transform.Translate(Vector3.back * 20);
        transform.eulerAngles += Vector3.up * 0.1f;
        timer --;
    }
    
    void Update(){
        if (timer == 0){
            timer = 450;
            GameObject enemyInst;
            //weighted raandom table type thing
            //not super formalized but still same concept
            randomNum = Random.Range(0,100);
            if (randomNum < 15)
                enemyInst = Instantiate(cube);
            else if (randomNum < 15 + 43) // previous percent + actual percent of event
                enemyInst = Instantiate(enemy);
            else
                enemyInst = Instantiate(ranged);
            if (!enemyInst)
                return;
            var script = enemyInst.GetComponent<EnemyScript>();
            if (script)
                script.player = player;
            enemyInst.transform.position = transform.position;
        }
    }
}
