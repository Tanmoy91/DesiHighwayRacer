using UnityEngine;

namespace DesiRacer.Gameplay
{
    public class TrafficVehicle : MonoBehaviour
    {
        public float speedMs = 15f;
        public bool isOncoming = false;
        public Vector3 hitboxSize = new Vector3(1.8f, 1.5f, 4.0f);
        public float vehicleLength = 4.0f;
        public bool nearMissTriggered = false;

        public Bounds GetBounds()
        {
            return new Bounds(transform.position + new Vector3(0f, hitboxSize.y * 0.5f, 0f), hitboxSize);
        }
    }
}
