using UnityEngine;

public class RetreafterAttackState : State<EnemyController>
{
    [SerializeField] float backwardWalkSpeed = 1.5f;
    [SerializeField] float distanceRetreat = 3f;

    EnemyController enemy;
    Vector3 targetPos;

    public override void Enter(EnemyController owner)
    {
        enemy = owner;
        targetPos=enemy.Target.transform.position;
    }

    public override void Execute()
    {
        if (Vector3.Distance(enemy.transform.position,targetPos)>=distanceRetreat)
        {
            enemy.ChangState(EnenyState.CombatMovement);
            return;
        }

        var vecToTarget = enemy.Target.transform.position - enemy.transform.position;
        enemy.NavAgent.Move(-vecToTarget*backwardWalkSpeed*Time.deltaTime);

        vecToTarget.y = 0;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(vecToTarget), 500 * Time.deltaTime);
    }
}
