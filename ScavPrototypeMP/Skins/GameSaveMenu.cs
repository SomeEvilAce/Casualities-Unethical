using CasualtiesTogetherUtils;
using System.Collections.Generic;
using TMPro;
using Together;
using UnityEngine;
using UnityEngine.UI;

internal static partial class SkinMenuUI {

    static float nextMenuRefresh;
    internal static void TickSaveMenu() {
        if (saveOverlay != null && Input.GetKeyDown(KeyCode.Escape)) CloseSaveGrid();
        if (Time.unscaledTime < nextMenuRefresh) return;
        nextMenuRefresh = Time.unscaledTime + 0.15f;
        bool visible = CanChooseRun && MenuGate.ShouldShowButton();
        if (visible) EnsureCanvas();
        SetVisible(visible);
        if (visible) AlignMenuButtonBesideMp();
    }
    static GameObject saveOverlay;
    static List<string> displayedRuns;
    static int savePage;
    static bool CanChooseRun => Util.IsInMainMenu() && !Net.IsClient && !LobbyHostTransfer.Busy
#if FULLGAME
        && !CharacterSelectWait.Waiting
#endif
        ;

    static void OpenSaveGrid() {
        if (!CanChooseRun || IsPopupOpen) return;
        displayedRuns = SavesystemPatch.ListSlots();
        displayedRuns.Reverse();
        savePage = Mathf.Max(0, displayedRuns.IndexOf(SavesystemPatch.SelectedSlot)) / 9;
        DrawSavePage();
        SetGameRaycasters(false);
        SetGameButtons(false);
    }

    static void CloseSaveGrid() {
        if (saveOverlay != null) {
            saveOverlay.SetActive(false);
            UnityEngine.Object.Destroy(saveOverlay);
            saveOverlay = null;
        }
        SetGameRaycasters(true);
        SetGameButtons(true);
    }

    static void PositionSaveElement(Component element, float x, float y, float width, float height) {
        var topLeft = new Vector2(0, 1);
        SetRect(element.GetComponent<RectTransform>(), topLeft, topLeft, topLeft,
            new Vector2(x, -y), new Vector2(width, height));
    }

    static Image CreateRunIcon(Transform parent, Color tint) {
        var icon = new GameObject("RunIcon", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        icon.transform.SetParent(parent, false);
        icon.sprite = _placeholder;
        icon.color = tint;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        return icon;
    }

    static void DrawSavePage() {
        if (saveOverlay != null) {
            saveOverlay.SetActive(false);
            UnityEngine.Object.Destroy(saveOverlay);
        }
        saveOverlay = new GameObject("GameSaveBackdrop", typeof(RectTransform), typeof(Image));
        saveOverlay.transform.SetParent(_canvas.transform, false);
        SetRect((RectTransform)saveOverlay.transform, Vector2.zero, Vector2.one,
            Vector2.one * 0.5f, Vector2.zero, Vector2.zero);
        saveOverlay.GetComponent<Image>().color = new Color(0, 0, 0, 0.55f);
        var panel = new GameObject("GameSaveWindow", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(saveOverlay.transform, false);
        var center = Vector2.one * 0.5f;
        SetRect((RectTransform)panel.transform, center, center, center, Vector2.zero, new Vector2(900, 600));
        GameTheme.StylePanel(panel.GetComponent<Image>());
        var title = CreateText(panel.transform, "Title", "Game save", 30, GameTheme.TextColor, TextAlignmentOptions.MidlineLeft);
        PositionSaveElement(title, 20, 5, 300, 54);
        var close = CreateButton(panel.transform, "Close", "X", GameTheme.DangerColor, 20);
        PositionSaveElement(close, 840, 12, 40, 36);
        close.onClick.AddListener(CloseSaveGrid);

        for (int i = 0; i < 9; i++) {
            int index = savePage * 9 + i;
            bool exists = index < displayedRuns.Count;
            string slot = exists ? displayedRuns[index] : null;
            bool selected = exists && slot == SavesystemPatch.SelectedSlot;
            string caption = !exists ? "—" : slot.Length == 0 ? Lang.Get("legacy_slot") :
                slot.Substring(0,10) + "  " + slot.Substring(11,8).Replace('-', ':');
            if (exists) {
                var info = RunCardInfo.Describe(SavesystemPatch.FolderForSlot(slot));
                caption += "\n" + info.mode + "\n" + Lang.Get("run_roster") + ": " + info.players;
            }
            var card = CreateButton(panel.transform, "Slot" + index,
                (index + 1) + "\n" + caption, selected ? GameTheme.AccentColor : GameTheme.TextColor, 15);
            PositionSaveElement(card, 20 + i % 3 * 288, 68 + i / 3 * 155, 278, 145);
            var label = card.GetComponentInChildren<TextMeshProUGUI>();
            label.richText = false;
            label.enableWordWrapping = true;
            label.enableAutoSizing = true;
            label.fontSizeMin = 11;
            label.fontSizeMax = 16;
            label.overflowMode = TextOverflowModes.Ellipsis;
            if (_placeholder != null) {
                var icon = CreateRunIcon(card.transform, selected ? GameTheme.AccentColor :
                    exists ? Color.white : new Color(1, 1, 1, 0.3f));
                PositionSaveElement(icon, 9, 49, 44, 44);
                card.GetComponentInChildren<TextMeshProUGUI>().rectTransform.offsetMin = new Vector2(60, 0);
            }
            card.interactable = exists;
            if (exists) card.onClick.AddListener(() => {
                if (CanChooseRun) SavesystemPatch.ChooseRun(slot);
                CloseSaveGrid();
            });
        }
        int pages = (displayedRuns.Count + 8) / 9;
        var count = CreateText(panel.transform, "Page", (savePage + 1) + " / " + pages,
            16, GameTheme.MutedColor, TextAlignmentOptions.Center);
        PositionSaveElement(count, 370, 543, 160, 36);
        if (pages <= 1) return;
        for (int direction = -1; direction <= 1; direction += 2) {
            int next = savePage + direction;
            var arrow = CreateButton(panel.transform, "PageButton", direction < 0 ? "<" : ">", GameTheme.TextColor, 18);
            PositionSaveElement(arrow, direction < 0 ? 305 : 535, 543, 50, 36);
            arrow.interactable = next >= 0 && next < pages;
            arrow.onClick.AddListener(() => { savePage = next; DrawSavePage(); });
        }
    }
}


internal sealed class GameSaveMenuDriver : MonoBehaviour {
    void Update() => SkinMenuUI.TickSaveMenu();
}
