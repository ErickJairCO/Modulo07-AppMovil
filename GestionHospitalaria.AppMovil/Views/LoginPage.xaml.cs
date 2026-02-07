using GestionHospitalaria.AppMovil.Services;

namespace GestionHospitalaria.AppMovil.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;
    public LoginPage()
	{
		InitializeComponent();
        _authService = new AuthService();
    }

    private async void OnIngresarClicked(object sender, EventArgs e)
    {
        string usuario = txtUsuario.Text;
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Atención", "Por favor, ingresa tus credenciales.", "Aceptar");
            return;
        }

        bool esValido = await _authService.LoginAsync(usuario, password);

        if (esValido)
        {
            await Navigation.PushAsync(new MainPage());
        }
        else
        {
            await DisplayAlert("Error de Autenticación",
                "Usuario o contraseña incorrectos. Inténtalo de nuevo.",
                "Reintentar");

            txtPassword.Text = string.Empty;
            txtPassword.Focus();
        }
    }
}