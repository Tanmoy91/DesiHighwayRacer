using System.Collections.Generic;
using UnityEngine;
using DesiRacer.Core;

namespace DesiRacer.Gameplay
{
    public class TrafficSpawner : MonoBehaviour
    {
        public PlayerCarController playerCar;
        public int maxTraffic = 10;
        public float spawnAheadMin = 85f;
        public float spawnAheadMax = 135f;

        private readonly float[] _laneXs = { -5.1f, -1.7f, 1.7f, 5.1f };
        private readonly List<TrafficVehicle> _activeTraffic = new List<TrafficVehicle>();
        private readonly List<CoinPickup> _activeCoins = new List<CoinPickup>();
        private Material _coinMat;
        private float _spawnTimer;
        private float _coinTimer;
        private bool _twoWayEnabled;

        private void Awake()
        {
            _coinMat = ProceduralMaterials.CreatePBR(new Color(1.0f, 0.80f, 0.14f), 0.90f, 0.92f, true, new Color(1.0f, 0.65f, 0.08f), 2.1f);
        }

        public void ResetSpawner(bool twoWay)
        {
            _twoWayEnabled = twoWay;
            ClearAll();
            _spawnTimer = 0.5f;
            _coinTimer = 1.2f;
        }

        public void ClearAll()
        {
            for (int i = 0; i < _activeTraffic.Count; i++)
            {
                if (_activeTraffic[i] != null) Destroy(_activeTraffic[i].gameObject);
            }
            _activeTraffic.Clear();

            for (int i = 0; i < _activeCoins.Count; i++)
            {
                if (_activeCoins[i] != null) Destroy(_activeCoins[i].gameObject);
            }
            _activeCoins.Clear();
        }

        public void ClearNearby(float centerZ, float radius)
        {
            for (int i = _activeTraffic.Count - 1; i >= 0; i--)
            {
                var v = _activeTraffic[i];
                if (v == null) { _activeTraffic.RemoveAt(i); continue; }
                if (Mathf.Abs(v.transform.position.z - centerZ) <= radius)
                {
                    Destroy(v.gameObject);
                    _activeTraffic.RemoveAt(i);
                }
            }
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing || playerCar == null)
                return;

            float pz = playerCar.transform.position.z;
            Bounds pBounds = playerCar.GetPlayerBounds();

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f && _activeTraffic.Count < maxTraffic)
            {
                SpawnTrafficWave(pz);
                float difficulty = Mathf.Clamp01(GameManager.Instance.RunDistanceKm / 6f);
                _spawnTimer = Mathf.Lerp(1.35f, 0.68f, difficulty) + Random.Range(0f, 0.35f);
            }

            _coinTimer -= Time.deltaTime;
            if (_coinTimer <= 0f)
            {
                SpawnCoinLine(pz + 95f);
                _coinTimer = Random.Range(2.4f, 4.2f);
            }

            // Update traffic & check collisions / near-misses
            for (int i = _activeTraffic.Count - 1; i >= 0; i--)
            {
                var v = _activeTraffic[i];
                if (v == null) { _activeTraffic.RemoveAt(i); continue; }

                float dir = v.isOncoming ? -1f : 1f;
                v.transform.position += new Vector3(0f, 0f, v.speedMs * dir * Time.deltaTime);

                float dz = v.transform.position.z - pz;
                if (dz < -25f)
                {
                    Destroy(v.gameObject);
                    _activeTraffic.RemoveAt(i);
                    continue;
                }

                Bounds vBounds = v.GetBounds();
                if (!playerCar.IsInvulnerable && pBounds.Intersects(vBounds))
                {
                    Vector3 hitPos = (pBounds.center + vBounds.center) * 0.5f;
                    GameManager.Instance.HandlePlayerCrash(hitPos);
                    return;
                }

                // Near-miss bonus when slicing past at high speed!
                if (!v.nearMissTriggered && playerCar.CurrentSpeedKmh > 95f && Mathf.Abs(dz) < (v.vehicleLength * 0.5f + 2.2f))
                {
                    float dx = Mathf.Abs(playerCar.transform.position.x - v.transform.position.x);
                    float safeGap = (pBounds.extents.x + vBounds.extents.x) + 1.15f;
                    if (dx <= safeGap && !pBounds.Intersects(vBounds))
                    {
                        v.nearMissTriggered = true;
                        Vector3 sparkPos = new Vector3((playerCar.transform.position.x + v.transform.position.x) * 0.5f, 0.75f, playerCar.transform.position.z);
                        GameManager.Instance.RegisterNearMiss(sparkPos);
                    }
                }
            }

