using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CampManager.Models;
using CampManager.Services;

namespace CampManager.Views
{
    public partial class NuevaActividadWindow : Window
    {
        public Actividad? ActividadCreada { get; private set; }

        public NuevaActividadWindow()
        {
            InitializeComponent();
            CargarMonitores();
        }

        private void CargarMonitores()
        {
            var empleados = DataService.Instance.Empleados.Select(e => e.NombreCompleto).ToList();
            if (empleados.Any())
            {
                cbMonitores.ItemsSource = empleados;
                cbMonitores.SelectedIndex = 0;
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MostrarAlerta("El nombre de la actividad es un campo obligatorio.");
                txtNombre.Focus();
                return;
            }

            string dias = txtDias.Text.Trim();
            if (string.IsNullOrWhiteSpace(dias))
            {
                MostrarAlerta("Debe especificar los días de realización de la actividad.");
                txtDias.Focus();
                return;
            }

            string horario = txtHorario.Text.Trim();
            if (string.IsNullOrWhiteSpace(horario))
            {
                MostrarAlerta("Debe especificar el horario estimado de la sesión.");
                txtHorario.Focus();
                return;
            }

            if (!int.TryParse(txtCupoMinimo.Text.Trim(), out int cupoMin) || cupoMin < 1)
            {
                MostrarAlerta("El cupo mínimo de plazas debe ser un número entero mayor que 0.");
                txtCupoMinimo.Focus();
                return;
            }

            if (!int.TryParse(txtCupoMaximo.Text.Trim(), out int cupoMax) || cupoMax < cupoMin)
            {
                MostrarAlerta("El cupo máximo de plazas debe ser mayor o igual al cupo mínimo.");
                txtCupoMaximo.Focus();
                return;
            }

            decimal precioH = 0;
            decimal precioM = 0;
            bool tienePrecioH = decimal.TryParse(txtPrecioHora.Text.Trim(), out precioH);
            bool tienePrecioM = decimal.TryParse(txtPrecioMes.Text.Trim(), out precioM);

            if ((!tienePrecioH || precioH <= 0) && (!tienePrecioM || precioM <= 0))
            {
                MostrarAlerta("Es obligatorio indicar al menos una tarifa válida (precio por hora o precio por mes).");
                txtPrecioHora.Focus();
                return;
            }

            string destinatarios = (cbDestinatarios.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Ambos";
            string zona = (cbZona.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Jardín";
            string monitor = cbMonitores.SelectedItem?.ToString() ?? "Laura Sánchez";

            int total = DataService.Instance.Actividades.Count + 1;
            string codigo = $"A-{total:D3}";

            var nuevaActividad = new Actividad
            {
                Codigo = codigo,
                Nombre = nombre,
                Descripcion = txtDescripcion.Text.Trim(),
                Destinatarios = destinatarios,
                ZonaCamping = zona,
                Monitores = monitor,
                Dias = dias,
                Horario = horario,
                CupoMinimo = cupoMin,
                CupoMaximo = cupoMax,
                PrecioHora = precioH,
                PrecioMes = precioM,
                Materiales = txtMateriales.Text.Trim()
            };

            DataService.Instance.Actividades.Add(nuevaActividad);
            ActividadCreada = nuevaActividad;

            MessageBox.Show(
                $"La actividad '{nuevaActividad.Nombre}' ({nuevaActividad.Codigo}) ha sido registrada con éxito.",
                "Actividad registrada — CampManager",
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
    }
}
