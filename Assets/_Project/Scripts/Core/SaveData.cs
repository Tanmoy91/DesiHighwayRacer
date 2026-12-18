using System;
using System.Collections.Generic;

namespace DesiRacer.Core
{
    [Serializable]
    public class CarUpgradeData
    {
        public string carId;
        public int speedLevel;
        public int accelLevel;
        public int brakeLevel;
        public int handlingLevel;
    }

    [Serializable]
    public class SaveData
    {
        public int coins = 1200;
        public int bestScore = 0;
        public float bestDistanceKm = 0f;
        public int totalNearMisses = 0;
        public int totalRuns = 0;
        public string selectedCarId = "calcutta_cruiser";
        public List<string> ownedCarIds = new List<string> { "calcutta_cruiser" };
        public List<CarUpgradeData> upgrades = new List<CarUpgradeData>();
        public int selectedMapVibe = (int)MapVibe.GoldenSunset;
        public int graphicsPreset = (int)GraphicsPreset.Medium;
        public int controlMode = (int)ControlMode.TouchButtons;
        public float masterVolume = 0.85f;
        public bool adsRemoved = false;
        public bool starterPackOwned = false;
    }
}
