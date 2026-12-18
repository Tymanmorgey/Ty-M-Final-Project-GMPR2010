using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class AStar
{

    private bool isMakingPath = false;

    private NodeManager nodeManager;
    public AStar(NodeManager manager)
    {
        this.nodeManager = manager;
    }


    public List<Node> FindPath(Node startNode, Node goalNode)
    {
        if (isMakingPath) return null;
        isMakingPath = true;

        //if(startNode.)

        List<Node> openNode = new List<Node>();
        List<Node> closedNode = new List<Node>();



        nodeManager.ResetNodesSearch();

        startNode.Gcost = 0;
        startNode.Hcost = CalculateHexDistance(startNode, goalNode);
        startNode.CalculateFCost();
        startNode.isOpen = true;

        openNode.Add(startNode);

        while (openNode.Count > 0)
        {
            //HexNode currentNode;
            Node currentNode = GetLowestCostNode(openNode);

            if (currentNode == goalNode)
            {
                isMakingPath = false;
                return ReconstructPath(goalNode);
            }

            openNode.Remove(currentNode);

            currentNode.isOpen = false;
            currentNode.isClosed = true;

            closedNode.Add(currentNode);

            //foreach (Node CurrentNeigbourNode in navigationGrid.GetConnectedNeighbours(currentNode))
            foreach (Node CurrentNeigbourNode in currentNode.connetedNodes)
            {
                if (CurrentNeigbourNode.isClosed) continue;
                if (CurrentNeigbourNode.isCantUse) continue;

                float candidateGCost = currentNode.Gcost + CalculateHexDistance(currentNode, CurrentNeigbourNode);

                if (candidateGCost < CurrentNeigbourNode.Gcost)
                {
                    CurrentNeigbourNode.Gcost = candidateGCost;
                    CurrentNeigbourNode.Hcost = CalculateHexDistance(CurrentNeigbourNode, goalNode);
                    CurrentNeigbourNode.CalculateFCost();

                    CurrentNeigbourNode.parent = currentNode;

                    openNode.Add(CurrentNeigbourNode);
                }
                if (!CurrentNeigbourNode.isOpen)
                {
                    currentNode.isOpen = true;
                    openNode.Add(CurrentNeigbourNode);

                }
            }
        }
        nodeManager.ResetNodesSearch();
        isMakingPath = false;
        return new List<Node>();

    }
    private float CalculateHexDistance(Node firstNode, Node secondNode)
    {
        // STUDENT TODO:
        // Translate the Hex Grid Distance resource into code using the
        // axial coordinates provided by the two nodes.

        float num1 = firstNode.positions.x - secondNode.positions.x;

        float num2 = firstNode.positions.y - secondNode.positions.y;

        return num1 + num2;

    }
    private Node GetLowestCostNode(List<Node> openNodes)
    {
        // STUDENT TODO:
        // Select the most appropriate open node for A* to evaluate next.
        Node CurrentBestNode = openNodes[0];

        foreach (Node CurrentCheckNode in openNodes)
        {

            if (CurrentCheckNode.CalculateFCost() < CurrentBestNode.CalculateFCost())
            {
                CurrentBestNode = CurrentCheckNode;
            }

        }

        return CurrentBestNode;
    }

    private List<Node> ReconstructPath(Node goalNode)
    {
        // STUDENT TODO:
        // Follow the Parent references and return the route in
        // start-to-goal order.
        List<Node> path = new List<Node>();
        Node currrentNode = goalNode;
        while (currrentNode != null)
        {
            path.Add(currrentNode);
            currrentNode = currrentNode.parent;
        }
        path.Reverse();

        return path;
    }
}
