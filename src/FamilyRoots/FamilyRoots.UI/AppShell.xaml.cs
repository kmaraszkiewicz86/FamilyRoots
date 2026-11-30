namespace FamilyRoots.UI
{
    using FamilyRoots.UI.Features.FamilyTree.Views;

    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(FamilyTreePage), typeof(FamilyTreePage));
        }
    }
}
