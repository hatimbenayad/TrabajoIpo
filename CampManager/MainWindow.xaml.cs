using System.Windows;
using CampManager.Services;

namespace CampManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CargarDatosUsuario();
        }

        private void CargarDatosUsuario()
        {
            var u = DataService.Instance.UsuarioLogueado;
            if (u != null)
            {
                txtBienvenida.Text = $"¡Bienvenida, {u.NombreCompleto}!";
                txtDetalleUsuario.Text = $"{u.Cargo} · Último acceso: {u.UltimoAccesoFormateado}";
            }
            else
            {
                txtBienvenida.Text = "Bienvenido a CampManager";
                txtDetalleUsuario.Text = "Sesión no autenticada";
            }
        }
    }
}
