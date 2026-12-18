using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesiRacer.Core
{
    [Serializable]
    public class CarSpec
    {
        public string id;
        public string displayName;
        public string tagline;
        public int price;
        public Color bodyColor;
        public Color accentColor;
        public float baseTopSpeedKmh;
        public float baseAccel;
        public float baseBrake;
        public float baseHandling;
        public bool hasSpoiler;
        public bool isTaxiStyle;
        public float width;
        public float length;
        public float height;
    }

    public static class CarCatalog
    {
        private static readonly List<CarSpec> _cars = new List<CarSpec>
        {
            new CarSpec
            {
                id = "calcutta_cruiser",
                displayName = "Calcutta Cruiser",
                tagline = "Classic Ambassador-inspired street icon",
                price = 0,
                bodyColor = new Color(0.98f, 0.78f, 0.10f),
                accentColor = new Color(0.10f, 0.10f, 0.12f),
                baseTopSpeedKmh = 185f,
                baseAccel = 18f,
                baseBrake = 32f,
                baseHandling = 8.5f,
                hasSpoiler = false,
                isTaxiStyle = true,
                width = 1.92f,
                length = 4.35f,
                height = 1.48f
            },
            new CarSpec
            {
                id = "konkan_swift",
                displayName = "Konkan GT",
                tagline = "Nimble coastal hatchback built to weave traffic",
                price = 2500,
                bodyColor = new Color(0.86f, 0.14f, 0.22f),
                accentColor = new Color(0.95f, 0.95f, 0.98f),
                baseTopSpeedKmh = 215f,
                baseAccel = 22f,
                baseBrake = 38f,
                baseHandling = 10.6f,
                hasSpoiler = true,
                isTaxiStyle = false,
                width = 1.88f,
                length = 4.05f,
                height = 1.38f
            },
            new CarSpec
            {
                id = "deccan_interceptor",
                displayName = "Deccan V8",
                tagline = "Widebody highway muscle with brutal nitro punch",
                price = 6500,
                bodyColor = new Color(0.10f, 0.36f, 0.88f),
                accentColor = new Color(1.0f, 0.56f, 0.12f),
                baseTopSpeedKmh = 250f,
                baseAccel = 26f,
                baseBrake = 42f,
                baseHandling = 10.0f,
                hasSpoiler = true,
                isTaxiStyle = false,
                width = 2.02f,
                length = 4.65f,
                height = 1.30f
            },
            new CarSpec
            {
                id = "surya_gt",
                displayName = "Surya Hyper",
                tagline = "Flagship sunset missile — pure expressway dominance",
                price = 15000,
                bodyColor = new Color(0.98f, 0.42f, 0.08f),
                accentColor = new Color(0.08f, 0.09f, 0.12f),
                baseTopSpeedKmh = 290f,
                baseAccel = 31f,
                baseBrake = 48f,
                baseHandling = 12.2f,
                hasSpoiler = true,
                isTaxiStyle = false,
                width = 2.08f,
                length = 4.55f,
                height = 1.16f
            }
        };

        public static IReadOnlyList<CarSpec> AllCars => _cars;

        public static CarSpec GetById(string id)
        {
            for (int i = 0; i < _cars.Count; i++)
            {
                if (_cars[i].id == id) return _cars[i];
            }
            return _cars[0];
        }

        public static int GetIndex(string id)
        {
            for (int i = 0; i < _cars.Count; i++)
            {
                if (_cars[i].id == id) return i;
            }
            return 0;
        }

        public static int GetUpgradeCost(int currentLevel)
        {
            return 450 + (currentLevel * 380);
        }

        public const int MaxUpgradeLevel = 5;
    }
}
