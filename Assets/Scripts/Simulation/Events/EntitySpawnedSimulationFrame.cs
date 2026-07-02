using System;
using UnityEngine;

namespace Manager.Simulations
{
    public struct EntitySpawnedSimulationFrame : ISimulationFrame
    {
        public string EntityId { get; set; }
        public string Type { get; set; }
        public Vector2 Position { get; set; }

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