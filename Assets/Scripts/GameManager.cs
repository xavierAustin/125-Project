using UnityEngine;

//doing this all the hard way cuz i really dislike the unity editor
//call me a circus cuz i got that clown in me :o)
public class GameManager
{
    private static GameManager _instance;
    private const int HPPMAX = 5;
    private static GameObject[] hpPickups = new GameObject[HPPMAX];
    private static bool noHp = true;
    private static int oldest = 0;
    public int score = 0;

    public static GameManager i {
        get{
            if (_instance == null)
                _instance = new GameManager();
            return _instance;
        }
    }

    public static GameObject MakeHealthPickup(){
        var mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var mat = Resources.Load("Transparquoise", typeof(Material)) as Material;
        if (noHp){
            for (int i = 0; i < HPPMAX; i ++){
                var hpPickupObj = new GameObject("Health Pickup");
                var f = hpPickupObj.AddComponent<MeshFilter>();
                var r = hpPickupObj.AddComponent<MeshRenderer>();
                r.material = mat;
                Debug.Log(r.material);
                f.sharedMesh = mesh;
                var sc = hpPickupObj.AddComponent<SphereCollider>();
                sc.radius = 2;
                sc.isTrigger = true;
                hpPickupObj.AddComponent<PickupScript>();
                hpPickups[i] = hpPickupObj;
                hpPickups[i].SetActive(false);
            }
            noHp = false;
        }
        for (int i = 0; i < HPPMAX; i ++){
            if (!hpPickups[i].activeSelf){
                hpPickups[i].SetActive(true);
                return hpPickups[i];
            }
        }
        oldest = (oldest % HPPMAX) + 1;
        return hpPickups[oldest - 1];
    }
}

/*// just to show i know how to make it w a game object
public class GameManagerScript : MonoBehaviour
{
    private static GameManagerScript _instance;
    public static GameManagerScript Inst {
        get{
            return _instance;
        }
    }
    void Awake(){
        if (_instance && _instance != this){
            Destroy(GameObject);
            return;
        }
        _instance = this;
    }
    //put the cool functions and shi
}
*/