using FruitDemo.ViewModels;

namespace FruitDemo
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel mainPageViewModel;

        public MainPage(MainPageViewModel mainPageViewModel)
        {
            InitializeComponent();
            this.mainPageViewModel = mainPageViewModel;
            BindingContext = this.mainPageViewModel;
        }
    }
}
