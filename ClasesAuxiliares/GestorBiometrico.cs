using Control_Gym.Capa_de_datos;
using libzkfpcsharp;
using Sample;
using System;
using System.Drawing;
using System.IO;
using System.Threading;

namespace Control_Gym.ClasesAuxiliares
{
    public enum ModoBiometrico
    {
        Inactivo = 0,
        Verificacion = 1,
        Registro = 2,
        Modificacion = 3
    }

    public sealed class GestorBiometrico
    {
        private const int TEMPLATE_SIZE = 2048;

        private static readonly Lazy<GestorBiometrico> _instancia =
            new Lazy<GestorBiometrico>(() => new GestorBiometrico());
        public static GestorBiometrico Instancia => _instancia.Value;

        private readonly object _syncLock = new object();
        private readonly object _estadoLock = new object();
        private readonly Random _random = new Random();
        private readonly HuellaRepositorio _huellaRepo = new HuellaRepositorio();

        private zkfp _fpInstance;
        private Thread _captureThread;
        private volatile bool _detenerHilo = true;
        private bool _inicializado = false;

        private byte[] _fpBuffer;
        private int _mfpWidth;
        private int _mfpHeight;
        private readonly byte[] _capTmp = new byte[TEMPLATE_SIZE];
        private readonly byte[] _regTmp = new byte[TEMPLATE_SIZE];
        private readonly byte[][] _regTmps = new byte[3][];
        private int _registerCount = 0;
        private int _fid = -1;

        public ModoBiometrico ModoActual { get; private set; } = ModoBiometrico.Inactivo;
        public int IdSocioObjetivo { get; private set; } = -1;
        public byte[] UltimaHuellaRegistrada { get; private set; }

        public event Action<Image, ModoBiometrico> ImagenCapturada;
        public event Action<string, int> ProgresoRegistro;
        public event Action<byte[]> RegistroCompletado;
        public event Action<int, byte[]> ModificacionCompletada;
        public event Action<int?, byte[]> VerificacionCompletada;
        public event Action<string> ErrorBiometrico;

        private GestorBiometrico()
        {
            for (int i = 0; i < _regTmps.Length; i++)
                _regTmps[i] = new byte[TEMPLATE_SIZE];
        }

        public bool AsegurarDispositivoAbierto(out string mensajeError)
        {
            mensajeError = string.Empty;

            lock (_syncLock)
            {
                if (_inicializado && _fpInstance != null && _captureThread != null && _captureThread.IsAlive)
                    return true;

                DetenerInternoSinLock();

                _fpInstance = new zkfp();
                if (_fpInstance.Initialize() != zkfp.ZKFP_ERR_OK)
                {
                    _fpInstance = null;
                    mensajeError = "No se pudo inicializar el SDK biométrico.";
                    return false;
                }

                if (zkfp2.GetDeviceCount() <= 0)
                {
                    _fpInstance.Finalize();
                    _fpInstance = null;
                    mensajeError = "No se detectó ningún lector de huellas conectado.";
                    return false;
                }

                if (_fpInstance.OpenDevice(0) != zkfp.ZKFP_ERR_OK)
                {
                    _fpInstance.Finalize();
                    _fpInstance = null;
                    mensajeError = "No se pudo abrir el lector de huellas.";
                    return false;
                }

                LeerDimensiones();
                _fpBuffer = new byte[Math.Max(1, _mfpWidth * _mfpHeight)];
                _inicializado = true;

                _detenerHilo = false;
                _captureThread = new Thread(LoopCaptura)
                {
                    IsBackground = true,
                    Name = "ZKTecoCaptureThread"
                };
                _captureThread.Start();
                return true;
            }
        }

