using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionHospitalaria.Contracts.Dtos.GestionMedica;
using System.Collections.ObjectModel;

namespace GestionHospitalaria.AppMovil.ViewModels;

public partial class HistorialViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<ConsultaResumenDto> consultas;

    public HistorialViewModel()
    {
        Consultas = new ObservableCollection<ConsultaResumenDto>();
        CargarDatosDummy();
    }

    private void CargarDatosDummy()
    {
        // Simulamos los datos que pide tu diseño: Fecha (como Título) e ID (como subtítulo/referencia)
        Consultas.Add(new ConsultaResumenDto { IdConsulta = 1024, FechaHora = DateTime.Now.AddDays(-2), NombreMedico = "Consulta Médica" });
        Consultas.Add(new ConsultaResumenDto { IdConsulta = 1025, FechaHora = DateTime.Now.AddDays(-10), NombreMedico = "Consulta Médica" });
        Consultas.Add(new ConsultaResumenDto { IdConsulta = 1026, FechaHora = DateTime.Now.AddDays(-30), NombreMedico = "Consulta Médica" });
    }

    [RelayCommand]
    private async Task SeleccionarConsulta(ConsultaResumenDto consulta)
    {
        if (consulta == null) return;

        // Aquí es donde pasaremos a la siguiente página de desglose más adelante
        // await Shell.Current.GoToAsync($"{nameof(DetalleConsultaPage)}", new Dictionary<string, object> { { "Consulta", consulta } });

        await App.Current.MainPage.DisplayAlert("Navegación", $"Abriendo detalle de la consulta #{consulta.IdConsulta}", "OK");
    }
}