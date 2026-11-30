using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using CampManager.Models;
using CampManager.Services;
using Microsoft.Win32;

namespace CampManager.Views
{
    public partial class NuevoEmpleadoWindow : Window
    {
        private readonly BitmapImage _imgCheck = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/check.png"));
        private readonly BitmapImage _imgCross = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/cross.png"));

        private string _rutaFotoSeleccionada = "/Resources/Images/avatar_laura.png";

        public Empleado? EmpleadoCreado { get; private set; }

        public NuevoEmpleadoWindow()
        {
            InitializeComponent();
        }

        private void txtTelefono_TextChanged(object sender, TextChangedEventArgs e)
        {
            string tel = txtTelefono.Text.Trim().Replace(" ", "");
            bool valido = tel.Length >= 9 && tel.All(char.IsDigit);
            imgFeedbackTelefono.Source = valido ? _imgCheck : _imgCross;
            imgFeedbackTelefono.Visibility = Visibility.Visible;
        }

        private void btnSeleccionarFoto_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Archivos de imagen (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|Todos los archivos (*.*)|*.*",
                Title = "Seleccionar fotografía reciente del empleado"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    _rutaFotoSeleccionada = dlg.FileName;
                    imgFotoPreview.Source = new BitmapImage(new Uri(dlg.FileName));
                    txtRutaFoto.Text = System.IO.Path.GetFileName(dlg.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo cargar la imagen seleccionada: {ex.Message}", "Error de archivo", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MostrarAlerta("El nombre del empleado es obligatorio.");
                txtNombre.Focus();
                return;
            }

            string apellidos = txtApellidos.Text.Trim();
            if (string.IsNullOrWhiteSpace(apellidos))
            {
                MostrarAlerta("Los apellidos del empleado son obligatorios.");
                txtApellidos.Focus();
                return;
            }

            string tel = txtTelefono.Text.Trim().Replace(" ", "");
            if (string.IsNullOrWhiteSpace(tel) || tel.Length < 9)
            {
                MostrarAlerta("El teléfono de contacto debe tener al menos 9 dígitos numéricos.");
                txtTelefono.Focus();
                return;
            }

            // Recopilar idiomas seleccionados
            var idiomas = new List<string>();
            if (chkEspanol.IsChecked == true) idiomas.Add("Español");
            if (chkIngles.IsChecked == true) idiomas.Add("Inglés");
            if (chkFrances.IsChecked == true) idiomas.Add("Francés");
            if (chkAleman.IsChecked == true) idiomas.Add("Alemán");
            if (chkItaliano.IsChecked == true) idiomas.Add("Italiano");
            if (chkPortugues.IsChecked == true) idiomas.Add("Portugués");

            if (idiomas.Count == 0)
            {
                MostrarAlerta("Debe marcar al menos un idioma que domine el empleado.");
                return;
            }

            int total = DataService.Instance.Empleados.Count + 1;
            string codigo = $"E-{total:D3}";

            var nuevoEmpleado = new Empleado
            {
                Codigo = codigo,
                Nombre = nombre,
                Apellidos = apellidos,
                Telefono = txtTelefono.Text.Trim(),
                TelefonoAdicional = txtTelefonoAdicional.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                EmailAdicional = txtEmailAdicional.Text.Trim(),
                Foto = _rutaFotoSeleccionada,
                Idiomas = idiomas,
                Formacion = txtFormacion.Text.Trim(),
                RestriccionesDisponibilidad = txtRestricciones.Text.Trim()
            };

            DataService.Instance.Empleados.Add(nuevoEmpleado);
            EmpleadoCreado = nuevoEmpleado;

            MessageBox.Show(
                $"El empleado {nuevoEmpleado.NombreCompleto} ({nuevoEmpleado.Codigo}) ha sido dado de alta correctamente.",
                "Empleado registrado — CampManager",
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
