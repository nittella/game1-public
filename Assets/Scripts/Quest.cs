using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Quest : MonoBehaviour
{
    [SerializeField] private string id;

    [TextArea(10,10)]
    [SerializeField] private string title;

    [TextArea(10,10)]
    [SerializeField] private string description;

    [SerializeField] private string status;
    
    [Header("On Taken")]
    public GameObject[] activateOnTaken;
    public GameObject[] deactivateOnTaken;

    [Header("On Done")]
    public GameObject[] activateOnDone;
    public GameObject[] deactivateOnDone;

    private const string STATUS_0_INACTIVE = "INACTIVE";
    private const string STATUS_1_IN_PROGRESS = "IN_PROGRESS";
    private const string STATUS_2_DONE = "DONE";

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string GetId()
    {
        return id;
    }

    public string GetTitle()
    {
        return title;
    }
        public string GetDescription()
    {
        return description;
    }

    public bool IsInactive()
    {
        return !IsDone() & !IsTaken();
    }

    public void Take()
    {
        status = STATUS_1_IN_PROGRESS;
        foreach (GameObject toActivate in activateOnTaken)
        {
            toActivate.gameObject.SetActive(true);
        }

        foreach (GameObject toDeactivate in deactivateOnTaken)
        {
            toDeactivate.gameObject.SetActive(false);
        }


    }

    public void Done()
    {
        status = STATUS_2_DONE;
                foreach (GameObject toActivate in activateOnDone)
        {
            toActivate.gameObject.SetActive(true);
        }

        foreach (GameObject toDeactivate in deactivateOnDone)
        {
            toDeactivate.gameObject.SetActive(false);
        }
    }

    public bool IsTaken()
    {
        return status == STATUS_1_IN_PROGRESS;
    }

    public bool IsDone()
    {
        return status == STATUS_2_DONE;
    }
}
