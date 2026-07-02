using System;

namespace Manager.Simulations
{
    public struct EntityAttackStartedSimulationFrame : ISimulationFrame
    {
        public string SourceId { get; set; }
        public string TargetId { get; set; }
        public int Damage { get; set; }
        public float Delay { get; set; }

        //base
        public float Time { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return $"{FormatTime(Time)} - {Description}";
        }

        private string FormatTime(float time)
        {
            var span = TimeSpan.FromSeconds(Math.Max(0f, time));
            return $"{(int)span.TotalMinutes:00}:{span.Seconds:00}";
        }
    }
}