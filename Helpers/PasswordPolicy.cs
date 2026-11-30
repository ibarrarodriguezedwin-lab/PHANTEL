namespace PHANTEL.Helpers
{
    /// <summary>
    /// Reglas para crear o cambiar contraseñas: 8 caracteres o más, con mayúscula,
    /// minúscula, número y carácter especial.
    /// </summary>
    public static class PasswordPolicy
    {
        public const int LongitudMinima = 8;

        public const string Reglas =
            "Mínimo 8 caracteres, con mayúscula, minúscula, número y carácter especial.";

        public static bool TieneLongitud(string? p) => (p ?? string.Empty).Length >= LongitudMinima;
        public static bool TieneMayuscula(string? p) => (p ?? string.Empty).Any(char.IsUpper);
        public static bool TieneMinuscula(string? p) => (p ?? string.Empty).Any(char.IsLower);
        public static bool TieneNumero(string? p) => (p ?? string.Empty).Any(char.IsDigit);
        public static bool TieneEspecial(string? p) =>
            (p ?? string.Empty).Any(c => !char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c));

        public static bool EsValida(string? p) =>
            TieneLongitud(p) && TieneMayuscula(p) && TieneMinuscula(p) && TieneNumero(p) && TieneEspecial(p);

        /// <summary>Devuelve null si la contraseña es válida; si no, qué le falta.</summary>
        public static string? Validar(string? p)
        {
            if (EsValida(p)) return null;

            var faltan = new List<string>();
            if (!TieneLongitud(p)) faltan.Add($"{LongitudMinima} caracteres o más");
            if (!TieneMayuscula(p)) faltan.Add("una mayúscula");
            if (!TieneMinuscula(p)) faltan.Add("una minúscula");
            if (!TieneNumero(p)) faltan.Add("un número");
            if (!TieneEspecial(p)) faltan.Add("un carácter especial (por ejemplo ! @ # $ %)");

            return "Tu contraseña necesita: " + string.Join(", ", faltan) + ".";
        }

        /// <summary>Lista de requisitos y si se cumplen, para mostrarlos mientras se escribe.</summary>
        public static List<(string Texto, bool Cumple)> Evaluar(string? p) => new()
        {
            ($"{LongitudMinima} caracteres o más", TieneLongitud(p)),
            ("Una mayúscula", TieneMayuscula(p)),
            ("Una minúscula", TieneMinuscula(p)),
            ("Un número", TieneNumero(p)),
            ("Un carácter especial (! @ # $ %)", TieneEspecial(p))
        };
    }
}