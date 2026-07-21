using PlayerController;
using UnityEngine;

namespace NPCSystem
{
    public class PlayerVisibilityMB : MonoBehaviour
    {
        [SerializeField] private PlayerBodyControllerMB player;

        public Vector3 GetPlayerPosition()
        {
            return player.transform.position;
        }
    }
}