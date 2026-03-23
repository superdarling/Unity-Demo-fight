using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AttackStates { Idle, Windup, Impact, Cooldown }
public class MeeleFighter : MonoBehaviour
{
    [field:SerializeField] public float Health { get; private set; } = 25f;
    [SerializeField] List<AttackData> attacks;
    [SerializeField] List<AttackData> longRangeAttacks;
    [SerializeField] float longRangeAttackThreshold = 1.5f;
    [SerializeField] GameObject sword;

    [SerializeField] float rotationSpeed = 500f;

    public bool IsTakingHit { get; private set; } =false;

    public event Action<MeeleFighter> OnGetHit;
    public event Action OnHitComplete;

    BoxCollider SwordCollider;
    SphereCollider LeftHandCollider, RightHandCollider,LeftFootCollider,RightFootCollider;
    Animator animator;
    public bool IsAction { get;private set; } =false;
    public AttackStates AttackState {  get; private set; }


    public bool Incounter { get; set; } = false;
    bool doCombo;
    int comboCount = 0;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (sword!=null)
        {
            SwordCollider = sword.GetComponent<BoxCollider>();
            LeftHandCollider = animator.GetBoneTransform(HumanBodyBones.LeftHand).GetComponent<SphereCollider>();
            RightHandCollider = animator.GetBoneTransform(HumanBodyBones.RightHand).GetComponent<SphereCollider>();
            LeftFootCollider = animator.GetBoneTransform(HumanBodyBones.LeftFoot).GetComponent<SphereCollider>();
            RightFootCollider = animator.GetBoneTransform(HumanBodyBones.RightFoot).GetComponent<SphereCollider>();

            DisableAllHitBoxes();
        }
    }
    public void TryToAttack(MeeleFighter target = null)
    {
        if (!IsAction)
        {
            StartCoroutine(Attack(target));
        }
        else if (AttackState==AttackStates.Impact||AttackState==AttackStates.Cooldown)
        {
            doCombo = true;
        }
    }
    MeeleFighter currTarget;
    IEnumerator Attack(MeeleFighter target=null)
    {
        IsAction = true;
        currTarget = target;
        AttackState = AttackStates.Windup;

        var attack = attacks[comboCount];

        var attackDir = transform.forward;
        Vector3 startPos=transform.position;
        Vector3 targetPos = Vector3.zero;
        if (target!=null)
        {
            var vecToTarget=target.transform.position-transform.position;
            vecToTarget.y = 0f;

            attackDir=vecToTarget.normalized;
            float distance = vecToTarget.magnitude - attack.DistanceToTarget;

            if (distance > longRangeAttackThreshold &&longRangeAttacks.Count>0)
                attack = longRangeAttacks[0];

            if (attack.MoveTarget)
            {
                if (distance < attack.MaxMoveDiatance)
                    targetPos = target.transform.position - attackDir * attack.DistanceToTarget;
                else
                    targetPos = startPos + attackDir * attack.MaxMoveDiatance;
            }
        }

        animator.CrossFade(attack.AnimName, 0.2f);
        yield return null;
        var animState = animator.GetNextAnimatorClipInfo(1);

        float timer = 0f;
        while (timer<=animState.Length)
        {
            if (IsTakingHit) break;

            timer += Time.deltaTime;
            float normalizedTime=timer/animState.Length;

            if (target!=null&&attack.MoveTarget)
            {
                //远距离攻击时向目标移动
                float percTime = (normalizedTime - attack.MoveStartTime) / (attack.MoveEneTime - attack.MoveStartTime);
                transform.position= Vector3.Lerp(startPos,targetPos,percTime);
            }
            //旋转到攻击方向
            if (attackDir!=null)
            {
                transform.rotation= Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(attackDir),
                    rotationSpeed*Time.deltaTime);
            }

            if (AttackState==AttackStates.Windup)
            {
                if(Incounter)break;
                if (normalizedTime >= attack.ImpactStartTime)
                {
                    AttackState = AttackStates.Impact;
                    EnableHitBox(attack);
                    //Enable collider
                }
            }
            else if (AttackState == AttackStates.Impact)
            {
                if (normalizedTime >= attack.ImpactEndTime)
                {
                    AttackState = AttackStates.Cooldown;
                    DisableAllHitBoxes(); 
                    //Disable collider
                }
            }
            else if(AttackState == AttackStates.Cooldown)
            {
                if (doCombo)
                {
                    doCombo=false;
                    comboCount=(comboCount+1) % attacks.Count;

                    StartCoroutine(Attack(target));
                    yield break;
                }
            }
            yield return null;
        }
        AttackState=AttackStates.Idle;
        comboCount = 0; 
        IsAction = false;
        currTarget = null;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag=="Hitbox"&&!IsTakingHit&&!Incounter)
        {
            var attacker = other.GetComponentInParent<MeeleFighter>();
            if(attacker.currTarget!=this)
                return;

            TakeDemage(5f);
            OnGetHit?.Invoke(attacker);

            if (Health > 0)
                StartCoroutine(PlayHitReaction(attacker));
            else
                PlayDeathAnimation(attacker);

        }
    }

    public void TakeDemage(float damage)
    {
        Health = Mathf.Clamp(Health-damage,0,Health);
    }

    IEnumerator PlayHitReaction(MeeleFighter attacker)
    {
        IsAction = true;
        IsTakingHit=true;

        var dispVec=attacker.transform.position-transform.position;
        dispVec.y = 0f;
        transform.rotation = Quaternion.LookRotation(dispVec);

        animator.CrossFade("Sword Impact", 0.2f);
        yield return null;
        var animState = animator.GetNextAnimatorClipInfo(1);
        yield return new WaitForSeconds(animState.Length*0.8f);

        OnHitComplete?.Invoke();

        IsAction = false;
        IsTakingHit = false;
    }

    void PlayDeathAnimation(MeeleFighter attacker)
    {
        animator.CrossFade("FallBackDeath",0.2f);
    }

    public IEnumerator PerformCounterAttack(EnemyController opponent)
    {
        IsAction = true;
        Incounter=true;
        opponent.Fighter.Incounter=true;
        opponent.ChangState(EnenyState.Dead);

        var dispVec=opponent.transform.position-transform.position;
        dispVec.y=0;
        transform.rotation=Quaternion.LookRotation(dispVec);
        opponent.transform.rotation=Quaternion.LookRotation(-dispVec);

        var targetPos = opponent.transform.position - dispVec.normalized * 1f;

        animator.CrossFade("CounterAttack", 0.2f);
        opponent.animator.CrossFade("CountAttackVictim", 0.2f);
        yield return null;
        var animState = animator.GetNextAnimatorClipInfo(1);

        float timer = 0f;
        while (timer <= animState.Length)
        {
            transform.position = Vector3.MoveTowards(transform.position,targetPos,5*Time.deltaTime);
            yield return null;

            timer += Time.deltaTime;
        }


            Incounter = false;
        opponent.Fighter.Incounter = false;
        IsAction = false;
    }
    void EnableHitBox(AttackData attack)
    {
        switch (attack.HitboxToUse)
        {
            case AttackHitbox.LeftHand:
                LeftHandCollider.enabled = true;
                break;
            case AttackHitbox.RightHand:
                RightHandCollider.enabled = true;
                break ;
            case AttackHitbox.LeftFoot:
                LeftFootCollider.enabled = true;
                break ;
            case AttackHitbox.RightFoot:
                RightFootCollider.enabled = true;
                break ;
            case AttackHitbox.Sword:
                SwordCollider.enabled = true;
                break ;
            default:
                break;

        }
    }
    void DisableAllHitBoxes()
    {
        if(SwordCollider!=null)
        SwordCollider.enabled = false;
        if(LeftHandCollider!=null)
        LeftHandCollider.enabled = false;
        if(RightHandCollider!=null)
        RightHandCollider.enabled = false;
        if (LeftFootCollider!=null)
        LeftFootCollider.enabled = false;
        if (RightFootCollider!=null)
        RightFootCollider.enabled = false;
    }

    public List<AttackData> Attacks => attacks;

    public bool IsCounterable => AttackState == AttackStates.Windup && comboCount == 0;
}
