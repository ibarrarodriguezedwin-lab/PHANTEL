using System.ComponentModel;

namespace PHANTEL.Helpers
{
    /// <summary>
    /// Entrega los textos al XAML y avisa cuando cambia el idioma,
    /// para que lo que ya está en pantalla se actualice sin reiniciar la app.
    /// </summary>
    public class LocalizadorTextos : INotifyPropertyChanged
    {
        public static LocalizadorTextos Instancia { get; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        public string this[string clave] => Textos.T(clave);

        public void Notificar()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        }
    }
}
