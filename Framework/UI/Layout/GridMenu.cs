using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.UI.Components;
using CombatExtended.Framework.Util;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Layout;

public enum GridMenuOrientation
{
    Horizontal,
    Vertical
}

/// <summary>
/// The menu that can display its components in a vertical or horizontal grid.
/// </summary>
/// <typeparam name="TC">The type of component.</typeparam>
public abstract class GridMenu<TC> : IClickableMenu where TC : IComponent
{
    /// <summary>
    /// The orientation of the grid.
    /// </summary>
    public GridMenuOrientation Orientation { get; set; }
    
    /// <summary>
    /// The size of single component.
    /// </summary>
    public Rectangle ComponentSize { get; set; }

    /// <summary>
    /// The list of components to display in a grid.
    /// </summary>
    public List<TC> Components { get; set; } = new ();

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
    public int ColAmount;
    /// <summary>
    /// The current amount of rows in the grid.
    /// </summary>
    public int RowAmount;

    public GridMenu(Rectangle componentSize, GridMenuOrientation orientation, int rowMaxAmount, int columnMaxAmount)
    {
        ComponentSize = componentSize;
        Orientation = orientation;
        RowMaxAmount = rowMaxAmount;
        ColumnMaxAmount = columnMaxAmount;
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
        if (componentAmount is 0) Components.Clear();
    }

    /// <summary>
    /// Get the screen coordinates of the component with given <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The index of the component.</param>
    /// <param name="x">The screen X coordinate of the component.</param>
    /// <param name="y">The screen Y coordinate of the component.</param>
    public void GetGridPosition(int index, out int x, out int y)
    {
        switch (Orientation)
        {
            case <= GridMenuOrientation.Horizontal:
                x = index % ColAmount * ComponentSize.Width;
                y = index / ColAmount * ComponentSize.Height;
                return;
            case >= GridMenuOrientation.Vertical:
                x = index / RowAmount * ComponentSize.Width;
                y = index % RowAmount * ComponentSize.Height;
                return;
        }
    }
    
    /// <summary>
    /// Find the component on <paramref name="x"/>, <paramref name="y"/> position, if any.
    /// </summary>
    /// <param name="x">The screen X coordinate to search for the component.</param>
    /// <param name="y">The screen Y coordinate to search for the component.</param>
    /// <param name="component">The found component, if any.</param>
    /// <returns>Whether the component was found.</returns>
    protected bool TryFindComponent(int x, int y, [MaybeNullWhen(false)]out TC component) => 
        Components.TryFind(component => component.Contains(x, y), out component);
}
