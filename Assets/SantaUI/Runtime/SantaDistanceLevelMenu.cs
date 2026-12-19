using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    // The viewport, controls and template are saved uGUI objects. Only the
    // visible rows and their overscan are instantiated as the list is opened.
    public sealed class SantaDistanceLevelMenu : MonoBehaviour
    {
        const int Columns = 3;
        const int RowCount = (SantaDistanceLevels.Count + Columns - 1) / Columns;
        [SerializeField] float rowHeight = 114;
        [SerializeField] float rowSpacing = 18;
        [SerializeField] float columnSpacing = 14;
        public ScrollRect scroll;
        public Button tileTemplate;
        public TMP_Text passedCount, currentTarget, goCaption, visibleRange;
        public Sprite passedTile, currentTile, lockedTile, check, play, locked;

        sealed class Tile
        {
            public RectTransform rect;
            public Button button;
            public SantaAction action;
            public TMP_Text number, target;
            public Image status;
            public int level, completed = -1;
        }

        readonly List<Tile> tiles = new List<Tile>();
        readonly string[] numbers = new string[SantaDistanceLevels.Count];
        readonly string[] targets = new string[SantaDistanceLevels.Count];
        static readonly Color32 Cream = new Color32(255, 240, 208, 255);
        static readonly Color32 Muted = new Color32(183, 215, 219, 255);
        static readonly Color32 Brown = new Color32(67, 34, 0, 255);
        int completed = -1;
        int firstVisible = -1, lastVisible = -1;
        float viewportHeight = -1;
        bool opened;
        bool atBottom;

        float Pitch => rowHeight + rowSpacing;
        int Current => Mathf.Min(SantaDistanceLevels.Count, completed + 1);
        public int PooledTileCount => tiles.Count;

        void OnEnable()
        {
            scroll.onValueChanged.AddListener(OnScroll);
            Open();
        }

        void OnDisable()
        {
            if (!scroll) return;
            scroll.onValueChanged.RemoveListener(OnScroll);
            scroll.StopMovement();
            opened = false;
        }

        public void Open()
        {
            opened = true;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != null) continue;
                numbers[i] = (i + 1).ToString();
                targets[i] = SantaDistanceLevels.Target(i + 1).ToString("N0") + " m";
            }
            scroll.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, RowCount * Pitch - rowSpacing);
            Canvas.ForceUpdateCanvases();
            Refresh();
            FocusCurrent();
        }

        public void Refresh()
        {
            int next = SantaDistanceLevels.Completed;
            if (completed != next)
            {
                completed = next;
                passedCount.text = completed.ToString("N0") + " / " + SantaDistanceLevels.Count + " passed";
                currentTarget.text = numbers[Current - 1] + " · " + targets[Current - 1];
                goCaption.text = "Go to level " + numbers[Current - 1];
            }
            if (opened) UpdateWindow();
        }

        public void FocusCurrent()
        {
            if (!opened) return;
            scroll.StopMovement();
            float maxOffset = Mathf.Max(0, scroll.content.rect.height - scroll.viewport.rect.height);
            float offset = Mathf.Min(maxOffset, ((Current - 1) / Columns) * Pitch);
            scroll.verticalNormalizedPosition = maxOffset > 0 ? 1 - offset / maxOffset : 1;
            UpdateWindow();
        }

        void LateUpdate()
        {
            if (opened && !Mathf.Approximately(viewportHeight, scroll.viewport.rect.height))
                UpdateWindow();
        }

        void OnScroll(Vector2 position)
        {
            if (opened) UpdateWindow();
        }

        void AddTile()
        {
            var button = Instantiate(tileTemplate, scroll.content, false);
            button.name = "PooledLevel" + (tiles.Count + 1);
            tiles.Add(new Tile {
                rect = (RectTransform)button.transform,
                button = button,
                action = button.GetComponent<SantaAction>(),
                number = button.transform.Find("Number").GetComponent<TMP_Text>(),
                target = button.transform.Find("Target").GetComponent<TMP_Text>(),
                status = button.transform.Find("StatusIcon").GetComponent<Image>()
            });
        }

        void UpdateWindow()
        {
            float height = scroll.viewport.rect.height;
            float maxOffset = Mathf.Max(0, scroll.content.rect.height - height);
            // Preserve the end of the continuous list if the safe area or
            // aspect ratio changes while the player is resting at its end.
            if (atBottom && viewportHeight > 0 && !Mathf.Approximately(viewportHeight, height))
            {
                scroll.StopMovement();
                scroll.content.anchoredPosition = new Vector2(0, maxOffset);
            }
            viewportHeight = height;
            float offset = Mathf.Clamp(scroll.content.anchoredPosition.y, 0, maxOffset);
            atBottom = maxOffset > 0 && maxOffset - offset < 1;
            int first = Mathf.Clamp(Mathf.FloorToInt(offset / Pitch), 0, RowCount - 1);
            int last = Mathf.Clamp(Mathf.CeilToInt((offset + viewportHeight) / Pitch) - 1, first, RowCount - 1);
            const int Overscan = 1;
            int startRow = Mathf.Max(0, first - Overscan);
            int endRow = Mathf.Min(RowCount - 1, last + Overscan);
            int needed = (Mathf.CeilToInt(viewportHeight / Pitch) + 1 + Overscan * 2) * Columns;
            needed = Mathf.Clamp(needed, Columns, RowCount * Columns);
            while (tiles.Count < needed) AddTile();

            int capacity = tiles.Count / Columns;
            for (int i = 0; i < tiles.Count; i++)
            {
                int row = startRow + (i / Columns - startRow % capacity + capacity) % capacity;
                int col = i % Columns;
                int level = row * Columns + col + 1;
                var tile = tiles[i];
                bool visible = row <= endRow && level <= SantaDistanceLevels.Count;
                if (visible) Bind(tile, level, row, col);
                if (tile.button.gameObject.activeSelf != visible)
                    tile.button.gameObject.SetActive(visible);
            }
            if (firstVisible != first || lastVisible != last)
            {
                firstVisible = first;
                lastVisible = last;
                visibleRange.text = "Levels " + (first * Columns + 1) + "–" +
                    Mathf.Min(SantaDistanceLevels.Count, (last + 1) * Columns) + " / " + SantaDistanceLevels.Count;
            }
        }

        void Bind(Tile tile, int level, int row, int col)
        {
            if (tile.level == level && tile.completed == completed) return;
            tile.level = level;
            tile.completed = completed;
            // Each pooled SantaAction owns one callback for its entire lifetime.
            // The EventSystem cancels the click when ScrollRect receives a drag.
            tile.action.argument = level;
            tile.rect.anchorMin = new Vector2(col / (float)Columns, 1);
            tile.rect.anchorMax = new Vector2((col + 1) / (float)Columns, 1);
            tile.rect.offsetMin = new Vector2(columnSpacing / 2, -row * Pitch - rowHeight);
            tile.rect.offsetMax = new Vector2(-columnSpacing / 2, -row * Pitch);
            bool passed = level <= completed;
            bool current = !passed && level == Current;
            tile.button.image.sprite = passed ? passedTile : current ? currentTile : lockedTile;
            tile.button.image.pixelsPerUnitMultiplier = current ? 3 : 2.3f;
            tile.button.image.color = passed || current ? Color.white : new Color32(117, 159, 172, 255);
            tile.button.interactable = passed || current;
            tile.number.text = numbers[level - 1];
            tile.target.text = targets[level - 1];
            tile.number.color = tile.target.color = current ? Brown : passed ? Cream : Muted;
            tile.status.sprite = passed ? check : current ? play : locked;
            tile.status.color = passed || current ? Color.white : new Color32(152, 169, 161, 255);
        }
    }
}
