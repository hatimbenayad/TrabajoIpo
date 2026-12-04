using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CampManager.Models;
using CampManager.Services;

namespace CampManager.Views
{
    public partial class NuevaReservaWindow : Window
    {
        private readonly BitmapImage _imgCheck = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/check.png"));
        private readonly BitmapImage _imgCross = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/cross.png"));

        public Reserva? ReservaCreada { get; private set; }

        public NuevaReservaWindow()
        {
            InitializeComponent();

            // Fechas iniciales por defecto (mañana y 3 días de estancia)
            dpEntrada.SelectedDate = DateTime.Today.AddDays(1);
            dpSalida.SelectedDate = DateTime.Today.AddDays(4);

            ConsultarDisponibilidad();
        }

        private void dpFechas_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            // Limpiar selección previa al cambiar fechas para obligar a verificar disponibilidad
            pnlDisponibilidadInfo.BorderBrush = (Brush)FindResource("BrushBorder");
            txtDisponibilidadMensaje.Text = "ℹ️ Las fechas han cambiado. Pulse 'Consultar disponibilidad' para actualizar los alojamientos libres.";
        }

        private void cbTipoAlojamiento_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ConsultarDisponibilidad();
            }
        }

        private void btnConsultarDisponibilidad_Click(object sender, RoutedEventArgs e)
        {
            ConsultarDisponibilidad();
        }

        private void ConsultarDisponibilidad()
        {
            if (!dpEntrada.SelectedDate.HasValue || !dpSalida.SelectedDate.HasValue)
            {
                MostrarAlerta("Debe seleccionar las fechas de entrada y salida para consultar disponibilidad.");
                return;
            }

            if (dpSalida.SelectedDate.Value <= dpEntrada.SelectedDate.Value)
            {
                MostrarAlerta("La fecha de salida debe ser posterior a la fecha de entrada.");
                return;
            }

            OcultarAlerta();

            string tipoSeleccionado = (cbTipoAlojamiento.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Parcela";

            // Buscar alojamientos del tipo seleccionado cuyo estado sea Libre
            var disponibles = DataService.Instance.Alojamientos
                .Where(a => a.Tipo.Equals(tipoSeleccionado, StringComparison.OrdinalIgnoreCase) && a.Estado == "Libre")
                .ToList();

            cbAlojamientosDisponibles.ItemsSource = disponibles;

            if (disponibles.Any())
            {
                cbAlojamientosDisponibles.SelectedIndex = 0;
                pnlDisponibilidadInfo.BorderBrush = (Brush)FindResource("BrushSuccess");
                txtDisponibilidadMensaje.Text = $"✅ ¡Disponibilidad confirmada! Se han encontrado {disponibles.Count} alojamientos libres de tipo {tipoSeleccionado}.";
            }
            else
            {
                cbAlojamientosDisponibles.SelectedIndex = -1;
                pnlDisponibilidadInfo.BorderBrush = (Brush)FindResource("BrushWarning");
                txtDisponibilidadMensaje.Text = $"⚠️ No hay {tipoSeleccionado}s libres para las fechas indicadas. Pruebe otro tipo de alojamiento.";
            }
        }

        private void txtValidarFoveal_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender == txtNombreCliente)
            {
                bool valido = !string.IsNullOrWhiteSpace(txtNombreCliente.Text);
                imgFeedbackNombre.Source = valido ? _imgCheck : _imgCross;
                imgFeedbackNombre.Visibility = Visibility.Visible;
            }
            else if (sender == txtTelefono)
            {
                string text = txtTelefono.Text.Trim().Replace(" ", "");
                bool valido = text.Length >= 9 && text.All(char.IsDigit);
                imgFeedbackTelefono.Source = valido ? _imgCheck : _imgCross;
                imgFeedbackTelefono.Visibility = Visibility.Visible;
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Validaciones
            if (!dpEntrada.SelectedDate.HasValue || !dpSalida.SelectedDate.HasValue)
            {
                MostrarAlerta("Debe indicar las fechas de entrada y salida.");
                dpEntrada.Focus();
                return;
            }

            if (dpSalida.SelectedDate.Value <= dpEntrada.SelectedDate.Value)
            {
                MostrarAlerta("La fecha de salida debe ser posterior a la fecha de entrada.");
                dpSalida.Focus();
                return;
            }

            if (cbAlojamientosDisponibles.SelectedItem is not Alojamiento alojamientoSeleccionado)
            {
                MostrarAlerta("Debe seleccionar un alojamiento libre disponible para completar la reserva.");
                btnConsultarDisponibilidad.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCliente.Text))
            {
                MostrarAlerta("El nombre y apellidos del cliente es un campo obligatorio.");
                txtNombreCliente.Focus();
                return;
            }

            string tel = txtTelefono.Text.Trim().Replace(" ", "");
            if (string.IsNullOrWhiteSpace(tel) || tel.Length < 9 || !tel.All(char.IsDigit))
            {
                MostrarAlerta("El teléfono de contacto debe tener al menos 9 dígitos.");
                txtTelefono.Focus();
                return;
            }

            if (!int.TryParse(txtOcupantes.Text, out int ocupantes) || ocupantes < 1)
            {
                MostrarAlerta("El número de ocupantes debe ser un valor numérico mayor o igual a 1.");
                txtOcupantes.Focus();
                return;
            }

            // Generar nuevo código correlativo
            int totalReservas = DataService.Instance.Reservas.Count + 1;
            string nuevoCodigo = $"R-2026-{totalReservas:D3}";

            // Crear modelo de reserva
            var nuevaReserva = new Reserva
            {
                Codigo = nuevoCodigo,
                NombreCliente = txtNombreCliente.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                TelefonoAdicional = txtTelefonoAdicional.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                FechaEntrada = dpEntrada.SelectedDate.Value,
                FechaSalida = dpSalida.SelectedDate.Value,
                HoraEstimadaEntrada = string.IsNullOrWhiteSpace(txtHoraEntrada.Text) ? "12:00" : txtHoraEntrada.Text.Trim(),
                HoraEstimadaSalida = string.IsNullOrWhiteSpace(txtHoraSalida.Text) ? "11:00" : txtHoraSalida.Text.Trim(),
                NumeroOcupantes = ocupantes,
                TipoAlojamiento = alojamientoSeleccionado.Tipo,
                AlojamientoCodigo = alojamientoSeleccionado.Codigo,
                AlojamientoNombre = alojamientoSeleccionado.Nombre,
                SolicitudesEspeciales = txtSolicitudesEspeciales.Text.Trim(),
                Estado = "Confirmada"
            };

            // Insertar al inicio de la colección para visibilidad inmediata en el DataGrid
            DataService.Instance.Reservas.Insert(0, nuevaReserva);
            ReservaCreada = nuevaReserva;

            MessageBox.Show(
                $"Reserva {nuevaReserva.Codigo} registrada correctamente para {nuevaReserva.NombreCliente} en {nuevaReserva.AlojamientoNombre}.",
                "Reserva confirmada — CampManager",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void MostrarAlerta(string mensaje)
        {
            txtErrorMensaje.Text = mensaje;
            pnlErrorAlerta.Visibility = Visibility.Visible;
        }

        private void OcultarAlerta()
        {
            pnlErrorAlerta.Visibility = Visibility.Collapsed;
        }
    }
}
