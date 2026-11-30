using FamilyRoots.UI.Features.FamilyTree.ViewModels;

namespace FamilyRoots.UI.Features.FamilyTree.Views;

/// <summary>Displays the family tree.</summary>
public partial class FamilyTreePage : ContentPage
{
    /// <summary>Initializes the family tree page.</summary>
    /// <param name="viewModel">The ViewModel that provides family tree data.</param>
    public FamilyTreePage(FamilyTreeViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}
