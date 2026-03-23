using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParkourController : MonoBehaviour
{
    public EnvironmentCheck environmentCheck;
    bool playerInAction;
    public Animator animator;
    public PlayerController playerController;


    [Header("Parkour Action Aera")]
    public List<ParkourAction> parkourActions;



    private void Awake()
    {
        environmentCheck = GetComponent<EnvironmentCheck>();  
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
    }
    private void Update()
    {
        if (Input.GetButton("Jump")&&!playerInAction)
        {
            var hitData = environmentCheck.CheckObstacle();

            if (hitData.hitFound)
            {
                foreach (var action in parkourActions)
                {
                    if (action.CheckIfAvailable(hitData, transform))
                    {
                        StartCoroutine(PerformParkourAction(action));
                        break; 
                    }
                }
            }
        }  
    }

    IEnumerator PerformParkourAction(ParkourAction action)
    {
        
        playerInAction = true;
        playerController.SetControl(false);

        animator.CrossFade(action.AnimtionName, 0.2f);
        yield return null;

        var animationAtate = animator.GetNextAnimatorStateInfo(1);
        if (!animationAtate.IsName(action.AnimtionName))
            Debug.Log("Action is null");

        float timerCount = 0f;
        while (timerCount<=animationAtate.length)
        {
            timerCount += Time.deltaTime;

            if (action.LookatObstacle)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, action.RequiredRotation,
                    playerController.RotationSpeed * Time.deltaTime);
            }


            if (action.AllowTargetMacthing)
            {
                CompareTarget(action);
            }
            yield return null;

        }
       
        playerController.SetControl(true);
        playerInAction=false;
        
    }

    void CompareTarget(ParkourAction action)
    {
        animator.MatchTarget(action.ComparePosition, transform.rotation, action.CompareBodyPart, 
            new MatchTargetWeightMask(action.ComparePositionWeight, 0), action.CompareStartTime, action.CompareEndTime);
    }
}
