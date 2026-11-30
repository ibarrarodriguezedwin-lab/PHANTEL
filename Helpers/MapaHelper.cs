using PHANTEL.Models;

namespace PHANTEL.Helpers
{
    public static class MapaHelper
    {
        /// <summary>Abre el mapa en la dirección del local del técnico.</summary>
        public static async Task AbrirLocalAsync(Usuario? tecnico)
        {
            if (tecnico == null || string.IsNullOrWhiteSpace(tecnico.DireccionLocal))
                return;

            try
            {
                string consulta = Uri.EscapeDataString($"{tecnico.DireccionLocal.Trim()}, México");
                await Launcher.Default.OpenAsync(new Uri($"https://www.google.com/maps/search/?api=1&query={consulta}"));
            }
            catch (Exception ex)
            {
                var pagina = Application.Current?.Windows.FirstOrDefault()?.Page;
                if (pagina != null)
                    await pagina.DisplayAlertAsync("Mapa", $"No se pudo abrir el mapa: {ex.Message}", "OK");
            }
        }
    }
}