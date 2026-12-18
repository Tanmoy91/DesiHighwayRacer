using System;
using System.IO;
using UnityEngine;

namespace DesiRacer.Core
{
    public static class SaveManager
    {
        private static SaveData _cached;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "desi_highway_racer_save.json");

        public static SaveData Data
        {
            get
            {
                if (_cached == null) Load();
                return _cached;
            }
        }

        public static SaveData Load()
        {
            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    _cached = JsonUtility.FromJson<SaveData>(json);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveManager] Failed to load save file, resetting: {ex.Message}");
            }

            if (_cached == null)
            {
                _cached = new SaveData();
            }

            if (_cached.ownedCarIds == null || _cached.ownedCarIds.Count == 0)
            {
                _cached.ownedCarIds = new System.Collections.Generic.List<string> { "calcutta_cruiser" };
            }

            if (_cached.upgrades == null)
            {
                _cached.upgrades = new System.Collections.Generic.List<CarUpgradeData>();
            }

            return _cached;
        }

        public static void Save()
        {
            try
            {
                string json = JsonUtility.ToJson(Data, true);
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveManager] Failed to write save file: {ex.Message}");
            }
        }

        public static bool OwnsCar(string carId)
        {
            return Data.ownedCarIds.Contains(carId);
        }

        public static CarUpgradeData GetUpgrades(string carId)
        {
            for (int i = 0; i < Data.upgrades.Count; i++)
            {
                if (Data.upgrades[i].carId == carId) return Data.upgrades[i];
            }

            var fresh = new CarUpgradeData { carId = carId };
            Data.upgrades.Add(fresh);
            return fresh;
        }

        public static int GetStatLevel(string carId, UpgradeStat stat)
        {
            var u = GetUpgrades(carId);
            switch (stat)
            {
                case UpgradeStat.TopSpeed: return u.speedLevel;
                case UpgradeStat.Acceleration: return u.accelLevel;
                case UpgradeStat.Braking: return u.brakeLevel;
                case UpgradeStat.Handling: return u.handlingLevel;
                default: return 0;
            }
        }

        public static void IncrementStatLevel(string carId, UpgradeStat stat)
        {
            var u = GetUpgrades(carId);
            switch (stat)
            {
                case UpgradeStat.TopSpeed: u.speedLevel = Mathf.Min(CarCatalog.MaxUpgradeLevel, u.speedLevel + 1); break;
                case UpgradeStat.Acceleration: u.accelLevel = Mathf.Min(CarCatalog.MaxUpgradeLevel, u.accelLevel + 1); break;
                case UpgradeStat.Braking: u.brakeLevel = Mathf.Min(CarCatalog.MaxUpgradeLevel, u.brakeLevel + 1); break;
                case UpgradeStat.Handling: u.handlingLevel = Mathf.Min(CarCatalog.MaxUpgradeLevel, u.handlingLevel + 1); break;
            }
            Save();
        }
    }
}
