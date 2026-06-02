using UnityEngine;
using System.Collections.Generic;

public class NPC_Manager : MonoBehaviour
{
    [Header("References")]
    public SimpleAutomaticCarController playerCarController;
    public List<GameObject> npc_Cars = new();

    [Header("Pathfinding")]
    public List<Transform> waypoints = new();

    private void Awake()
    {
        if (waypoints.Count == 0)
        {
            foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Waypoint"))
            {
                if (!waypoints.Contains(obj.GetComponent<Transform>()))
                {
                    waypoints.Add(obj.GetComponent<Transform>());
                }
            }
        }

        if (npc_Cars.Count == 0)
        {
            foreach (GameObject obj in GameObject.FindGameObjectsWithTag("NPC_Car"))
            {
                if (!npc_Cars.Contains(obj))
                {
                    npc_Cars.Add(obj);
                }
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
