namespace DesiRacer.Core
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        RevivePrompt,
        GameOver
    }

    public enum MapVibe
    {
        GoldenSunset = 0,
        MonsoonNight = 1,
        FoggyPahari = 2
    }

    public enum GraphicsPreset
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public enum ControlMode
    {
        TouchButtons = 0,
        TiltSteering = 1
    }

    public enum TrafficVehicleType
    {
        YellowTaxi,
        CompactHatch,
        AutoRickshaw,
        DesiPickup,
        HighwayBus
    }

    public enum UpgradeStat
    {
        TopSpeed,
        Acceleration,
        Braking,
        Handling
    }
}
