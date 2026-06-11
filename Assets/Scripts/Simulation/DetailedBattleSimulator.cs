//using Manager.Battles;
//using Manager.Maps;
//using Manager.Players;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;

//namespace Manager.Simulations
//{
//    public class DetailedBattleSimulator : IBattleSimulator
//    {
//        private const int DEFAULT_SEED = 20260610;
//        private const float MATCH_LIMIT = 30f * 60f;
//        private const float TICK_LENGTH = 0.25f;
//        private const float DECISION_INTERVAL = 3f;
//        private const float LOG_MOVEMENT_INTERVAL = 10f;
//        private const float LOG_MINION_MOVEMENT_INTERVAL = 2f;
//        private const float INITIAL_MINION_SPAWN_TIME = 5f;

//        private readonly MapData map = default;
//        private readonly int seed = default;
//        private readonly System.Random random = default;
//        private readonly List<SimulationEvent> events = new List<SimulationEvent>();

//        public DetailedBattleSimulator(MapData map, int seed = DEFAULT_SEED)
//        {
//            this.map = map;
//            this.seed = seed;
//            this.random = new System.Random(seed);
//        }

//        public Simulation Simulate(Battle battle)
//        {
//            events.Clear();

//            var state = new MatchState
//            {
//                Battle = battle,
//                Blue = CreateTeamState(TeamSide.Blue, battle.Blue.Participants),
//                Red = CreateTeamState(TeamSide.Red, battle.Red.Participants),
//                Lanes = CreateLanes(),
//                Objectives = CreateObjectives(),
//                JungleCamps = CreateJungleCamps(),
//                Structures = CreateStructures(),
//            };

//            AddEvent(0f, SimulationEventType.MatchStarted, TeamSide.None, MatchZone.None, Vector2.zero, Vector2.zero, "Detailed spatial simulation started.");
//            LogMapSetup(state);

//            for (var time = 0f; time <= MATCH_LIMIT; time += TICK_LENGTH)
//            {
//                state.Time = time;
//                UpdateRespawns(state);

//                if (time >= INITIAL_MINION_SPAWN_TIME && !state.MinionsSpawned)
//                {
//                    state.MinionsSpawned = true;
//                    SpawnMinionWaves(state);
//                }
//                else if (state.MinionsSpawned && IsInterval(time, 30f))
//                {
//                    SpawnMinionWaves(state);
//                }

//                if (IsInterval(time, DECISION_INTERVAL))
//                {
//                    UpdateIntentions(state);
//                }

//                MoveUnits(state);
//                MoveMinions(state);
//                ResolveUnitCombat(state);
//                ResolveProjectiles(state);
//                ResolveTowers(state);
//                ResolveStructurePressure(state);
//                ResolveObjectives(state);
//                ResolveJungleCamps(state);
//                ResolveInhibitorRespawns(state);
//                ResolveMinionFarming(state);

//                if (IsInterval(time, LOG_MOVEMENT_INTERVAL))
//                {
//                    LogUnitPositions(state);
//                }

//                if (state.Winner != TeamSide.None)
//                {
//                    break;
//                }
//            }

//            if (state.Winner == TeamSide.None)
//            {
//                ForceFinish(state);
//            }

//            AddEvent(state.Time, SimulationEventType.MatchEnded, state.Winner, GetEnemyBase(state.Winner), Vector2.zero, Vector2.zero, 
//                $"{state.Winner} wins the detailed simulation in {FormatTime(state.Time)}.");

//            return new Simulation
//            {
//                Battle = battle,
//                Winner = state.Winner,
//                FinalTime = state.Time,
//                RandomSeed = seed,
//                Events = new List<SimulationEvent>(events),
//            };
//        }

//        private void UpdateIntentions(MatchState state)
//        {
//            foreach (var unit in state.AllChampions)
//            {
//                if (!unit.Alive)
//                {
//                    continue;
//                }

//                var enemy = GetClosestEnemyChampion(state, unit);
//                var enemyWave = GetClosestEnemyMinionGroup(state, unit);
//                var laneFollowPosition = GetLaneFollowPosition(state, unit);

//                if (unit.Health <= 28f && unit.Performance.Mental.Ego < 70f)
//                {
//                    SetDestination(unit, GetBasePosition(unit.Side), "retreating to reset");
//                    continue;
//                }

//                if (enemy != null && Vector2.Distance(unit.Position, enemy.Position) <= GetThreatRange(unit))
//                {
//                    var holdDistance = unit.Participant.Champion.Stats.Range > 250f ? 5f : 1.8f;
//                    var direction = (unit.Position - enemy.Position).normalized;
//                    SetDestination(unit, enemy.Position + direction * holdDistance, "spacing around enemy champion");
//                    continue;
//                }

//                if (unit.Participant.Role == Role.Jungle)
//                {
//                    UpdateJungleIntention(state, unit);
//                    continue;
//                }

//                if (ShouldGroupForObjective(state, unit))
//                {
//                    var objective = GetActiveObjective(state);
//                    SetDestination(unit, objective.Position + GetTeamOffset(unit.Side), $"grouping for {objective.Name}");
//                    continue;
//                }

//                if (enemyWave != null && Vector2.Distance(unit.Position, enemyWave.Position) < 10f)
//                {
//                    SetDestination(unit, laneFollowPosition ?? enemyWave.Position + GetLaneHoldOffset(unit.Side), "managing minion wave");
//                    continue;
//                }

//                if (laneFollowPosition.HasValue)
//                {
//                    SetDestination(unit, laneFollowPosition.Value, "following allied minion wave");
//                    continue;
//                }

//                SetDestination(unit, GetLaneAnchor(unit.Side, unit.Participant.Role), "holding assigned lane");
//            }
//        }

//        private void UpdateJungleIntention(MatchState state, ChampionUnit jungler)
//        {
//            var objective = GetActiveObjective(state);
//            if (objective != null && objective.Spawned && !objective.Taken && state.Time >= objective.SpawnTime + 8f)
//            {
//                SetDestination(jungler, objective.Position + GetTeamOffset(jungler.Side), $"moving to {objective.Name}");
//                return;
//            }

//            var camp = GetClosestAliveCamp(state, jungler);
//            if (camp != null)
//            {
//                SetDestination(jungler, camp.Position, $"clearing {camp.Name}");
//                return;
//            }

//            var bestLane = state.Lanes
//                .OrderByDescending(lane => GetGankScore(state, jungler, lane))
//                .First();

//            var laneTarget = GetLaneAnchor(jungler.Side, GetLaneCarryRole(bestLane.Lane));
//            SetDestination(jungler, laneTarget + GetTeamOffset(jungler.Side), $"pathing for {bestLane.Lane} gank");
//        }

