using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EnenyState { Idle,CombatMovement,Attack,RetreatAfterAttack,Dead,GettingHit}
public class EnemyController : MonoBehaviour
{
    [field: SerializeField] public float Fov { get; private set; } = 180f;
    [field: SerializeField] public float AlerRange { get; private set; } = 20f;
    public List<MeeleFighter> TargetsInRange {  get; set; }=new List<MeeleFighter>();

    public MeeleFighter Target {  get;set; }
    public float combatMovementTimer=0f;
    public StateMachine<EnemyController> StateMachine {  get; private set; }

    Dictionary<EnenyState, State<EnemyController>> stateDict;

    public NavMeshAgent NavAgent { get; private set; }

    public CharacterController CharacterController { get; private set; }
    public Animator animator { get; private set; }

    public MeeleFighter Fighter { get; private set; }

    public SkinnedMeshHigLight MeshHigLight { get; private set; }

    public VisionSensor VisionSensor { get; set; }
    private void Start()
    {
        MeshHigLight = GetComponent<SkinnedMeshHigLight>();
        CharacterController = GetComponent<CharacterController>();
        Fighter = GetComponent<MeeleFighter>();
        animator = GetComponent<Animator>();
        NavAgent = GetComponent<NavMeshAgent>();
        stateDict=new Dictionary<EnenyState, State<EnemyController>>();
        stateDict[EnenyState.Idle] = GetComponent<IdleState>();
        stateDict[EnenyState.CombatMovement] = GetComponent<CombatMovementState>();
        stateDict[EnenyState.Attack] = GetComponent<Attackstate>();
        stateDict[EnenyState.RetreatAfterAttack] = GetComponent<RetreafterAttackState>();
        stateDict[EnenyState.Dead] = GetComponent<DeadState>();
        stateDict[EnenyState.GettingHit] = GetComponent<GettingHitState>();

        StateMachine =new StateMachine<EnemyController>(this);
        StateMachine.ChangeState(stateDict[EnenyState.Idle]);

        Fighter.OnGetHit += (MeeleFighter attacker) =>
        {
            if (Fighter.Health > 0)
            {
                if (Target==null)
                {
                    Target = attacker;
                    AlertNearbyEnemies();
                }
                ChangState(EnenyState.GettingHit);
            }
            else
                ChangState(EnenyState.Dead);

        };
    }

    public void ChangState(EnenyState state)
    {
        StateMachine.ChangeState(stateDict[state]);
    }

    public bool IsInState(EnenyState state)
    {
        return StateMachine.CurrentState==stateDict[state];
    }
    Vector3 prevpos;
    private void Update()
    {
        StateMachine.Execute();

        var deltaPos=animator.applyRootMotion?Vector3.zero: transform.position - prevpos;
        var velocity=deltaPos/Time.deltaTime;

        float forwardSpeed = Vector3.Dot(velocity, transform.forward);
        animator.SetFloat("forwardSpeed", forwardSpeed / NavAgent.speed, 0.2f, Time.deltaTime);

        float angle = Vector3.SignedAngle(transform.forward,velocity,Vector3.up);
        float strafeSpeed = Mathf.Sin(angle*Mathf.Deg2Rad);

        animator.SetFloat("strafeSpeed", strafeSpeed, 0.2f, Time.deltaTime);

        if (Target?.Health<=0)
        {
            TargetsInRange.Remove(Target);
            EnemyManager.i.RemoveEnemiesInRange(this);
        }

        prevpos=transform.position;
    }

    public MeeleFighter FindTarget()
    {
        foreach (var target in TargetsInRange)
        {
            var vecToTarget = target.transform.position - transform.position;
            float angle = Vector3.Angle(transform.forward, vecToTarget);

            if (angle <= Fov / 2)
            {
                return target;
            }
        }
        return null;
    }

    public void AlertNearbyEnemies()
    {
        var colliders= Physics.OverlapBox(transform.position,new Vector3(AlerRange/2f,1f,AlerRange/2f)
            ,Quaternion.identity,EnemyManager.i.EnemyLayer);
        foreach (var collider in colliders)
        {
            if(collider.gameObject==gameObject) continue;

            var nearbyEnemy=collider.GetComponent<EnemyController>();
            if (nearbyEnemy!=null&&nearbyEnemy.Target==null)
            {
                nearbyEnemy.Target = Target;
                nearbyEnemy.ChangState(EnenyState.CombatMovement);
            }

        }
    }
}
