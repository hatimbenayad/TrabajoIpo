using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using CampManager.Models;
using CampManager.Services;
using Microsoft.Win32;

namespace CampManager.Views
{
    public partial class NuevoBungalowWindow : Window
    {
        private readonly BitmapImage _imgCheck = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/check.png"));
        private readonly BitmapImage _imgCross = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/cross.png"));

        private readonly ObservableCollection<string> _fotosLista = new ObservableCollection<string>();

        public Bungalow? BungalowCreado { get; private set; }

        public NuevoBungalowWindow()
        {
            InitializeComponent();

            lstFotos.ItemsSource = _fotosLista;
            // Foto por defecto
            _fotosLista.Add("/Resources/Images/bungalow1.jpg");

            SugerirCodigoYNombre();
        }

        private void SugerirCodigoYNombre()
        {
            int totalBungalows = DataService.Instance.Alojamientos.Count(a => a is Bungalow) + 1;
            string codigo = $"B-{totalBungalows:D2}";
            txtCodigo.Text = codigo;
            txtNombre.Text = $"Bungalow {codigo}";
            txtUbicacion.Text = "Sector Central frente a la piscina";
        }

        private void txtCodigo_TextChanged(object sender, TextChangedEventArgs e)
        {
            string cod = txtCodigo.Text.Trim();
            bool valido = !string.IsNullOrWhiteSpace(cod);
            imgFeedbackCodigo.Source = valido ? _imgCheck : _imgCross;
            imgFeedbackCodigo.Visibility = Visibility.Visible;
        }

        private void btnExaminarFoto_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Archivos de imagen (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|Todos los archivos (*.*)|*.*",
                Title = "Seleccionar fotografía del bungalow"
            };

            if (dlg.ShowDialog() == true)
            {
                _fotosLista.Add(dlg.FileName);
                lstFotos.SelectedIndex = _fotosLista.Count - 1;
            }
        }

        private void btnQuitarFoto_Click(object sender, RoutedEventArgs e)
        {
            if (lstFotos.SelectedItem is string fotoSeleccionada)
            {
                _fotosLista.Remove(fotoSeleccionada);
            }
            else
            {
                MessageBox.Show("Seleccione primero una fotografía de la lista para quitarla.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string codigo = txtCodigo.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MostrarAlerta("Debe especificar un código identificador para el bungalow.");
                txtCodigo.Focus();
                return;
            }

            // Validar unicidad
            if (DataService.Instance.Alojamientos.Any(a => a.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)))
            {
                MostrarAlerta($"Ya existe un alojamiento registrado con el código '{codigo}'. Introduzca un código único.");
                txtCodigo.Focus();
                return;
            }

            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MostrarAlerta("El nombre del bungalow no puede estar vacío.");
                txtNombre.Focus();
                return;
            }

            if (!int.TryParse(txtCapacidadMaxima.Text.Trim(), out int capacidad) || capacidad <= 0)
            {
                MostrarAlerta("La capacidad máxima debe ser un número entero mayor que 0.");
                txtCapacidadMaxima.Focus();
                return;
            }

            if (!double.TryParse(txtTamanoM2.Text.Trim(), out double tamano) || tamano <= 0)
            {
                MostrarAlerta("La superficie en m² debe ser un número positivo.");
                txtTamanoM2.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrecioPorNoche.Text.Trim(), out decimal precio) || precio <= 0)
            {
                MostrarAlerta("El precio por noche debe ser una cantidad positiva.");
                txtPrecioPorNoche.Focus();
                return;
            }

            string ubicacion = txtUbicacion.Text.Trim();
            if (string.IsNullOrWhiteSpace(ubicacion))
            {
                MostrarAlerta("Debe especificar la ubicación del bungalow.");
                txtUbicacion.Focus();
                return;
            }

            int estanciaMinima = 1;
            if (!string.IsNullOrWhiteSpace(txtEstanciaMinima.Text))
            {
                int.TryParse(txtEstanciaMinima.Text.Trim(), out estanciaMinima);
                if (estanciaMinima < 1) estanciaMinima = 1;
            }

            string categoria = (cbCategoria.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Familiar";
            string estado = (cbEstado.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Libre";

            var nuevoBungalow = new Bungalow
            {
                Codigo = codigo,
                Nombre = nombre,
                Categoria = categoria,
                CapacidadMaxima = capacidad,
                TamanoM2 = tamano,
                PrecioPorNoche = precio,
                EstanciaMinimaNoches = estanciaMinima,
                Ubicacion = ubicacion,
                Estado = estado,
                Descripcion = txtDescripcion.Text.Trim(),
                TieneMenaje = chkMenaje.IsChecked == true,
                TieneMicroondas = chkMicroondas.IsChecked == true,
                TieneRopaCama = chkRopaCama.IsChecked == true,
                TieneToallas = chkToallas.IsChecked == true,
                TieneWiFi = chkWiFi.IsChecked == true,
                Fotos = _fotosLista.ToList()
            };

            DataService.Instance.Alojamientos.Add(nuevoBungalow);
            BungalowCreado = nuevoBungalow;

            MessageBox.Show(
                $"El bungalow '{nuevoBungalow.Nombre}' ({nuevoBungalow.Codigo}) ha sido registrado correctamente.",
                "Bungalow registrado — CampManager",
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
