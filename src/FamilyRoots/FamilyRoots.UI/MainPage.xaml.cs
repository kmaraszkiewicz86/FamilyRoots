namespace FamilyRoots.UI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage(FamilySelectionViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
