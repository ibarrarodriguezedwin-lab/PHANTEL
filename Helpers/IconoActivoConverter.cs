using System.Globalization;

namespace PHANTEL.Helpers
{
    /// <summary>
    /// Pinta el icono de la barra inferior según el color de su texto:
    /// blanco puro cuando la pestaña está activa, blanco atenuado cuando no lo está.
    /// </summary>
    public class IconoActivoConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Color color)
            {
                bool activo = color.Red > 0.95f && color.Green > 0.95f && color.Blue > 0.95f;
                return new SolidColorBrush(activo ? Colors.White : Color.FromRgba(1f, 1f, 1f, 0.55f));
            }

            return new SolidColorBrush(Colors.White);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}