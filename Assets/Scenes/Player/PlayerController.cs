using UnityEngine;
public class PlayerController : MonoBehaviour
{
    private float inputH;
    private float inputV;
    public float speed;
    public float speedrotation = 500f;
    Quaternion TargetRotation;

    public Vector3 InputDir {  get; private set; }

    public Animator anim;
    CameraController camController;
    CharacterController characterController;
    MeeleFighter meeleFight;
    CombatController combbatController;
    public static PlayerController i { get; private set; }

    [SerializeField] float groundCheckRadius = 0.2f;
    [SerializeField] Vector3 groundCheckoffset;
    [SerializeField] LayerMask groundLayer;
    bool isground;
    float yspeed;
    bool hasControl=true;
    private void Start()
    {
        anim= GetComponent<Animator>();
        camController = Camera.main.GetComponent<CameraController>();
        characterController =GetComponent<CharacterController>();
        meeleFight = GetComponent<MeeleFighter>();
        combbatController = GetComponent<CombatController>();
        i=this;
    }
    private void Update()
    {
        if (meeleFight.IsAction ||meeleFight.Health<=0)
        {
            TargetRotation = transform.rotation;
            anim.SetFloat("forwardSpeed", 0f);
            return;
        }
           

        inputH = Input.GetAxis("Horizontal");
        inputV = Input.GetAxis("Vertical");
        float moveAmount=Mathf.Clamp01(Mathf.Abs(inputH) + Mathf.Abs(inputV));
        anim.SetFloat("forwardSpeed", moveAmount,0.2f,Time.deltaTime);
        var moveInput=(new Vector3(inputH,0,inputV)).normalized;
        var moveDir=camController.planarotation*moveInput;
        InputDir = moveDir;

        if(!hasControl)
            return;


        GroundCheck();

        if (isground)
        {
            yspeed = -0.5f;
        }
        else
        {
            yspeed += Physics.gravity.y * Time.deltaTime;
        }
        var velocity = moveDir * speed;

        if (combbatController.CombatMode)
        {
            velocity /= 4f;

            //面向敌人旋转
            var targetVec=combbatController.TargetEnemy.transform.position-transform.position;
            targetVec.y = 0f;
            if (moveAmount > 0)
            {
                TargetRotation = Quaternion.LookRotation(targetVec);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, TargetRotation, speedrotation * Time.deltaTime);
            }
            //使用战斗姿态进行移动
            float forwardSpeed = Vector3.Dot(velocity, transform.forward);
            anim.SetFloat("forwardSpeed", forwardSpeed / speed, 0.2f, Time.deltaTime);

            float angle = Vector3.SignedAngle(transform.forward, velocity, Vector3.up);
            float strafeSpeed = Mathf.Sin(angle * Mathf.Deg2Rad);

            anim.SetFloat("strafeSpeed", strafeSpeed, 0.2f, Time.deltaTime);
        }
        else
        {
            if (moveAmount > 0)
            {
                TargetRotation = Quaternion.LookRotation(moveDir);
            }
            transform.rotation = Quaternion.RotateTowards(transform.rotation, TargetRotation, speedrotation * Time.deltaTime);
        }
        velocity.y = yspeed;
        characterController.Move(velocity * Time.deltaTime);
    }
    void GroundCheck()
    {
        isground=Physics.CheckSphere(transform.TransformPoint(groundCheckoffset),groundCheckRadius,groundLayer);
    }


    public void SetControl(bool hasControl)
    {
        this.hasControl = hasControl;
        characterController.enabled = hasControl;

        if (!hasControl)
        {
            anim.SetFloat("forwardSpeed",0f);
            TargetRotation=transform.rotation;
        }
    }
    public Vector3 GetIntentDirection()
    {
        return InputDir != Vector3.zero ? InputDir : transform.forward;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0,1,0,0.5f);
        Gizmos.DrawSphere(transform.TransformPoint(groundCheckoffset), groundCheckRadius);
    }


    public float RotationSpeed => speedrotation;
}