//        private float GetGankScore(MatchState state, ChampionUnit jungler, LaneState lane)
//        {
//            var enemy = GetEnemyTeam(state, jungler.Side).Champions
//                .Where(unit => unit.Alive && IsRoleInLane(unit.Participant.Role, lane.Lane))
//                .OrderBy(unit => unit.Health)
//                .FirstOrDefault();

//            if (enemy == null)
//            {
//                return 0f;
//            }

//            var setup = Average(
//                jungler.Performance.GameSense.Roaming,
//                jungler.Performance.GameSense.Judgement,
//                jungler.Performance.Teamplay.Calls,
//                jungler.Performance.Teamplay.Communication,
//                jungler.Performance.Teamplay.Coordination);
//            var vulnerability = 100f - Average(enemy.Performance.GameSense.Observation, enemy.Performance.GameSense.Positioning, enemy.Performance.Mechanics.ReactionTime);
//            return setup + vulnerability + Roll(-12f, 12f);
//        }

//        private void MoveUnits(MatchState state)
//        {
//            foreach (var unit in state.AllChampions)
//            {
//                if (!unit.Alive)
//                {
//                    continue;
//                }

//                var before = unit.Position;
//                var speed = GetMoveSpeed(unit) * TICK_LENGTH;
//                var movementTarget = GetLanePathStep(unit, speed) ?? unit.Destination;
//                var desired = movementTarget - unit.Position;
//                if (desired.sqrMagnitude <= 0.01f)
//                {
//                    continue;
//                }

//                var separation = GetSeparationVector(state, unit);
//                var direction = (desired.normalized + separation * 0.55f).normalized;
//                var movement = direction * Math.Min(speed, desired.magnitude);
//                unit.Position = map.Bounds.Clamp(unit.Position + movement);
//                unit.Velocity = movement / TICK_LENGTH;

//                if (Vector2.Distance(before, unit.Position) > 0.01f)
//                {
//                    unit.Zone = GetZone(unit.Position);
//                }
//            }
//        }

//        private Vector2 GetSeparationVector(MatchState state, ChampionUnit unit)
//        {
//            var separation = Vector2.zero;
//            foreach (var other in state.AllChampions)
//            {
//                if (other == unit || !other.Alive)
//                {
//                    continue;
//                }

//                var distance = Vector2.Distance(unit.Position, other.Position);
//                if (distance > 0.01f && distance < 1.4f)
//                {
//                    separation += (unit.Position - other.Position).normalized * (1.4f - distance);
//                }
//            }

//            return separation;
//        }

//        private void MoveMinions(MatchState state)
//        {
//            foreach (var minion in state.Minions)
//            {
//                if (!minion.Alive)
//                {
//                    continue;
//                }

//                minion.AttackTimer -= TICK_LENGTH;
//                var target = state.Minions
//                    .Where(other => other.Alive && other.Side != minion.Side && other.Lane == minion.Lane)
//                    .OrderBy(other => Vector2.Distance(minion.Position, other.Position))
//                    .FirstOrDefault();

//                if (target != null && Vector2.Distance(minion.Position, target.Position) <= 1.8f)
//                {
//                    minion.TargetId = target.Id;
//                    if (minion.AttackTimer <= 0f)
//                    {
//                        target.Health -= GetMinionDamage(minion.Type);
//                        minion.AttackTimer = 1f;
//                        if (target.Health <= 0f)
//                        {
//                            KillMinion(state, minion.Id, minion.Side, target, $"{minion.Id} killed {target.Id}.");
//                        }
//                    }

//                    continue;
//                }

//                minion.TargetId = string.Empty;
//                var before = minion.Position;
//                MoveMinionAlongLane(minion, 2.2f * TICK_LENGTH);
//                minion.Zone = GetZone(minion.Position);

//                if (Vector2.Distance(before, minion.Position) > 0.01f && ShouldLogMinionMovement(state, minion))
//                {
//                    AddEvent(state.Time, SimulationEventType.MinionMoved, minion.Side, minion.Zone, before, minion.Position, $"{minion.Id} advanced through {minion.Lane}.", minion.Id);
//                    minion.LastMoveEventTime = state.Time;
//                }
//            }
//        }

//        private void MoveMinionAlongLane(MinionUnit minion, float distance)
//        {
//            var path = map.GetLanePath(minion.Lane);
//            if (path == null || path.GetLength() <= 0.0001f)
//            {
//                minion.Position = map.Bounds.Clamp(Vector2.MoveTowards(minion.Position, GetEnemyBasePosition(minion.Side), distance));
//                return;
//            }

//            var direction = minion.Side == TeamSide.Blue ? 1f : -1f;
//            minion.PathProgress = Mathf.Clamp01(minion.PathProgress + direction * distance / path.GetLength());
//            minion.Position = map.Bounds.Clamp(path.GetPointAtProgress(minion.PathProgress));
//        }

//        private Vector2? GetLaneFollowPosition(MatchState state, ChampionUnit unit)
//        {
//            if (!TryGetAssignedLane(unit.Participant.Role, out var lane))
//            {
//                return null;
//            }

//            var alliedWave = state.Minions
//                .Where(minion => minion.Alive && minion.Side == unit.Side && minion.Lane == lane)
//                .OrderByDescending(minion => GetMinionLaneProgressForSide(minion, unit.Side))
//                .FirstOrDefault();

//            if (alliedWave == null)
//            {
//                return GetLaneAnchor(unit.Side, unit.Participant.Role);
//            }

//            return alliedWave.Position + GetLaneHoldOffset(unit.Side);
//        }

//        private float GetMinionLaneProgressForSide(MinionUnit minion, TeamSide side)
//        {
//            return side == TeamSide.Blue ? minion.PathProgress : 1f - minion.PathProgress;
//        }

//        private Vector2? GetLanePathStep(ChampionUnit unit, float distance)
//        {
//            if (!ShouldUseLanePath(unit) || !TryGetAssignedLane(unit.Participant.Role, out var lane))
//            {
//                return null;
//            }

//            var path = map.GetLanePath(lane);
//            if (path == null || path.GetLength() <= 0.0001f)
//            {
//                return null;
//            }

//            var currentDistance = path.ProjectProgress(unit.Position) * path.GetLength();
//            var targetDistance = path.ProjectProgress(unit.Destination) * path.GetLength();
//            var delta = targetDistance - currentDistance;
//            if (Math.Abs(delta) <= 0.2f)
//            {
//                return null;
//            }

//            return path.MoveAlongPath(unit.Position, Math.Sign(delta) * distance);
//        }

//        private bool ShouldUseLanePath(ChampionUnit unit)
//        {
//            if (string.IsNullOrEmpty(unit.Intention))
//            {
//                return false;
//            }

//            return unit.Intention.Contains("minion wave")
//                || unit.Intention.Contains("assigned lane")
//                || unit.Intention.Contains("allied minion wave")
//                || unit.Intention.Contains("retreating to reset");
//        }

