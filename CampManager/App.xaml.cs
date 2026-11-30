using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace CampManager
{
    /// <summary>
    /// Lógica de interacción para App.xaml
    /// Incorpora captura global de excepciones y telemetría de errores.
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ShutdownMode = ShutdownMode.OnMainWindowClose;

            // Manejador global de excepciones del Dispatcher (UI Thread)
            DispatcherUnhandledException += App_DispatcherUnhandledException;

            // Manejador de excepciones no controladas a nivel de AppDomain
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            RegistrarErrorEnDisco("DispatcherUnhandledException", e.Exception);

            MessageBox.Show(
                $"Se ha producido un error inesperado en la interfaz de CampManager:\n\n" +
                $"Mensaje: {e.Exception?.Message}\n\n" +
                $"Origen: {e.Exception?.Source}\n\n" +
                $"Detalles técnicos registrados en crash.log.",
                "Error en tiempo de ejecución — CampManager",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            // Marcamos como manejado para evitar que el proceso finalice abruptamente si es recuperable
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                RegistrarErrorEnDisco("AppDomain.UnhandledException", ex);
            }
        }

        private static void RegistrarErrorEnDisco(string origen, Exception? ex)
        {
            try
            {
                string rutaLog = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash.log");
                string entrada =
                    $"================================================================================\n" +
                    $"FECHA Y HORA: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}\n" +
                    $"ORIGEN: {origen}\n" +
                    $"TIPO DE EXCEPCIÓN: {ex?.GetType().FullName}\n" +
                    $"MENSAJE: {ex?.Message}\n" +
                    $"STACK TRACE:\n{ex?.StackTrace}\n" +
                    $"INNER EXCEPTION: {ex?.InnerException?.GetType().FullName}: {ex?.InnerException?.Message}\n" +
                    $"================================================================================\n\n";

                File.AppendAllText(rutaLog, entrada);
            }
            catch
            {
                // No propagar fallos en el logger de emergencia
            }
        }
    }
}

