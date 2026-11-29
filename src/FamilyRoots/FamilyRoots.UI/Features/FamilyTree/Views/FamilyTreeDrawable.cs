using FamilyRoots.UI.Features.FamilyTree.Models;

namespace FamilyRoots.UI.Features.FamilyTree.Views;

/// <summary>Draws the people and connections of a family tree.</summary>
public sealed class FamilyTreeDrawable : IDrawable
{
    private const float CardWidth = 200;
    private const float CardHeight = 70;

    /// <summary>Gets or sets the people displayed on the family tree.</summary>
    public IReadOnlyCollection<FamilyTreePerson> People { get; set; } = [];

    /// <summary>Draws the family tree on the provided canvas.</summary>
    /// <param name="canvas">The canvas used to draw the tree.</param>
    /// <param name="dirtyRect">The area that needs to be redrawn.</param>
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var peopleById = People.ToDictionary(person => person.Id);

        canvas.StrokeColor = Colors.Gray;
        canvas.StrokeSize = 2;

        foreach (var person in People)
        {
            foreach (var connection in person.Connections)
            {
                if (peopleById.TryGetValue(connection.TargetPersonId, out var target))
                {
                    canvas.DrawLine(person.X, person.Y, target.X, target.Y);
                }
            }
        }

        foreach (var person in People)
        {
            var left = person.X - CardWidth / 2;
            var top = person.Y - CardHeight / 2;

            canvas.FillColor = Colors.White;
            canvas.FillRoundedRectangle(left, top, CardWidth, CardHeight, 8);

            canvas.StrokeColor = Colors.Gray;
            canvas.DrawRoundedRectangle(left, top, CardWidth, CardHeight, 8);

            canvas.FontColor = Colors.Black;
            canvas.FontSize = 14;
            canvas.DrawString(
                person.DisplayName,
                left + 8,
                top,
                CardWidth - 16,
                CardHeight,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);
        }
    }
}
