using System;
using MelonLoader;
using UnityEngine;
using UnityEngine.InputSystem;
using Il2CppScrapFortune.Core;
using Il2CppScrapFortune.Player;
using Il2CppScrapFortune.Upgrades;

[assembly: MelonInfo(typeof(LostBitcoinModMenu.ModMenu), "Lost Bitcoin Mod Menu", "1.1.0", "Antigravity")]
[assembly: MelonGame(null, null)]

namespace LostBitcoinModMenu
{
    public class ModMenu : MelonMod
    {
        private bool _menuOpen = false;
        private bool _uiRegistered = false;
        private Il2CppSystem.Object _uiOwner;

        private Rect _windowRect = new Rect(36, 76, 470, 560);
        private bool _dragging = false;
        private Vector2 _dragOffset;
        private int _tabIndex = 0;
        private int _upgradePage = 0;

        // Feature toggles & multipliers
        private bool _infJetFuel = false;
        private bool _freeUpgrades = false;
        private bool _xrayNoCooldown = false;
        private bool _flyMode = false;
        private float _flySpeed = 25f;

        private float _walkSpeedMult = 1f;
        private float _jumpMult = 1f;
        private float _reachMult = 1f;
        private float _timeScale = 1f;

        private bool _hasSavedPos = false;
        private Vector3 _savedPos = Vector3.zero;
        private string _customCoinsText = "1000000000";
        private string _statusMsg = "";
        private float _statusTimer = 0f;
        private Vector2 _mouseGuiPos = Vector2.zero;
        private bool _pendingClick = false;
        private bool _mouseHeld = false;

        // Cached styles & rounded textures
        private bool _stylesInit = false;
        private GUIStyle _panelStyle;
        private GUIStyle _cardStyle;
        private GUIStyle _pillHudStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _badgeStyle;
        private GUIStyle _tabStyle;
        private GUIStyle _tabActiveStyle;
        private GUIStyle _btnStyle;
        private GUIStyle _toggleOnStyle;
        private GUIStyle _closeBtnStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _inputStyle;
        private GUIStyle _valueStyle;
        private GUIStyle _mutedStyle;
        private GUIStyle _sectionStyle;

        private Texture2D _panelTex;
        private Texture2D _cardTex;
        private Texture2D _pillHudTex;
        private Texture2D _btnTex;
        private Texture2D _btnHoverTex;
        private Texture2D _tabTex;
        private Texture2D _accentTex;
        private Texture2D _accentHoverTex;
        private Texture2D _closeHoverTex;

        private readonly string[] _tabs = { "Economy", "Player", "World", "System" };

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Lost Bitcoin Mod Menu v1.1.0 loaded! Press INSERT or F1 in-game to toggle.");
        }

        public override void OnUpdate()
        {
            try
            {
                if (_statusTimer > 0f)
                    _statusTimer -= Time.unscaledDeltaTime;

                var kb = Keyboard.current;
                if (kb != null && (kb.insertKey.wasPressedThisFrame || kb.f1Key.wasPressedThisFrame))
                {
                    ToggleMenu();
                }

                if (_menuOpen)
                {
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                    var mouse = Mouse.current;
                    if (mouse != null)
                    {
                        Vector2 mp = mouse.position.ReadValue();
                        _mouseGuiPos = new Vector2(mp.x, Screen.height - mp.y);
                        if (mouse.leftButton.wasPressedThisFrame)
                            _pendingClick = true;
                        _mouseHeld = mouse.leftButton.isPressed;
                    }
                }
                else
                {
                    _pendingClick = false;
                    _mouseHeld = false;
                }

                var game = Game.I;
                if (game == null) return;

                if (_menuOpen && !_uiRegistered)
                {
                    EnsureUiOwner();
                    game.SetUiOpen(_uiOwner, true);
                    Game.LockCursor(false);
                    _uiRegistered = true;
                }

                var player = game.Player;
                if (player != null)
                {
                    if (_infJetFuel)
                    {
                        player.jetFuel = 999f;
                        player._JetFuel01_k__BackingField = 1f;
                    }

                    if (_flyMode && kb != null)
                    {
                        HandleFlyMode(player, kb);
                    }
                }

                if (_xrayNoCooldown)
                {
                    var xray = UnityEngine.Object.FindObjectOfType<XrayPulse>();
                    if (xray != null)
                    {
                        xray._CooldownLeft_k__BackingField = 0f;
                    }
                }

                if (Math.Abs(Time.timeScale - _timeScale) > 0.01f && !_menuOpen)
                {
                    Time.timeScale = _timeScale;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"OnUpdate error: {ex.Message}");
            }
        }

