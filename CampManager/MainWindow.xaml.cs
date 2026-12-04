using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CampManager.Models;
using CampManager.Services;
using CampManager.Views;

namespace CampManager
{
    public partial class MainWindow : Window
    {
        private ICollectionView? _reservasView;
        private ListCollectionView? _proximasView; // Vista propia del panel principal
        private ICollectionView? _alojamientosView;
        private ICollectionView? _empleadosView;
        private ICollectionView? _actividadesView;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = DataService.Instance;
            CargarDatosUsuario();
            ConfigurarVistaReservas();
            ConfigurarVistaAlojamientos();
            ConfigurarVistaEmpleados();
            ConfigurarVistaActividades();
            ActualizarMetricasDashboard();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (dgModuloReservas != null && dgModuloReservas.Items.Count > 0 && dgModuloReservas.SelectedIndex < 0)
                dgModuloReservas.SelectedIndex = 0;
            if (dgModuloAlojamientos != null && dgModuloAlojamientos.Items.Count > 0 && dgModuloAlojamientos.SelectedIndex < 0)
                dgModuloAlojamientos.SelectedIndex = 0;
            if (dgModuloEmpleados != null && dgModuloEmpleados.Items.Count > 0 && dgModuloEmpleados.SelectedIndex < 0)
                dgModuloEmpleados.SelectedIndex = 0;
            if (dgModuloActividades != null && dgModuloActividades.Items.Count > 0 && dgModuloActividades.SelectedIndex < 0)
                dgModuloActividades.SelectedIndex = 0;
        }

        // Admite tanto recursos del proyecto ("/Resources/...") como fotos elegidas con OpenFileDialog
        private static BitmapImage CargarImagen(string ruta)
        {
            if (System.IO.File.Exists(ruta))
                return new BitmapImage(new Uri(ruta, UriKind.Absolute));
            return new BitmapImage(new Uri($"pack://application:,,,/{ruta.TrimStart('/')}"));
        }

        private void CargarDatosUsuario()
        {
            var u = DataService.Instance.UsuarioLogueado;
            if (u != null)
            {
                txtNombreUsuario.Text = u.NombreCompleto;
                txtCargoYAcceso.Text = $"{u.Cargo} · Último acceso: {u.UltimoAccesoFormateado}";

                // RF-02: foto del usuario que ha iniciado sesión
                try
                {
                    if (!string.IsNullOrWhiteSpace(u.FotoPerfil))
                        imgAvatarUsuario.ImageSource = new BitmapImage(new Uri($"pack://application:,,,{u.FotoPerfil}"));
                }
                catch { /* si falla se queda la imagen por defecto */ }

                // Se muestra el acceso anterior y después se registra el actual
                u.UltimoAcceso = DateTime.Now;
            }
            else
            {
                txtNombreUsuario.Text = "Marta García";
                txtCargoYAcceso.Text = "Gestora del complejo · Último acceso: 05/10/2026, 09:12";
            }
        }

        // ==================== MÓDULO DE RESERVAS (BOCETOS 03, 04, 05) ====================

