using FamilyRoots.UI.Features.FamilyTree.Models;

namespace FamilyRoots.UI.Features.FamilyTree.Views;

/// <summary>Displays the people and connections of a family tree.</summary>
public sealed class FamilyTreeGraphicsView : GraphicsView
{
    /// <summary>Identifies the bindable collection of people displayed on the family tree.</summary>
    public static readonly BindableProperty PeopleProperty = BindableProperty.Create(
        nameof(People),
        typeof(IReadOnlyCollection<FamilyTreePerson>),
        typeof(FamilyTreeGraphicsView),
        defaultValue: null,
        propertyChanged: OnPeopleChanged);

    private readonly FamilyTreeDrawable drawable = new();

    /// <summary>Initializes the family tree graphics view.</summary>
    public FamilyTreeGraphicsView()
    {
        Drawable = drawable;
    }

    /// <summary>Gets or sets the people displayed on the family tree.</summary>
    public IReadOnlyCollection<FamilyTreePerson>? People
    {
        get => (IReadOnlyCollection<FamilyTreePerson>?)GetValue(PeopleProperty);
        set => SetValue(PeopleProperty, value);
    }

    private static void OnPeopleChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var view = (FamilyTreeGraphicsView)bindable;
        view.drawable.People = (IReadOnlyCollection<FamilyTreePerson>?)newValue ?? [];
        view.Invalidate();
    }
}