//        private void ResolveUnitCombat(MatchState state)
//        {
//            foreach (var unit in state.AllChampions)
//            {
//                if (!unit.Alive)
//                {
//                    continue;
//                }

//                unit.BasicAttackTimer -= TICK_LENGTH;
//                unit.SkillShotTimer -= TICK_LENGTH;

//                var target = GetClosestEnemyChampion(state, unit);
//                if (target == null)
//                {
//                    continue;
//                }

//                var distance = Vector2.Distance(unit.Position, target.Position);
//                if (unit.SkillShotTimer <= 0f && distance <= GetSkillShotRange(unit))
//                {
//                    CastSkillShot(state, unit, target);
//                }

//                if (unit.BasicAttackTimer <= 0f && distance <= GetBasicAttackRange(unit))
//                {
//                    BasicAttack(state, unit, target);
//                }
//            }
//        }

//        private void CastSkillShot(MatchState state, ChampionUnit caster, ChampionUnit target)
//        {
//            var precision = Average(caster.Performance.Mechanics.Precision, caster.Performance.Mechanics.APM, caster.ChampionMastery);
//            var targetRead = Average(target.Performance.Mechanics.Dodging, target.Performance.Mechanics.ReactionTime, target.Performance.GameSense.Positioning);
//            var predictionError = (targetRead - precision) / 90f;
//            var aimPoint = target.Position + target.Velocity * (0.25f + predictionError);
//            var direction = (aimPoint - caster.Position).normalized;

//            state.Projectiles.Add(new SkillShot
//            {
//                Caster = caster,
//                Side = caster.Side,
//                Position = caster.Position,
//                Direction = direction,
//                Speed = 15f + caster.Performance.Mechanics.APM * 0.03f,
//                Radius = 0.75f,
//                RemainingDistance = GetSkillShotRange(caster),
//                Damage = 9f + caster.Level * 1.5f + precision * 0.05f,
//            });

//            caster.SkillShotTimer = Math.Max(2.2f, 8f - caster.Performance.Mechanics.APM * 0.045f);
//            AddEvent(state.Time, SimulationEventType.SkillShotCast, caster.Side, caster.Zone, caster.Position, aimPoint, $"{caster.DisplayName} cast a skill shot toward {target.DisplayName}.", caster.Id, target.Id);
//        }

//        private void ResolveProjectiles(MatchState state)
//        {
//            foreach (var projectile in state.Projectiles)
//            {
//                if (!projectile.Active)
//                {
//                    continue;
//                }

//                var movement = projectile.Speed * TICK_LENGTH;
//                projectile.Position += projectile.Direction * movement;
//                projectile.RemainingDistance -= movement;

//                var target = state.AllChampions
//                    .Where(unit => unit.Alive && unit.Side != projectile.Side)
//                    .OrderBy(unit => Vector2.Distance(unit.Position, projectile.Position))
//                    .FirstOrDefault();

//                if (target != null && Vector2.Distance(target.Position, projectile.Position) <= projectile.Radius + 0.55f)
//                {
//                    DamageChampion(state, projectile.Caster, target, projectile.Damage, SimulationEventType.SkillShotHit, $"{projectile.Caster.DisplayName} hit {target.DisplayName} with a skill shot.");
//                    projectile.Active = false;
//                    continue;
//                }

//                if (projectile.RemainingDistance <= 0f)
//                {
//                    projectile.Active = false;
//                }
//            }

//            state.Projectiles.RemoveAll(projectile => !projectile.Active);
//        }

//        private void BasicAttack(MatchState state, ChampionUnit attacker, ChampionUnit target)
//        {
//            var kiting = Average(attacker.Performance.Mechanics.Kiting, attacker.Performance.GameSense.Positioning);
//            var damage = 4f + attacker.Participant.Champion.Stats.AttackDamage * 0.08f + kiting * 0.025f;
//            attacker.BasicAttackTimer = Math.Max(0.6f, 1.8f - attacker.Participant.Champion.Stats.AttackSpeed * 0.65f);
//            DamageChampion(state, attacker, target, damage, SimulationEventType.BasicAttack, $"{attacker.DisplayName} basic attacked {target.DisplayName}.");
//        }

//        private void DamageChampion(MatchState state, ChampionUnit source, ChampionUnit target, float damage, SimulationEventType eventType, string description)
//        {
//            target.Health -= damage;
//            target.LastDamagedBy = source;
//            AddEvent(state.Time, eventType, source.Side, target.Zone, source.Position, target.Position, description, source.Id, target.Id);

//            if (target.Health > 0f)
//            {
//                return;
//            }

//            KillChampion(state, source, target);
//        }

//        private void KillChampion(MatchState state, ChampionUnit killer, ChampionUnit victim)
//        {
//            victim.Alive = false;
//            victim.Health = 0f;
//            victim.Deaths++;
//            victim.RespawnTime = state.Time + 18f + victim.Level * 2f;
//            killer.Kills++;
//            killer.Gold += 300;
//            killer.Team.TeamGold += 300;
//            killer.Experience += 60;

//            AddEvent(state.Time, SimulationEventType.Kill, killer.Side, victim.Zone, killer.Position, victim.Position, $"{killer.DisplayName} killed {victim.DisplayName} at {victim.Zone}.", killer.Id, victim.Id);
//        }

//        private void ResolveTowers(MatchState state)
//        {
//            foreach (var tower in state.Structures.Where(structure => structure.Alive && structure.IsTower))
//            {
//                tower.AttackTimer -= TICK_LENGTH;
//                var target = state.AllChampions
//                    .Where(unit => unit.Alive && unit.Side != tower.Side && Vector2.Distance(unit.Position, tower.Position) <= 5.5f)
//                    .OrderBy(unit => Vector2.Distance(unit.Position, tower.Position))
//                    .FirstOrDefault();

//                if (target != null && tower.AttackTimer <= 0f)
//                {
//                    target.Health -= 12f;
//                    tower.AttackTimer = 1.5f;
//                    AddEvent(state.Time, SimulationEventType.TowerDamaged, tower.Side, tower.Zone, tower.Position, target.Position, $"{tower.Name} shot {target.DisplayName}.", tower.Name, target.Id);
//                    if (target.Health <= 0f)
//                    {
//                        target.Alive = false;
//                        target.RespawnTime = state.Time + 18f + target.Level * 2f;
//                        AddEvent(state.Time, SimulationEventType.Kill, tower.Side, tower.Zone, tower.Position, target.Position, $"{tower.Name} killed {target.DisplayName} during a dive.", tower.Name, target.Id);
//                    }
//                }

//                var enemyMinions = state.Minions
//                    .Where(minion => minion.Alive && minion.Side != tower.Side && Vector2.Distance(minion.Position, tower.Position) <= 3.5f)
//                    .ToArray();

