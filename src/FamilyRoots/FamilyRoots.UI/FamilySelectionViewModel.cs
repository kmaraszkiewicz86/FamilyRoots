using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FamilyRoots.UI.Features.FamilyTree.Views;

namespace FamilyRoots.UI
{
    /// <summary>Provides navigation to the available family trees.</summary>
    public sealed class FamilySelectionViewModel : ObservableObject
    {
        /// <summary>Initializes the family selection commands.</summary>
        public FamilySelectionViewModel()
        {
            OpenMaraszkiewiczCommand = new AsyncRelayCommand(OpenMaraszkiewiczAsync);
        }

        /// <summary>Gets the command that opens the Maraszkiewicz family tree.</summary>
        public IAsyncRelayCommand OpenMaraszkiewiczCommand { get; }

        private static async Task OpenMaraszkiewiczAsync()
        {
            await Shell.Current.GoToAsync(nameof(FamilyTreePage));
        }
    }
}