        public override void OnLateUpdate()
        {
            if (_menuOpen)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }

        private void HandleFlyMode(PlayerController player, Keyboard kb)
        {
            var cc = player.controller;
            if (cc == null) return;

            player.velocity = Vector3.zero;
            Vector3 move = Vector3.zero;
            Transform camT = player.cam != null ? player.cam.transform : player.transform;

            if (kb.wKey.isPressed) move += camT.forward;
            if (kb.sKey.isPressed) move -= camT.forward;
            if (kb.dKey.isPressed) move += camT.right;
            if (kb.aKey.isPressed) move -= camT.right;
            if (kb.spaceKey.isPressed) move += Vector3.up;
            if (kb.leftCtrlKey.isPressed || kb.cKey.isPressed) move -= Vector3.up;

            float mult = kb.leftShiftKey.isPressed ? 2.5f : 1f;
            if (move.sqrMagnitude > 0.001f)
            {
                cc.Move(move.normalized * (_flySpeed * mult * Time.unscaledDeltaTime));
            }
        }

        private void ToggleMenu()
        {
            _menuOpen = !_menuOpen;
            var game = Game.I;
            if (game != null)
            {
                EnsureUiOwner();
                game.SetUiOpen(_uiOwner, _menuOpen);
                _uiRegistered = _menuOpen;
                Game.LockCursor(!_menuOpen);
            }
            else
            {
                Cursor.visible = _menuOpen;
                Cursor.lockState = _menuOpen ? CursorLockMode.None : CursorLockMode.Locked;
            }
        }

        private void EnsureUiOwner()
        {
            if (_uiOwner == null)
                _uiOwner = new Il2CppSystem.Object();
        }

