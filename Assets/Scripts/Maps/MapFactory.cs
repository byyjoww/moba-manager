using Manager.Battles;
using Pathfinding;
using SLS.Core.Logging;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.Tilemaps;

namespace Manager.Maps
{
    public class MapFactory : MonoBehaviour, IMapDataFactory
    {
        [System.Serializable]
        internal struct TeamStructureData
        {
            public TileBase nexus;
            public TileBase inhibTop;
            public TileBase inhibMid;
            public TileBase inhibBot;
            public TileBase innerTop;
            public TileBase innerMid;
            public TileBase innerBot;
            public TileBase outerTop;
            public TileBase outerMid;
            public TileBase outerBot;
        }

        [System.Serializable]
        internal struct TeamJungleData
        {
            public TileBase jungle1;
            public TileBase jungle2;
            public TileBase jungle3;
            public TileBase jungle4;
            public TileBase jungle5;
            public TileBase jungle6;
        }

        public const int TAG_GROUND = 0;
        public const int TAG_LANE_TOP = 1;
        public const int TAG_LANE_MID = 2;
        public const int TAG_LANE_BOT = 3;

        [SerializeField] private LogLevel logLevel = default;
        [SerializeField] private AstarPath astar = default;

        [Header("Tilemaps")]
        [SerializeField] private Tilemap ground = default;
        [SerializeField] private Tilemap walls = default;
        [SerializeField] private Tilemap lanes = default;
        [SerializeField] private Tilemap functional = default;

        [Header("Common")]
        [SerializeField] private TileBase wall;
        [SerializeField] private TileBase grass;
        [SerializeField] private TileBase laneTop;
        [SerializeField] private TileBase laneMid;
        [SerializeField] private TileBase laneBot;

        [Header("Red Team")]
        [SerializeField] private TeamStructureData redStructures = default;
        [SerializeField] private TeamJungleData redJungle = default;

        [Header("Blue Team")]
        [SerializeField] private TeamStructureData blueStructures = default;
        [SerializeField] private TeamJungleData blueJungle = default;

        [Header("Objectives")]
        [SerializeField] private TileBase baron = default;
        [SerializeField] private TileBase dragon = default;

        private IUnityLogger logger = default;

