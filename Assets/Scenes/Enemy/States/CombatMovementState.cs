using UnityEngine;


public enum AICombatState { Idle,Chase,Circling}
public class CombatMovementState : State<EnemyController>
{
    [SerializeField] float circlingSpeed = 20f;
    [SerializeField] float distanceToStand =3f;
    [SerializeField] float adjustdistance = 1f;
    [SerializeField] Vector2 IdleTimeRange = new Vector2(2,5);
    [SerializeField] Vector2 CirclingTimeRange = new Vector2(3,6);
    float timer=0f;
    int circlingDir = 1;
    AICombatState state;

    EnemyController enemy;
    public override void Enter(EnemyController owner)
    {
        enemy = owner;
        enemy.NavAgent.stoppingDistance = distanceToStand;
        enemy.combatMovementTimer = 0f;

        enemy.animator.SetBool("combatMode", true);
    }

    public override void Execute()
    {
        if (enemy.Target.Health<=0)
        {
            enemy.Target = null;
            enemy.ChangState(EnenyState.Idle);
            return;
        }

        if(Vector3.Distance(enemy.Target.transform.position,enemy.transform.position)>distanceToStand+adjustdistance)
            StartChase();

        if (state==AICombatState.Idle)
        {
            if (timer<=0)
            {
                if (Random.Range(0, 2) == 0)
                {
                    StartIdle();
                }
                else
                {
                    StartCircling();
                }
            }
        }
        else if (state==AICombatState.Chase)
        {
            if (Vector3.Distance(enemy.Target.transform.position, enemy.transform.position) <= distanceToStand + 0.03f)
            {
                StartIdle();
                return;
            }
                enemy.NavAgent.SetDestination(enemy.Target.transform.position);
        }
        else if (state==AICombatState.Circling)
        {
            if (timer<=0)
            {
                StartIdle();
                return ;
            }
            var vecToTarget=enemy.transform.position-enemy.Target.transform.position;
            var rotatedpos = Quaternion.Euler(0, circlingSpeed * circlingDir * Time.deltaTime,0)*vecToTarget;
            enemy.NavAgent.Move(rotatedpos-vecToTarget);
            enemy.transform.rotation = Quaternion.LookRotation(-rotatedpos);
        }

        if (timer>0)
        {
            timer-=Time.deltaTime;
            enemy.combatMovementTimer += Time.deltaTime;
        }
    }

    void StartIdle()
    {
        state = AICombatState.Idle;
        timer =Random.Range(IdleTimeRange.x,IdleTimeRange.y);
    }
     void StartChase()
    {
        state = AICombatState.Chase;
    }

    void StartCircling()
    {
        state=AICombatState.Circling;

        enemy.NavAgent.ResetPath();
        timer = Random.Range(CirclingTimeRange.x, CirclingTimeRange.y);

        circlingDir = Random.Range(0, 2) == 0 ? 1 : -1;
    
    }
    public override void Exit()
    {
        enemy.combatMovementTimer = 0f;
    }
}