        private void ConfigurarVistaReservas()
        {
            // Vista propia para el módulo de Reservas (así sus filtros no afectan al panel principal)
            _reservasView = new ListCollectionView(DataService.Instance.Reservas);
            _reservasView.Filter = FiltroReservasPredicado;
            dgModuloReservas.ItemsSource = _reservasView;

            // Panel principal: solo reservas no canceladas que aún no han terminado, ordenadas por entrada
            _proximasView = new ListCollectionView(DataService.Instance.Reservas);
            _proximasView.Filter = o => o is Reserva r && r.Estado != "Cancelada" && r.FechaSalida.Date >= DateTime.Today;
            _proximasView.SortDescriptions.Add(new SortDescription(nameof(Reserva.FechaEntrada), ListSortDirection.Ascending));
            dgProximasReservas.ItemsSource = _proximasView;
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
            if (!IsLoaded) return;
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
            if (!IsLoaded || btnVerDetalleReserva == null || txtReservaSeleccionadaTitulo == null) return;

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

        // ==================== MÓDULO DE ALOJAMIENTOS (BOCETO 06: MASTER-DETAIL) ====================

        private void ConfigurarVistaAlojamientos()
        {
            _alojamientosView = CollectionViewSource.GetDefaultView(DataService.Instance.Alojamientos);
            if (_alojamientosView != null)
            {
                _alojamientosView.Filter = FiltroAlojamientosPredicado;
                dgModuloAlojamientos.ItemsSource = _alojamientosView;
            }
        }

        private bool FiltroAlojamientosPredicado(object item)
        {
            if (item is not Alojamiento a)
                return false;

            // 1. Buscador por código o nombre
            if (!string.IsNullOrWhiteSpace(txtFiltroAlojamiento?.Text))
            {
                string query = txtFiltroAlojamiento.Text.Trim();
                bool coincide = (a.Codigo != null && a.Codigo.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                                (a.Nombre != null && a.Nombre.Contains(query, StringComparison.OrdinalIgnoreCase));
                if (!coincide)
                    return false;
            }

            // 2. Filtro Tipo
            if (cbFiltroTipoAlojamiento?.SelectedIndex > 0 && cbFiltroTipoAlojamiento.SelectedItem is ComboBoxItem itemTipo)
            {
                string tipoSel = itemTipo.Content.ToString() ?? "";
                if (!string.Equals(a.Tipo, tipoSel, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            // 3. Filtro Estado
            if (cbFiltroEstadoAlojamiento?.SelectedIndex > 0 && cbFiltroEstadoAlojamiento.SelectedItem is ComboBoxItem itemEstado)
            {
                string estadoSel = itemEstado.Content.ToString() ?? "";
                if (!string.Equals(a.Estado, estadoSel, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        private void FiltroAlojamiento_Changed(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            _alojamientosView?.Refresh();
        }

        private void btnLimpiarFiltrosAlojamiento_Click(object sender, RoutedEventArgs e)
        {
            if (txtFiltroAlojamiento != null) txtFiltroAlojamiento.Text = string.Empty;
            if (cbFiltroTipoAlojamiento != null) cbFiltroTipoAlojamiento.SelectedIndex = 0;
            if (cbFiltroEstadoAlojamiento != null) cbFiltroEstadoAlojamiento.SelectedIndex = 0;

            _alojamientosView?.Refresh();
        }

        private void dgModuloAlojamientos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || pnlAlojamientoSinSeleccion == null || pnlAlojamientoConSeleccion == null) return;

            if (dgModuloAlojamientos.SelectedItem is Alojamiento a)
            {
                pnlAlojamientoSinSeleccion.Visibility = Visibility.Collapsed;
                pnlAlojamientoConSeleccion.Visibility = Visibility.Visible;

                txtDetalleAlojamientoNombre.Text = a.Nombre;
                txtDetalleTipoCategoria.Text = $"{a.Tipo} · {a.Categoria} ({a.TamanoM2} m²)";
                txtDetalleEstadoTexto.Text = a.Estado;

                var brush = new BrushConverter().ConvertFromString(a.EstadoBadgeColor) as Brush ?? Brushes.SlateGray;
                badgeDetalleEstado.BorderBrush = brush;
                txtDetalleEstadoTexto.Foreground = brush;

                txtDetalleCodigo.Text = a.Codigo;
                txtDetalleUbicacion.Text = a.Ubicacion;
                txtDetalleSuperficie.Text = $"{a.TamanoM2} m²";

                try
                {
                    imgDetalleAlojamiento.Source = CargarImagen(a.FotoPrincipal);
                }
                catch
                {
                    try
                    {
                        imgDetalleAlojamiento.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/bungalow1.jpg"));
                    }
                    catch { }
                }

                if (a is Parcela p)
                {
                    txtDetalleTarifa.Text = p.TarifasCompletasFormateadas;
                    txtDetalleDotaciones.Text =
                        $"• Dotaciones: {p.ResumenCaracteristicas}\n" +
                        $"• Toma eléctrica: {(p.TieneElectricidad ? "Sí (220V / 16A)" : "No")}\n" +
                        $"• Toma de agua: {(p.TieneTomaAgua ? "Sí (individual)" : "No")}\n" +
                        $"• Desagüe propio: {(p.TieneDesague ? "Sí" : "No")}\n" +
                        $"• Sombra: {(p.TieneZonaSombra ? "Arbolada natural" : "Sin sombra")}\n" +
                        $"• Delimitación: {(p.DelimitadaPorSetos ? "Setos vegetales" : "Abierta")}";
                }
                else if (a is Bungalow b)
                {
                    txtDetalleTarifa.Text = $"{b.PrecioPorNoche:C0} / noche (Estancia mín. {b.EstanciaMinimaNoches} noches)";
                    txtDetalleDotaciones.Text =
                        $"• Capacidad máx: {b.CapacidadMaxima} ocupantes\n" +
                        $"• Descripción: {b.Descripcion}\n" +
                        $"• Wi-Fi alta velocidad: {(b.TieneWiFi ? "Sí" : "No")}\n" +
                        $"• Cocina y menaje: {(b.TieneMenaje ? "Sí" : "No")}\n" +
                        $"• Microondas y electrod.: {(b.TieneMicroondas ? "Sí" : "No")}\n" +
                        $"• Ropa de cama: {(b.TieneRopaCama ? "Sí" : "No")}\n" +
                        $"• Juego de toallas: {(b.TieneToallas ? "Sí" : "No")}";
                }
            }
            else
            {
                pnlAlojamientoSinSeleccion.Visibility = Visibility.Visible;
                pnlAlojamientoConSeleccion.Visibility = Visibility.Collapsed;
            }
        }

        private void btnNuevaParcela_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NuevaParcelaWindow { Owner = this };
            if (dialog.ShowDialog() == true)
            {
                _alojamientosView?.Refresh();
                ActualizarMetricasDashboard();
                if (dialog.ParcelaCreada != null)
                {
                    dgModuloAlojamientos.SelectedItem = dialog.ParcelaCreada;
                    dgModuloAlojamientos.ScrollIntoView(dialog.ParcelaCreada);
                }
            }
        }

        private void btnNuevoBungalow_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NuevoBungalowWindow { Owner = this };
            if (dialog.ShowDialog() == true)
            {
                _alojamientosView?.Refresh();
                ActualizarMetricasDashboard();
                if (dialog.BungalowCreado != null)
                {
                    dgModuloAlojamientos.SelectedItem = dialog.BungalowCreado;
                    dgModuloAlojamientos.ScrollIntoView(dialog.BungalowCreado);
                }
            }
        }

        private void btnCambiarEstadoAlojamiento_Click(object sender, RoutedEventArgs e)
        {
            if (dgModuloAlojamientos.SelectedItem is not Alojamiento a)
                return;

            // Ciclar estado: Libre -> Ocupado -> Pendiente de limpieza -> En reparación -> Libre
            string nuevoEstado = a.Estado switch
            {
                "Libre" => "Ocupado",
                "Ocupado" => "Pendiente de limpieza",
                "Pendiente de limpieza" => "En reparación",
                "En reparación" => "Libre",
                _ => "Libre"
            };

            a.Estado = nuevoEstado;
            _alojamientosView?.Refresh();
            ActualizarMetricasDashboard();
            dgModuloAlojamientos_SelectionChanged(this, null!);

            MessageBox.Show(
                $"El estado de disponibilidad de '{a.Nombre}' ha cambiado a: '{nuevoEstado}'.",
                "Estado actualizado — CampManager",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void btnEliminarAlojamiento_Click(object sender, RoutedEventArgs e)
        {
            if (dgModuloAlojamientos.SelectedItem is not Alojamiento a)
                return;

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el alojamiento '{a.Nombre}' ({a.Codigo})?\n\nEsta operación dará de baja permanente el alojamiento del complejo turístico.",
                "Confirmar baja de alojamiento",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes)
            {
                DataService.Instance.Alojamientos.Remove(a);
                _alojamientosView?.Refresh();
                ActualizarMetricasDashboard();
                dgModuloAlojamientos_SelectionChanged(this, null!);

                MessageBox.Show(
                    $"El alojamiento '{a.Nombre}' ha sido dado de baja satisfactoriamente.",
                    "Alojamiento eliminado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==================== MÓDULO DE EMPLEADOS (BOCETOS 07 Y 08) ====================

        private void ConfigurarVistaEmpleados()
        {
            _empleadosView = CollectionViewSource.GetDefaultView(DataService.Instance.Empleados);
            if (_empleadosView != null)
            {
                _empleadosView.Filter = FiltroEmpleadosPredicado;
                dgModuloEmpleados.ItemsSource = _empleadosView;
            }
        }

        private bool FiltroEmpleadosPredicado(object item)
        {
            if (item is not Empleado emp)
                return false;

            // 1. Buscador por nombre o apellidos
            if (!string.IsNullOrWhiteSpace(txtFiltroEmpleado?.Text))
            {
                string query = txtFiltroEmpleado.Text.Trim();
                bool coincide = (emp.NombreCompleto != null && emp.NombreCompleto.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                                (emp.Codigo != null && emp.Codigo.Contains(query, StringComparison.OrdinalIgnoreCase));
                if (!coincide)
                    return false;
            }

            // 2. Filtro por idioma
            if (cbFiltroIdiomaEmpleado?.SelectedIndex > 0 && cbFiltroIdiomaEmpleado.SelectedItem is ComboBoxItem itemIdioma)
            {
                string idiomaSel = itemIdioma.Content.ToString() ?? "";
                if (emp.Idiomas == null || !emp.Idiomas.Any(i => string.Equals(i, idiomaSel, StringComparison.OrdinalIgnoreCase)))
                    return false;
            }

            return true;
        }

        private void FiltroEmpleado_Changed(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            _empleadosView?.Refresh();
        }

        private void btnLimpiarFiltrosEmpleado_Click(object sender, RoutedEventArgs e)
        {
            if (txtFiltroEmpleado != null) txtFiltroEmpleado.Text = string.Empty;
            if (cbFiltroIdiomaEmpleado != null) cbFiltroIdiomaEmpleado.SelectedIndex = 0;

            _empleadosView?.Refresh();
        }

        private void dgModuloEmpleados_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || pnlEmpleadoSinSeleccion == null || pnlEmpleadoConSeleccion == null) return;

            if (dgModuloEmpleados.SelectedItem is Empleado emp)
            {
                pnlEmpleadoSinSeleccion.Visibility = Visibility.Collapsed;
                pnlEmpleadoConSeleccion.Visibility = Visibility.Visible;

                txtDetalleEmpleadoNombre.Text = emp.NombreCompleto;
                txtDetalleEmpleadoCargo.Text = $"Monitor / Guía · {emp.Codigo}";
                txtDetalleEmpleadoIdiomas.Text = emp.IdiomasTexto;

                txtDetalleEmpleadoTel.Text = string.IsNullOrWhiteSpace(emp.Telefono) ? "No indicado" : emp.Telefono;
                txtDetalleEmpleadoTelAdic.Text = string.IsNullOrWhiteSpace(emp.TelefonoAdicional) ? "No indicado" : emp.TelefonoAdicional;
                txtDetalleEmpleadoEmail.Text = string.IsNullOrWhiteSpace(emp.Email) ? "No indicado" : emp.Email;
                txtDetalleEmpleadoEmailAdic.Text = string.IsNullOrWhiteSpace(emp.EmailAdicional) ? "No indicado" : emp.EmailAdicional;

                txtDetalleEmpleadoFormacion.Text = string.IsNullOrWhiteSpace(emp.Formacion) ? "Sin titulaciones registradas." : emp.Formacion;
                txtDetalleEmpleadoRestricciones.Text = string.IsNullOrWhiteSpace(emp.RestriccionesDisponibilidad) ? "Disponibilidad completa sin restricciones." : emp.RestriccionesDisponibilidad;

                try
                {
                    imgDetalleEmpleadoFoto.Source = CargarImagen(emp.Foto);
                }
                catch
                {
                    try
                    {
                        imgDetalleEmpleadoFoto.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/avatar_marta.png"));
                    }
                    catch { }
                }
            }
            else
            {
                pnlEmpleadoSinSeleccion.Visibility = Visibility.Visible;
                pnlEmpleadoConSeleccion.Visibility = Visibility.Collapsed;
            }
        }

        private void btnNuevoEmpleado_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NuevoEmpleadoWindow { Owner = this };
            if (dialog.ShowDialog() == true)
            {
                _empleadosView?.Refresh();
                if (dialog.EmpleadoCreado != null)
                {
                    dgModuloEmpleados.SelectedItem = dialog.EmpleadoCreado;
                    dgModuloEmpleados.ScrollIntoView(dialog.EmpleadoCreado);
                }
            }
        }

        private void btnDarBajaEmpleado_Click(object sender, RoutedEventArgs e)
        {
            if (dgModuloEmpleados.SelectedItem is not Empleado emp)
                return;

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea dar de baja al empleado {emp.NombreCompleto} ({emp.Codigo})?\n\nEsta acción revocará su asignación en el complejo.",
                "Confirmar baja de empleado",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes)
            {
                DataService.Instance.Empleados.Remove(emp);
                _empleadosView?.Refresh();
                dgModuloEmpleados_SelectionChanged(this, null!);

                MessageBox.Show(
                    $"El empleado {emp.NombreCompleto} ha sido dado de baja satisfactoriamente.",
                    "Baja completada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==================== MÓDULO DE ACTIVIDADES (BOCETOS 09 Y 10) ====================

        private void ConfigurarVistaActividades()
        {
            _actividadesView = CollectionViewSource.GetDefaultView(DataService.Instance.Actividades);
            if (_actividadesView != null)
            {
                _actividadesView.Filter = FiltroActividadesPredicado;
                dgModuloActividades.ItemsSource = _actividadesView;
            }
        }

        private bool FiltroActividadesPredicado(object item)
        {
            if (item is not Actividad act)
                return false;

            // 1. Buscador por nombre
            if (!string.IsNullOrWhiteSpace(txtFiltroActividad?.Text))
            {
                string query = txtFiltroActividad.Text.Trim();
                bool coincide = (act.Nombre != null && act.Nombre.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                                (act.Codigo != null && act.Codigo.Contains(query, StringComparison.OrdinalIgnoreCase));
                if (!coincide)
                    return false;
            }

            // 2. Filtro Destinatarios
            if (cbFiltroDestinatariosActividad?.SelectedIndex > 0 && cbFiltroDestinatariosActividad.SelectedItem is ComboBoxItem itemDest)
            {
                string destSel = itemDest.Content.ToString() ?? "";
                if (!string.Equals(act.Destinatarios, destSel, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            // 3. Filtro Zona
            if (cbFiltroZonaActividad?.SelectedIndex > 0 && cbFiltroZonaActividad.SelectedItem is ComboBoxItem itemZona)
            {
                string zonaSel = itemZona.Content.ToString() ?? "";
                if (!string.Equals(act.ZonaCamping, zonaSel, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        private void FiltroActividad_Changed(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            _actividadesView?.Refresh();
        }

        private void btnLimpiarFiltrosActividad_Click(object sender, RoutedEventArgs e)
        {
            if (txtFiltroActividad != null) txtFiltroActividad.Text = string.Empty;
            if (cbFiltroDestinatariosActividad != null) cbFiltroDestinatariosActividad.SelectedIndex = 0;
            if (cbFiltroZonaActividad != null) cbFiltroZonaActividad.SelectedIndex = 0;

            _actividadesView?.Refresh();
        }

        private void dgModuloActividades_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || pnlActividadSinSeleccion == null || pnlActividadConSeleccion == null) return;

            if (dgModuloActividades.SelectedItem is Actividad act)
            {
                pnlActividadSinSeleccion.Visibility = Visibility.Collapsed;
                pnlActividadConSeleccion.Visibility = Visibility.Visible;

                txtDetalleActividadNombre.Text = act.Nombre;
                txtDetalleActividadMeta.Text = $"Zona: {act.ZonaCamping} · Destinatarios: {act.Destinatarios} · Código: {act.Codigo}";
                txtDetalleActividadDesc.Text = string.IsNullOrWhiteSpace(act.Descripcion) ? "Sin descripción detallada." : act.Descripcion;
                txtDetalleActividadMonitor.Text = string.IsNullOrWhiteSpace(act.Monitores) ? "Sin monitor asignado" : act.Monitores;
                txtDetalleActividadHorario.Text = $"{act.Dias} ({act.Horario})";
                txtDetalleActividadPlazas.Text = $"Mín. {act.CupoMinimo} pers. · Máx. {act.CupoMaximo} pers.";
                txtDetalleActividadPrecios.Text = act.PreciosResumen;
                txtDetalleActividadMateriales.Text = string.IsNullOrWhiteSpace(act.Materiales) ? "No se requieren materiales específicos." : act.Materiales;
            }
            else
            {
                pnlActividadSinSeleccion.Visibility = Visibility.Visible;
                pnlActividadConSeleccion.Visibility = Visibility.Collapsed;
            }
        }

        private void btnNuevaActividad_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NuevaActividadWindow { Owner = this };
            if (dialog.ShowDialog() == true)
            {
                _actividadesView?.Refresh();
                ActualizarMetricasDashboard();
                if (dialog.ActividadCreada != null)
                {
                    dgModuloActividades.SelectedItem = dialog.ActividadCreada;
                    dgModuloActividades.ScrollIntoView(dialog.ActividadCreada);
                }
            }
        }

        private void btnEliminarActividad_Click(object sender, RoutedEventArgs e)
        {
            if (dgModuloActividades.SelectedItem is not Actividad act)
                return;

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar la actividad '{act.Nombre}' ({act.Codigo})?\n\nEsta operación cancelará las sesiones programadas.",
                "Confirmar cancelación de actividad",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes)
            {
                DataService.Instance.Actividades.Remove(act);
                _actividadesView?.Refresh();
                ActualizarMetricasDashboard();
                dgModuloActividades_SelectionChanged(this, null!);

                MessageBox.Show(
                    $"La actividad '{act.Nombre}' ha sido eliminada del programa semanal.",
                    "Actividad eliminada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // ==================== DASHBOARD Y NAVEGACIÓN ====================

        private void ActualizarMetricasDashboard()
        {
            if (txtKpiLlegadas == null || txtKpiSalidas == null || txtKpiLibres == null || txtKpiActividades == null)
                return;

            var datos = DataService.Instance;
            int libres = datos.Alojamientos.Count(a => a.Estado == "Libre");

            // Actividades cuyo campo Dias incluye el día de hoy (p. ej. "Miércoles y Viernes")
            string hoy = new CultureInfo("es-ES").DateTimeFormat.GetDayName(DateTime.Today.DayOfWeek);
            int actividadesHoy = datos.Actividades.Count(a =>
                !string.IsNullOrEmpty(a.Dias) && a.Dias.Contains(hoy, StringComparison.OrdinalIgnoreCase));

            txtKpiLlegadas.Text = datos.ContarLlegadasHoy().ToString();
            txtKpiSalidas.Text = datos.ContarSalidasHoy().ToString();
            txtKpiLibres.Text = libres.ToString();
            txtKpiActividades.Text = actividadesHoy.ToString();

            _proximasView?.Refresh();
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
                // Sin esto, al cerrar la ventana principal se cerraría toda la aplicación (ShutdownMode.OnMainWindowClose)
                Application.Current.MainWindow = loginWin;
                loginWin.Show();
                this.Close();
            }
        }

        // ==================== MÓDULO DE AYUDA Y ACERCA DE (BOCETOS 11 Y 12) ====================

        private void btnAbrirAcercaDe_Click(object sender, RoutedEventArgs e)
        {
            var acercaDeWin = new AcercaDeWindow
            {
                Owner = this
            };
            acercaDeWin.ShowDialog();
        }

        private void btnAyudaTema_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                // Resetear estado visual de los botones del sub-menú de ayuda
                btnAyudaTemaInicio.Tag = null;
                btnAyudaTemaReservas.Tag = null;
                btnAyudaTemaAlojamientos.Tag = null;
                btnAyudaTemaEmpleados.Tag = null;
                btnAyudaTemaActividades.Tag = null;
                btnAyudaTemaAtajos.Tag = null;

                // Marcar activo el botón pulsado
                btn.Tag = "Active";

                // Ocultar todos los paneles de contenido de ayuda
                pnlAyudaContenidoInicio.Visibility = Visibility.Collapsed;
                pnlAyudaContenidoReservas.Visibility = Visibility.Collapsed;
                pnlAyudaContenidoAlojamientos.Visibility = Visibility.Collapsed;
                pnlAyudaContenidoEmpleados.Visibility = Visibility.Collapsed;
                pnlAyudaContenidoActividades.Visibility = Visibility.Collapsed;
                pnlAyudaContenidoAtajos.Visibility = Visibility.Collapsed;

                // Mostrar el panel correspondiente
                if (btn == btnAyudaTemaInicio)
                {
                    pnlAyudaContenidoInicio.Visibility = Visibility.Visible;
                }
                else if (btn == btnAyudaTemaReservas)
                {
                    pnlAyudaContenidoReservas.Visibility = Visibility.Visible;
                }
                else if (btn == btnAyudaTemaAlojamientos)
                {
                    pnlAyudaContenidoAlojamientos.Visibility = Visibility.Visible;
                }
                else if (btn == btnAyudaTemaEmpleados)
                {
                    pnlAyudaContenidoEmpleados.Visibility = Visibility.Visible;
                }
                else if (btn == btnAyudaTemaActividades)
                {
                    pnlAyudaContenidoActividades.Visibility = Visibility.Visible;
                }
                else if (btn == btnAyudaTemaAtajos)
                {
                    pnlAyudaContenidoAtajos.Visibility = Visibility.Visible;
                }
            }
        }
    }
}
