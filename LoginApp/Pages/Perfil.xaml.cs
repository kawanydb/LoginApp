using LoginApp.Models;
using Microsoft.Maui.Controls;

namespace LoginApp.Pages
{
    public partial class Perfil : ContentPage
    {
        public Perfil()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CarregarDadosUsuario();
        }

        private async void CarregarDadosUsuario()
        {
            if (App.Usuario != null) // já tem o ID do usuário logado
            {
                var usuarioBanco = await App.BancoDados.UsuarioDataTable.ObtemIdUsuario(App.Usuario.Id);

                if (usuarioBanco != null)
                {
                    BindingContext = usuarioBanco;
                }
            }
            else
            {
                await DisplayAlert("Erro", "Nenhum usuário logado encontrado.", "OK");
            }
        }

        private void ImageButton_Clicked(object sender, EventArgs e)
        {
            App.Current.MainPage = new NavigationPage(new HomePage());
        }

        private void btnRegistrar_Clicked(object sender, EventArgs e)
        {
            App.Current.MainPage = new NavigationPage(new LoginUuarioPage());
        }

        private async void Button_Clicked_1(object sender, EventArgs e)
        {
            var usuarioAtual = BindingContext as Usuario ?? App.Usuario;

            if (usuarioAtual == null)
            {
                await DisplayAlert("Erro", "Nenhum usuário para editar.", "OK");
                return;
            }

            await Navigation.PushAsync(new EditaInformacao(usuarioAtual));
        }

        private void Button_Clicked(object sender, EventArgs e)
        {

        }
    }
}
