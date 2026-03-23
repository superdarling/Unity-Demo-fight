using UnityEngine;

[CreateAssetMenu(menuName ="攻击系统/创建新攻击")]
public class AttackData : ScriptableObject
{
    [field:SerializeField]public string AnimName {  get;private set; }

    [field: SerializeField] public AttackHitbox HitboxToUse{ get; private set; }

    [field: SerializeField] public float ImpactStartTime { get; private set; }

    [field: SerializeField] public float ImpactEndTime { get; private set; }

    [field:Header("朝目标移动")]

    [field: SerializeField] public bool MoveTarget { get; private set; }
    [field: SerializeField] public float DistanceToTarget { get; private set; } = 1f;
    [field: SerializeField] public float MaxMoveDiatance { get; private set; } = 3f;
    [field: SerializeField] public float MoveStartTime { get; private set; } = 0f;
    [field: SerializeField] public float MoveEneTime { get; private set; } = 1f;
}
public enum AttackHitbox{LeftHand,RightHand,LeftFoot,RightFoot,Sword }