            // Update coins
            for (int i = _activeCoins.Count - 1; i >= 0; i--)
            {
                var c = _activeCoins[i];
                if (c == null) { _activeCoins.RemoveAt(i); continue; }

                if (c.transform.position.z < pz - 15f)
                {
                    Destroy(c.gameObject);
                    _activeCoins.RemoveAt(i);
                    continue;
                }

                float dSq = (c.transform.position - (playerCar.transform.position + Vector3.up * 0.8f)).sqrMagnitude;
                if (dSq <= 4.0f)
                {
                    GameManager.Instance.CollectCoin(c.transform.position, c.value);
                    Destroy(c.gameObject);
                    _activeCoins.RemoveAt(i);
                }
            }
        }

        private void SpawnTrafficWave(float playerZ)
        {
            // Never block all 4 lanes simultaneously (fair play rule!)
            int laneIndex = Random.Range(0, _laneXs.Length);
            float laneX = _laneXs[laneIndex];
            float spawnZ = playerZ + Random.Range(spawnAheadMin, spawnAheadMax);

            // Prevent overlapping another spawned vehicle
            for (int i = 0; i < _activeTraffic.Count; i++)
            {
                var other = _activeTraffic[i];
                if (other == null) continue;
                if (Mathf.Abs(other.transform.position.x - laneX) < 1.2f && Mathf.Abs(other.transform.position.z - spawnZ) < 22f)
                {
                    return;
                }
            }

            bool oncoming = _twoWayEnabled && laneIndex < 2;
            TrafficVehicleType type = ChooseTrafficType();

            Vector3 hitbox;
            float len;
            var go = ProceduralVehicleBuilder.BuildTrafficVehicle(type, out hitbox, out len);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(laneX, 0f, spawnZ);
            go.transform.rotation = oncoming ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.identity;

            var tv = go.AddComponent<TrafficVehicle>();
            tv.isOncoming = oncoming;
            tv.hitboxSize = hitbox;
            tv.vehicleLength = len;

            switch (type)
            {
                case TrafficVehicleType.AutoRickshaw: tv.speedMs = Random.Range(11f, 15f); break;
                case TrafficVehicleType.HighwayBus: tv.speedMs = Random.Range(15f, 20f); break;
                case TrafficVehicleType.DesiPickup: tv.speedMs = Random.Range(14f, 19f); break;
                default: tv.speedMs = Random.Range(17f, 25f); break;
            }

            _activeTraffic.Add(tv);
        }

        private TrafficVehicleType ChooseTrafficType()
        {
            float r = Random.value;
            if (r < 0.24f) return TrafficVehicleType.AutoRickshaw;
            if (r < 0.48f) return TrafficVehicleType.YellowTaxi;
            if (r < 0.72f) return TrafficVehicleType.CompactHatch;
            if (r < 0.87f) return TrafficVehicleType.DesiPickup;
            return TrafficVehicleType.HighwayBus;
        }

        private void SpawnCoinLine(float startZ)
        {
            float laneX = _laneXs[Random.Range(0, _laneXs.Length)];
            int count = Random.Range(3, 6);
            for (int i = 0; i < count; i++)
            {
                var coinObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                coinObj.name = "Coin";
                Destroy(coinObj.GetComponent<Collider>());
                coinObj.transform.SetParent(transform, false);
                coinObj.transform.position = new Vector3(laneX, 1.05f, startZ + i * 4.2f);
                coinObj.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                coinObj.transform.localScale = new Vector3(0.85f, 0.12f, 0.85f);
                coinObj.GetComponent<Renderer>().sharedMaterial = _coinMat;

                var pickup = coinObj.AddComponent<CoinPickup>();
                pickup.value = 15;
                _activeCoins.Add(pickup);
            }
        }
    }
}
