using PlayerController;
using UnityEngine;

namespace NPCSystem
{
    public class PlayerVisibalPartMB : MonoBehaviour
    {
        [SerializeField] private PlayerBodyControllerMB player;

        public Vector3 GetPlayerPosition()
        {
            return player.transform.position;
        }
    }
}