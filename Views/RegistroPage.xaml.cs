using PHANTEL.Helpers;
using PHANTEL.Models;
using PHANTEL.Services;

namespace PHANTEL.Views
{
    public partial class RegistroPage : ContentPage
    {
        private readonly CloudDatabaseService _dbService = new();

        public RegistroPage()
        {
            InitializeComponent();
        }

        private void OnRolChanged(object sender, EventArgs e)
        {
            if (pickerRol.SelectedIndex == -1)
            {
                layoutSeccionTecnico.IsVisible = false;
                cardTerminosCondiciones.IsVisible = false;
                chkAceptoTerminos.IsChecked = false;
                ActualizarEstadoBotonRegistro();
                return;
            }

            bool esTecnico = pickerRol.SelectedIndex == 1;
            layoutSeccionTecnico.IsVisible = esTecnico;
            cardTerminosCondiciones.IsVisible = true;
            chkAceptoTerminos.IsChecked = false;

            if (esTecnico)
            {
                lblTituloTerminos.Text = "Condiciones Legales y Operativas — Perfil Técnico";
                lblResumenTerminos.Text =
                    "• Traslado ($8/km): Se entrega 100% íntegro para tu movilidad.\n" +
                    "• Comisión PHANTEL (3%): Se retiene únicamente sobre el presupuesto aceptado.\n" +
                    "• Cierre con PIN: El pago en custodia se libera cuando el cliente te entrega su PIN de 4 dígitos al terminar.\n" +
                    "• Tratos por fuera: Prohibido acordar o cobrar servicios fuera de PHANTEL; la plataforma no responde por trabajos externos.\n" +
                    "• Disciplina: Acumular 3 reportes suspende la cuenta automáticamente; fraude o agresión conllevan baneo inmediato.";
                lblCheckTerminos.Text = "He leído y acepto los Términos de Técnico, comisiones, cierre por PIN y reglas de conducta PHANTEL.";
            }
            else
            {
                lblTituloTerminos.Text = "Condiciones Legales y Protección al Cliente";
                lblResumenTerminos.Text =
                    "• Proceso del servicio: Solicitas cita → recibes presupuesto → pagas en custodia PHANTEL → entregas tu PIN de 4 dígitos solo al quedar satisfecho.\n" +
                    "• Dinero protegido: Tu pago permanece resguardado en custodia y solo se libera con tu PIN, salvo que se comprueben irregularidades o fraude de tu parte.\n" +
                    "• Tratos por fuera: Si realizas acuerdos o pagos por fuera de la app, PHANTEL se deslinda de cualquier garantía, daño o reembolso.\n" +
                    "• Conducta: Con 3 reportes acumulados tu cuenta quedará inhabilitada; faltas graves conllevan baneo inmediato.";
                lblCheckTerminos.Text = "He leído y acepto los Términos de Cliente, el sistema de custodia con PIN y las políticas de conducta PHANTEL.";
            }

            ActualizarEstadoBotonRegistro();
        }

        private void OnTerminosCheckedChanged(object? sender, CheckedChangedEventArgs e)
        {
            ActualizarEstadoBotonRegistro();
        }

        private void ActualizarEstadoBotonRegistro()
        {
            bool habilitado = pickerRol.SelectedIndex != -1 && chkAceptoTerminos.IsChecked;
            btnRegistrarCuenta.IsEnabled = habilitado;
            btnRegistrarCuenta.BackgroundColor = habilitado ? Color.FromArgb("#0088FF") : Color.FromArgb("#2C2C2E");
            btnRegistrarCuenta.TextColor = habilitado ? Colors.White : Color.FromArgb("#8E8E93");
            btnRegistrarCuenta.Text = habilitado
                ? "Registrar Cuenta en la Nube"
                : "Acepta los términos para continuar";
        }

