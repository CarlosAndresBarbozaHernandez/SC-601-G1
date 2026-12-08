using ProductDB.Business.BackgroundTasks;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Threading;
using System.Web.Hosting;

namespace ProductDB.Mvc
{
    /// <summary>
    /// Temporizador que corre en segundo plano dentro de la aplicación web.
    /// Arranca en Application_Start (Global.asax), así que funciona aunque NADIE
    /// tenga abierta la pantalla de tareas.
    ///
    /// Cada 10 segundos llama a BackgroundTaskProcessor.ProcessPendingTasks().
    /// Si la vuelta anterior todavía no terminó, la nueva se salta (nunca corren dos a la vez).
    /// </summary>
    public sealed class BackgroundTaskScheduler : IRegisteredObject
    {
        private static readonly object StartLock = new object();
        private static BackgroundTaskScheduler _instance;

        private Timer _timer;
        private int _isRunning;     // 0 = libre, 1 = procesando
        private TimeSpan _delayPerTask;

        public static void Start()
        {
            lock (StartLock)
            {
                if (_instance != null)
                    return;

                int seconds;
                if (!int.TryParse(ConfigurationManager.AppSettings["BackgroundTasks:IntervalSeconds"], out seconds) || seconds < 1)
                    seconds = 10;

                int delaySeconds;
                if (!int.TryParse(ConfigurationManager.AppSettings["BackgroundTasks:DelayPerTaskSeconds"], out delaySeconds) || delaySeconds < 0)
                    delaySeconds = 10;

                _instance = new BackgroundTaskScheduler();
                _instance._delayPerTask = TimeSpan.FromSeconds(delaySeconds);
                HostingEnvironment.RegisterObject(_instance);   // IIS avisa antes de apagar la app
                _instance._timer = new Timer(_instance.Tick, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(seconds));
            }
        }

        private void Tick(object state)
        {
            // Candado: si ya hay una ejecución en curso, esta vuelta no hace nada
            if (Interlocked.CompareExchange(ref _isRunning, 1, 0) != 0)
            {
                Debug.WriteLine(string.Format("[{0:HH:mm:ss}] Background Tasks: vuelta saltada, la anterior sigue en curso", DateTime.Now));
                return;
            }

            try
            {
                var processed = new BackgroundTaskProcessor(_delayPerTask).ProcessPendingTasks();
                if (processed > 0)
                    Trace.TraceInformation("Background Tasks: {0} tarea(s) procesada(s).", processed);

                // Para comprobar en Visual Studio (Ver > Salida > Depurar) que la verificación corre cada 10 segundos
                Debug.WriteLine(string.Format("[{0:HH:mm:ss}] Background Tasks: se hizo la verificación ({1} tarea(s) procesada(s))", DateTime.Now, processed));
            }
            catch (Exception ex)
            {
                // Error general (por ejemplo, la BD no responde). Se reintenta en la siguiente vuelta.
                Trace.TraceError("Background Tasks: " + ex);
            }
            finally
            {
                Interlocked.Exchange(ref _isRunning, 0);
            }
        }

        public void Stop(bool immediate)
        {
            lock (StartLock)
            {
                if (_timer != null)
                {
                    _timer.Dispose();
                    _timer = null;
                }
                HostingEnvironment.UnregisterObject(this);
                _instance = null;
            }
        }
    }
}
