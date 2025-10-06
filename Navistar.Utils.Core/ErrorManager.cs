using System;
using log4net;
using System.IO;
using log4net.Repository;
using System.Diagnostics;
using System.Collections.Generic;
using System.Reflection;
using log4net.Appender;
using System.Linq;

namespace Navistar.Utils.Core
{
    public class ErrorManager
    {
        private readonly ILog _log;

        public ErrorManager(ILog logger)
        {
            _log = logger ?? throw new ArgumentNullException(nameof(logger));
            EliminarArchivosAntiguos();
        }

        public void LogError(Exception ex, string contexto, object parametros = null)
        {
            try
            {
                string mensaje = $"Error {(string.IsNullOrEmpty(contexto) ? "" : $"en {contexto}")}\n" +
                                 $"Mensaje: {ex.Message}\n" +
                                 $"Linea: {getLineNumber(ex)}\n" +
                                 getParameters(parametros) + "--------------------------------------------------------------------------------------------------\n";


                _log.Error(mensaje);
            }
            catch (Exception logException)
            {
                Console.WriteLine($"Error al intentar loguear un error: {logException.Message}");
            }
        }

        public void LogInfo(string mensaje)
        {
            _log.Info(mensaje);
        }

        public void LogError(string contexto, string message, int line, object parametros = null)
        {
            string mensaje = $"Error {(string.IsNullOrEmpty(contexto) ? "" : $"en {contexto}")}\n" +
                                 $"Mensaje: {message}\n" +
                                 $"Linea: {line}\n" +
                                 getParameters(parametros) + "--------------------------------------------------------------------------------------------------\n";


            _log.Error(mensaje);
        }



        private void EliminarArchivosAntiguos()
        {
            ILoggerRepository _repository = log4net.LogManager.GetRepository(Assembly.GetEntryAssembly());
            FileAppender appenders = _repository.GetAppenders().First(appenders => appenders is FileAppender) as FileAppender;
            string _logDirectory = Path.GetDirectoryName(appenders.File);
            int DIAS = 15;

            var archivosLog = Directory.GetFiles(_logDirectory, "*");

            foreach(var archivo in archivosLog)
            {
                DateTime fechaCreacion = File.GetCreationTime(archivo);
                if((DateTime.Now - fechaCreacion).TotalDays > DIAS)
                {
                    File.Delete(archivo);
                }
            }
        }

        private string getParameters(object parametros = null)
        {
            string response = "";

            if (parametros != null)
            {
                var parametrosDetalles = new Dictionary<string, object>();

                foreach (var propiedad in parametros.GetType().GetProperties())
                {
                    parametrosDetalles.Add(propiedad.Name, propiedad.GetValue(parametros));
                }
                response += "\nParámetros:\n";
                foreach(var parametro in parametrosDetalles)
                {
                    response += $"{parametro.Key}: {parametro.Value}\n";
                }
            }

            return response;
        }

        private int getLineNumber(Exception ex)
        {
            StackTrace stackTrace = new StackTrace(ex, true);
            int indexFrame = stackTrace.FrameCount - 1;
            StackFrame stackFrame = stackTrace.GetFrame(indexFrame);

            return stackFrame?.GetFileLineNumber() ?? 0;
        }

        private string NormalizeLength(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Substring(0, maxLength - 1);

        }
    }
}
