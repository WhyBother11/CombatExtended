using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.Core.Abilities;
using CombatExtended.Framework.UI.Interface.Components;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Interface;

public class AbilityHotbar : IClickableMenu
{
    
    private static AbilityHotbar? _hotbar;
    public static AbilityHotbar Hotbar () => _hotbar ??= new AbilityHotbar();

    private const int Size = 28;

    private const int ScaledSize = Size * 4;
    
    private const float HotbarHeightRatio = 0.6f;

    private List<Ability> _abilities = new ();

    private List<AbilityComponent> _abilityComponents = new ();
    
    private int Selected { get; set; } = -1;
    
    private int Hovered { get; set; } = -1;

    private int _hoverPositionX;
    private int _hoverPositionY;
    
    private int _colAmount;
    private int _rowAmount;

    private bool _dirty = true;

    private AbilityHotbar()
    {
        xPositionOnScreen = 16;
        yPositionOnScreen = Game1.uiViewport.Height / 2;
    }

    public void NotifyAbilitiesUpdated()
    {
        // some stability ig
        //_weaponAbilities.Sort((a1, a2) => a1.Id.CompareTo(a2.Id));
        //_farmerAbilities.Sort((a1, a2) => a1.Id.CompareTo(a2.Id));
        var abilities = new List<Ability>();
        abilities.AddRange(AbilityManager.WeaponAbilities.Values.ToList());
        abilities.AddRange(AbilityManager.FarmerAbilities.Values.ToList());
        _abilities = abilities;
        _dirty = true;
        //UpdateBounds(abilities.Count);
        //UpdateAbilityComponents(abilities);
    }
    
    public Ability Current => _abilityComponents[Selected].Ability;

    public override void draw(SpriteBatch b)
    {
        if (Game1.activeClickableMenu != null) return;
        if (_dirty)
        {
            UpdateBounds(_abilities.Count);
            UpdateAbilityComponents(_abilities);
            _dirty = false;
        }
        if (_abilityComponents.Count <= 0) return;
        foreach (var abilityComponent in _abilityComponents)
        {
            abilityComponent.Draw(b, Game1.smallFont, 0, 0);
        }
        if (Hovered != -1)
        {
            _abilityComponents[Hovered].OnHover(b, _hoverPositionX, _hoverPositionY);
        }
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (!TryFindAbilityComponent(x, y, out var component))
        {
            Selected = -1;
            DeselectComponents();
            return;
        }
        if (component.IsSelected) 
            Selected = -1;
        else 
            Selected = component.Index;
        component.IsSelected = !component.IsSelected;
        DeselectComponents(component);
    }

    public override void performHoverAction(int x, int y)
    {
        if (!isWithinBounds(x, y) || !TryFindAbilityComponent(x, y, out var abilityComponent))
        {
            Hovered = -1;
            return;
        }
        Hovered = abilityComponent.Index;
        _hoverPositionX = x;
        _hoverPositionY = y;
        base.performHoverAction(x, y);
    }

    private void Next() => Selected = (Selected + 1) % _abilityComponents.Count;
    
    private void Previous() => Selected = (Selected - 1 + _abilityComponents.Count) % _abilityComponents.Count;

    private bool IsSelected() => Selected != -1 && Selected < _abilityComponents.Count;
    
    private void UpdateBounds(int abilityCount)
    {
        xPositionOnScreen = 16;
        _rowAmount = (int) Math.Min(abilityCount, Game1.uiViewport.Height * HotbarHeightRatio / ScaledSize);
        _colAmount = _rowAmount == 0 ? 0 : (int)MathF.Ceiling((float)abilityCount / _rowAmount);
        yPositionOnScreen = Game1.uiViewport.Height / 2 - _rowAmount * ScaledSize / 2;
        width = ScaledSize * _colAmount;
        height = ScaledSize * _rowAmount;
    }