        [ContextMenu("Create Map")]
        public Map CreateMap()
        {
            logger ??= new UnityLogger(logLevel);

            astar.Scan();

            astar.data.gridGraph.GetNodes(node => {
                var gridNode = node as GridNodeBase;

                // if we have a ground tile by default this area is walkable
                node.Walkable = TryGetTileAtPosition(node.position, ground, out _);
                if (node.Walkable)
                {
                    node.Tag = TAG_GROUND;
                }

                if (TryGetTileAtPosition(node.position, walls, out var wallTile))
                {
                    node.Walkable = wallTile != wall;
                }
                
                if (TryGetTileAtPosition(node.position, lanes, out TileBase laneTile))
                {
                    if (laneTile == laneTop)
                    {
                        node.Tag = TAG_LANE_TOP;
                    }

                    if (laneTile == laneMid)
                    {
                        node.Tag = TAG_LANE_MID;
                    }

                    if (laneTile == laneBot)
                    {
                        node.Tag = TAG_LANE_BOT;
                    }
                }
            });
            
            astar.FlushGraphUpdates();

            var map = new Map
            {
                BlueStructures = new TeamStructures
                {
                    Nexus = new Nexus
                    {
                        Name = "Nexus (Blue)",
                        Health = 1000,
                        Position = GetTilesOfType(functional, blueStructures.nexus).FirstOrDefault(),
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 10,
                        AttackInterval = 2f,
                        AttackRange = 3f,
                        HitDelay = 0.5f,
                    },
                    Top = new TeamTowers
                    {
                        Inhib = new Tower
                        {
                            Name = "Inhib Top (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.inhibTop).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(0),
                        },
                        Inner = new Tower
                        {
                            Name = "Inner Top (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.innerTop).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(0),
                        },
                        Outer = new Tower
                        {
                            Name = "Outer Top (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.outerTop).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(0),
                        },
                    },
                    Mid = new TeamTowers
                    {
                        Inhib = new Tower
                        {
                            Name = "Inhib Mid (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.inhibMid).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(1),
                        },
                        Inner = new Tower
                        {
                            Name = "Inner Mid (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.innerMid).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(1),
                        },
                        Outer = new Tower
                        {
                            Name = "Outer Mid (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.outerMid).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(1),
                        },
                    },
                    Bot = new TeamTowers
                    {
                        Inhib = new Tower
                        {
                            Name = "Inhib Bot (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.inhibBot).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(2),
                        },
                        Inner = new Tower
                        {
                            Name = "Inner Bot (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.innerBot).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(2),
                        },
                        Outer = new Tower
                        {
                            Name = "Outer Bot (Blue)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, blueStructures.outerBot).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(2),
                        },
                    },
                },
                RedStructures = new TeamStructures
                {
                    Nexus = new Nexus
                    {
                        Name = "Nexus (Red)",
                        Health = 1000,
                        Position = GetTilesOfType(functional, redStructures.nexus).FirstOrDefault(),
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 10,
                        AttackInterval = 2f,
                        AttackRange = 3f,
                        HitDelay = 0.5f,
                    },
                    Top = new TeamTowers
                    {
                        Inhib = new Tower
                        {
                            Name = "Inhib Top (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.inhibTop).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(0),
                        },
                        Inner = new Tower
                        {
                            Name = "Inner Top (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.innerTop).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(0),
                        },
                        Outer = new Tower
                        {
                            Name = "Outer Top (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.outerTop).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(0),
                        },
                    },
                    Mid = new TeamTowers
                    {
                        Inhib = new Tower
                        {
                            Name = "Inhib Mid (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.inhibMid).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(1),
                        },
                        Inner = new Tower
                        {
                            Name = "Inner Mid (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.innerMid).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(1),
                        },
                        Outer = new Tower
                        {
                            Name = "Outer Mid (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.outerMid).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(1),
                        },
                    },
                    Bot = new TeamTowers
                    {
                        Inhib = new Tower
                        {
                            Name = "Inhib Bot (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.inhibBot).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(2),
                        },
                        Inner = new Tower
                        {
                            Name = "Inner Bot (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.innerBot).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(2),
                        },
                        Outer = new Tower
                        {
                            Name = "Outer Bot (Red)",
                            Health = 100,
                            Armor = 0,
                            MagicResist = 0,
                            Damage = 10,
                            AttackInterval = 2f,
                            AttackRange = 3f,
                            HitDelay = 0.5f,
                            Position = GetTilesOfType(functional, redStructures.outerBot).OrderBy(pos => pos.x).ThenBy(pos => pos.y).ElementAt(2),
                        },
                    },
                },
                BlueJungle = new TeamJungle
                {
                    Jungle1 = new MonsterCamp
                    {
                        Name = "Jungle 1 (Blue)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, blueJungle.jungle1).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle2 = new MonsterCamp
                    {
                        Name = "Jungle 2 (Blue)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, blueJungle.jungle2).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle3 = new MonsterCamp
                    {
                        Name = "Jungle 3 (Blue)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, blueJungle.jungle3).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle4 = new MonsterCamp
                    {
                        Name = "Jungle 4 (Blue)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, blueJungle.jungle4).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle5 = new MonsterCamp
                    {
                        Name = "Jungle 5 (Blue)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, blueJungle.jungle5).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle6 = new MonsterCamp
                    {
                        Name = "Jungle 6 (Blue)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, blueJungle.jungle6).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                },
                RedJungle = new TeamJungle
                {
                    Jungle1 = new MonsterCamp
                    {
                        Name = "Jungle 1 (Red)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, redJungle.jungle1).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle2 = new MonsterCamp
                    {
                        Name = "Jungle 2 (Red)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, redJungle.jungle2).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle3 = new MonsterCamp
                    {
                        Name = "Jungle 3 (Red)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, redJungle.jungle3).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle4 = new MonsterCamp
                    {
                        Name = "Jungle 4 (Red)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, redJungle.jungle4).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle5 = new MonsterCamp
                    {
                        Name = "Jungle 5 (Red)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, redJungle.jungle5).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                    Jungle6 = new MonsterCamp
                    {
                        Name = "Jungle 6 (Red)",
                        Health = 50,
                        Armor = 0,
                        MagicResist = 0,
                        Damage = 5,
                        AttackInterval = 1f,
                        AttackRange = 1f,
                        HitDelay = 0.1f,
                        Position = GetTilesOfType(functional, redJungle.jungle6).FirstOrDefault(),
                        RespawnTime = 60f,
                        SpawnDelay = 10f,
                    },
                },
                Baron = new MonsterCamp
                {
                    Name = "Baron",
                    Health = 500,
                    Armor = 0,
                    MagicResist = 0,
                    Damage = 15,
                    AttackInterval = 1f,
                    AttackRange = 1f,
                    HitDelay = 0.1f,
                    Position = GetTilesOfType(functional, baron).FirstOrDefault(),
                    RespawnTime = 180f,
                    SpawnDelay = 320f,
                },
                Dragon = new MonsterCamp
                {
                    Name = "Dragon",
                    Health = 500,
                    Armor = 0,
                    MagicResist = 0,
                    Damage = 15,
                    AttackInterval = 1f,
                    AttackRange = 1f,
                    HitDelay = 0.1f,
                    Position = GetTilesOfType(functional, dragon).FirstOrDefault(),
                    RespawnTime = 180f,
                    SpawnDelay = 120f,
                },
                Paths = new Dictionary<TeamSide, Dictionary<Lane, ABPath>>(),
            };

            map.Paths.Add(TeamSide.Red, new Dictionary<Lane, ABPath>()
            {
                { Lane.Top, ConstructMinionPath(map.RedStructures.Nexus.Position, map.BlueStructures.Nexus.Position, Lane.Top) },
                { Lane.Mid, ConstructMinionPath(map.RedStructures.Nexus.Position, map.BlueStructures.Nexus.Position, Lane.Mid) },
                { Lane.Bot, ConstructMinionPath(map.RedStructures.Nexus.Position, map.BlueStructures.Nexus.Position, Lane.Bot) },
            });

            map.Paths.Add(TeamSide.Blue, new Dictionary<Lane, ABPath>()
            {
                { Lane.Top, ConstructMinionPath(map.BlueStructures.Nexus.Position, map.RedStructures.Nexus.Position, Lane.Top) },
                { Lane.Mid, ConstructMinionPath(map.BlueStructures.Nexus.Position, map.RedStructures.Nexus.Position, Lane.Mid) },
                { Lane.Bot, ConstructMinionPath(map.BlueStructures.Nexus.Position, map.RedStructures.Nexus.Position, Lane.Bot) },
            });

            return map;
        }

        private ABPath ConstructMinionPath(Vector2 start, Vector2 end, Lane lane)
        {
            var path = ABPath.Construct(start, end);

            path.traversalConstraint.tags =
                (1 << TAG_GROUND) |
                (1 << TAG_LANE_TOP) |
                (1 << TAG_LANE_MID) |
                (1 << TAG_LANE_BOT);

            path.traversalCosts.tagEntryCosts = new uint[32];
            path.traversalCosts.tagEntryCosts[TAG_GROUND] = 1000u;
            path.traversalCosts.tagEntryCosts[TAG_LANE_TOP] = (lane == Lane.Top) ? 0u : 1000u;
            path.traversalCosts.tagEntryCosts[TAG_LANE_MID] = (lane == Lane.Mid) ? 0u : 1000u;
            path.traversalCosts.tagEntryCosts[TAG_LANE_BOT] = (lane == Lane.Bot) ? 0u : 1000u;

            AstarPath.StartPath(path);
            path.BlockUntilCalculated();

            var s = AstarPath.active.GetNearest(start).node;
            var e = AstarPath.active.GetNearest(end).node;

            logger.LogDebug($"Start nearest: {(Vector3)s.position}, walkable={s.Walkable}, tag={s.Tag}");
            logger.LogDebug($"End nearest: {(Vector3)e.position}, walkable={e.Walkable}, tag={e.Tag}");
            logger.LogDebug($"Path ({start} > {end}): [{string.Join(",", path.vectorPath.Select(x => $"{x.ToString()}"))}]");

            return path;
        }

        private bool TryGetTileAtPosition(Int3 pos, Tilemap tilemap, out TileBase tile)
        {
            Vector3Int cell = tilemap.WorldToCell((Vector3)pos);
            tile = tilemap.GetTile(cell);
            return tile != null;
        }

        public List<Vector2> GetTilesOfType(Tilemap tilemap, TileBase targetTile)
        {
            var result = new List<Vector2>();

            foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.GetTile(cell) == targetTile)
                {
                    Vector3 world = tilemap.GetCellCenterWorld(cell);
                    result.Add(new Vector2(world.x, world.y));
                }
            }

            return result;
        }

        private void OnValidate()
        {
            astar ??= FindFirstObjectByType<AstarPath>();
        }
    }
}
