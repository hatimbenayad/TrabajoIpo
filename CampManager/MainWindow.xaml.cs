using System.Windows;
using System.Windows.Controls;
using CampManager.Services;
using CampManager.Views;

namespace CampManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = DataService.Instance;
            CargarDatosUsuario();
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

        private void ActualizarMetricasDashboard()
        {
            // Métricas calculadas o del DataService
            txtKpiLlegadas.Text = "3";
            txtKpiSalidas.Text = "2";
            txtKpiLibres.Text = "12";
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

        private void btnNuevaReservaDash_Click(object sender, RoutedEventArgs e)
        {
            // Transición a la vista de reservas
            NavegarASeccion(btnNavReservas);
            MessageBox.Show(
                "En la Fase 4 se abrirá el diálogo modal 'Nueva Reserva' con comprobación interactiva de disponibilidad y captura de solicitudes especiales.",
                "Nueva Reserva — CampManager",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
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
