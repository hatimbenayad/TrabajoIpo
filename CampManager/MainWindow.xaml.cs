using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using CampManager.Models;
using CampManager.Services;
using CampManager.Views;

namespace CampManager
{
    public partial class MainWindow : Window
    {
        private ICollectionView? _reservasView;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = DataService.Instance;
            CargarDatosUsuario();
            ConfigurarVistaReservas();
            ActualizarMetricasDashboard();
        }

        private void CargarDatosUsuario()
        {
            var u = DataService.Instance.UsuarioLogueado;
            if (u != null)
            {
                txtNombreUsuario.Text = u.NombreCompleto;
                txtCargoYAcceso.Text = $"{u.Cargo} · Último acceso: {u.UltimoAccesoFormateado}";
            }
            else
            {
                txtNombreUsuario.Text = "Marta García";
                txtCargoYAcceso.Text = "Gestora del complejo · Último acceso: 05/10/2026, 09:12";
            }
        }

        private void ConfigurarVistaReservas()
        {
            _reservasView = CollectionViewSource.GetDefaultView(DataService.Instance.Reservas);
            if (_reservasView != null)
            {
                _reservasView.Filter = FiltroReservasPredicado;
                dgModuloReservas.ItemsSource = _reservasView;
            }
        }

        private bool FiltroReservasPredicado(object item)
        {
            if (item is not Reserva r)
                return false;

            // 1. Filtro por texto (Cliente, Código o Alojamiento)
            if (!string.IsNullOrWhiteSpace(txtFiltroCliente?.Text))
            {
                string query = txtFiltroCliente.Text.Trim();
                bool coincide = (r.NombreCliente != null && r.NombreCliente.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                                (r.Codigo != null && r.Codigo.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                                (r.AlojamientoNombre != null && r.AlojamientoNombre.Contains(query, StringComparison.OrdinalIgnoreCase));

                if (!coincide)
                    return false;
            }

            // 2. Filtro Fecha Desde
            if (dpFiltroDesde?.SelectedDate.HasValue == true)
            {
                if (r.FechaEntrada.Date < dpFiltroDesde.SelectedDate.Value.Date)
                    return false;
            }

            // 3. Filtro Fecha Hasta
            if (dpFiltroHasta?.SelectedDate.HasValue == true)
            {
                if (r.FechaEntrada.Date > dpFiltroHasta.SelectedDate.Value.Date)
                    return false;
            }

            // 4. Filtro Tipo de Alojamiento
            if (cbFiltroTipo?.SelectedIndex > 0 && cbFiltroTipo.SelectedItem is ComboBoxItem itemTipo)
            {
                string tipoSel = itemTipo.Content.ToString() ?? "";
                if (!string.Equals(r.TipoAlojamiento, tipoSel, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            // 5. Filtro Estado
            if (cbFiltroEstado?.SelectedIndex > 0 && cbFiltroEstado.SelectedItem is ComboBoxItem itemEstado)
            {
                string estadoSel = itemEstado.Content.ToString() ?? "";
                if (!string.Equals(r.Estado, estadoSel, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        private void Filtro_Changed(object sender, EventArgs e)
        {
            _reservasView?.Refresh();
        }

        private void btnLimpiarFiltros_Click(object sender, RoutedEventArgs e)
        {
            if (txtFiltroCliente != null) txtFiltroCliente.Text = string.Empty;
            if (dpFiltroDesde != null) dpFiltroDesde.SelectedDate = null;
            if (dpFiltroHasta != null) dpFiltroHasta.SelectedDate = null;
            if (cbFiltroTipo != null) cbFiltroTipo.SelectedIndex = 0;
            if (cbFiltroEstado != null) cbFiltroEstado.SelectedIndex = 0;

            _reservasView?.Refresh();
        }

        private void dgModuloReservas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgModuloReservas.SelectedItem is Reserva r)
            {
                btnVerDetalleReserva.IsEnabled = true;
                btnCancelarReserva.IsEnabled = r.Estado != "Cancelada";

                txtReservaSeleccionadaTitulo.Text = $"{r.Codigo} · {r.NombreCliente} ({r.AlojamientoNombre})";
                string solicitudes = string.IsNullOrWhiteSpace(r.SolicitudesEspeciales) ? "Ninguna petición registrada" : r.SolicitudesEspeciales;
                txtReservaSeleccionadaDetalle.Text = $"Estancia: {r.RangoFechasFormateado} ({r.NumeroOcupantes} ocupantes) · Teléfono: {r.Telefono} · Estado: {r.Estado} · Solicitudes: {solicitudes}";
            }
            else
            {
                btnVerDetalleReserva.IsEnabled = false;
                btnCancelarReserva.IsEnabled = false;
                txtReservaSeleccionadaTitulo.Text = "Seleccione una reserva de la tabla para ver su detalle o gestionarla.";
                txtReservaSeleccionadaDetalle.Text = "Puede cancelar una reserva o consultar sus peticiones especiales de estancia.";
            }
        }

        private void btnNuevaReserva_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NuevaReservaWindow
            {
                Owner = this
            };

            bool? resultado = dialog.ShowDialog();
            if (resultado == true)
            {
                _reservasView?.Refresh();
                ActualizarMetricasDashboard();

                if (dialog.ReservaCreada != null)
                {
                    dgModuloReservas.SelectedItem = dialog.ReservaCreada;
                    dgModuloReservas.ScrollIntoView(dialog.ReservaCreada);
                }
            }
        }

        private void btnNuevaReservaDash_Click(object sender, RoutedEventArgs e)
        {
            btnNuevaReserva_Click(sender, e);
        }

        private void btnVerDetalleReserva_Click(object sender, RoutedEventArgs e)
        {
            if (dgModuloReservas.SelectedItem is not Reserva r)
                return;

            string emailInfo = string.IsNullOrWhiteSpace(r.Email) ? "No indicado" : r.Email;
            string telAdicional = string.IsNullOrWhiteSpace(r.TelefonoAdicional) ? "No indicado" : r.TelefonoAdicional;
            string solicitudes = string.IsNullOrWhiteSpace(r.SolicitudesEspeciales) ? "Sin peticiones especiales" : r.SolicitudesEspeciales;

            string mensaje =
                $"═══ FICHA DETALLADA DE LA RESERVA ═══\n\n" +
                $"• Código: {r.Codigo}\n" +
                $"• Estado actual: {r.Estado}\n" +
                $"• Cliente: {r.NombreCliente}\n" +
                $"• Teléfono principal: {r.Telefono}\n" +
                $"• Teléfono adicional: {telAdicional}\n" +
                $"• Email: {emailInfo}\n\n" +
                $"• Tipo alojamiento: {r.TipoAlojamiento}\n" +
                $"• Alojamiento asignado: {r.AlojamientoNombre} ({r.AlojamientoCodigo})\n" +
                $"• Entrada: {r.FechaEntradaFormateada} a las {r.HoraEstimadaEntrada} h\n" +
                $"• Salida: {r.FechaSalidaFormateada} a las {r.HoraEstimadaSalida} h\n" +
                $"• Número de ocupantes: {r.NumeroOcupantes} personas\n\n" +
                $"• Solicitudes especiales:\n  {solicitudes}";

            MessageBox.Show(mensaje, $"Detalle de Reserva — {r.Codigo}", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnCancelarReserva_Click(object sender, RoutedEventArgs e)
        {
            if (dgModuloReservas.SelectedItem is not Reserva r)
                return;

            if (r.Estado == "Cancelada")
            {
                MessageBox.Show("Esta reserva ya se encuentra cancelada.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea cancelar la reserva {r.Codigo} a nombre de {r.NombreCliente}?\n\nEsta acción liberará la ocupación del alojamiento {r.AlojamientoNombre}.",
                "Confirmar cancelación de reserva",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes)
            {
                r.Estado = "Cancelada";
                _reservasView?.Refresh();
                ActualizarMetricasDashboard();
                dgModuloReservas_SelectionChanged(this, null!);

                MessageBox.Show(
                    $"La reserva {r.Codigo} ha sido cancelada satisfactoriamente.",
                    "Cancelación completada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void ActualizarMetricasDashboard()
        {
            int confirmadas = DataService.Instance.Reservas.Count(r => r.Estado == "Confirmada");
            int libres = DataService.Instance.Alojamientos.Count(a => a.Estado == "Libre");

            txtKpiLlegadas.Text = "3";
            txtKpiSalidas.Text = "2";
            txtKpiLibres.Text = libres.ToString();
            txtKpiActividades.Text = "4";
        }

        private void btnNav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                // Resetear estado visual de todos los botones del menú
                btnNavInicio.Tag = null;
                btnNavReservas.Tag = null;
                btnNavAlojamientos.Tag = null;
                btnNavEmpleados.Tag = null;
                btnNavActividades.Tag = null;
                btnNavAyuda.Tag = null;

                // Marcar el botón pulsado como activo
                btn.Tag = "Active";

                // Ocultar todos los paneles
                pnlInicio.Visibility = Visibility.Collapsed;
                pnlReservas.Visibility = Visibility.Collapsed;
                pnlAlojamientos.Visibility = Visibility.Collapsed;
                pnlEmpleados.Visibility = Visibility.Collapsed;
                pnlActividades.Visibility = Visibility.Collapsed;
                pnlAyuda.Visibility = Visibility.Collapsed;

                // Mostrar el panel correspondiente
                if (btn == btnNavInicio)
                {
                    pnlInicio.Visibility = Visibility.Visible;
                    txtTituloSeccion.Text = "Panel principal";
                }
                else if (btn == btnNavReservas)
                {
                    pnlReservas.Visibility = Visibility.Visible;
                    txtTituloSeccion.Text = "Gestión de Reservas";
                }
                else if (btn == btnNavAlojamientos)
                {
                    pnlAlojamientos.Visibility = Visibility.Visible;
                    txtTituloSeccion.Text = "Gestión de Alojamientos";
                }
                else if (btn == btnNavEmpleados)
                {
                    pnlEmpleados.Visibility = Visibility.Visible;
                    txtTituloSeccion.Text = "Guías y Monitores";
                }
                else if (btn == btnNavActividades)
                {
                    pnlActividades.Visibility = Visibility.Visible;
                    txtTituloSeccion.Text = "Actividades de Animación";
                }
                else if (btn == btnNavAyuda)
                {
                    pnlAyuda.Visibility = Visibility.Visible;
                    txtTituloSeccion.Text = "Ayuda y Acerca de";
                }
            }
        }

        private void btnVerReservasDash_Click(object sender, RoutedEventArgs e)
        {
            NavegarASeccion(btnNavReservas);
        }

        private void NavegarASeccion(Button btnDestino)
        {
            btnNav_Click(btnDestino, new RoutedEventArgs());
        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var respuesta = MessageBox.Show(
                "¿Está seguro de que desea cerrar la sesión actual?",
                "Cerrar sesión — CampManager",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta == MessageBoxResult.Yes)
            {
                var loginWin = new LoginWindow();
                loginWin.Show();
                this.Close();
            }
        }
    }
}
