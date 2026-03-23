using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] Vector2 timeRangeBeewentAttack = new Vector2(1,4);

    [SerializeField] CombatController player;

    [field:SerializeField] public LayerMask EnemyLayer {  get;private set; }
    public static EnemyManager i {  get; private set; }
    List<EnemyController> enemiesInRange=new List<EnemyController>();

    float noAttackingTimer=3f;

    private void Awake()
    {
        i = this;
    }
    public void AddEnemiesInRange(EnemyController enemy)
    {
        if (!enemiesInRange.Contains(enemy))
        {
            enemiesInRange.Add(enemy);
        }
    }

    public void RemoveEnemiesInRange(EnemyController enemy)
    {
        enemiesInRange.Remove(enemy);

        if (enemy==player.TargetEnemy)
        {
            enemy.MeshHigLight?.HighLightMesh(false);
            player.TargetEnemy = GetClosesEnemyDirection(player.GetTargetingDir());
            player.TargetEnemy?.MeshHigLight?.HighLightMesh(true);
        }
    }

    float timer = 0f;
    private void Update()
    {
        if(enemiesInRange.Count==0)return;
       if(!enemiesInRange.Any(e => e.IsInState(EnenyState.Attack)))
        {
            if (noAttackingTimer>0)
            {
                noAttackingTimer-= Time.deltaTime;
            }
            if (noAttackingTimer<=0)
            {
                //attavk player
                var attackingEnemy = SelectEnemyForAttack();
                if (attackingEnemy != null)
                {
                    attackingEnemy.ChangState(EnenyState.Attack);
                    noAttackingTimer = Random.Range(timeRangeBeewentAttack.x, timeRangeBeewentAttack.y);
                }
            }
        }

        if (timer >= 0.1f)
        {
            timer = 0f;
            var closestEnemy = GetClosesEnemyDirection(player.GetTargetingDir());
            if (closestEnemy!=null&&closestEnemy!=player.TargetEnemy)
            {
                var prevEnermy=player.TargetEnemy;
                player.TargetEnemy = closestEnemy;

                player?.TargetEnemy?.MeshHigLight.HighLightMesh(true);
                prevEnermy?.MeshHigLight?.HighLightMesh(false);
            }
        }
        
        timer += Time.deltaTime;
    }


    EnemyController SelectEnemyForAttack()
    {
        return enemiesInRange.OrderByDescending(e=>e.combatMovementTimer).FirstOrDefault
            (e=>e.Target!=null&&e.IsInState(EnenyState.CombatMovement));
    }

    public EnemyController GetAttackingEnemy()
    {
        return enemiesInRange.FirstOrDefault(e=>e.IsInState(EnenyState.Attack));
    }

    public EnemyController GetClosesEnemyDirection(Vector3 direction)
    {

        float minDistance = Mathf.Infinity;
        EnemyController closestEnemy = null;

        foreach (var enemy in enemiesInRange)
        {
            var vecToEnemy = enemy.transform.position - player.transform.position;
            vecToEnemy.y = 0;

            float angle = Vector3.Angle(direction,vecToEnemy);
            float distance = vecToEnemy.magnitude * Mathf.Sin(angle * Mathf.Deg2Rad);

            if (distance<minDistance)
            {
                minDistance = distance; 
                closestEnemy = enemy;
            }
        }
        return closestEnemy;
    }
}
