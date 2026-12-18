using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    // Twenty recycled controls cover all 500 levels (25 pages), with no
    // per-frame construction or hidden 500-button layout/rebuild cost.
    internal sealed class SantaDistanceLevelMenu
    {
        public const int PageSize = 20;
        public const int PageCount = SantaDistanceLevels.Count / PageSize;
        readonly SantaMainUI owner;
        readonly Button[] tiles = new Button[PageSize];
        readonly TMP_Text[] labels = new TMP_Text[PageSize];
        readonly SantaAction[] actions = new SantaAction[PageSize];
        readonly Button previous, next;
        readonly TMP_Text pageLabel;
        readonly Button template;
        readonly TMP_Text font;
        int page;
        public SantaDistanceLevelMenu(SantaMainUI screen)
        {
            owner = screen;
            var panel = owner.Panel("LevelSelectionPanel");
            template = owner.levelButtons[0]; font = owner.levelLabels[0];
            foreach(var text in panel.GetComponentsInChildren<TMP_Text>(true))
                if(text.name=="Subtitle") text.text="Reach the target and keep running";
            // Use the verified existing panel body, below subtitle and above
            // bottom paging row. The header, wallets and Back stay untouched.
            var root = Rect("DistanceLevelGrid", panel.transform, .055f, .045f, .945f, .775f);
            for (int i = 0; i < PageSize; i++)
            {
                int col = i % 4, row = i / 4;
                float x = col * .25f, y = .985f - row * .17f;
                tiles[i] = Control(root, "LevelSlot" + (i + 1),
                    x + .008f, y - .155f, x + .242f, y, "selectDistanceLevel", out labels[i], out actions[i]);
            }
            previous = Control(root, "PreviousPage", .025f, .012f, .24f, .115f, "distancePrevious", out var prevLabel, out _);
            prevLabel.text = "PREV";
            next = Control(root, "NextPage", .76f, .012f, .975f, .115f, "distanceNext", out var nextLabel, out _);
            nextLabel.text = "NEXT";
            pageLabel = Label(Rect("Page", root, .25f, .012f, .75f, .115f));
            foreach (var old in owner.levelButtons) if (old) old.gameObject.SetActive(false);
            foreach (var old in owner.levelStars) if (old) old.gameObject.SetActive(false);
        }
        static RectTransform Rect(string name, Transform parent, float x0, float y0, float x1, float y1)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = new Vector2(x0,y0); rect.anchorMax = new Vector2(x1,y1);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }
        TMP_Text Label(RectTransform rect)
        {
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font.font; label.fontSharedMaterial = font.fontSharedMaterial;
            label.color = font.color; label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true; label.fontSizeMin = 12; label.fontSizeMax = 30;
            label.lineSpacing = -4;
            label.textWrappingMode = TextWrappingModes.NoWrap; label.raycastTarget = false;
            return label;
        }
        Button Control(Transform parent, string name, float x0, float y0, float x1, float y1,
                       string action, out TMP_Text label, out SantaAction command)
        {
            var rect = Rect(name, parent, x0,y0,x1,y1);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = template.image.sprite; image.type = template.image.type;
            image.color = template.image.color;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image; button.colors = template.colors;
            button.transition = Selectable.Transition.ColorTint;
            var navigation = button.navigation; navigation.mode = Navigation.Mode.None; button.navigation = navigation;
            label = Label(Rect("Caption", rect,.1f,.15f,.9f,.85f));
            command = rect.gameObject.AddComponent<SantaAction>(); command.action = action;
            return button;
        }
        public void Open() { page = (SantaDistanceLevels.Current - 1) / PageSize; Refresh(); }
        public void Change(int delta) { page = Mathf.Clamp(page + delta, 0, PageCount - 1); Refresh(); }
        public void Refresh()
        {
            for(int i = 0; i < PageSize; i++)
            {
                int level = page * PageSize + i + 1;
                actions[i].argument = level;
                tiles[i].interactable = SantaDistanceLevels.Unlocked(level);
                string status = SantaDistanceLevels.Passed(level) ? "PASSED" : tiles[i].interactable ? "PLAY" : "LOCKED";
                labels[i].text = level + "\n" + SantaDistanceLevels.Target(level).ToString("N0") + " m\n" + status;
                tiles[i].gameObject.name = "DistanceLevel" + level;
            }
            previous.interactable = page > 0; next.interactable = page + 1 < PageCount;
            pageLabel.text = (page + 1) + " / " + PageCount;
        }
    }
}