//                if (enemyMinions.Length == 0)
//                {
//                    continue;
//                }

//                DamageStructure(state, tower, 5f * TICK_LENGTH, GetOpponent(tower.Side), $"{GetOpponent(tower.Side)} destroyed {tower.Name} with a minion wave.");
//            }
//        }

//        private void ResolveStructurePressure(MatchState state)
//        {
//            foreach (var structure in state.Structures.Where(structure => structure.Alive && !structure.IsTower))
//            {
//                var enemyMinionDamage = state.Minions
//                    .Where(minion => minion.Alive && minion.Side != structure.Side && minion.Lane == structure.Lane && Vector2.Distance(minion.Position, structure.Position) <= 4.5f)
//                    .Sum(minion => GetMinionDamage(minion));

//                if (enemyMinionDamage > 0f)
//                {
//                    DamageStructure(state, structure, enemyMinionDamage * TICK_LENGTH, GetOpponent(structure.Side), $"{GetOpponent(structure.Side)} destroyed {structure.Name} with a minion wave.");
//                }

//                var enemyChampions = state.AllChampions
//                    .Where(unit => unit.Alive && unit.Side != structure.Side && Vector2.Distance(unit.Position, structure.Position) <= GetBasicAttackRange(unit))
//                    .ToArray();

//                if (enemyChampions.Length == 0)
//                {
//                    continue;
//                }

//                var championDamage = enemyChampions.Sum(unit => GetParticipantPower(unit) * 0.025f) * TICK_LENGTH;
//                DamageStructure(state, structure, championDamage, GetOpponent(structure.Side), $"{GetOpponent(structure.Side)} destroyed {structure.Name} with a coordinated siege.");
//            }
//        }

//        private void DamageStructure(MatchState state, StructureState structure, float damage, TeamSide attackerSide, string destroyedDescription)
//        {
//            if (!CanDamageStructure(state, structure))
//            {
//                return;
//            }

//            structure.Health -= damage;
//            if (structure.Health > 0f)
//            {
//                return;
//            }

//            structure.Alive = false;
//            structure.Health = 0f;

//            switch (structure.Type)
//            {
//                //case StructureType.Inhibitor:
//                //    structure.RespawnTime = state.Time + 300f;
//                //    AddEvent(state.Time, SimulationEventType.InhibitorDestroyed, attackerSide, structure.Zone, structure.Position, structure.Position, $"{attackerSide} destroyed {structure.Name}. Super minions will spawn in {structure.Lane}.", structure.Name);
//                //    break;
//                case StructureType.Nexus:
//                    state.Winner = attackerSide;
//                    AddEvent(state.Time, SimulationEventType.NexusDestroyed, attackerSide, GetEnemyBase(attackerSide), structure.Position, structure.Position, $"{attackerSide} destroyed {structure.Name}.");
//                    break;
//                default:
//                    AddEvent(state.Time, SimulationEventType.TowerDestroyed, attackerSide, structure.Zone, structure.Position, structure.Position, destroyedDescription, structure.Name);
//                    break;
//            }
//        }

//        private bool CanDamageStructure(MatchState state, StructureState structure)
//        {
//            switch (structure.Type)
//            {
//                case StructureType.InnerTower:
//                    return !IsStructureAlive(state, structure.Side, structure.Lane, StructureType.OuterTower);
//                case StructureType.InhibitorTower:
//                    return !IsStructureAlive(state, structure.Side, structure.Lane, StructureType.InnerTower);
//                //case StructureType.Inhibitor:
//                //    return !IsStructureAlive(state, structure.Side, structure.Lane, StructureType.InhibitorTower);
//                //case StructureType.NexusTower:
//                //    return state.Structures.Any(item => item.Side == structure.Side && item.Type == StructureType.Inhibitor && !item.Alive);
//                case StructureType.Nexus:
//                    return !state.Structures.Any(item => item.Side == structure.Side && item.Type == StructureType.InhibitorTower && item.Alive);
//                default:
//                    return true;
//            }
//        }

//        private bool IsStructureAlive(MatchState state, TeamSide side, Lane lane, StructureType type)
//        {
//            return state.Structures.Any(structure => structure.Side == side && structure.Lane == lane && structure.Type == type && structure.Alive);
//        }

//        private void ResolveObjectives(MatchState state)
//        {
//            foreach (var objective in state.Objectives)
//            {
//                if (!objective.Spawned && state.Time >= objective.SpawnTime)
//                {
//                    objective.Spawned = true;
//                    AddEvent(state.Time, SimulationEventType.ObjectiveSpawned, TeamSide.None, objective.Zone, objective.Position, objective.Position, $"{objective.Name} spawned.", objective.Name);
//                }

//                if (!objective.Spawned || objective.Taken)
//                {
//                    continue;
//                }

//                var blueNearby = state.Blue.Champions.Count(unit => unit.Alive && Vector2.Distance(unit.Position, objective.Position) <= 6f);
//                var redNearby = state.Red.Champions.Count(unit => unit.Alive && Vector2.Distance(unit.Position, objective.Position) <= 6f);
//                if (blueNearby == 0 && redNearby == 0)
//                {
//                    continue;
//                }

//                var side = blueNearby >= redNearby ? TeamSide.Blue : TeamSide.Red;
//                var team = GetTeam(state, side);
//                var dps = team.Champions
//                    .Where(unit => unit.Alive && Vector2.Distance(unit.Position, objective.Position) <= 6f)
//                    .Sum(unit => GetParticipantPower(unit) * 0.04f);

//                objective.Health -= dps * TICK_LENGTH;
//                if (objective.Health > 0f)
//                {
//                    continue;
//                }

//                objective.Taken = true;
//                team.Objectives++;
//                team.TeamGold += objective.GoldValue;
//                AddEvent(state.Time, SimulationEventType.ObjectiveTaken, side, objective.Zone, objective.Position, objective.Position, $"{side} secured {objective.Name} after grouping {Math.Max(blueNearby, redNearby)} champions.", objective.Name);
//            }
//        }

//        private void ResolveJungleCamps(MatchState state)
//        {
//            foreach (var camp in state.JungleCamps)
//            {
//                if (!camp.Alive && state.Time >= camp.RespawnTime)
//                {
//                    camp.Alive = true;
//                    camp.Health = camp.MaxHealth;
//                    AddEvent(state.Time, SimulationEventType.JungleCampSpawned, camp.Side, GetZone(camp.Position), camp.Position, camp.Position, $"{camp.Name} respawned.", camp.Name);
//                }

//                if (!camp.Alive)
//                {
//                    continue;
//                }