        private async void OnVerTerminosCompletosClicked(object sender, EventArgs e)
        {
            bool esTecnico = pickerRol.SelectedIndex == 1;

            string titulo = esTecnico
                ? "Contrato de Prestación y Uso — Técnico PHANTEL"
                : "Términos y Condiciones de Uso — Cliente PHANTEL";

            string textoCompleto = esTecnico
                ? "1. PROCESO OPERATIVO Y CUSTODIA:\n" +
                  "Recibirás solicitudes de servicio, emitirás un presupuesto formal y, una vez aprobado y pagado por el cliente en PHANTEL, el dinero quedará resguardado en custodia hasta finalizar el trabajo.\n\n" +
                  "2. LIBERACIÓN MEDIANTE PIN DE SEGURIDAD:\n" +
                  "Al concluir la reparación, deberás solicitar al cliente su PIN único de 4 dígitos e ingresarlo en la app para liberar tus fondos a saldo disponible.\n\n" +
                  "3. ESQUEMA DE COMISIONES:\n" +
                  "• Traslado ($8.00 MXN/km): 100% libre de comisión.\n" +
                  "• Comisión PHANTEL: 3% sobre el monto del presupuesto de reparación.\n" +
                  "• Disputa procedente: Penalización adicional del 5% por abandono, incumplimiento o servicio deficiente.\n\n" +
                  "4. PROHIBICIÓN DE TRATOS POR FUERA:\n" +
                  "Queda estrictamente prohibido solicitar pagos directos o evadir la plataforma. PHANTEL no se hace responsable por acuerdos externos y sancionará dicha práctica.\n\n" +
                  "5. POLÍTICA DE REPORTES Y BANEO:\n" +
                  "• Conductas irregulares generan advertencias formales.\n" +
                  "• Al acumular 3 reportes validados, la cuenta quedará suspendida automáticamente.\n" +
                  "• Fraude, suplantación de identidad (KYC falso), robo o agresión ameritan baneo definitivo inmediato."
                : "1. FLUJO DEL SERVICIO EN PHANTEL:\n" +
                  "Exploras técnicos verificados, agendas tu cita, revisas el presupuesto detallado y realizas el pago dentro de la plataforma. Tu dinero queda retenido en custodia hasta que el técnico concluya.\n\n" +
                  "2. PROTECCIÓN DE TU DINERO Y PIN DE ENTREGA:\n" +
                  "Tu dinero está protegido por PHANTEL mientras no se detecten irregularidades o mal uso de tu parte. Al terminar el trabajo y verificar que funciona correctamente, entregarás tu PIN de 4 dígitos al técnico para liberar el pago.\n\n" +
                  "3. DESLINDE POR TRATOS FUERA DE LA PLATAFORMA:\n" +
                  "Si decides contratar, negociar o pagar en efectivo/transferencia directa por fuera de PHANTEL, pierdes automáticamente el respaldo de custodia, garantía y arbitraje; PHANTEL no se hace responsable.\n\n" +
                  "4. REGLAS DE CONVIVENCIA Y SUSPENSIÓN:\n" +
                  "• Los técnicos pueden reportar conductas indebidas, faltas de respeto o intentos de fraude.\n" +
                  "• Al acumular 3 reportes, tu cuenta será inhabilitada automáticamente.\n" +
                  "• Si la gravedad de la irregularidad lo amerita (fraude, agresión o falsedad), la cuenta será baneada de inmediato.";

            await DisplayAlertAsync(titulo, textoCompleto, "Cerrar");
        }

        private async void OnRegistrarClicked(object sender, EventArgs e)
        {
            string nombre = entryNombre.Text?.Trim() ?? "";
            string email = entryEmail.Text?.Trim() ?? "";
            string pass = entryPassword.Text?.Trim() ?? "";
            string telefono = entryTelefono.Text?.Trim() ?? "";
            string direccion = entryDireccion.Text?.Trim() ?? "";
            string codigoPostal = entryCodigoPostal.Text?.Trim() ?? "";

            if (pickerRol.SelectedIndex == -1)
            {
                MostrarError("Por favor selecciona si te registras como Cliente o Técnico.");
                return;
            }

            if (!chkAceptoTerminos.IsChecked)
            {
                MostrarError("Debes aceptar los Términos y Condiciones de PHANTEL para crear tu cuenta.");
                return;
            }

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MostrarError("Ingresa tu nombre, correo y contraseña.");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MostrarError("Por favor ingresa un correo electrónico válido.");
                return;
            }

            string? errorPassword = PasswordPolicy.Validar(pass);
            if (errorPassword != null)
            {
                MostrarError(errorPassword);
                return;
            }

