using Manager.Battles;
using Manager.Maps;
using Pathfinding;
using SLS.Combat;
using SLS.Combat.Calculator;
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
        private const float MINION_SPAWN_INTERVAL = 30f;

        // minion stats
        private const int MINION_MELEE_HEALTH = 100; // 477
        private const int MINION_CASTER_HEALTH = 100; // 296
        private const int MINION_MELEE_DAMAGE = 3; // 12
        private const int MINION_CASTER_DAMAGE = 9; // 24
        private const int MINION_MELEE_ARMOR = 50; // 0
        private const int MINION_CASTER_ARMOR = 0; // 0
        private const int MINION_MELEE_MAGIC_RESIST = 0; // 0
        private const int MINION_CASTER_MAGIC_RESIST = 0; // 0
        private const float MINION_MELEE_ATTACK_INTERVAL = 2f; // 1.25
        private const float MINION_CASTER_ATTACK_INTERVAL = 1f; // 0.667
        private const float MINION_MELEE_ATTACK_RANGE = 1f; // 110
        private const float MINION_CASTER_ATTACK_RANGE = 3f; // 550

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

            var state = new MatchState
            {
                Time = 0f,
                Tick = 0,
                TotalMinionsSummoned = 0,
                MinionWave = 0,
                Spawns = new Queue<(float, SimulationEntity)>(),
                Attacks = new Queue<(float, SimulationAttack)>(),

                Map = CreateInitialMapState(),
                Blue = CreateInitialTeamState(),
                Red = CreateInitialTeamState(),
            };

            var simulation = new Simulation
            {
                Battle = battle,
                Seed = seed,
                Winner = default,
                Events = new List<ISimulationFrame>(),
            };

            // initial spawns
            foreach (var team in state.Teams)
            {
                SpawnStructures(battle, state, simulation, team);
                SpawnJungle(battle, state, simulation, team);
            }

            // simulation loop
            for (var time = 0f; time <= MATCH_LIMIT; time += TICK_LENGTH)
            {
                logger.LogDebug($"Advancing simulation by {TICK_LENGTH}s: {time}/{MATCH_LIMIT}");
                state.Time = time;

                // try create minion spawns every N ticks
                if ((state.Tick % (int)(MINION_SPAWN_INTERVAL / TICK_LENGTH)) == 0)
                {
                    CreateMinionSpawn(battle, state);
                    state.MinionWave++;
                }

                // try spawn any pending entities
                SpawnQueuedEntities(battle, state, simulation);

                // resolve targets and enqueue attacks
                EnqueueAttacks(battle, state, simulation);

                // try move minions
                MoveEntities(battle, state, simulation);

                // resolve attacks for the round (ex: projectiles)
                ResolveAttacks(battle, state, simulation);

                // cleanup round
                RoundCleanup(battle, state, simulation);

                state.Tick++;
            }

            logger.LogInfo($"Ending battle simulation at {simulation.Events.Count} frames");

            return simulation;
        }

        private void SpawnJungle(Battle battle, MatchState state, Simulation simulation, TeamSide team)
        {
            var jungle = (team == TeamSide.Red)
                ? battle.Map.RedJungle
                : battle.Map.BlueJungle;

            SpawnJungleCamp(battle, state, simulation, team, jungle);
        }

        private void SpawnJungleCamp(Battle battle, MatchState state, Simulation simulation, TeamSide team, TeamJungle jungle)
        {
            List<(float, SimulationMonster)> spawnList = new List<(float, SimulationMonster)>();

            var teamcamps = new MonsterCamp[] { jungle.Jungle1, jungle.Jungle2, jungle.Jungle3, jungle.Jungle4, jungle.Jungle5, jungle.Jungle6, };
            for (int i = 0; i < teamcamps.Length; i++)
            {
                var camp = teamcamps[i];
                spawnList.Add((state.Time + camp.SpawnDelay, new SimulationMonster
                {
                    Id = $"{i}_jungle_{team}",
                    Position = camp.Position,
                    Armor = camp.Armor,
                    MagicResist = camp.MagicResist,
                    Health = new Health<ISource>(camp.Health, 0, camp.Health, false),
                    AttackTimer = camp.AttackInterval,
                    AttackInterval = camp.AttackInterval,
                    AttackRange = camp.AttackRange,
                    Damage = camp.Damage,
                    HitDelay = camp.HitDelay,

                    // minion data
                    Side = TeamSide.None,
                    Target = null,

                    // unit data

                    MoveInterval = MINION_MOVE_INTERVAL,
                    MoveDistance = MINION_MOVE_DISTANCE,
                    MoveTimer = MINION_MOVE_INTERVAL,
                }));
            }

            spawnList.OrderBy(x => x.Item1).ForEach(x => state.Spawns.Enqueue(x));
        }

        private void SpawnStructures(Battle battle, MatchState state, Simulation simulation, TeamSide team)
        {
            var structures = (team == TeamSide.Red)
                ? battle.Map.RedStructures 
                : battle.Map.BlueStructures;

            SpawnNexus(battle, state, simulation, team, structures);
            SpawnTowers(battle, state, simulation, team, structures);
        }

        private void SpawnNexus(Battle battle, MatchState state, Simulation simulation, TeamSide team, TeamStructures structures)
        {
            var nexus = new SimulationNexus
            {
                Id = $"nexus_{team}",
                Position = structures.Nexus.Position,
                Armor = structures.Nexus.Armor,
                MagicResist = structures.Nexus.MagicResist,
                Health = new Health<ISource>(structures.Nexus.Health, 0, structures.Nexus.Health, false),
                AttackTimer = structures.Nexus.AttackInterval,
                AttackInterval = structures.Nexus.AttackInterval,
                AttackRange = structures.Nexus.AttackRange,
                Damage = structures.Nexus.Damage,
                HitDelay = structures.Nexus.HitDelay,
                Side = team,
                Target = null,
            };

            simulation.Events.Add(new EntitySpawnedSimulationFrame
            {
                Time = state.Time,
                Description = $"Spawned nexus for team {team} at time {state.Time}s",
                EntityId = $"{nexus.Id}",
                Type = "nexus",
                Position = nexus.Position,
            });
        }

        private void SpawnTowers(Battle battle, MatchState state, Simulation simulation, TeamSide team, TeamStructures structures)
        {
            int towerId = 0;
            var teamTowers = new TeamTowers[] { structures.Bot, structures.Mid, structures.Top };
            foreach (var tt in teamTowers)
            {
                var dict = new Dictionary<string, Tower>()
                {
                    { "inhib_tower", tt.Inhib },
                    { "inner_tower", tt.Inner },
                    { "outer_tower", tt.Outer },
                };

                foreach (var kvp in dict)
                {
                    var type = kvp.Key;
                    var structure = kvp.Value;

                    var tower = new SimulationTower
                    {
                        Id = $"{towerId}_{type}_{team}",
                        Position = structure.Position,
                        Armor = structure.Armor,
                        MagicResist = structure.MagicResist,
                        Health = new Health<ISource>(structure.Health, 0, structure.Health, false),
                        AttackTimer = structure.AttackInterval,
                        AttackInterval = structures.Nexus.AttackInterval,
                        AttackRange = structures.Nexus.AttackRange,
                        Damage = structure.Damage,
                        HitDelay = structure.HitDelay,
                        Side = team,
                        Target = null,
                    };

                    towerId++;
                    simulation.Events.Add(new EntitySpawnedSimulationFrame
                    {
                        Time = state.Time,
                        Description = $"Spawned nexus for team {team} at time {state.Time}s",
                        EntityId = $"{tower.Id}",
                        Type = "nexus",
                        Position = tower.Position,
                    });
                }
            }
        }

        private void SpawnQueuedEntities(Battle battle, MatchState state, Simulation simulation)
        {
            while (state.Spawns.Count > 0 && state.Time >= state.Spawns.Peek().Item1)
            {
                var (_, entity) = state.Spawns.Dequeue();
                string type = string.Empty;

                if (entity is SimulationMinion minion)
                {
                    state.Map.Minions.Add(minion);
                    type = "minion";
                }

                if (entity is SimulationStructure structure)
                {
                    state.Map.Structures.Add(structure);

                    if (entity is SimulationNexus)
                    {
                        type = "nexus";
                    }

                    if (entity is SimulationTower)
                    {
                        type = "tower";
                    }
                }

                if (entity is SimulationMonster monster)
                {
                    state.Map.Monsters.Add(monster);
                    type = "monster";
                }

                simulation.Events.Add(new EntitySpawnedSimulationFrame
                {
                    Time = state.Time,
                    Description = $"Spawned {type} {entity} at time {state.Time}s",
                    EntityId = $"{entity.Id}",
                    Type = type,
                    Position = entity.Position,
                });
            }
        }

        private void EnqueueAttacks(Battle battle, MatchState state, Simulation simulation)
        {
            foreach (var minion in state.Map.Minions)
            {
                EntityAttack(battle, state, simulation, minion);
            }
        }

        private void EntityAttack(Battle battle, MatchState state, Simulation simulation, SimulationEntity entity)
        {
            // lose old target
            if (entity.Target != null && (entity.Target.Health.IsDead || Vector2.Distance(entity.Target.Position, entity.Position) > entity.AttackRange))
            {
                entity.SetTarget(null);
            }

            // acquire new target
            if (entity.Target == null)
            {
                entity.SetTarget(state.Map.Minions
                    .Where(x => entity.CanAttack(x) && Vector2.Distance(x.Position, entity.Position) <= entity.AttackRange)
                    .OrderBy(x => Vector2.Distance(x.Position, entity.Position))
                    .FirstOrDefault());
            }

            // attack target
            entity.TickAttackTimer(TICK_LENGTH);
            if (entity.AttackTimer > 0)
            {
                // logger.LogDebug("Minion cant attack yet");
                return;
            }

            if (entity.Target == null)
            {
                // logger.LogDebug("Minion has no target");    
                return;
            }

            entity.ResetAttackTimer();
            var attackTime = state.Time + entity.HitDelay;

            state.Attacks.Enqueue((attackTime, new SimulationAttack
            {
                Source = entity,
                Target = entity.Target,
            }));

            var calc = new CombinedCalculator
            {
                Base = entity.Damage,
                Defense = entity.Target.Armor,
                FlatReduction = 0,
                DefensiveAdditiveMultipliers = new float[0],
                DefensiveMultiplicativeMultipliers = new float[0],
                OffensiveAdditiveMultipliers = new float[0],
                OffensiveMultiplicativeMultipliers = new float[0],
                CriticalChance = 0.05f,
                CriticalEffectiveness = 1f,
                MinimumValue = 1,
                MaximumValue = int.MaxValue,
                Variance = 0f,
            };

            simulation.Events.Add(new EntityAttackStartedSimulationFrame
            {
                Time = state.Time,
                Description = $"Minion {entity} attacked target {entity.Target.Id} at time {state.Time}s",
                SourceId = entity.Id,
                TargetId = entity.Target.Id,
                Damage = calc.Calculate().Value,
                Delay = entity.HitDelay,
            });
        }

        private void MoveEntities(Battle battle, MatchState state, Simulation simulation)
        {
            foreach (var minion in state.Map.Minions)
            {
                if (minion.Health.IsDead)
                {
                    logger.LogDebug($"Minion {minion} is dead");
                    continue;
                }

                if (minion.Target != null)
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

                minion.MoveTimer -= TICK_LENGTH;
                if (minion.MoveTimer > 0)
                {
                    // logger.LogDebug("Minion cant move yet");
                    continue;
                }

                minion.MoveTimer = minion.MoveInterval;

                var prev = minion.Position;
                var distance = minion.MoveDistance * TICK_LENGTH;

                minion.PathProgress = Mathf.Clamp01(minion.PathProgress + distance / path.GetTotalLength());
                minion.Position = GetPosition(path, minion.PathProgress);

                logger.LogDebug($"Minion {minion} moved from {prev} to {minion.Position}");
                simulation.Events.Add(new EntityMovedSimulationFrame
                {
                    Time = state.Time,
                    Description = $"Moved minion {minion} at time {state.Time}s from {prev} to {minion.Position}",
                    EntityId = $"{minion.Id}",
                    Position = minion.Position,
                });
            }
        }

        private void ResolveAttacks(Battle battle, MatchState state, Simulation simulation)
        {
            while (state.Attacks.Count > 0 && state.Time >= state.Attacks.Peek().Item1)
            {
                var (_, attack) = state.Attacks.Dequeue();
                attack.Target.Health.TakeDamage(attack.Source.Damage, null);
            }
        }

        private void RoundCleanup(Battle battle, MatchState state, Simulation simulation)
        {
            state.Map.Minions.RemoveAll(x => x.Health.IsDead);
        }

        private void CreateMinionSpawn(Battle battle, MatchState state)
        {
            List<(float, SimulationMinion)> spawnList = new List<(float, SimulationMinion)>();

            foreach (var team in state.Teams)
            {
                foreach (var lane in state.Map.Lanes)
                {
                    for (var i = 0; i < MINIONS_PER_WAVE; i++)
                    {
                        // starts at index 0
                        int minionId = state.TotalMinionsSummoned + spawnList.Count;
                        var spawnTime = state.Time + (MINION_SPAWN_OFFSET * i);
                        var minionType = i != 2
                            ? SimulationMinion.MinionType.Melee
                            : SimulationMinion.MinionType.Caster;

                        var health = minionType == SimulationMinion.MinionType.Melee ? MINION_MELEE_HEALTH : MINION_CASTER_HEALTH;
                        var armor = minionType == SimulationMinion.MinionType.Melee ? MINION_MELEE_ARMOR : MINION_CASTER_ARMOR;
                        var magicresist = minionType == SimulationMinion.MinionType.Melee ? MINION_MELEE_MAGIC_RESIST : MINION_CASTER_MAGIC_RESIST;
                        var damage = minionType == SimulationMinion.MinionType.Melee ? MINION_MELEE_DAMAGE : MINION_CASTER_DAMAGE;
                        var attackInterval = minionType == SimulationMinion.MinionType.Melee ? MINION_MELEE_ATTACK_INTERVAL : MINION_CASTER_ATTACK_INTERVAL;
                        var attackRange = minionType == SimulationMinion.MinionType.Melee ? MINION_MELEE_ATTACK_RANGE : MINION_CASTER_ATTACK_RANGE;
                        var hitDelay = minionType == SimulationMinion.MinionType.Melee ? 0f : 0.5f;

                        spawnList.Add((spawnTime, new SimulationMinion
                        {
                            // minion data
                            Id = $"{minionId}",
                            Type = minionType,
                            Side = team,
                            Lane = lane,
                            PathProgress = 0f,
                            Target = null,

                            // unit data
                            Position = battle.Map.GetNexusPosition(team),
                            Health = new Health<ISource>(health, 0, health, false),
                            Armor = armor,
                            MagicResist = magicresist,
                            Damage = damage,
                            AttackInterval = attackInterval,
                            AttackRange = attackRange,
                            HitDelay = hitDelay,
                            AttackTimer = attackInterval,

                            MoveInterval = MINION_MOVE_INTERVAL,
                            MoveDistance = MINION_MOVE_DISTANCE,
                            MoveTimer = MINION_MOVE_INTERVAL,
                        }));
                    }
                }
            }

            state.TotalMinionsSummoned += spawnList.Count;
            spawnList.OrderBy(x => x.Item1).ForEach(x => state.Spawns.Enqueue(x));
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

        private SimulationTeam CreateInitialTeamState()
        {
            return new SimulationTeam
            {
                TotalGold = 0,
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