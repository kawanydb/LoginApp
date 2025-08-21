using System;
using Microsoft.Maui.Controls;

namespace LoginApp.Pages
{
    public partial class PoliticaEPrivacidade : ContentPage
    {
        public PoliticaEPrivacidade()
        {
            InitializeComponent();
        }

        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            // volta se houver página anterior; senão, ajuste para a sua tela inicial
            if (Navigation.NavigationStack.Count > 1)
                await Navigation.PopAsync();
            else
                await Navigation.PushAsync(new LoginUuarioPage());
        }

        private async void OnPerfilClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Perfil());
        }
    }
}
