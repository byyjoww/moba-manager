using System;

namespace Manager.Players
{
    [Flags]
    public enum PlayerTrait
    {
        None = 0,
        ShotCaller = 1 << 0,
        LaneBully = 1 << 1,
        Clutch = 1 << 2,
        Roamer = 1 << 3,
        RiskTaker = 1 << 4,
        TiltProne = 1 << 5,
        Selfish = 1 << 6,
    }
}