//                var attackers = state.AllChampions
//                    .Where(unit => unit.Alive && (camp.Side == TeamSide.None || unit.Side == camp.Side) && unit.Participant.Role == Role.Jungle && Vector2.Distance(unit.Position, camp.Position) <= 5f)
//                    .ToArray();

//                if (attackers.Length == 0)
//                {
//                    continue;
//                }

//                camp.Health -= attackers.Sum(GetParticipantPower) * 0.035f * TICK_LENGTH;
//                if (camp.Health > 0f)
//                {
//                    continue;
//                }

//                var jungler = attackers[0];
//                camp.Alive = false;
//                camp.RespawnTime = state.Time + camp.RespawnDelay;
//                jungler.Gold += camp.GoldValue;
//                jungler.Experience += camp.ExperienceValue;
//                jungler.Team.TeamGold += camp.GoldValue;
//                AddEvent(state.Time, SimulationEventType.JungleCampTaken, jungler.Side, GetZone(camp.Position), jungler.Position, camp.Position, $"{jungler.DisplayName} cleared {camp.Name}.", jungler.Id, camp.Name);
//            }
//        }

//        private void ResolveInhibitorRespawns(MatchState state)
//        {
//            //foreach (var inhibitor in state.Structures.Where(structure => !structure.Alive && structure.Type == StructureType.Inhibitor))
//            //{
//            //    if (state.Time < inhibitor.RespawnTime)
//            //    {
//            //        continue;
//            //    }

//            //    inhibitor.Alive = true;
//            //    inhibitor.Health = inhibitor.MaxHealth;
//            //    AddEvent(state.Time, SimulationEventType.InhibitorRespawned, inhibitor.Side, inhibitor.Zone, inhibitor.Position, inhibitor.Position, $"{inhibitor.Name} respawned.", inhibitor.Name);
//            //}
//        }

//        private void ResolveMinionFarming(MatchState state)
//        {
//            foreach (var unit in state.AllChampions)
//            {
//                if (!unit.Alive || unit.Participant.Role == Role.Support)
//                {
//                    continue;
//                }

//                var minion = GetBestLastHitTarget(state, unit);
//                if (minion == null || Vector2.Distance(unit.Position, minion.Position) > GetBasicAttackRange(unit))
//                {
//                    continue;
//                }

//                unit.LastHitTimer -= TICK_LENGTH;
//                if (unit.LastHitTimer > 0f)
//                {
//                    continue;
//                }

//                var chance = Clamp(0.35f + (unit.Performance.Mechanics.Farming - 50f) / 100f + (unit.ChampionMastery - 55f) / 180f, 0.12f, 0.92f);
//                if (Chance(chance))
//                {
//                    unit.CreepScore++;
//                    unit.Gold += 18;
//                    unit.Team.TeamGold += 18;
//                    unit.Experience += 20;
//                    KillMinion(state, unit.Id, unit.Side, minion, $"{unit.DisplayName} last-hit {minion.Id}. CS {unit.CreepScore}.");
//                }

//                unit.LastHitTimer = 1.2f;
//            }
//        }

//        private void UpdateRespawns(MatchState state)
//        {
//            foreach (var unit in state.AllChampions)
//            {
//                if (unit.Alive || unit.RespawnTime > state.Time)
//                {
//                    continue;
//                }

//                unit.Alive = true;
//                unit.Health = 100f;
//                unit.Mana = 100f;
//                unit.Position = GetBasePosition(unit.Side);
//                unit.Destination = GetLaneAnchor(unit.Side, unit.Participant.Role);
//                AddEvent(state.Time, SimulationEventType.UnitMoved, unit.Side, unit.Zone, unit.Position, unit.Destination, $"{unit.DisplayName} respawned and left base.", unit.Id);
//            }
//        }

//        private void SpawnMinionWaves(MatchState state)
//        {
//            foreach (var lane in state.Lanes)
//            {
//                var blueComposition = GetWaveComposition(state, TeamSide.Blue, lane.Lane);
//                var redComposition = GetWaveComposition(state, TeamSide.Red, lane.Lane);
//                SpawnMinions(state, TeamSide.Blue, lane, blueComposition);
//                SpawnMinions(state, TeamSide.Red, lane, redComposition);
//            }

//            AddEvent(state.Time, SimulationEventType.MinionsSpawned, TeamSide.None, MatchZone.None, Vector2.zero, Vector2.zero, $"Wave {state.WaveNumber} spawned with 3 melee and 3 caster minions. Siege minions spawn every third wave; super minions spawn in lanes with destroyed inhibitors.");
//            state.WaveNumber++;
//        }

//        private void SpawnMinions(MatchState state, TeamSide side, LaneState lane, MinionWaveComposition composition)
//        {
//            SpawnMinionsOfType(state, side, lane, MinionType.Melee, composition.Melee);
//            SpawnMinionsOfType(state, side, lane, MinionType.Caster, composition.Caster);
//            SpawnMinionsOfType(state, side, lane, MinionType.Siege, composition.Siege);
//            SpawnMinionsOfType(state, side, lane, MinionType.Super, composition.Super);
//        }

//        private void SpawnMinionsOfType(MatchState state, TeamSide side, LaneState lane, MinionType type, int count)
//        {
//            for (var i = 0; i < count; i++)
//            {
//                var minion = CreateMinion(state.WaveNumber, side, lane, type, i);
//                state.Minions.Add(minion);
//                AddEvent(state.Time, SimulationEventType.MinionSpawned, side, lane.Zone, minion.Position, minion.Position, $"{minion.Id} spawned.", minion.Id);
//            }
//        }

//        private MinionUnit CreateMinion(int waveNumber, TeamSide side, LaneState lane, MinionType type, int index)
//        {
//            var path = map.GetLanePath(lane.Lane);
//            var baseProgress = side == TeamSide.Blue ? 0f : 1f;
//            var direction = side == TeamSide.Blue ? 1f : -1f;
//            var formationOffset = GetMinionFormationOffset(type, index);
//            var progress = baseProgress;
//            var position = GetLaneSpawn(side, lane.Lane);

//            if (path != null && path.GetLength() > 0.0001f)
//            {
//                progress = Mathf.Clamp01(baseProgress + direction * formationOffset / path.GetLength());
//                position = map.Bounds.Clamp(path.GetPointAtProgress(progress));
//            }
//            else
//            {
//                position += GetLaneHoldOffset(side).normalized * formationOffset;
//                position = map.Bounds.Clamp(position);
//            }

//            return new MinionUnit
//            {
//                Id = $"minion:{waveNumber}:{side}:{lane.Lane}:{type}:{index}",
//                WaveNumber = waveNumber,
//                Side = side,
//                Lane = lane.Lane,
//                Type = type,
//                Position = position,
//                PathProgress = progress,
//                Health = GetMinionHealth(type),
//                Alive = true,
//                Zone = lane.Zone,
//                LastMoveEventTime = -LOG_MINION_MOVEMENT_INTERVAL,
//            };
//        }

