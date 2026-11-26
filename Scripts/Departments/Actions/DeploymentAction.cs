using UnityEngine;
using System.Collections.Generic;

public class DeploymentAction : Action
{
    [SerializeField] GameObject trainPrefab;
    private void Awake()
    {
        fundCost = 0;
        manpowerCost = 0;
        displayName = "Deployment";
        turnCost = 1;
    }
    public override void NodeClicked(MapGridObject nodeClicked)
    {
        //MAKE A TRAIN OBJECT
        MapMovable newTrain = Instantiate(trainPrefab).GetComponent<MapMovable>();
        //SET IT AT THE HOME NODE
        newTrain.gameObject.transform.position=ResourceManager.Instance.GetHomeNode().transform.position;
        //CREATE A PATH TO CLICKED NODE
        List<MapGridObject> newpath =MapPathFind.FindPath(ResourceManager.Instance.GetHomeNode(), nodeClicked);
        if (newpath!=null)
        {
            newTrain.SetPath(newpath);

            base.PerformAction();
        }
        else
        {
            Debug.Log("No path found!");
        }

    }

}
