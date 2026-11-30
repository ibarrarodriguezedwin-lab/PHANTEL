using Microsoft.Maui.Controls.Xaml;

namespace PHANTEL.Helpers
{
    /// <summary>
    /// Uso en XAML:  Text="{helpers:Texto exp_buscar}"
    /// (con xmlns:helpers="clr-namespace:PHANTEL.Helpers")
    /// </summary>
    [ContentProperty(nameof(Clave))]
    public class TextoExtension : IMarkupExtension<BindingBase>
    {
        public string Clave { get; set; } = string.Empty;

        public BindingBase ProvideValue(IServiceProvider serviceProvider) => new Binding
        {
            Mode = BindingMode.OneWay,
            Path = $"[{Clave}]",
            Source = LocalizadorTextos.Instancia
        };

        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
            => ProvideValue(serviceProvider);
    }
}