//        private MinionWaveComposition GetWaveComposition(MatchState state, TeamSide side, Lane lane)
//        {
//            var composition = new MinionWaveComposition
//            {
//                Melee = 3,
//                Caster = 3,
//                Siege = state.WaveNumber % 3 == 0 ? 1 : 0,
//                Super = IsStructureAlive(state, GetOpponent(side), lane, StructureType.InhibitorTower) ? 0 : 1,
//            };

//            return composition;
//        }

//        private float GetMinionFormationOffset(MinionType type, int index)
//        {
//            switch (type)
//            {
//                case MinionType.Melee:
//                    return 0.25f + index * 0.35f;
//                case MinionType.Caster:
//                    return 1.45f + index * 0.35f;
//                case MinionType.Siege:
//                    return 2.65f + index * 0.35f;
//                case MinionType.Super:
//                    return 3.05f + index * 0.35f;
//                default:
//                    return index * 0.35f;
//            }
//        }

//        private float GetMinionHealth(MinionType type)
//        {
//            switch (type)
//            {
//                case MinionType.Melee:
//                    return 12f;
//                case MinionType.Caster:
//                    return 8f;
//                case MinionType.Siege:
//                    return 24f;
//                case MinionType.Super:
//                    return 42f;
//                default:
//                    return 8f;
//            }
//        }

//        private float GetMinionDamage(MinionUnit minion)
//        {
//            return GetMinionDamage(minion.Type);
//        }

//        private float GetMinionDamage(MinionType type)
//        {
//            switch (type)
//            {
//                case MinionType.Melee:
//                    return 0.7f;
//                case MinionType.Caster:
//                    return 0.55f;
//                case MinionType.Siege:
//                    return 1.8f;
//                case MinionType.Super:
//                    return 3.2f;
//                default:
//                    return 0.55f;
//            }
//        }

//        private void LogUnitPositions(MatchState state)
//        {
//            foreach (var unit in state.AllChampions.Where(unit => unit.Alive))
//            {
//                AddEvent(state.Time, SimulationEventType.UnitMoved, unit.Side, unit.Zone, unit.Position, unit.Destination, $"{unit.DisplayName} at {unit.Position} moving toward {unit.Intention}.", unit.Id);
//            }
//        }

//        private void ForceFinish(MatchState state)
//        {
//            var bluePower = state.Blue.Champions.Where(unit => unit.Alive).Sum(GetParticipantPower) + state.Blue.TeamGold / 200f + state.Blue.Objectives * 12f;
//            var redPower = state.Red.Champions.Where(unit => unit.Alive).Sum(GetParticipantPower) + state.Red.TeamGold / 200f + state.Red.Objectives * 12f;
//            state.Winner = bluePower >= redPower ? TeamSide.Blue : TeamSide.Red;
//            state.Time = MATCH_LIMIT;
//            AddEvent(state.Time, SimulationEventType.NexusDestroyed, state.Winner, GetEnemyBase(state.Winner), GetEnemyBasePosition(GetOpponent(state.Winner)), Vector2.zero, $"{state.Winner} won the final base fight and destroyed the Nexus.");
//        }

//        private TeamState CreateTeamState(TeamSide side, Participant[] participants)
//        {
//            var team = new TeamState { Side = side };
//            team.Champions = participants.Select(participant => new ChampionUnit
//            {
//                Team = team,
//                Side = side,
//                Participant = participant,
//                ChampionMastery = participant.Player.GetChampionMastery(participant.Champion.Name),
//                RoleMastery = participant.Player.GetRoleMastery(participant.Role),
//                Id = $"{side}:{participant.Player.Name}:{participant.Champion.Name}",
//                Position = GetBasePosition(side),
//                Destination = GetLaneAnchor(side, participant.Role),
//                Health = 100f,
//                Mana = 100f,
//                Alive = true,
//                Level = 1,
//                Zone = GetZone(GetBasePosition(side)),
//            }).ToList();

//            return team;
//        }

//        private LaneState[] CreateLanes()
//        {
//            return new[]
//            {
//                new LaneState { Lane = Lane.Top, Zone = MatchZone.TopLane },
//                new LaneState { Lane = Lane.Mid, Zone = MatchZone.MidLane },
//                new LaneState { Lane = Lane.Bot, Zone = MatchZone.BotLane },
//            };
//        }

//        private List<ObjectiveState> CreateObjectives()
//        {
//            return map.Objectives.Select(definition => new ObjectiveState
//            {
//                Name = definition.Name,
//                SpawnTime = definition.SpawnTime,
//                Position = definition.Position,
//                Health = definition.Health,
//                GoldValue = definition.GoldValue,
//                Zone = definition.Zone,
//            }).ToList();
//        }

//        private void LogMapSetup(MatchState state)
//        {
//            AddEvent(0f, SimulationEventType.StructureSpawned, TeamSide.None, MatchZone.None, map.Bounds.Min, map.Bounds.Max, $"Map bounds set to min {map.Bounds.Min}, max {map.Bounds.Max}.", "Map Bounds");

//            foreach (var path in map.Paths)
//            {
//                if (path.Points == null || path.Points.Length < 2)
//                {
//                    continue;
//                }

//                for (var i = 0; i < path.Points.Length - 1; i++)
//                {
//                    AddEvent(0f, SimulationEventType.MapPath, TeamSide.None, path.Zone, path.Points[i], path.Points[i + 1], $"{path.Name} segment {i + 1}.", path.Name);
//                }
//            }

//            foreach (var structure in state.Structures)
//            {
//                AddEvent(0f, SimulationEventType.StructureSpawned, structure.Side, structure.Zone, structure.Position, structure.Position, $"{structure.Name} active ({structure.Type}).", structure.Name);
//            }

//            foreach (var camp in state.JungleCamps)
//            {
//                AddEvent(0f, SimulationEventType.JungleCampSpawned, camp.Side, GetZone(camp.Position), camp.Position, camp.Position, $"{camp.Name} active ({camp.Type}).", camp.Name);
//            }
//        }

//        private List<StructureState> CreateStructures()
//        {
//            return map.Structures.Select(definition => new StructureState
//            {
//                Name = definition.Name,
//                Side = definition.Side,
//                Type = definition.Type,
//                Lane = definition.Lane,
//                Position = definition.Position,
//                Zone = definition.Zone,
//                Health = definition.Health,
//                MaxHealth = definition.Health,
//                Alive = true,
//            }).ToList();
//        }

//        private List<JungleCampState> CreateJungleCamps()
//        {
//            return map.JungleCamps.Select(definition => new JungleCampState
//            {
//                Name = definition.Name,
//                Side = definition.Side,
//                Type = definition.Type,
//                Position = definition.Position,
//                Health = definition.Health,
//                MaxHealth = definition.Health,
//                GoldValue = definition.GoldValue,
//                ExperienceValue = definition.ExperienceValue,
//                RespawnDelay = definition.RespawnDelay,
//                Alive = true,
//            }).ToList();
//        }

