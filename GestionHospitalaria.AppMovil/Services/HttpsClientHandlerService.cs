namespace GestionHospitalaria.AppMovil.Services;

public class HttpsClientHandlerService
{
    // Cambiamos HttpClientHandler por HttpMessageHandler
    public HttpMessageHandler GetPlatformMessageHandler()
    {
#if ANDROID
        var handler = new Xamarin.Android.Net.AndroidMessageHandler();
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
        {
            // Permite el certificado de desarrollo de localhost
            if (cert != null && cert.Issuer.Equals("CN=localhost"))
                return true;

            return errors == System.Net.Security.SslPolicyErrors.None;
        };
        return handler;
#else
        // Para Windows o iOS usamos el handler estándar
        return new HttpClientHandler();
#endif
    }
}