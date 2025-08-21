using LoginApp.Models;

namespace LoginApp.Pages;

public partial class HomePage : ContentPage
{
    Usuario _usuario;
    public HomePage()
    {
        _usuario = new Usuario();

        this.BindingContext = _usuario;

        InitializeComponent();
    }



    private async void ImageButton_Clicked(object sender, EventArgs e)
    {
        App.Current.MainPage = new NavigationPage(new Perfil());
    }

}