//        private TeamState GetTeam(MatchState state, TeamSide side)
//        {
//            return side == TeamSide.Blue ? state.Blue : state.Red;
//        }

//        private TeamState GetEnemyTeam(MatchState state, TeamSide side)
//        {
//            return GetTeam(state, GetOpponent(side));
//        }

//        private ChampionUnit GetClosestEnemyChampion(MatchState state, ChampionUnit unit)
//        {
//            return GetEnemyTeam(state, unit.Side).Champions
//                .Where(enemy => enemy.Alive)
//                .OrderBy(enemy => Vector2.Distance(unit.Position, enemy.Position))
//                .FirstOrDefault();
//        }

//        private MinionGroup GetClosestEnemyMinionGroup(MatchState state, ChampionUnit unit)
//        {
//            return state.Minions
//                .Where(minion => minion.Alive && minion.Side != unit.Side)
//                .GroupBy(minion => new { minion.Side, minion.Lane, minion.WaveNumber })
//                .Select(group => CreateMinionGroup(group))
//                .OrderBy(group => Vector2.Distance(unit.Position, group.Position))
//                .FirstOrDefault();
//        }

//        private MinionUnit GetBestLastHitTarget(MatchState state, ChampionUnit unit)
//        {
//            return state.Minions
//                .Where(minion => minion.Alive && minion.Side != unit.Side)
//                .Where(minion => Vector2.Distance(unit.Position, minion.Position) <= GetBasicAttackRange(unit))
//                .OrderBy(minion => minion.Health)
//                .ThenBy(minion => Vector2.Distance(unit.Position, minion.Position))
//                .FirstOrDefault();
//        }

//        private MinionGroup CreateMinionGroup(IEnumerable<MinionUnit> minions)
//        {
//            var group = minions.ToArray();
//            var first = group[0];
//            return new MinionGroup
//            {
//                Side = first.Side,
//                Lane = first.Lane,
//                WaveNumber = first.WaveNumber,
//                Position = group.Aggregate(Vector2.zero, (sum, minion) => sum + minion.Position) / group.Length,
//            };
//        }

//        private bool ShouldLogMinionMovement(MatchState state, MinionUnit minion)
//        {
//            return state.Time - minion.LastMoveEventTime >= LOG_MINION_MOVEMENT_INTERVAL;
//        }

//        private void KillMinion(MatchState state, string killerId, TeamSide killerSide, MinionUnit minion, string description)
//        {
//            if (!minion.Alive)
//            {
//                return;
//            }

//            minion.Alive = false;
//            minion.Health = 0f;
//            AddEvent(state.Time, SimulationEventType.MinionKilled, killerSide, minion.Zone, minion.Position, minion.Position, description, killerId, minion.Id);
//        }

//        private JungleCampState GetClosestAliveCamp(MatchState state, ChampionUnit unit)
//        {
//            return state.JungleCamps
//                .Where(camp => camp.Alive && (camp.Side == unit.Side || camp.Side == TeamSide.None))
//                .OrderBy(camp => Vector2.Distance(unit.Position, camp.Position))
//                .FirstOrDefault();
//        }

//        private ObjectiveState GetActiveObjective(MatchState state)
//        {
//            return state.Objectives.FirstOrDefault(objective => objective.Spawned && !objective.Taken)
//                ?? state.Objectives.FirstOrDefault(objective => !objective.Taken);
//        }

//        private bool ShouldGroupForObjective(MatchState state, ChampionUnit unit)
//        {
//            var objective = GetActiveObjective(state);
//            if (objective == null || objective.Taken)
//            {
//                return false;
//            }

//            var timeToSpawn = objective.SpawnTime - state.Time;
//            if (timeToSpawn > 18f || timeToSpawn < -35f)
//            {
//                return false;
//            }

//            var callQuality = Average(unit.Performance.Teamplay.Calls, unit.Performance.Teamplay.Communication, unit.Performance.GameSense.Observation);
//            var egoPenalty = unit.Performance.Mental.Ego * 0.25f;
//            return callQuality - egoPenalty + Roll(-12f, 12f) > 42f;
//        }

//        private void SetDestination(ChampionUnit unit, Vector2 destination, string intention)
//        {
//            unit.Destination = destination;
//            unit.Intention = intention;
//        }

//        private float GetParticipantPower(ChampionUnit unit)
//        {
//            var stats = unit.Participant.Champion.Stats;
//            return unit.Level * 2f
//                + unit.Health / 8f
//                + unit.Gold / 160f
//                + stats.AttackDamage / 10f
//                + stats.AttackSpeed * 4f
//                + Average(unit.ChampionMastery, unit.RoleMastery, unit.Performance.Mechanics.Precision, unit.Performance.GameSense.Positioning, unit.Performance.Teamplay.Coordination) * 0.16f;
//        }

//        private float GetMoveSpeed(ChampionUnit unit)
//        {
//            return 3.1f + unit.Participant.Champion.Stats.MoveSpeed / 220f + unit.Performance.Mechanics.APM / 180f;
//        }

//        private float GetBasicAttackRange(ChampionUnit unit)
//        {
//            return Math.Max(1.5f, unit.Participant.Champion.Stats.Range / 1005f);
//        }

//        private float GetSkillShotRange(ChampionUnit unit)
//        {
//            return Math.Max(5.5f, unit.Participant.Champion.Stats.Range / 70f);
//        }

//        private float GetThreatRange(ChampionUnit unit)
//        {
//            return Math.Max(GetBasicAttackRange(unit), GetSkillShotRange(unit)) + 1.5f;
//        }

//        private Vector2 GetBasePosition(TeamSide side)
//        {
//            return map.GetBasePosition(side);
//        }

//        private Vector2 GetEnemyBasePosition(TeamSide side)
//        {
//            return map.GetEnemyBasePosition(side);
//        }

//        private Vector2 GetLaneSpawn(TeamSide side, Lane lane)
//        {
//            return map.GetLaneSpawn(side, lane);
//        }

//        private Vector2 GetLaneAnchor(TeamSide side, Role role)
//        {
//            return map.GetRoleAnchor(side, role);
//        }

//        private Vector2 GetLaneHoldOffset(TeamSide side)
//        {
//            return map.GetLaneHoldOffset(side);
//        }

//        private Vector2 GetTeamOffset(TeamSide side)
//        {
//            return map.GetTeamOffset(side);
//        }

//        private Role GetLaneCarryRole(Lane lane)
//        {
//            switch (lane)
//            {
//                case Lane.Top:
//                    return Role.Top;
//                case Lane.Mid:
//                    return Role.Mid;
//                case Lane.Bot:
//                    return Role.Bot;
//                default:
//                    return Role.Mid;
//            }
//        }

