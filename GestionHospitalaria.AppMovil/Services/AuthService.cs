using GestionHospitalaria.Contracts.Dtos.Usuarios;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace GestionHospitalaria.AppMovil.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://10.0.2.2:5143/login";

        public AuthService()
        {
            // Instanciamos el handler especial
            var handlerService = new HttpsClientHandlerService();
            _httpClient = new HttpClient(handlerService.GetPlatformMessageHandler());
        }

        public async Task<bool> LoginAsync(string usuario, string password)
        {
            try
            {
                var loginDto = new { Usuario = usuario, Password = password };
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}login", loginDto);

                if (!response.IsSuccessStatusCode)
                {
                    // Esto te dirá en la consola de Visual Studio qué dijo la API (401, 404, 500, etc)
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Error de API: {response.StatusCode} - {errorContent}");
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                // Si entra aquí, es que ni siquiera pudo llegar a la API (Error de red)
                System.Diagnostics.Debug.WriteLine($"EXCEPCIÓN DE RED: {ex.Message}");
                return false;
            }
            /*
            try
            {
                var loginDto = new { Usuario = usuario, Password = password };
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}login", loginDto);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                // Útil para ver qué falló exactamente durante la prueba
                System.Diagnostics.Debug.WriteLine($"Error de Login: {ex.Message}");
                return false;
            }*/
        }
    }
}