            if (codigoPostal.Length != 5 || !codigoPostal.All(char.IsDigit))
            {
                MostrarError("Por favor ingresa un Código Postal válido de 5 dígitos.");
                return;
            }

            string rolSeleccionado = pickerRol.SelectedIndex == 0 ? "Cliente" : "Técnico";

            if (rolSeleccionado == "Técnico")
            {
                if (pickerEspecialidad.SelectedIndex == -1)
                {
                    MostrarError("Por favor selecciona tu especialidad/oficio.");
                    return;
                }

                if (pickerModalidad.SelectedIndex == -1)
                {
                    MostrarError("Indica si atiendes a domicilio, en local fijo o ambos.");
                    return;
                }

                if (pickerModalidad.SelectedIndex >= 1 && (entryDireccionLocal.Text?.Trim().Length ?? 0) < 8)
                {
                    MostrarError("Escribe la dirección completa de tu local.");
                    return;
                }
            }

            lblError.IsVisible = false;

            var (latBase, lonBase) = await DatabaseService.ObtenerCoordenadasPorDireccionOCpAsync(
                $"{codigoPostal}, Ciudad de México",
                codigoPostal);

            var nuevoUsuario = new Usuario
            {
                Nombre = nombre,
                Email = email,
                Password = pass,
                Telefono = telefono,
                Direccion = direccion,
                CodigoPostal = codigoPostal,
                Latitud = latBase,
                Longitud = lonBase,
                TipoPerfil = rolSeleccionado,
                AceptoTerminosGenerales = true,
                AceptoTerminosComision = true,
                FechaAceptacionTerminos = DateTime.Now,
                VersionTerminosAceptada = "v1.0-2026"
            };

            if (rolSeleccionado == "Técnico")
            {
                nuevoUsuario.Especialidad = pickerEspecialidad.SelectedItem?.ToString() ?? "Técnico General";
                nuevoUsuario.Experiencia = entryExperiencia.Text?.Trim() ?? "1 año";

                nuevoUsuario.Modalidad = pickerModalidad.SelectedIndex switch
                {
                    1 => "Local",
                    2 => "Ambos",
                    _ => "Domicilio"
                };

                if (pickerModalidad.SelectedIndex >= 1)
                {
                    nuevoUsuario.DireccionLocal = entryDireccionLocal.Text?.Trim() ?? "";
                    nuevoUsuario.HorarioLocal = entryHorarioLocal.Text?.Trim() ?? "";
                }
            }

            bool exito = await _dbService.RegistrarUsuarioAsync(nuevoUsuario);

            if (!exito)
            {
                MostrarError("Este correo ya se encuentra registrado. Intenta con otro o inicia sesión.");
                return;
            }

            LoginPage.UsuarioActual = nuevoUsuario;

            await DisplayAlertAsync("Éxito", $"¡Bienvenido {nombre}! Tu cuenta de {rolSeleccionado} ha sido guardada en la nube.", "Aceptar");

            if (rolSeleccionado == "Técnico")
            {
                Application.Current!.Windows[0].Page = new NavigationPage(new PanelTecnicoPage());
            }
            else
            {
                Application.Current!.Windows[0].Page = new AppShell();
            }
        }

        private void OnModalidadChanged(object sender, EventArgs e)
        {
            layoutLocal.IsVisible = pickerModalidad.SelectedIndex >= 1;
        }

        private void OnPasswordRegistroChanged(object? sender, TextChangedEventArgs e)
        {
            string texto = e.NewTextValue ?? string.Empty;

            if (texto.Length == 0)
            {
                lblRequisitosPassword.FormattedText = null;
                lblRequisitosPassword.Text = PasswordPolicy.Reglas;
                lblRequisitosPassword.TextColor = Colors.Gray;
                return;
            }

            var formato = new FormattedString();
            foreach (var (requisito, cumple) in PasswordPolicy.Evaluar(texto))
            {
                formato.Spans.Add(new Span
                {
                    Text = (cumple ? "✓ " : "✗ ") + requisito + "\n",
                    TextColor = cumple ? Color.FromArgb("#30D158") : Color.FromArgb("#FF6B6B")
                });
            }

            lblRequisitosPassword.FormattedText = formato;
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.IsVisible = true;
        }

        private async void OnVolverLoginClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}