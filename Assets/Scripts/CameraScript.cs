using UnityEngine;

public class CameraScript : MonoBehaviour
{
    private float cameraLocalRot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraLocalRot = transform.eulerAngles.y;
    }

    // Update is called once per frame
    void Update()
    {
        //cameraTranslateVector.y = -Input.mousePositionDelta.y * sensitivity;
        cameraLocalRot = Mathf.Clamp(cameraLocalRot - Input.mousePositionDelta.y, -90, 90);
        transform.eulerAngles = Vector3.up * transform.eulerAngles.y;
        transform.eulerAngles += Vector3.right * cameraLocalRot;
        transform.localPosition = Vector3.zero;
        transform.Translate(Vector3.back * 10);
    }
}
