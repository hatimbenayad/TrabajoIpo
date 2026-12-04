using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CampManager.Services;

namespace CampManager.Views
{
    public partial class LoginWindow : Window
    {
        private readonly BitmapImage _imagCheck = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/check.png"));
        private readonly BitmapImage _imagCross = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/cross.png"));
        private bool _isLoggedIn = false;

        public LoginWindow()
        {
            InitializeComponent();
            txtUsuario.Focus();
        }

        // Comprobador foveal genérico (IPO Sesión 3)
        private bool ComprobarEntrada(string valor, bool condicionValida, Control control, Image imgFeedback)
        {
            imgFeedback.Visibility = Visibility.Visible;

            if (condicionValida)
            {
                control.BorderBrush = (SolidColorBrush)FindResource("BrushSuccess");
                control.Background = new SolidColorBrush(Color.FromRgb(20, 42, 34));
                imgFeedback.Source = _imagCheck;
                return true;
            }
            else
            {
                control.BorderBrush = (SolidColorBrush)FindResource("BrushError");
                control.Background = new SolidColorBrush(Color.FromRgb(45, 23, 28));
                imgFeedback.Source = _imagCross;
                return false;
            }
        }

        private void ResetearEstiloControl(Control control, Image imgFeedback)
        {
            control.ClearValue(BorderBrushProperty);
            control.ClearValue(BackgroundProperty);
            imgFeedback.Visibility = Visibility.Hidden;
        }

        private void txtUsuario_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (imgCheckUsuario.Visibility == Visibility.Visible)
            {
                ResetearEstiloControl(txtUsuario, imgCheckUsuario);
            }
            if (pnlAlertError.Visibility == Visibility.Visible)
            {
                pnlAlertError.Visibility = Visibility.Collapsed;
            }
        }

        private void passContrasena_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (imgCheckContrasena.Visibility == Visibility.Visible)
            {
                ResetearEstiloControl(passContrasena, imgCheckContrasena);
            }
            if (pnlAlertError.Visibility == Visibility.Visible)
            {
                pnlAlertError.Visibility = Visibility.Collapsed;
            }
        }

        // Validación escalonada: Al pulsar Enter en usuario pasa el foco a contraseña
        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                string usuario = txtUsuario.Text.Trim();
                if (!string.IsNullOrEmpty(usuario))
                {
                    ComprobarEntrada(usuario, true, txtUsuario, imgCheckUsuario);
                    passContrasena.Focus();
                }
                else
                {
                    ComprobarEntrada(usuario, false, txtUsuario, imgCheckUsuario);
                }
            }
            else
            {
                pnlAlertError.Visibility = Visibility.Collapsed;
            }
        }

        private void passContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                IntentarLogin();
            }
            else
            {
                pnlAlertError.Visibility = Visibility.Collapsed;
            }
        }

        private void passContrasena_KeyUp(object sender, KeyEventArgs e)
        {
            // Se ignora el Enter: al soltarlo justo después de un login fallido ocultaría el aviso
            if (e.Key != Key.Return && pnlAlertError.Visibility == Visibility.Visible)
            {
                pnlAlertError.Visibility = Visibility.Collapsed;
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            IntentarLogin();
        }

        private void IntentarLogin()
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = passContrasena.Password;

            // Validación de campos vacíos
            if (string.IsNullOrEmpty(usuario))
            {
                ComprobarEntrada(usuario, false, txtUsuario, imgCheckUsuario);
                txtUsuario.Focus();
                return;
            }

            // Comprobación de credenciales con DataService
            var usuarioValido = DataService.Instance.ValidarCredenciales(usuario, contrasena);

            if (usuarioValido != null)
            {
                // Feedback visual positivo en ambos campos
                ComprobarEntrada(usuario, true, txtUsuario, imgCheckUsuario);
                ComprobarEntrada(contrasena, true, passContrasena, imgCheckContrasena);
                pnlAlertError.Visibility = Visibility.Collapsed;

                // Actualizar sesión y último acceso
                usuarioValido.UltimoAcceso = DateTime.Now;
                DataService.Instance.UsuarioLogueado = usuarioValido;

                // Transición al Shell Principal (MainWindow)
                _isLoggedIn = true;
                var mainWindow = new MainWindow();
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // Conforme al Boceto 02: el usuario permanece escrito y solo se limpia la contraseña.
                // Se limpia ANTES de mostrar el aviso, porque vaciarla dispara PasswordChanged,
                // que oculta el aviso y el icono de error.
                passContrasena.Password = string.Empty;

                // Feedback visual de error foveal + Cuadro Alert (Boceto 02)
                ComprobarEntrada(contrasena, false, passContrasena, imgCheckContrasena);
                pnlAlertError.Visibility = Visibility.Visible;
                passContrasena.Focus();
            }
        }

        private void btnEntendido_Click(object sender, RoutedEventArgs e)
        {
            pnlAlertError.Visibility = Visibility.Collapsed;
            passContrasena.Focus();
        }

        private void btnAyuda_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Credenciales de prueba disponibles:\n\n" +
                "👤 Usuario: mgarcia  |  Clave: 123  (Marta García - Gestora)\n" +
                "👤 Usuario: admin    |  Clave: ipo  (Hatim Ben Ayad - Administrador)\n\n" +
                "💡 Atajos de teclado:\n" +
                "• [Enter] en Usuario valida y pasa el foco a Contraseña.\n" +
                "• [Enter] en Contraseña ejecuta el inicio de sesión.\n" +
                "• [Tab] navega en orden entre todos los controles.",
                "Ayuda de Inicio de Sesión — CampManager",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void LoginWindow_Closing(object sender, CancelEventArgs e)
        {
            if (!_isLoggedIn)
            {
                // Si el usuario cierra la ventana de login con la 'X', cerramos la app por completo
                Application.Current.Shutdown();
            }
        }
    }
}
