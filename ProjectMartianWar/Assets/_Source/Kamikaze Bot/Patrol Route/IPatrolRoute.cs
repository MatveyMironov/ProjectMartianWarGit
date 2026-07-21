using System.Collections.Generic;
using UnityEngine;

namespace NPCSystem
{
    public interface IPatrolRoute
    {
        List<Vector3> Waypoints { get; }
    }
}