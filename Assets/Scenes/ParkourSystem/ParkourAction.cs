using UnityEngine;

[CreateAssetMenu(menuName ="攀爬/攀爬系统")]
public class ParkourAction : ScriptableObject
{
    [Header("动画高度")]
    [SerializeField] string animtionName;
    [SerializeField] string BarrierTag;
    [SerializeField] float minmumHeight;
    [SerializeField] float maxmumHeight;

    [Header("面向障碍")]
    [SerializeField] bool lookatObstacle;

    [Header("动作匹配高度")]
    [SerializeField] bool allowTargetMacthing = true;
    [SerializeField] AvatarTarget compareBodyPart;
    [SerializeField] float compareStartTime;
    [SerializeField] float compareEndTime;
    [SerializeField] Vector3 comparePositionWeight=new Vector3(0,1,0);

    public Vector3 ComparePosition {  get; set; }

    public Quaternion RequiredRotation {  get; set; }
    public bool CheckIfAvailable(ObstacleInfo hitData,Transform player)
    {
        if (hitData.hitInfo.transform.tag!=BarrierTag)
        {
            return false;
        }

        float checkHeight = hitData.heightInfo.point.y - player.position.y;

        if (checkHeight < minmumHeight || checkHeight > maxmumHeight)
        {
            return false;
        }

        if (lookatObstacle)
        {
            RequiredRotation = Quaternion.LookRotation(-hitData.hitInfo.normal);
        }

        if (allowTargetMacthing)
        {
            ComparePosition = hitData.heightInfo.point;
        }
        return true;
    }


    public string AnimtionName => animtionName;
    public bool LookatObstacle => lookatObstacle;

    public bool AllowTargetMacthing => allowTargetMacthing;
    public AvatarTarget CompareBodyPart => compareBodyPart;
    public float CompareStartTime => compareStartTime;
    public float CompareEndTime => compareEndTime;

    public Vector3 ComparePositionWeight=>comparePositionWeight;
}
