using CombatExtended.Framework.Core.Misc.ActionPoints;
using CombatExtended.Framework.UI.Components;
using CombatExtended.Framework.UI.Layout;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.UI.Interface;

public class ActionPointIcons : GridMenu<ActionPointComponent>
{

    private static ActionPointIcons? _icons;
    public static ActionPointIcons Icons () => _icons ??= new ActionPointIcons();

    private List<ActionPoint> _actionPoints = new();

    private const int IconSize = 16;

    private const int ScaledIconSize = IconSize * 4;

    private const int ScaledFullIconSizeWidth = ScaledIconSize + 8;
    private const int ScaledFullIconSizeHeight = ScaledIconSize + Utility.DigitHeight * 3 + 4;
    
    private int Hovered { get; set; } = -1;
    
    private int _hoverPositionX;
    private int _hoverPositionY;

    private bool _dirty = true;

    private ActionPointIcons() : base(new Rectangle(0, 0, ScaledFullIconSizeWidth, ScaledFullIconSizeHeight), GridMenuOrientation.Horizontal,
        -1, (int)(Game1.uiViewport.Width * 0.1 / ScaledFullIconSizeWidth))
    {
        xPositionOnScreen = 16;
        yPositionOnScreen = 16;
    }
    
    public static void Register()
    {
        Helper.Events.Display.RenderedHud += EventHandlers.OnRenderedHud_Draw;
        Helper.Events.Display.WindowResized += EventHandlers.OnWindowResized_UpdatePosition;
        Helper.Events.Input.CursorMoved += EventHandlers.OnCursorMoved_HandleCursorHover;
        Helper.Events.GameLoop.ReturnedToTitle += (_, _) => { _icons = null; };
        Helper.Events.GameLoop.DayEnding += (_, _) => { _icons = null; };
    }
    
    public void NotifyActionPointsUpdated()
    {
        Hovered = -1;
        _actionPoints = ActionPointManager.ActionPoints.Values.ToList();
        // some stability ig
        _actionPoints.Sort((ap1, ap2) => ap1.Id.CompareTo(ap2.Id));
        _dirty = true;
    }

    public override void draw(SpriteBatch b)
    {
        if (Game1.activeClickableMenu != null) return;
        if (_dirty)
        {
            Update(_actionPoints);
            _dirty = false;
        }
        if (Components.Count <= 0) return;
        foreach (var actionPointComponent in Components)
        {
            actionPointComponent.Draw(b, Game1.smallFont, 0, 0);
        }
        if (Hovered is not -1)
        {
            Components[Hovered].OnHover(b, _hoverPositionX, _hoverPositionY);
        }
    }

    public override void performHoverAction(int x, int y)
    {
        if (!isWithinBounds(x, y) || !TryFindComponent(x, y, out var component))
        {
            Hovered = -1;
            return;
        }
        Hovered = component.Index;
        _hoverPositionX = x;
        _hoverPositionY = y;
        base.performHoverAction(x, y);
    }

    private void Update(List<ActionPoint> updated)
    {
        UpdateGrid(updated.Count, () => 16, () => 16);
        if (updated.Count is 0)
        {
            Components.Clear();
            return;
        }
        var updatedComponents = new List<ActionPointComponent>();
        foreach (var (ap, index) in _actionPoints.Select((ap, index) => (ap, index)))
        {
            var yOffset = index / ColAmount * ScaledFullIconSizeHeight;
            var xIndex = index % ColAmount;
            var bounds = new Rectangle(xPositionOnScreen + xIndex * ScaledFullIconSizeWidth,
                yPositionOnScreen + yOffset, ScaledFullIconSizeWidth, ScaledFullIconSizeHeight);
            updatedComponents.Add(new ActionPointComponent(ap, bounds, index));
        }
        UpdateComponents(updatedComponents);
        if (Hovered >= updatedComponents.Count) 
            Hovered = -1;
    }

    private static class EventHandlers
    {
        public static void OnRenderedHud_Draw(object? sender, RenderedHudEventArgs e)
        {
            if (!Context.IsPlayerFree) return;
            Icons().draw(e.SpriteBatch);
        }

        public static void OnWindowResized_UpdatePosition(object? sender, WindowResizedEventArgs e)
        {
            if (!Context.IsPlayerFree) return;
            Icons()._dirty = true;
        }

        public static void OnCursorMoved_HandleCursorHover(object? sender, CursorMovedEventArgs e)
        {
            var scaled = SUtility.ModifyCoordinatesForUIScale(e.NewPosition.ScreenPixels);
            var x = (int)scaled.X;
            var y = (int)scaled.Y;
            Icons().performHoverAction(x, y);
        }
    }
}