    private void UpdateAbilityComponents(List<Ability> updatedAbilities)
    {
        if (updatedAbilities.Count is 0)
        {
            _abilityComponents.Clear();
            return;
        }
        var updated = new List<AbilityComponent>();
        foreach (var (ability, index) in updatedAbilities.Select((ability, index) => (ability, index)))
        {
            var xOffset = index / _rowAmount * ScaledSize;
            var yIndex = index % _rowAmount;
            var bounds = new Rectangle(xPositionOnScreen + xOffset, yPositionOnScreen + yIndex * ScaledSize, ScaledSize,
                ScaledSize);
            updated.Add(new AbilityComponent(ability, bounds, index));
        }
        _abilityComponents = updated;
        if (Selected >= updated.Count) 
            Selected = -1;
        if (Hovered >= updated.Count) 
            Hovered = -1;
    }

    private void DeselectComponents(AbilityComponent? ignore = null)
    {
        foreach (var abilityComponent in _abilityComponents)
        {
            if (abilityComponent == ignore) continue;
            abilityComponent.IsSelected = false;
        }
    }

    private bool TryFindAbilityComponent(int x, int y, [MaybeNullWhen(false)]out AbilityComponent abilityComponent)
    {
        foreach (var component in _abilityComponents)
        {
            if (component.Contains(x, y))
            {
                abilityComponent = component;
                return true;
            }
        }
        abilityComponent = null;
        return false;
    }

    public static void Register()
    {
        Helper.Events.Display.RenderedHud += EventHandlers.OnRenderedHud_Draw;
        Helper.Events.Display.WindowResized += EventHandlers.OnWindowResized_UpdatePosition;
        Helper.Events.Input.ButtonPressed += EventHandlers.OnButtonPressed;
        Helper.Events.Input.ButtonsChanged += EventHandlers.OnButtonReleased_ClearHighlighting;
        Helper.Events.Input.CursorMoved += EventHandlers.OnCursorMoved;
        Helper.Events.Input.MouseWheelScrolled += EventHandlers.OnMouseWheelScrolled;
        Helper.Events.GameLoop.UpdateTicked += EventHandlers.OnUpdateTicked_RecalculateHighlightedTiles;
        Helper.Events.GameLoop.ReturnedToTitle += (_, _) => { _hotbar = null; };
        Helper.Events.GameLoop.DayEnding += (_, _) => { _hotbar = null; };
    }
    
    private static class EventHandlers
    {
        private const int TicksToCheckPlayerPosition = 5;
        private const int MouseWheelDeltaPerOneAbility = 64;

        private static bool _hotbarKeyHeld;

        private static int _prevTileX;
        private static int _prevTileY;

        private static int _mouseWheelPlusDelta;
        private static int _mouseWheelMinusDelta;

        public static void OnRenderedHud_Draw(object? sender, RenderedHudEventArgs e)
        {
            if (!Context.IsPlayerFree) return;
            Hotbar().draw(e.SpriteBatch);
        }

        public static void OnWindowResized_UpdatePosition(object? sender, WindowResizedEventArgs e)
        {
            if (!Context.IsPlayerFree) return;
            Hotbar()._dirty = true;
        }

        public static void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsPlayerFree) return;
            var hotbar = Hotbar();
            SButton.MouseLeft.TryGetController(out var controllerButtons);
            if (e.Button == SButton.MouseLeft || e.Button == controllerButtons.ToSButton())
            {
                var scaled = SUtility.ModifyCoordinatesForUIScale(e.Cursor.ScreenPixels);
                var x = (int)scaled.X;
                var y = (int)scaled.Y;
                if (hotbar.isWithinBounds(x, y) && hotbar._abilityComponents.Any())
                {
                    Log.Trace("Registered click on ability hotbar.");
                    hotbar.receiveLeftClick(x, y);
                    TileHighlighting.ClearHighlightedTiles();
                    // set false to recalculate highlighted abilities if corresponding keys are pressed
                    _hotbarKeyHeld = false;
                    if (e.Button == SButton.MouseLeft) 
                        Helper.Input.Suppress(SButton.MouseLeft);
                    else 
                        Helper.Input.Suppress(controllerButtons.ToSButton());
                }
            }
            if (!_hotbarKeyHeld && Config.HotbarKey.IsDown() && hotbar.IsSelected())
            {
                Log.Trace("Registered hotbar key holding with ability selected.");
                _hotbarKeyHeld = true;
                var ability = hotbar.Current;
                TileHighlighting.HighlightAbility(ability);
            }

