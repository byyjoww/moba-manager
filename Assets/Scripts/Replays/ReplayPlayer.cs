using Manager.Simulations;
using SLS.Core.Logging;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Manager.Replays
{
    public class ReplayPlayer
    {
        private class VisualEntity
        {
            public GameObject Root;
            public SpriteRenderer Renderer;
            public TMP_Text Label;
        }

        [System.Serializable]
        public class Config
        {
            public float playbackSpeed = 1f;
            public float scale = 1f;
            public float fontSize = 1.5f;
            public Transform root = default;
        }

        private IUnityLogger logger = default;
        private Config config = default;
        private Dictionary<string, VisualEntity> entities = default;
        private Coroutine playbackRoutine = default;
        private MonoBehaviour monobehaviour = default;

        public int FrameIndex { get; private set; }
        public float FrameTime { get; private set; }        

        public ReplayPlayer(IUnityLogger logger, MonoBehaviour monobehaviour, Config config)
        {
            this.logger = new UnityLoggerWrapper(logger);
            this.monobehaviour = monobehaviour;
            this.config = config;
            entities = new Dictionary<string, VisualEntity>();
        }

        public void Play(Simulation simulation)
        {
            playbackRoutine = monobehaviour.StartCoroutine(PlayRoutine(simulation));
        }

        public void Stop()
        {
            logger.LogInfo("Replay Stopped");

            if (playbackRoutine != null)
            {
                monobehaviour.StopCoroutine(playbackRoutine);
                playbackRoutine = null;
            }

            Clear();
        }

        public void Clear()
        {
            foreach (var obj in entities.Values)
            {
                if (obj != null)
                {
                    GameObject.Destroy(obj.Root);
                }
            }

            entities.Clear();
        }

        private IEnumerator PlayRoutine(Simulation simulation)
        {
            if (simulation.Events == null || simulation.Events.Count == 0)
            {
                yield break;
            }

            var events = simulation.Events.OrderBy(matchEvent => matchEvent.Time).ToArray();
            var eventIndex = 0;
            var replayTime = 0f;

            logger.LogInfo("Replay Started");

            while (eventIndex < events.Length)
            {
                replayTime += Time.deltaTime * config.playbackSpeed;
                // UpdateTokenMovement(replayTime);

                while (eventIndex < events.Length && events[eventIndex].Time <= replayTime)
                {
                    var frame = events[eventIndex];
                    ExecuteFrame(frame, replayTime);
                    FrameIndex = eventIndex;
                    FrameTime = frame.Time;
                    // logger.LogInfo(frame.Description);
                    eventIndex++;
                }

                yield return null;
            }

            logger.LogInfo("Replay Finished");
        }

        private void ExecuteFrame(ISimulationFrame frame, float t)
        {
            if (frame is EntitySpawnedSimulationFrame spawn)
            {
                var entity = GetOrCreateEntity(spawn.Entity);
                entity.Root.transform.position = new Vector3(spawn.Position.x, spawn.Position.y, 0f);
            }

            if (frame is EntityMovedSimulationFrame move)
            {
                var entity = GetOrCreateEntity(move.Entity);
                entity.Root.transform.position = new Vector3(move.Position.x, move.Position.y, 0f);
            }
        }

        private VisualEntity GetOrCreateEntity(string id)
        {
            if (entities.TryGetValue(id, out var entity))
            {
                return entity;
            }

            var root = new GameObject(id);
            if (config.root != null) { root.transform.SetParent(config.root); }            
            root.transform.localScale = Vector3.one * config.scale;

            var renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateCircleSprite();
            renderer.color = Color.black;
            renderer.sortingLayerID = SortingLayer.NameToID("Units");

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(root.transform);
            labelObject.transform.localPosition = new Vector3(0f, 0.8f, 0f);

            var text = labelObject.AddComponent<TextMeshPro>();
            text.text = id.Split("_").FirstOrDefault();
            text.fontSize = config.fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.black;
            text.sortingLayerID = SortingLayer.NameToID("UI");
            text.textWrappingMode = TextWrappingModes.Normal;

            entity = new VisualEntity
            {
                Root = root,
                Renderer = renderer,
                Label = text
            };

            entities[id] = entity;
            return entity;
        }

        private Sprite CreateCircleSprite()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            var radius = size * 0.46f;

            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var distance = Vector2.Distance(new Vector2(x, y), center);
                    var alpha = distance <= radius ? 1f : 0f;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