        public void EstablecerModo(ModoBiometrico nuevoModo, int idSocioObjetivo = -1)
        {
            lock (_estadoLock)
            {
                ModoActual = nuevoModo;
                IdSocioObjetivo = idSocioObjetivo;
                _registerCount = 0;
                Array.Clear(_regTmp, 0, _regTmp.Length);
                for (int i = 0; i < _regTmps.Length; i++)
                    Array.Clear(_regTmps[i], 0, _regTmps[i].Length);

                if (nuevoModo == ModoBiometrico.Registro)
                    UltimaHuellaRegistrada = null;

                Program.isRegistering = (nuevoModo == ModoBiometrico.Registro);
                Program.isModifiying = (nuevoModo == ModoBiometrico.Modificacion);
                Program.isIdentifying = (nuevoModo == ModoBiometrico.Verificacion);
                Program.idSocioSeleccionado = idSocioObjetivo;
                Program.RegisterCount = 0;
            }
        }

        public void LimpiarHuellaTemporal()
        {
            lock (_estadoLock)
            {
                UltimaHuellaRegistrada = null;
                _registerCount = 0;
                Program.ResetearEstadoHuellas();
            }
        }

        public void PausarSiNoEstaEnSocio()
        {
            lock (_estadoLock)
            {
                if (ModoActual == ModoBiometrico.Verificacion)
                {
                    ModoActual = ModoBiometrico.Inactivo;
                    Program.isIdentifying = false;
                }
            }
        }

        public void ApagarDispositivo()
        {
            lock (_syncLock)
            {
                EstablecerModo(ModoBiometrico.Inactivo, -1);
                DetenerInternoSinLock();
            }
        }

        private void DetenerInternoSinLock()
        {
            _detenerHilo = true;
            if (_captureThread != null && _captureThread.IsAlive)
                _captureThread.Join(500);
            _captureThread = null;
            _inicializado = false;

            if (_fpInstance != null)
            {
                try
                {
                    _fpInstance.CloseDevice();
                    _fpInstance.Finalize();
                }
                catch { }
                _fpInstance = null;
            }
        }

        private void LeerDimensiones()
        {
            byte[] param = new byte[4];
            int size = 4;
            _fpInstance.GetParameters(1, param, ref size);
            zkfp2.ByteArray2Int(param, ref _mfpWidth);

            size = 4;
            _fpInstance.GetParameters(2, param, ref size);
            zkfp2.ByteArray2Int(param, ref _mfpHeight);
        }

        private void LoopCaptura()
        {
            while (!_detenerHilo)
            {
                ModoBiometrico modo;
                lock (_estadoLock)
                    modo = ModoActual;

                if (modo == ModoBiometrico.Inactivo)
                {
                    Thread.Sleep(120);
                    continue;
                }

                byte[] templateCapturado = null;
                int lenCapturado = 0;
                Image imagenHuella = null;

                lock (_syncLock)
                {
                    if (_detenerHilo || _fpInstance == null)
                        break;

                    int cbCapTmp = TEMPLATE_SIZE;
                    if (_fpInstance.AcquireFingerprint(_fpBuffer, _capTmp, ref cbCapTmp) == zkfp.ZKFP_ERR_OK)
                    {
                        lenCapturado = Math.Min(Math.Max(0, cbCapTmp), _capTmp.Length);
                        templateCapturado = new byte[lenCapturado];
                        Array.Copy(_capTmp, templateCapturado, lenCapturado);
                        imagenHuella = CrearBitmapHuella();
                    }
                }

                if (templateCapturado == null || lenCapturado <= 0)
                {
                    Thread.Sleep(90);
                    continue;
                }

                ProcesarCaptura(modo, imagenHuella, templateCapturado, lenCapturado);
                Thread.Sleep(100);
            }
        }

        private Image CrearBitmapHuella()
        {
            if (_fpBuffer == null || _mfpWidth <= 0 || _mfpHeight <= 0) return null;

            MemoryStream ms = new MemoryStream();
            try
            {
                BitmapFormat.GetBitmap(_fpBuffer, _mfpWidth, _mfpHeight, ref ms);
                ms.Position = 0;
                using (var temp = Image.FromStream(ms))
                    return new Bitmap(temp);
            }
            finally
            {
                ms.Dispose();
            }
        }