//        private bool TryGetAssignedLane(Role role, out Lane lane)
//        {
//            switch (role)
//            {
//                case Role.Top:
//                    lane = Lane.Top;
//                    return true;
//                case Role.Mid:
//                    lane = Lane.Mid;
//                    return true;
//                case Role.Bot:
//                case Role.Support:
//                    lane = Lane.Bot;
//                    return true;
//                default:
//                    lane = Lane.Mid;
//                    return false;
//            }
//        }

//        private bool IsRoleInLane(Role role, Lane lane)
//        {
//            return lane == Lane.Top && role == Role.Top
//                || lane == Lane.Mid && role == Role.Mid
//                || lane == Lane.Bot && (role == Role.Bot || role == Role.Support);
//        }

//        private MatchZone GetZone(Vector2 position)
//        {
//            return map.GetZone(position);
//        }

//        private MatchZone GetEnemyBase(TeamSide side)
//        {
//            return side == TeamSide.Blue ? MatchZone.RedBase : MatchZone.BlueBase;
//        }

//        private TeamSide GetOpponent(TeamSide side)
//        {
//            return side == TeamSide.Blue ? TeamSide.Red : TeamSide.Blue;
//        }

//        private bool IsInterval(float time, float interval)
//        {
//            return time > 0f && Math.Abs(time % interval) < TICK_LENGTH * 0.5f;
//        }

//        private bool Chance(float chance)
//        {
//            return random.NextDouble() <= chance;
//        }

//        private float Roll(float min, float max)
//        {
//            return min + (float)random.NextDouble() * (max - min);
//        }

//        private float Clamp(float value, float min, float max)
//        {
//            return Math.Max(min, Math.Min(max, value));
//        }

//        private float Average(params float[] values)
//        {
//            return values.Sum() / values.Length;
//        }

//        private string FormatTime(float time)
//        {
//            var span = TimeSpan.FromSeconds(Math.Max(0f, time));
//            return $"{(int)span.TotalMinutes:00}:{span.Seconds:00}";
//        }

//        private void AddEvent(float time, SimulationEventType type, TeamSide team, MatchZone zone, Vector2 position, Vector2 targetPosition, string description, string actor = "", string target = "")
//        {
//            events.Add(new SimulationEvent
//            {
//                Time = time,
//                Type = type,
//                Team = team,
//                Zone = zone,
//                Position = position,
//                TargetPosition = targetPosition,
//                Actor = actor,
//                Target = target,
//                Description = description,
//            });
//        }

//        private class MatchState
//        {
//            public Battle Battle;
//            public TeamState Blue;
//            public TeamState Red;
//            public LaneState[] Lanes;
//            public List<MinionUnit> Minions = new List<MinionUnit>();
//            public List<SkillShot> Projectiles = new List<SkillShot>();
//            public List<ObjectiveState> Objectives = new List<ObjectiveState>();
//            public List<JungleCampState> JungleCamps = new List<JungleCampState>();
//            public List<StructureState> Structures = new List<StructureState>();
//            public bool MinionsSpawned;
//            public int WaveNumber = 1;
//            public float Time;
//            public TeamSide Winner;

//            public IEnumerable<ChampionUnit> AllChampions => Blue.Champions.Concat(Red.Champions);
//        }

//        private class TeamState
//        {
//            public TeamSide Side;
//            public List<ChampionUnit> Champions = new List<ChampionUnit>();
//            public int TeamGold;
//            public int Objectives;
//        }

//        private class ChampionUnit
//        {
//            public TeamState Team;
//            public string Id;
//            public TeamSide Side;
//            public Participant Participant;
//            public float ChampionMastery;
//            public float RoleMastery;
//            public int Level;
//            public int Experience;
//            public float Health;
//            public float Mana;
//            public int Gold;
//            public int Kills;
//            public int Deaths;
//            public int CreepScore;
//            public bool Alive;
//            public float RespawnTime;
//            public Vector2 Position;
//            public Vector2 Destination;
//            public Vector2 Velocity;
//            public MatchZone Zone;
//            public string Intention;
//            public float BasicAttackTimer;
//            public float SkillShotTimer;
//            public float LastHitTimer;
//            public ChampionUnit LastDamagedBy;

//            public PlayerPerformance Performance => Participant.Player.Performance;
//            public string DisplayName => $"{Participant.Name} ({Participant.Champion.Name})";
//        }

//        private class LaneState
//        {
//            public Lane Lane;
//            public MatchZone Zone;
//        }

//        private enum MinionType
//        {
//            Melee,
//            Caster,
//            Siege,
//            Super,
//        }

//        private class MinionUnit
//        {
//            public string Id;
//            public int WaveNumber;
//            public TeamSide Side;
//            public Lane Lane;
//            public MinionType Type;
//            public Vector2 Position;
//            public float PathProgress;
//            public float Health;
//            public bool Alive;
//            public MatchZone Zone;
//            public float AttackTimer;
//            public string TargetId;
//            public float LastMoveEventTime;
//        }

//        private class MinionGroup
//        {
//            public TeamSide Side;
//            public Lane Lane;
//            public int WaveNumber;
//            public Vector2 Position;
//        }

//        private class SkillShot
//        {
//            public ChampionUnit Caster;
//            public TeamSide Side;
//            public Vector2 Position;
//            public Vector2 Direction;
//            public float Speed;
//            public float Radius;
//            public float RemainingDistance;
//            public float Damage;
//            public bool Active = true;
//        }

//        private class ObjectiveState
//        {
//            public string Name;
//            public float SpawnTime;
//            public Vector2 Position;
//            public float Health;
//            public int GoldValue;
//            public MatchZone Zone;
//            public bool Spawned;
//            public bool Taken;
//        }

//        private class JungleCampState
//        {
//            public string Name;
//            public TeamSide Side;
//            public JungleCampType Type;
//            public Vector2 Position;
//            public float Health;
//            public float MaxHealth;
//            public int GoldValue;
//            public int ExperienceValue;
//            public float RespawnTime;
//            public float RespawnDelay;
//            public bool Alive;
//        }

//        private class StructureState
//        {
//            public string Name;
//            public TeamSide Side;
//            public StructureType Type;
//            public Lane Lane;
//            public Vector2 Position;
//            public MatchZone Zone;
//            public float Health;
//            public float MaxHealth;
//            public bool Alive = true;
//            public float RespawnTime;
//            public float AttackTimer;

//            public bool IsTower => Type == StructureType.OuterTower
//                || Type == StructureType.InnerTower
//                || Type == StructureType.InhibitorTower;
//                //|| Type == StructureType.NexusTower;
//        }
//    }
//}
