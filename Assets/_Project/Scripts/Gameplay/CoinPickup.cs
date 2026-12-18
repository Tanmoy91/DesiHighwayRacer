using UnityEngine;

namespace DesiRacer.Gameplay
{
    public class CoinPickup : MonoBehaviour
    {
        public int value = 15;
        private float _spinSpeed = 160f;
        private float _bobOffset;

        private void Start()
        {
            _bobOffset = Random.Range(0f, 6.28f);
        }

        private void Update()
        {
            transform.Rotate(0f, 0f, _spinSpeed * Time.deltaTime, Space.Self);
            Vector3 p = transform.position;
            p.y = 1.05f + Mathf.Sin(Time.time * 4f + _bobOffset) * 0.16f;
            transform.position = p;
        }
    }
}