        private void ProcesarCaptura(ModoBiometrico modo, Image imagen, byte[] template, int len)
        {
            ImagenCapturada?.Invoke(imagen, modo);

            switch (modo)
            {
                case ModoBiometrico.Verificacion:
                    EjecutarVerificacion(template);
                    break;
                case ModoBiometrico.Registro:
                case ModoBiometrico.Modificacion:
                    EjecutarEnrolamiento(modo, template, len);
                    break;
            }
        }

        private void EjecutarVerificacion(byte[] template)
        {
            int? idEncontrado = null;
            lock (_syncLock)
            {
                if (_fpInstance == null) return;
                var huellas = _huellaRepo.ObtenerHuellasDesdeDB();
                foreach (var (idSocio, guardada) in huellas)
                {
                    if (_fpInstance.Match(template, guardada) > 0)
                    {
                        idEncontrado = idSocio;
                        break;
                    }
                }
            }
            VerificacionCompletada?.Invoke(idEncontrado, template);
        }

        private void EjecutarEnrolamiento(ModoBiometrico modo, byte[] template, int len)
        {
            int faltantes;
            byte[] finalTemplate = null;
            int idSocioObjetivo;

            lock (_syncLock)
            {
                if (_fpInstance == null) return;

                lock (_estadoLock)
                {
                    idSocioObjetivo = IdSocioObjetivo;
                    if (_registerCount == 0)
                        _fid = _random.Next(1, 100000);

                    int score = 0;
                    if (_fpInstance.Identify(template, ref _fid, ref score) == zkfp.ZKFP_ERR_OK)
                        _fpInstance.DelRegTemplate(_fid);

                    if (_registerCount > 0 && _fpInstance.Match(template, _regTmps[_registerCount - 1]) <= 0)
                    {
                        ErrorBiometrico?.Invoke("Por favor, use el mismo dedo 3 veces.");
                        return;
                    }

                    Array.Copy(template, _regTmps[_registerCount], Math.Min(len, TEMPLATE_SIZE));
                    _registerCount++;
                    faltantes = Math.Max(0, 3 - _registerCount);

                    if (_registerCount < 3)
                    {
                        ProgresoRegistro?.Invoke($"Presione el mismo dedo {faltantes} veces más", faltantes);
                        return;
                    }

                    int regLen = TEMPLATE_SIZE;
                    int ret = _fpInstance.GenerateRegTemplate(_regTmps[0], _regTmps[1], _regTmps[2], _regTmp, ref regLen);
                    if (ret != zkfp.ZKFP_ERR_OK)
                    {
                        _registerCount = 0;
                        ErrorBiometrico?.Invoke("No se pudo generar la plantilla de huella.");
                        return;
                    }

                    _fid = _random.Next(1, 100000);
                    _fpInstance.AddRegTemplate(_fid, _regTmp);

                    finalTemplate = new byte[Math.Min(regLen, _regTmp.Length)];
                    Array.Copy(_regTmp, finalTemplate, finalTemplate.Length);

                    _registerCount = 0;
                    ModoActual = ModoBiometrico.Inactivo;
                    Program.isRegistering = false;
                    Program.isModifiying = false;
                    Program.isIdentifying = false;
                }
            }

            if (modo == ModoBiometrico.Registro)
            {
                UltimaHuellaRegistrada = finalTemplate;
                Program.HuellaTemplate = finalTemplate;
                RegistroCompletado?.Invoke(finalTemplate);
            }
            else if (modo == ModoBiometrico.Modificacion)
            {
                if (idSocioObjetivo > 0 && _huellaRepo.GuardarHuella(idSocioObjetivo, finalTemplate))
                {
                    Program.HuellaTemplate = finalTemplate;
                    ModificacionCompletada?.Invoke(idSocioObjetivo, finalTemplate);
                }
            }
        }
    }
}