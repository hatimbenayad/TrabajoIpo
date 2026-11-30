using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using CampManager.Models;
using CampManager.Services;

namespace CampManager.Views
{
    public partial class NuevaParcelaWindow : Window
    {
        private readonly BitmapImage _imgCheck = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/check.png"));
        private readonly BitmapImage _imgCross = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/cross.png"));

        public Parcela? ParcelaCreada { get; private set; }

        public NuevaParcelaWindow()
        {
            InitializeComponent();
            SugerirCodigoYNombre();
        }

        private void SugerirCodigoYNombre()
        {
            int totalParcelas = DataService.Instance.Alojamientos.Count(a => a is Parcela) + 1;
            string codigo = $"P-{totalParcelas:D2}";
            txtCodigo.Text = codigo;
            txtNombre.Text = $"Parcela {codigo}";
            txtUbicacion.Text = "Sector Norte, calle los Robles";
        }

        private void txtCodigo_TextChanged(object sender, TextChangedEventArgs e)
        {
            string cod = txtCodigo.Text.Trim();
            bool valido = !string.IsNullOrWhiteSpace(cod);
            imgFeedbackCodigo.Source = valido ? _imgCheck : _imgCross;
            imgFeedbackCodigo.Visibility = Visibility.Visible;
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string codigo = txtCodigo.Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MostrarAlerta("Debe especificar un código identificador para la parcela.");
                txtCodigo.Focus();
                return;
            }

            // Validar unicidad de código
            if (DataService.Instance.Alojamientos.Any(a => a.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)))
            {
                MostrarAlerta($"Ya existe un alojamiento registrado con el código '{codigo}'. Introduzca un código único.");
                txtCodigo.Focus();
                return;
            }

            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MostrarAlerta("El nombre descriptivo de la parcela no puede estar vacío.");
                txtNombre.Focus();
                return;
            }

            if (!double.TryParse(txtTamanoM2.Text.Trim(), out double tamano) || tamano <= 0)
            {
                MostrarAlerta("El tamaño en m² debe ser un número positivo.");
                txtTamanoM2.Focus();
                return;
            }

            string ubicacion = txtUbicacion.Text.Trim();
            if (string.IsNullOrWhiteSpace(ubicacion))
            {
                MostrarAlerta("Debe especificar la ubicación de la parcela dentro del camping.");
                txtUbicacion.Focus();
                return;
            }

            if (!decimal.TryParse(txtTarifaBaja.Text.Trim(), out decimal tBaja) || tBaja < 0 ||
                !decimal.TryParse(txtTarifaMedia.Text.Trim(), out decimal tMedia) || tMedia < 0 ||
                !decimal.TryParse(txtTarifaAlta.Text.Trim(), out decimal tAlta) || tAlta < 0)
            {
                MostrarAlerta("Las tarifas de temporada deben ser cantidades monetarias numéricas válidas.");
                txtTarifaBaja.Focus();
                return;
            }

            string categoria = (cbCategoria.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Estándar";
            string estado = (cbEstado.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Libre";

            var nuevaParcela = new Parcela
            {
                Codigo = codigo,
                Nombre = nombre,
                Categoria = categoria,
                TamanoM2 = tamano,
                Ubicacion = ubicacion,
                Estado = estado,
                TarifaTemporadaBaja = tBaja,
                TarifaTemporadaMedia = tMedia,
                TarifaTemporadaAlta = tAlta,
                TieneElectricidad = chkElectricidad.IsChecked == true,
                TieneTomaAgua = chkAgua.IsChecked == true,
                TieneDesague = chkDesague.IsChecked == true,
                TieneZonaSombra = chkSombra.IsChecked == true,
                DelimitadaPorSetos = chkSetos.IsChecked == true
            };

            DataService.Instance.Alojamientos.Add(nuevaParcela);
            ParcelaCreada = nuevaParcela;

            MessageBox.Show(
                $"La parcela '{nuevaParcela.Nombre}' ({nuevaParcela.Codigo}) ha sido registrada correctamente.",
                "Parcela registrada — CampManager",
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
