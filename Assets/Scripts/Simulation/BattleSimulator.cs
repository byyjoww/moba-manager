using Manager.Battles;
using Manager.Maps;
using Pathfinding;
using SLS.Combat;
using SLS.Combat.Resources;
using SLS.Core.Extensions;
using SLS.Core.Logging;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Manager.Simulations
{
    public class BattleSimulator : IBattleSimulator
    {
        private const int DEFAULT_SEED = 20260610;
        private const float TICK_LENGTH = 0.25f;
        private const float MATCH_LIMIT = 10f * 60f;
        private const float MINIONS_PER_WAVE = 3f;
        private const float MINION_SPAWN_OFFSET = 1.5f;

        private const int MINION_HEALTH = 100;
        private const int MINION_DAMAGE = 5;
        private const float MINION_ATTACK_INTERVAL = 5;
        private const float MINION_MOVE_INTERVAL = 0.25f;
        private const float MINION_MOVE_DISTANCE = 2f;

        private readonly IUnityLogger logger = default;
        private readonly int seed = default;
        private readonly System.Random random = default;

        public BattleSimulator(IUnityLogger logger, int seed = DEFAULT_SEED)
        {
            this.logger = new UnityLoggerWrapper(logger);
            this.seed = seed;
            this.random = new System.Random(seed);
        }

        public Simulation Simulate(Battle battle)
        {
            logger.LogInfo($"Starting battle simulation");
            List<ISimulationFrame> events = new List<ISimulationFrame>();

            var state = new MatchState
            {
                Time = 0f,
                Map = CreateInitialMapState(),
                Blue = CreateInitialTeamState(),
                Red = CreateInitialTeamState(),
            };

            int minionsSummoned = 0;

            var queue = CreateMinionSpawn(events, battle, state, minionsSummoned);
            minionsSummoned += queue.Count;

            for (var time = 0f; time <= MATCH_LIMIT; time += TICK_LENGTH)
            {
                logger.LogDebug($"Advancing simulation by {TICK_LENGTH}s: {time}/{MATCH_LIMIT}");

                // try spawn any pending minions
                if (queue.Count > 0 && time >= queue.Peek().Item1)
                {
                    var (_, minion) = queue.Dequeue();
                    state.Map.Minions.Add(minion);
                    
                    events.Add(new EntitySpawnedSimulationFrame
                    { 
                        Time = time,
                        Description = $"Spawned minion {minion} at time {time}s",
                        Entity = $"{minion}",
                        Position = minion.Position,
                    });
                }

                // try spawn other team as well
                if (queue.Count > 0 && time >= queue.Peek().Item1)
                {
                    var (_, minion) = queue.Dequeue();
                    state.Map.Minions.Add(minion);

                    events.Add(new EntitySpawnedSimulationFrame
                    {
                        Time = time,
                        Description = $"Spawned minion {minion} at time {time}s",
                        Entity = $"{minion}",
                        Position = minion.Position,
                    });
                }

                // try move minions
                foreach (var minion in state.Map.Minions)
                {
                    if (minion.Health.IsDead) 
                    {
                        logger.LogDebug($"Minion {minion} is dead");
                        continue; 
                    }

                    if (minion.Target != string.Empty)
                    {
                        logger.LogDebug($"Minion {minion} has target");
                        continue;
                    }

                    // construct path
                    
                    var path = battle.Map.Paths[minion.Side][minion.Lane];
                    if (path == null)
                    {
                        logger.LogError($"Minion {minion} has no path");
                        continue;
                    }

                    if (minion.MoveTimer > 0)
                    {
                        // logger.LogDebug("Minion cant move yet");
                        minion.MoveTimer -= TICK_LENGTH;
                        continue;
                    }

                    minion.MoveTimer = MINION_MOVE_INTERVAL;

                    var prev = minion.Position;
                    var distance = MINION_MOVE_DISTANCE * TICK_LENGTH;

                    minion.PathProgress = Mathf.Clamp01(minion.PathProgress + distance / path.GetTotalLength());
                    minion.Position = GetPosition(path, minion.PathProgress);

                    logger.LogDebug($"Minion {minion} moved from {prev} to {minion.Position}");
                    events.Add(new EntityMovedSimulationFrame
                    {
                        Time = time,
                        Description = $"Moved minion {minion} at time {time}s from {prev} to {minion.Position}",
                        Entity = $"{minion}",
                        Position = minion.Position,
                    });
                }
            }

            logger.LogInfo($"Ending battle simulation at {events.Count} frames");
            return new Simulation
            {
                Battle = battle,
                Seed = seed,
                Winner = default,
                Events = events,
            };
        }

        public Vector2 GetPosition(ABPath path, float normalizedProgress)
        {
            var points = path.vectorPath;

            if (points == null || points.Count == 0)
                return default;

            normalizedProgress = Mathf.Clamp01(normalizedProgress);
            float progress = normalizedProgress * path.GetTotalLength();

            if (progress <= 0)
                return points[0];

            float distanceTravelled = 0f;

            for (int i = 1; i < points.Count; i++)
            {
                float segmentLength = Vector3.Distance(points[i - 1], points[i]);

                if (progress <= distanceTravelled + segmentLength)
                {
                    float t = (progress - distanceTravelled) / segmentLength;

                    Vector3 pos = Vector3.Lerp(
                        points[i - 1],
                        points[i],
                        t);

                    return new Vector2(pos.x, pos.y);
                }

                distanceTravelled += segmentLength;
            }

            // Reached end of path
            return points[^1];
        }

        private ABPath ConstructHeroPath(SimulationMinion minion, Map map)
        {
            Vector2 dest = minion.Side == TeamSide.Blue
                ? map.RedStructures.Nexus.Position
                : map.BlueStructures.Nexus.Position;

            var path = ABPath.Construct(minion.Position, dest);

            path.traversalConstraint.tags = (1 << MapFactory.TAG_GROUND);

            return path;
        }

        private Queue<(float, SimulationMinion)> CreateMinionSpawn(List<ISimulationFrame> events, Battle battle, MatchState state, int prevMinionsSummoned)
        {
            List<(float, SimulationMinion)> spawnList = new List<(float, SimulationMinion)>();

            foreach (var team in state.Teams)
            {
                foreach (var lane in state.Map.Lanes)
                {
                    for (var i = 0; i < MINIONS_PER_WAVE; i++)
                    {
                        // starts at index 0
                        int minionId = prevMinionsSummoned + spawnList.Count;
                        var spawnTime = state.Time + (MINION_SPAWN_OFFSET * i);
                        var minionType = i != 2
                            ? SimulationMinion.MinionType.Melee
                            : SimulationMinion.MinionType.Caster;

                        spawnList.Add((spawnTime, new SimulationMinion
                        {
                            // minion data
                            Id = $"{minionId}",
                            Type = minionType,
                            Side = team,
                            Lane = lane,
                            PathProgress = 0f,
                            Target = string.Empty,

                            // unit data
                            Health = new Health<ISource>(MINION_HEALTH, 0, MINION_HEALTH, false),
                            Position = battle.Map.GetNexusPosition(team),
                            MoveSpeed = MINION_MOVE_INTERVAL,
                            Damage = MINION_DAMAGE,
                            AttackSpeed = MINION_ATTACK_INTERVAL,
                            HitDelay = 0f,
                            AttackTimer = MINION_ATTACK_INTERVAL,
                            MoveTimer = MINION_MOVE_INTERVAL,
                        }));
                    }
                }
            }

            Queue<(float, SimulationMinion)> spawnQueue = new Queue<(float, SimulationMinion)>();
            spawnList.OrderBy(x => x.Item1).ForEach(x => spawnQueue.Enqueue(x));            
            return spawnQueue;
        }

        private SimulationTeam CreateInitialTeamState()
        {
            return new SimulationTeam
            {
                TotalGold = 0,
                MonstersKilled = new Dictionary<SimulationMonster.MonsterType, int>(),
            };
        }

        public SimulationMap CreateInitialMapState()
        {
            return new SimulationMap
            {
                Minions = new List<SimulationMinion>(),
                Monsters = new List<SimulationMonster>(),
                Structures = new List<SimulationStructure>(),
            };
        }
    }
}