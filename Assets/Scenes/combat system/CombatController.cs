using UnityEngine;

public class CombatController : MonoBehaviour
{
    EnemyController targetEnemy;
    public EnemyController TargetEnemy 
    {
        get => targetEnemy;
        set
        {
            targetEnemy = value;
            if (targetEnemy==null)
                CombatMode = false;
        }
    }


    bool combatMode;
    public bool CombatMode
    {
        get => combatMode;
        set
        {
            combatMode = value;

            if(TargetEnemy==null)
                combatMode=false;

            animator.SetBool("combatMode", combatMode);
        }
    }
    Animator animator;
    MeeleFighter meelefight;
    CameraController cam;

    private void Awake()
    {
        meelefight = GetComponent<MeeleFighter>();
        animator = GetComponent<Animator>();
        cam =Camera.main.GetComponent<CameraController>();
    }

    private void Start()
    {
        meelefight.OnGetHit += (MeeleFighter attacker) =>
        {
            if(CombatMode&& attacker!=targetEnemy.Fighter)
                targetEnemy=attacker.GetComponent<EnemyController>();
        };
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0)&&!meelefight.IsTakingHit&&meelefight.Health>0)
        {
            var enemy=EnemyManager.i.GetAttackingEnemy();
            if (enemy != null && enemy.Fighter.IsCounterable && !meelefight.IsAction)
            {
                StartCoroutine(meelefight.PerformCounterAttack(enemy));
            }
            else
            {
                var enemyToAttack = EnemyManager.i.GetClosesEnemyDirection(PlayerController.i.GetIntentDirection());

                meelefight.TryToAttack(enemyToAttack?.Fighter);

                CombatMode=true;
            }
        }
        if (Input.GetButtonDown("LockOn"))
        {
            CombatMode=!CombatMode;
        }
    }

    private void OnAnimatorMove()
    {
        if (!meelefight.Incounter)
            transform.position += animator.deltaPosition;
        transform.rotation *= animator.deltaRotation;
    }

    public Vector3 GetTargetingDir()
    {
        if (!CombatMode)
        {
            var vecFormCam = transform.position - cam.transform.position;
            vecFormCam.y = 0f;
            return vecFormCam.normalized;
        }
        else
        {
            return transform.forward;
        }
        
    }
}