        public override void OnGUI()
        {
            try
            {
                InitStyles();

                if (!_menuOpen)
                {
                    return;
                }

                HandleWindowDrag();

                // Main rounded container
                GUI.Box(_windowRect, GUIContent.none, _panelStyle);

                float x = _windowRect.x + 16;
                float y = _windowRect.y + 14;
                float w = _windowRect.width - 32;

                // Header
                GUI.Label(new Rect(x, y, 160, 26), "LOST BITCOIN", _titleStyle);
                GUI.Box(new Rect(x + 118, y + 3, 84, 20), "MOD MENU", _badgeStyle);

                if (MenuButton(new Rect(_windowRect.xMax - 40, y, 26, 26), "×", _closeBtnStyle))
                {
                    ToggleMenu();
                    return;
                }
                y += 38;

                // Pill Tab Bar
                float tabGap = 6f;
                float tabW = (w - tabGap * (_tabs.Length - 1)) / _tabs.Length;
                for (int i = 0; i < _tabs.Length; i++)
                {
                    Rect tr = new Rect(x + i * (tabW + tabGap), y, tabW, 30);
                    if (MenuButton(tr, _tabs[i], i == _tabIndex ? _tabActiveStyle : _tabStyle))
                    {
                        _tabIndex = i;
                    }
                }
                y += 42;

                if (_menuOpen)
                {
                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                    var mouse = Mouse.current;
                    if (mouse != null)
                    {
                        Vector2 mp = mouse.position.ReadValue();
                        _mouseGuiPos = new Vector2(mp.x, Screen.height - mp.y);
                        if (mouse.leftButton.wasPressedThisFrame)
                            _pendingClick = true;
                        _mouseHeld = mouse.leftButton.isPressed;
                    }
                }
                else
                {
                    _pendingClick = false;
                    _mouseHeld = false;
                }

                var game = Game.I;
                if (game == null)
                {
                    GUI.Box(new Rect(x, y, w, 64), GUIContent.none, _cardStyle);
                    GUI.Label(new Rect(x + 14, y + 20, w - 28, 24), "Enter a world or load a save to use mod features.", _mutedStyle);
                }
                else
                {
                    switch (_tabIndex)
                    {
                        case 0: DrawEconomyTab(game, x, y, w); break;
                        case 1: DrawPlayerTab(game, x, y, w); break;
                        case 2: DrawWorldTab(game, x, y, w); break;
                        case 3: DrawSystemTab(game, x, y, w); break;
                    }
                }

                // Bottom toast status
                if (_statusTimer > 0f && !string.IsNullOrEmpty(_statusMsg))
                {
                    GUI.Box(new Rect(x, _windowRect.yMax - 36, w, 24), _statusMsg, _badgeStyle);
                }

                // Clear unconsumed click after Repaint so it doesn't linger to next frame
                if (Event.current != null && Event.current.type == EventType.Repaint)
                {
                    _pendingClick = false;
                }

                // Draw subtle gold pointer dot so cursor is always visible even if OS cursor is hidden
                GUI.Box(new Rect(_mouseGuiPos.x - 4, _mouseGuiPos.y - 4, 8, 8), GUIContent.none, _badgeStyle);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"OnGUI error: {ex.Message}");
            }
        }

        private void DrawEconomyTab(Game game, float x, float y, float w)
        {
            var wallet = game.Wallet;
            // Wallet Card
            GUI.Box(new Rect(x, y, w, 124), GUIContent.none, _cardStyle);
            float cy = y + 10;
            float cx = x + 12;
            float cw = w - 24;

            GUI.Label(new Rect(cx, cy, cw, 20), "WALLET & COINS", _sectionStyle);
            cy += 22;

            if (wallet != null)
            {
                GUI.Label(new Rect(cx, cy, cw * 0.5f, 20), $"Coins: {wallet.Coins:N0}", _valueStyle);
                GUI.Label(new Rect(cx + cw * 0.5f, cy, cw * 0.5f, 20), $"Earned: {wallet.TotalEarned:N0}", _mutedStyle);
                cy += 24;

                float bw = (cw - 18) / 4f;
                if (MenuButton(new Rect(cx, cy, bw, 26), "+10K", _btnStyle)) { wallet.Add(10000, false); SetStatus("Added 10,000 coins"); }
                if (MenuButton(new Rect(cx + bw + 6, cy, bw, 26), "+1M", _btnStyle)) { wallet.Add(1000000, false); SetStatus("Added 1,000,000 coins"); }
                if (MenuButton(new Rect(cx + (bw + 6) * 2, cy, bw, 26), "+100M", _btnStyle)) { wallet.Add(100000000, false); SetStatus("Added 100,000,000 coins"); }
                if (MenuButton(new Rect(cx + (bw + 6) * 3, cy, bw, 26), "+1B", _btnStyle)) { wallet.Add(1000000000, false); SetStatus("Added 1,000,000,000 coins"); }
                cy += 32;

                GUI.Label(new Rect(cx, cy + 3, 56, 20), "Custom:", _mutedStyle);
                float tfW = cw - 176;
                _customCoinsText = GUI.TextField(new Rect(cx + 56, cy, tfW, 24), _customCoinsText, 18, _inputStyle);
                if (MenuButton(new Rect(cx + 62 + tfW, cy, 54, 24), "Add", _btnStyle))
                {
                    if (double.TryParse(_customCoinsText, out double amt) && amt > 0)
                    {
                        wallet.Add(amt, false);
                        SetStatus($"Added {amt:N0} coins");
                    }
                    else
                    {
                        SetStatus("Invalid coin amount");
                    }
                }
                if (MenuButton(new Rect(cx + 120 + tfW, cy, 56, 24), "Set", _btnStyle))
                {
                    if (double.TryParse(_customCoinsText, out double amt) && amt >= 0)
                    {
                        wallet.ApplyState(amt, Math.Max(wallet.TotalEarned, amt));
                        SetStatus($"Set coins to {amt:N0}");
                    }
                    else
                    {
                        SetStatus("Invalid coin amount");
                    }
                }
            }
            y += 134;

            // Upgrades Card
            var upgrades = game.Upgrades;
            float cardH = _windowRect.yMax - y - 44;
            GUI.Box(new Rect(x, y, w, cardH), GUIContent.none, _cardStyle);
            cy = y + 10;

            GUI.Label(new Rect(cx, cy, cw, 20), "UPGRADES", _sectionStyle);
            cy += 22;

            if (upgrades != null)
            {
                float hw = (cw - 8) / 2f;
                if (MenuButton(new Rect(cx, cy, hw, 28), "Max All Upgrades", _btnStyle))
                {
                    var all = upgrades.upgrades;
                    int count = 0;
                    if (all != null)
                    {
                        for (int i = 0; i < all.Length; i++)
                        {
                            var u = all[i];
                            if (u != null)
                            {
                                upgrades.SetLevel(u, u.maxLevel);
                                count++;
                            }
                        }
                        if (game.Stats != null) upgrades.Apply(game.Stats);
                    }
                    SetStatus($"Maxed {count} upgrades!");
                }

                string freeLabel = _freeUpgrades ? "Free Upgrades: ON" : "Free Upgrades: OFF";
                if (MenuButton(new Rect(cx + hw + 8, cy, hw, 28), freeLabel, _freeUpgrades ? _toggleOnStyle : _btnStyle))
                {
                    _freeUpgrades = !_freeUpgrades;
                    upgrades.SetPricePercent(_freeUpgrades ? 0 : 100);
                    SetStatus(_freeUpgrades ? "Upgrade prices set to 0%" : "Upgrade prices restored to 100%");
                }
                cy += 36;

                var list = upgrades.upgrades;
                if (list != null && list.Length > 0)
                {
                    const int perPage = 7;
                    int totalPages = (list.Length + perPage - 1) / perPage;
                    if (_upgradePage >= totalPages) _upgradePage = Math.Max(0, totalPages - 1);

                    if (MenuButton(new Rect(cx, cy, 68, 22), "‹ Prev", _btnStyle) && _upgradePage > 0)
                        _upgradePage--;
                    GUI.Label(new Rect(cx + 74, cy + 1, cw - 148, 20), $"Page {_upgradePage + 1} / {totalPages}  ({list.Length} total)", _mutedStyle);
                    if (MenuButton(new Rect(cx + cw - 68, cy, 68, 22), "Next ›", _btnStyle) && _upgradePage < totalPages - 1)
                        _upgradePage++;
                    cy += 28;

                    int start = _upgradePage * perPage;
                    int end = Math.Min(list.Length, start + perPage);
                    for (int i = start; i < end; i++)
                    {
                        var u = list[i];
                        if (u == null) continue;
                        int lvl = upgrades.Level(u);
                        GUI.Label(new Rect(cx, cy + 1, cw - 108, 22), $"{u.DisplayName}  ({lvl}/{u.maxLevel})", _labelStyle);
                        if (MenuButton(new Rect(cx + cw - 104, cy, 48, 22), "+1", _btnStyle))
                        {
                            upgrades.SetLevel(u, Math.Min(u.maxLevel, lvl + 1));
                            if (game.Stats != null) upgrades.Apply(game.Stats);
                        }
                        if (MenuButton(new Rect(cx + cw - 52, cy, 52, 22), "Max", _btnStyle))
                        {
                            upgrades.SetLevel(u, u.maxLevel);
                            if (game.Stats != null) upgrades.Apply(game.Stats);
                        }
                        cy += 26;
                    }
                }
            }
        }

        private void DrawPlayerTab(Game game, float x, float y, float w)
        {
            var player = game.Player;
            var stats = game.Stats;

            float abilitiesH = _flyMode ? 176f : 144f;
            GUI.Box(new Rect(x, y, w, abilitiesH), GUIContent.none, _cardStyle);
            float cx = x + 12;
            float cw = w - 24;
            float cy = y + 10;

            GUI.Label(new Rect(cx, cy, cw, 20), "ABILITIES", _sectionStyle);
            cy += 24;

            if (MenuButton(new Rect(cx, cy, cw, 28), _infJetFuel ? "Infinite Jet Fuel: ON" : "Infinite Jet Fuel: OFF", _infJetFuel ? _toggleOnStyle : _btnStyle))
                _infJetFuel = !_infJetFuel;
            cy += 34;

            if (MenuButton(new Rect(cx, cy, cw, 28), _flyMode ? "Fly Mode (WASD + Space/Ctrl): ON" : "Fly Mode (WASD + Space/Ctrl): OFF", _flyMode ? _toggleOnStyle : _btnStyle))
                _flyMode = !_flyMode;
            cy += 34;

            if (_flyMode)
            {
                GUI.Label(new Rect(cx, cy + 2, cw - 96, 22), $"Fly Speed: {_flySpeed:F0}  (Shift = 2.5x)", _labelStyle);
                if (MenuButton(new Rect(cx + cw - 92, cy, 44, 24), "-", _btnStyle)) _flySpeed = Math.Max(5f, _flySpeed - 5f);
                if (MenuButton(new Rect(cx + cw - 44, cy, 44, 24), "+", _btnStyle)) _flySpeed = Math.Min(100f, _flySpeed + 5f);
                cy += 32;
            }

            if (MenuButton(new Rect(cx, cy, cw, 28), _xrayNoCooldown ? "X-Ray Pulse No Cooldown: ON" : "X-Ray Pulse No Cooldown: OFF", _xrayNoCooldown ? _toggleOnStyle : _btnStyle))
                _xrayNoCooldown = !_xrayNoCooldown;
            y += abilitiesH + 10;

            // Stats Card
            GUI.Box(new Rect(x, y, w, 166), GUIContent.none, _cardStyle);
            cy = y + 10;
            GUI.Label(new Rect(cx, cy, cw, 20), "STAT MULTIPLIERS", _sectionStyle);
            cy += 24;

            if (stats != null && stats.values != null)
            {
                GUI.Label(new Rect(cx, cy + 2, cw - 96, 22), $"Walk Speed: {_walkSpeedMult:F1}x  ({stats.WalkSpeed:F1})", _labelStyle);
                if (MenuButton(new Rect(cx + cw - 92, cy, 44, 24), "-", _btnStyle)) { _walkSpeedMult = Math.Max(0.5f, _walkSpeedMult - 0.5f); ApplyStatMults(game); }
                if (MenuButton(new Rect(cx + cw - 44, cy, 44, 24), "+", _btnStyle)) { _walkSpeedMult = Math.Min(10f, _walkSpeedMult + 0.5f); ApplyStatMults(game); }
                cy += 30;

                GUI.Label(new Rect(cx, cy + 2, cw - 96, 22), $"Jump Height: {_jumpMult:F1}x  ({stats.JumpHeight:F1})", _labelStyle);
                if (MenuButton(new Rect(cx + cw - 92, cy, 44, 24), "-", _btnStyle)) { _jumpMult = Math.Max(0.5f, _jumpMult - 0.5f); ApplyStatMults(game); }
                if (MenuButton(new Rect(cx + cw - 44, cy, 44, 24), "+", _btnStyle)) { _jumpMult = Math.Min(10f, _jumpMult + 0.5f); ApplyStatMults(game); }
                cy += 30;

                GUI.Label(new Rect(cx, cy + 2, cw - 96, 22), $"Reach: {_reachMult:F1}x  ({stats.Reach:F1})", _labelStyle);
                if (MenuButton(new Rect(cx + cw - 92, cy, 44, 24), "-", _btnStyle)) { _reachMult = Math.Max(0.5f, _reachMult - 0.5f); ApplyStatMults(game); }
                if (MenuButton(new Rect(cx + cw - 44, cy, 44, 24), "+", _btnStyle)) { _reachMult = Math.Min(10f, _reachMult + 0.5f); ApplyStatMults(game); }
                cy += 34;

                if (MenuButton(new Rect(cx, cy, cw, 26), "Reset Stat Multipliers", _btnStyle))
                {
                    _walkSpeedMult = 1f;
                    _jumpMult = 1f;
                    _reachMult = 1f;
                    if (game.Upgrades != null) game.Upgrades.Apply(stats);
                    SetStatus("Stats reset to upgrade defaults");
                }
            }
            y += 176;

            if (player != null)
            {
                var bp = player.GetComponent<Backpack>();
                if (bp != null)
                {
                    GUI.Box(new Rect(x, y, w, 46), GUIContent.none, _cardStyle);
                    GUI.Label(new Rect(cx, y + 12, cw - 134, 22), $"Backpack: {bp.Count} / {bp.Capacity}", _labelStyle);
                    if (MenuButton(new Rect(cx + cw - 128, y + 10, 128, 26), "Clear Backpack", _btnStyle))
                    {
                        bp.Clear();
                        SetStatus("Backpack cleared");
                    }
                }
            }
        }

        private void ApplyStatMults(Game game)
        {
            var stats = game.Stats;
            if (stats == null || stats.values == null) return;
            if (game.Upgrades != null) game.Upgrades.Apply(stats);
            stats.values[(int)StatId.WalkSpeed] *= _walkSpeedMult;
            stats.values[(int)StatId.JumpHeight] *= _jumpMult;
            stats.values[(int)StatId.Reach] *= _reachMult;
        }

        private void DrawWorldTab(Game game, float x, float y, float w)
        {
            var player = game.Player;
            var stick = game.Stick;

            GUI.Box(new Rect(x, y, w, 124), GUIContent.none, _cardStyle);
            float cx = x + 12;
            float cw = w - 24;
            float cy = y + 10;

            GUI.Label(new Rect(cx, cy, cw, 20), "LOST BITCOIN LOCATOR", _sectionStyle);
            cy += 24;

            if (stick != null && stick.Exists)
            {
                Vector3 spos = stick.Position;
                float dist = player != null ? Vector3.Distance(player.transform.position, spos) : 0f;
                GUI.Label(new Rect(cx, cy, cw, 20), "Status: FOUND IN WORLD", _valueStyle);
                cy += 20;
                GUI.Label(new Rect(cx, cy, cw, 20), $"Coords: ({spos.x:F1}, {spos.y:F1}, {spos.z:F1})  •  {dist:F1}m away", _mutedStyle);
                cy += 26;

                if (player != null && MenuButton(new Rect(cx, cy, cw, 28), "Teleport to Lost Bitcoin", _btnStyle))
                {
                    TeleportPlayer(player, spos + Vector3.up * 2.5f);
                    SetStatus("Teleported to Lost Bitcoin!");
                }
            }
            else
            {
                GUI.Label(new Rect(cx, cy, cw, 22), "Status: Not spawned / already collected", _mutedStyle);
            }
            y += 134;

            GUI.Box(new Rect(x, y, w, 134), GUIContent.none, _cardStyle);
            cy = y + 10;
            GUI.Label(new Rect(cx, cy, cw, 20), "WAYPOINTS & TELEPORT", _sectionStyle);
            cy += 24;

            if (player != null)
            {
                Vector3 ppos = player.transform.position;
                GUI.Label(new Rect(cx, cy, cw, 20), $"Player Pos: ({ppos.x:F1}, {ppos.y:F1}, {ppos.z:F1})", _mutedStyle);
                cy += 24;

                float hw = (cw - 8) / 2f;
                if (MenuButton(new Rect(cx, cy, hw, 28), "Save Current Pos", _btnStyle))
                {
                    _savedPos = ppos;
                    _hasSavedPos = true;
                    SetStatus($"Saved waypoint ({ppos.x:F1}, {ppos.y:F1}, {ppos.z:F1})");
                }
                if (_hasSavedPos && MenuButton(new Rect(cx + hw + 8, cy, hw, 28), "Teleport to Saved", _btnStyle))
                {
                    TeleportPlayer(player, _savedPos);
                    SetStatus("Teleported to saved waypoint!");
                }
                cy += 34;

                if (game.Furnace != null && MenuButton(new Rect(cx, cy, cw, 28), "Teleport to Furnace", _btnStyle))
                {
                    TeleportPlayer(player, game.Furnace.transform.position + Vector3.up * 2f);
                    SetStatus("Teleported to Furnace!");
                }
            }
        }

        private void DrawSystemTab(Game game, float x, float y, float w)
        {
            GUI.Box(new Rect(x, y, w, 140), GUIContent.none, _cardStyle);
            float cx = x + 12;
            float cw = w - 24;
            float cy = y + 10;

            GUI.Label(new Rect(cx, cy, cw, 20), "GAME SPEED & SAVE", _sectionStyle);
            cy += 24;

            GUI.Label(new Rect(cx, cy + 2, cw - 96, 22), $"Time Scale: {_timeScale:F2}x", _labelStyle);
            if (MenuButton(new Rect(cx + cw - 92, cy, 44, 24), "-", _btnStyle))
                _timeScale = Math.Max(0.25f, _timeScale - 0.25f);
            if (MenuButton(new Rect(cx + cw - 44, cy, 44, 24), "+", _btnStyle))
                _timeScale = Math.Min(5f, _timeScale + 0.25f);
            cy += 30;

            if (MenuButton(new Rect(cx, cy, cw, 26), "Reset Time Scale (1.0x)", _btnStyle))
            {
                _timeScale = 1f;
                Time.timeScale = 1f;
                SetStatus("Time scale reset to 1.0x");
            }
            cy += 32;

            if (MenuButton(new Rect(cx, cy, cw, 28), "Force Save Game", _btnStyle))
            {
                bool ok = game.Save();
                SetStatus(ok ? "Game saved!" : "Save returned false");
            }
            y += 150;

            GUI.Box(new Rect(x, y, w, 82), GUIContent.none, _cardStyle);
            cy = y + 10;
            GUI.Label(new Rect(cx, cy, cw, 20), "CONTROLS", _sectionStyle);
            cy += 22;
            GUI.Label(new Rect(cx, cy, cw, 20), "INSERT or F1  —  Toggle Mod Menu", _mutedStyle);
            cy += 20;
            GUI.Label(new Rect(cx, cy, cw, 20), "Drag top header  —  Move Window", _mutedStyle);
        }

        private static void TeleportPlayer(PlayerController player, Vector3 target)
        {
            var cc = player.controller;
            if (cc != null) cc.enabled = false;
            player.transform.position = target;
            player.velocity = Vector3.zero;
            if (cc != null) cc.enabled = true;
        }

        private void SetStatus(string msg)
        {
            _statusMsg = msg;
            _statusTimer = 3f;
        }

        private bool MenuButton(Rect rect, string text, GUIStyle style)
        {
            if (GUI.Button(rect, text, style))
            {
                _pendingClick = false;
                return true;
            }
            if (_pendingClick && Event.current != null && Event.current.type == EventType.Repaint && rect.Contains(_mouseGuiPos))
            {
                _pendingClick = false;
                return true;
            }
            return false;
        }

        private void HandleWindowDrag()
        {
            Rect dragBar = new Rect(_windowRect.x, _windowRect.y, _windowRect.width - 48, 44);
            if (_mouseHeld)
            {
                if (!_dragging && _pendingClick && dragBar.Contains(_mouseGuiPos))
                {
                    _dragging = true;
                    _dragOffset = _mouseGuiPos - new Vector2(_windowRect.x, _windowRect.y);
                    _pendingClick = false;
                }
                else if (_dragging)
                {
                    _windowRect.x = Mathf.Clamp(_mouseGuiPos.x - _dragOffset.x, 0, Screen.width - _windowRect.width);
                    _windowRect.y = Mathf.Clamp(_mouseGuiPos.y - _dragOffset.y, 0, Screen.height - _windowRect.height);
                }
            }
            else
            {
                _dragging = false;
            }
        }

        private static Texture2D MakeRoundedTex(int w, int h, int radius, Color fill, Color border)
        {
            var tex = new Texture2D(w, h, TextureFormat.ARGB32, false);
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            float r = radius;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Math.Max(0, Math.Max(r - x - 0.5f, x + 0.5f - (w - r)));
                    float dy = Math.Max(0, Math.Max(r - y - 0.5f, y + 0.5f - (h - r)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist > r + 0.5f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                    else if (dist > r - 1.2f)
                    {
                        float alpha = Mathf.Clamp01((r + 0.5f - dist) / 1.0f);
                        Color c = border;
                        c.a *= alpha;
                        tex.SetPixel(x, y, c);
                    }
                    else
                    {
                        tex.SetPixel(x, y, fill);
                    }
                }
            }
            tex.Apply();
            return tex;
        }

        private void InitStyles()
        {
            if (_stylesInit && _panelTex != null) return;

            Color gold = new Color(0.96f, 0.65f, 0.14f, 1f);
            Color goldHover = new Color(1.00f, 0.73f, 0.24f, 1f);
            Color borderSubtle = new Color(1f, 1f, 1f, 0.10f);

            _panelTex = MakeRoundedTex(64, 64, 14, new Color(0.07f, 0.08f, 0.10f, 0.92f), borderSubtle);
            _cardTex = MakeRoundedTex(64, 64, 10, new Color(0.11f, 0.13f, 0.16f, 0.94f), new Color(1f, 1f, 1f, 0.07f));
            _pillHudTex = MakeRoundedTex(64, 32, 14, new Color(0.07f, 0.08f, 0.10f, 0.84f), borderSubtle);
            _btnTex = MakeRoundedTex(48, 32, 8, new Color(0.16f, 0.18f, 0.23f, 1f), new Color(1f, 1f, 1f, 0.08f));
            _btnHoverTex = MakeRoundedTex(48, 32, 8, new Color(0.22f, 0.25f, 0.31f, 1f), new Color(1f, 1f, 1f, 0.18f));
            _tabTex = MakeRoundedTex(48, 32, 8, new Color(0.12f, 0.14f, 0.18f, 1f), new Color(1f, 1f, 1f, 0.06f));
            _accentTex = MakeRoundedTex(48, 32, 8, gold, goldHover);
            _accentHoverTex = MakeRoundedTex(48, 32, 8, goldHover, Color.white);
            _closeHoverTex = MakeRoundedTex(32, 32, 8, new Color(0.85f, 0.25f, 0.25f, 1f), borderSubtle);

            _panelStyle = new GUIStyle(GUI.skin.box);
            _panelStyle.normal.background = _panelTex;
            _panelStyle.border = new RectOffset(16, 16, 16, 16);

            _cardStyle = new GUIStyle(GUI.skin.box);
            _cardStyle.normal.background = _cardTex;
            _cardStyle.border = new RectOffset(12, 12, 12, 12);

            _pillHudStyle = new GUIStyle(GUI.skin.button);
            _pillHudStyle.normal.background = _pillHudTex;
            _pillHudStyle.hover.background = _btnHoverTex;
            _pillHudStyle.border = new RectOffset(14, 14, 14, 14);
            _pillHudStyle.normal.textColor = new Color(0.96f, 0.96f, 0.98f, 1f);
            _pillHudStyle.fontStyle = FontStyle.Bold;
            _pillHudStyle.fontSize = 11;
            _pillHudStyle.alignment = TextAnchor.MiddleLeft;

            _titleStyle = new GUIStyle(GUI.skin.label);
            _titleStyle.normal.textColor = Color.white;
            _titleStyle.fontStyle = FontStyle.Bold;
            _titleStyle.fontSize = 15;
            _titleStyle.alignment = TextAnchor.MiddleLeft;

            _badgeStyle = new GUIStyle(GUI.skin.box);
            _badgeStyle.normal.background = _accentTex;
            _badgeStyle.border = new RectOffset(8, 8, 8, 8);
            _badgeStyle.normal.textColor = new Color(0.07f, 0.08f, 0.10f, 1f);
            _badgeStyle.fontStyle = FontStyle.Bold;
            _badgeStyle.fontSize = 11;
            _badgeStyle.alignment = TextAnchor.MiddleCenter;

            _btnStyle = new GUIStyle(GUI.skin.button);
            _btnStyle.normal.background = _btnTex;
            _btnStyle.hover.background = _btnHoverTex;
            _btnStyle.border = new RectOffset(10, 10, 10, 10);
            _btnStyle.normal.textColor = Color.white;
            _btnStyle.hover.textColor = Color.white;
            _btnStyle.fontSize = 12;

            _toggleOnStyle = new GUIStyle(_btnStyle);
            _toggleOnStyle.normal.background = _accentTex;
            _toggleOnStyle.hover.background = _accentHoverTex;
            _toggleOnStyle.normal.textColor = new Color(0.07f, 0.08f, 0.10f, 1f);
            _toggleOnStyle.hover.textColor = new Color(0.07f, 0.08f, 0.10f, 1f);
            _toggleOnStyle.fontStyle = FontStyle.Bold;

            _closeBtnStyle = new GUIStyle(_btnStyle);
            _closeBtnStyle.hover.background = _closeHoverTex;
            _closeBtnStyle.fontStyle = FontStyle.Bold;
            _closeBtnStyle.fontSize = 14;

            _tabStyle = new GUIStyle(_btnStyle);
            _tabStyle.normal.background = _tabTex;
            _tabStyle.fontStyle = FontStyle.Bold;

            _tabActiveStyle = new GUIStyle(_toggleOnStyle);

            _labelStyle = new GUIStyle(GUI.skin.label);
            _labelStyle.normal.textColor = new Color(0.92f, 0.94f, 0.97f, 1f);
            _labelStyle.fontSize = 12;

            _inputStyle = new GUIStyle(GUI.skin.textField);
            _inputStyle.normal.background = _tabTex;
            _inputStyle.focused.background = _btnHoverTex;
            _inputStyle.border = new RectOffset(8, 8, 8, 8);
            _inputStyle.normal.textColor = Color.white;
            _inputStyle.focused.textColor = Color.white;
            _inputStyle.fontSize = 12;
            _inputStyle.alignment = TextAnchor.MiddleLeft;
            _inputStyle.padding = new RectOffset(8, 8, 3, 3);

            _valueStyle = new GUIStyle(_labelStyle);
            _valueStyle.normal.textColor = gold;
            _valueStyle.fontStyle = FontStyle.Bold;

            _mutedStyle = new GUIStyle(_labelStyle);
            _mutedStyle.normal.textColor = new Color(0.65f, 0.70f, 0.78f, 1f);
            _mutedStyle.fontSize = 11;

            _sectionStyle = new GUIStyle(_labelStyle);
            _sectionStyle.normal.textColor = gold;
            _sectionStyle.fontStyle = FontStyle.Bold;
            _sectionStyle.fontSize = 11;

            _stylesInit = true;
        }
    }
}