            if (Config.HotbarKey.IsDown() && Config.HotbarNextKey.IsDown() && hotbar.IsSelected())
            {
                hotbar.Next();
                TileHighlighting.HighlightAbility(hotbar.Current);
            }

            if (Config.UseAbilityKey.IsDown() && hotbar.IsSelected())
            {
                Log.Trace("Registered use ability key usage.");
                var ability = hotbar.Current;
                AbilityManager.TriggerAbility(ability);
            }
        }

        /// <summary>
        /// Stop highlighting affected by ability tiles once one of <see cref="ModConfig.HotbarKey"/> combinations is released.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e"><see cref="ButtonsChangedEventArgs"/>.</param>
        public static void OnButtonReleased_ClearHighlighting(object? sender, ButtonsChangedEventArgs e)
        {
            if (!Context.IsPlayerFree) return;
            var released = e.Released.ToList();
            if (!released.Any()) return;
            if (Config.HotbarKey.AnyEquals(released))
            {
                _hotbarKeyHeld = false;
                TileHighlighting.ClearHighlightedTiles();
            }
        }

        /// <summary>
        /// Recalculate affected tiles when the cursor moves to account for abilities relative to cursor.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">See <see cref="CursorMovedEventArgs"/>.</param>
        public static void OnCursorMoved(object? sender, CursorMovedEventArgs e)
        {
            var scaled = SUtility.ModifyCoordinatesForUIScale(e.NewPosition.ScreenPixels);
            var x = (int)scaled.X;
            var y = (int)scaled.Y;
            var hotbar = Hotbar();
            hotbar.performHoverAction(x, y);
            if (!Context.IsPlayerFree) return;
            if (ShouldHighlight) 
                TileHighlighting.HighlightAbility(hotbar.Current);
        }

        public static void OnMouseWheelScrolled(object? sender, MouseWheelScrolledEventArgs e)
        {
            if (!_hotbarKeyHeld || !Hotbar().IsSelected()) return;
            Helper.Input.SuppressScrollWheel();
            if (e.Delta >= 0) _mouseWheelMinusDelta -= e.Delta;
            else _mouseWheelPlusDelta -= e.Delta;
            
            var hotbar = Hotbar();
            if (_mouseWheelPlusDelta >= MouseWheelDeltaPerOneAbility)
                hotbar.Next();
            else if (_mouseWheelMinusDelta <= -MouseWheelDeltaPerOneAbility)
                hotbar.Previous();
            if (_mouseWheelPlusDelta >= MouseWheelDeltaPerOneAbility || 
                _mouseWheelMinusDelta <= -MouseWheelDeltaPerOneAbility)
            {
                TileHighlighting.HighlightAbility(hotbar.Current);
                _mouseWheelPlusDelta = 0;
                _mouseWheelMinusDelta = 0;
            }
        }

        /// <summary>
        /// Recalculate affected tiles when the player moves to account for abilities relative to player.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">See <see cref="UpdateTickedEventArgs"/>.</param>
        public static void OnUpdateTicked_RecalculateHighlightedTiles(object? sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsPlayerFree) return;
            var player = Game1.player;
            var playerTileX = (int) player.Tile.X;
            var playerTileY = (int) player.Tile.Y;
            if (e.IsMultipleOf(TicksToCheckPlayerPosition) && (playerTileX != _prevTileX || playerTileY != _prevTileY) && ShouldHighlight)
            {
                _prevTileX = playerTileX;
                _prevTileY = playerTileY;
                TileHighlighting.HighlightAbility(Hotbar().Current);
            }
        }

        private static bool ShouldHighlight => _hotbarKeyHeld && Hotbar().IsSelected();
    }
}
