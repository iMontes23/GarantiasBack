using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office.CustomXsn;
using DocumentFormat.OpenXml.Wordprocessing;
using log4net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Navistar.Model.Response.Warranty;
using Navistar.Repository.Carga.ScheduleTask;
using Navistar.Utils.Core;

namespace Navistar.Business.CoreImp.ScheduleTask
{
    public class ScheduleTask : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private ILog _log;
        private readonly ErrorManager _errorManager;
        private Timer _timer;
        private readonly EmailNotificacion _emailNotificacion;
        // 🛠️ Define tu intervalo de ejecución en minutos (30 o 60) 
        private const int INTERVALO_MINUTOS = 15;

        public ScheduleTask(IServiceProvider serviceProvider, EmailNotificacion _email)
        {
            this._emailNotificacion = _email;
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {            
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    DateTime ahora = DateTime.Now;

                    // 🔄 Calcula la siguiente ejecución múltiplo de INTERVALO_MINUTOS 
                    int minutosSiguientes = ((ahora.Minute / INTERVALO_MINUTOS) + 1) * INTERVALO_MINUTOS;
                    if (minutosSiguientes >= 60)
                    {
                        // Pasa a la siguiente hora 
                        ahora = ahora.AddHours(1);
                        minutosSiguientes = 0;
                    }

                    DateTime siguienteEjecucion = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, minutosSiguientes, 0);
                    TimeSpan tiempoEspera = siguienteEjecucion - DateTime.Now;

                    _errorManager.LogInfo($"⏱ Esperando hasta {siguienteEjecucion:HH:mm:ss} (faltan {tiempoEspera})");
                    try
                    { 
                        await EnvioCorreosAsync();
                    }
                    catch (Exception ex)
                    {
                        _errorManager.LogError(ex, "Error al enviar correos");
                    }
                    await Task.Delay(tiempoEspera, stoppingToken);

                    _errorManager.LogInfo("✅ Iniciando procesos...");

                    

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var _scheduleTaskRepository = scope.ServiceProvider.GetRequiredService<IScheduleTaskRepository>();

                        await EjecutarConControlAsync(() => _scheduleTaskRepository.executeExtractInvoices(), "executeExtractInvoices");
                        await EjecutarConControlAsync(() => _scheduleTaskRepository.executeExtractClaims(), "executeExtractClaims");
                        await EjecutarConControlAsync(() => _scheduleTaskRepository.executeAutomaticReconciliation(), "executeAutomaticReconciliation");
                    }

                    _errorManager.LogInfo("🏁 Procesos finalizados correctamente");
                }
                catch (Exception ex)
                {
                    _errorManager.LogError(ex, "‼️ Error inesperado en el ciclo principal");
                }
            }
        }

        private async Task EjecutarConControlAsync(Func<Task> proceso, string nombre)
        {
            try
            {
                _errorManager.LogInfo($"▶️ Ejecutando: {nombre}");
                await proceso();
                _errorManager.LogInfo($"✔️ Finalizó: {nombre}");
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, $"❌ Error en: {nombre}");
                // Aquí también podrías enviar un correo 
            }
        }
        
        private async Task EnvioCorreosAsync()
        {
            try
            {
                //Console.WriteLine("▶️ Ejecutando envio de notificaciones");
                var scope = _serviceProvider.CreateScope();
                var _scheduleTaskRepository = scope.ServiceProvider.GetRequiredService<IScheduleTaskRepository>();
                _errorManager.LogInfo($"▶️ Ejecutando envio de notificaciones");

                //ejecutamos este sp para detectar las acciones de los reclamos y validar si hay notificaciones por mandar
                //Console.WriteLine("▶️ Ejecutando sp para detectar");
                await _scheduleTaskRepository.executeNotification();
                //validamos el registro de las notificaciones pendientes y estraemos los registros para generar el envio de las notificaciones
                //Console.WriteLine("▶️ Consulta notificaciones pendientes");
                var resultList = await _scheduleTaskRepository.executeExtractNotification();
                //operamos con cada uno de los registros que existan con estatus pendiente de envio
                //Console.WriteLine("▶️ Ejecutando foreach");
                foreach ( var result in resultList )
                {
                    //aqui mandamos cada una de las notificaciones que esten pendientes
                    //Console.WriteLine("▶️ Ejecutando generacion de correo");
                    await GeneraCorreo(result.UserName, result.Correo, result.Mensaje);
                    //aqui cierra la notificacion, le pone estatus de enviado
                    //Console.WriteLine("▶️ Ejecutando cambio de estatus");
                    await _scheduleTaskRepository.executeCloseNotification(result.ID);
                }
                _errorManager.LogInfo($"✔️ Finalizó envio de notificaciones");
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, $"❌ Error en");
            }
        }
        public async Task GeneraCorreo(string UserName, string Correo, string Mensaje)
        {
            Console.WriteLine("▶️ armando body");
            string html = "<body style='font-family: Verdana, sans-serif; color: #444;'>" +
                            "<div class='container'>" +
                                "<div class='header'>"+
                                    "<h2>Notificación de Reclamos</h2>"+
                                "</div>"+
                                "<div class='content'>"+
                                    $"<p>Estimado/a {UserName},</p>" +
                                    $"<p>{Mensaje}</ p >"+
                                    "<p> Por favor ingrese al sistema para revisar los detalles correspondientes.</p>"+
                                "</div>"+
                                "<div class= 'footer' >"+
                                    "Este es un mensaje automático. Por favor, no responda a este correo."+
                                "</div>"+
                            "</div>" +
                        "</body>";
            _emailNotificacion.sendSimpleEmail(Correo, "Notificación de Reclamos", html);
            //Console.WriteLine("▶️ Ejecutando envio de mail");
            //_emailNotificacion.sendSimpleEmail("Javier.Cortes@International.com", "Notificación de Reclamos", html);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _errorManager.LogInfo("Tarea programada detenida");
            return base.StopAsync(cancellationToken);
        }
    }
}
