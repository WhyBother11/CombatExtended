using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.UI.Components;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Layout;

public enum GridMenuOrientation
{
    Horizontal,
    Vertical
}

public abstract class GridMenu<TC> : IClickableMenu where TC : IComponent
{
    /// <summary>
    /// The orientation of the grid.
    /// </summary>
    protected GridMenuOrientation Orientation { get; set; }
    
    /// <summary>
    /// The size of single component.
    /// </summary>
    protected Rectangle ComponentSize { get; set; }

    /// <summary>
    /// The list of components to display in a grid.
    /// </summary>
    protected List<TC> Components { get; set; } = new ();

    /// <summary>
    /// The maximum amount of rows in the grid.
    /// </summary>
    protected int RowMaxAmount;
    /// <summary>
    /// The maximum amount of columns in the grid.
    /// </summary>
    protected int ColumnMaxAmount;
    
    /// <summary>
    /// The current amount of columns in the grid.
    /// </summary>
    protected int ColAmount;
    /// <summary>
    /// The current amount of rows in the grid.
    /// </summary>
    protected int RowAmount;

    public GridMenu(Rectangle componentSize, GridMenuOrientation orientation, int rowMaxAmount, int columnMaxAmount)
    {
        ComponentSize = componentSize;
        Orientation = orientation;
        RowMaxAmount = rowMaxAmount;
        ColumnMaxAmount = columnMaxAmount;
    }

    public virtual void UpdateComponents(List<TC> components)
    {
        Components = components;
    }

    /// <summary>
    /// Update the grid, modifying <see cref="RowAmount"/>, <see cref="ColAmount"/>, as well as position on screen and total
    /// menu size.
    /// </summary>
    /// <param name="componentAmount">The updated amount of components.</param>
    /// <param name="adjustX">The function to update X coordinate of position on screen once amount of columns and rows and
    /// size are updated.</param>
    /// <param name="adjustY">The function to update Y coordinate of position on screen once amount of columns and rows and
    /// size are updated.</param>
    public virtual void UpdateGrid(int componentAmount, Func<int> adjustX, Func<int> adjustY)
    {
        if (Orientation is GridMenuOrientation.Vertical)
        {
            RowAmount = Math.Min(componentAmount, RowMaxAmount);
            ColAmount = RowAmount == 0 ? 0 : (int)MathF.Ceiling((float)componentAmount / RowAmount);
        }
        else
        {
            ColAmount = Math.Min(componentAmount, ColumnMaxAmount);
            RowAmount = ColAmount == 0 ? 0 : (int)MathF.Ceiling((float)componentAmount / ColAmount);
        }
        width = ComponentSize.Width * ColAmount;
        height = ComponentSize.Height * RowAmount;
        xPositionOnScreen = adjustX.Invoke();
        yPositionOnScreen = adjustY.Invoke();
    }
    
    /// <summary>
    /// Find the component on <paramref name="x"/>, <paramref name="y"/> position, if any.
    /// </summary>
    /// <param name="x">The screen X coordinate to search for the component.</param>
    /// <param name="y">The screen Y coordinate to search for the component.</param>
    /// <param name="component">The found component, if any.</param>
    /// <returns>Whether the component was found.</returns>
    protected bool TryFindComponent(int x, int y, [MaybeNullWhen(false)]out TC component)
    {
        foreach (var comp in Components)
        {
            if (comp.Contains(x, y))
            {
                component = comp;
                return true;
            }
        }
        component = default;
        return false;
    }
}
