using UnityEngine;

public class BuildRailAction : Action
{
    MapGridObject firstNode;
    [SerializeField] Connection connectPrefab;

    private void Awake()
    {
        fundCost = 0;
        manpowerCost = 0;
        displayName = "Build Rail";
        turnCost = 3;
    }
    public override void NodeClicked(MapGridObject nodeClicked)
    {
        if (firstNode == null)
        {
            firstNode = nodeClicked;
            return;
        }
        Connection firstConnection = Instantiate(connectPrefab,firstNode.gameObject.transform).GetComponent<Connection>();
        firstConnection.Setup(firstNode, nodeClicked);
        Connection secondConnection = Instantiate(connectPrefab, nodeClicked.gameObject.transform).GetComponent<Connection>();
        secondConnection.Setup(nodeClicked, firstNode);
        base.PerformAction();
    }
}
