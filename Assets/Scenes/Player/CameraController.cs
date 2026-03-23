using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform followTarget;
    public float distance = 5f;
    float rotationY;
    float rotationX;
    public float Maxrotation;
    public float Minrotation;
    public Vector2 playerdistance;
    public float Mousespeed;


    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Update()
    {
        rotationY += Input.GetAxis("Mouse X") * Mousespeed ;
        rotationX += Input.GetAxis("Mouse Y") * Mousespeed ;
        rotationX = Mathf.Clamp(rotationX, Minrotation, Maxrotation);
        var newrotationX = -rotationX;
        var targetrotation = Quaternion.Euler(newrotationX, rotationY, 0);
        var focuspotion = followTarget.position + new Vector3(playerdistance.x, playerdistance.y, 0);
        transform.position = focuspotion - targetrotation * new Vector3(0, 0, distance);
        transform.rotation = targetrotation;
    }
    public Quaternion planarotation => Quaternion.Euler(0,rotationY,0);
}
