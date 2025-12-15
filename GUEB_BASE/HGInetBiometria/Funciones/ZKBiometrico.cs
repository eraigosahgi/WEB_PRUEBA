using System.Collections.Generic;
using zkemkeeper;

namespace HGInetBiometria
{
    public class ZKBiometrico
    {
        private string mensaje;
        private int b;
        private List<UsuarioInformacion> lista_usuarios;
        private UsuarioInformacion informacion_usuario;
        private List<UsuarioMarcaje> Marcaciones;
        private UsuarioInformacion otra_informacion;
        private bool bandera;
        private int h;
        private CZKEM Zkteco;
        private Modelo modelo;

        public string ERROR
        {
            get
            {
                return this.mensaje;
            }
        }

        public int ResultadoConsulta
        {
            get
            {
                return this.b;
            }
        }

        public List<UsuarioInformacion> ListaUsuarios
        {
            get
            {
                return this.lista_usuarios;
            }
        }

        public UsuarioInformacion Usuario
        {
            get
            {
                return this.informacion_usuario;
            }
        }

        public List<UsuarioMarcaje> ListaMarcajes
        {
            get
            {
                return this.Marcaciones;
            }
        }

        public ZKBiometrico()
        {
        }

        public ZKBiometrico(Modelo device)
        {
            this.modelo = device;
        }

        ~ZKBiometrico()
        {
            this.Zkteco = (CZKEM)null;
        }

        private string MensajeError(int codigo)
        {
            this.mensaje = string.Empty;
            switch (codigo)
            {
                case -100:
                    this.mensaje = "Operación fallida o el dato no existe.";
                    break;
                case -10:
                    this.mensaje = "La longitud del dato transmitido no es correcto.";
                    break;
                case -7:
                    this.mensaje = "No se encontró conexión con el dispositivo.";
                    break;
                case -5:
                    this.mensaje = "El dato ya existe.";
                    break;
                case -4:
                    this.mensaje = "El espacio no es suficiente.";
                    break;
                case -3:
                    this.mensaje = "Error de tamaño.";
                    break;
                case -2:
                    this.mensaje = "Error en el archivo (read/write).";
                    break;
                case -1:
                    this.mensaje = "El SDK no está inicializado.";
                    break;
                case 0:
                    this.mensaje = "El dato no se encuentra o está repetido.";
                    break;
                case 1:
                    this.mensaje = "Operación correcta.";
                    break;
                case 4:
                    this.mensaje = "Parámetro incorrecto.";
                    break;
                case 101:
                    this.mensaje = "Error en la asignación del bufer.";
                    break;
            }
            return this.mensaje;
        }

        public bool Beep()
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (this.Zkteco.Beep(100))
            {
                this.bandera = true;
            }
            else
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: Beep) - Error al enviar Beep. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        public bool DispositivoConectar(string IP, int IntentosConexion, bool bBeep)
        {
            if (IntentosConexion == 0)
                IntentosConexion = 1;
            int num = 1;
            this.mensaje = string.Empty;
            this.bandera = false;
            this.Zkteco = new CZKEM();
            while (num <= IntentosConexion)
            {
                if (this.Zkteco.Connect_Net(IP, 4370))
                {
                    this.bandera = true;
                    if (bBeep)
                        this.Beep();
                    num = IntentosConexion + 1;
                }
                else
                {
                    ++num;
                    this.Zkteco.GetLastError(ref this.h);
                    this.mensaje = "(Método: Conectar) - Error al conectar el dispositivo. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
                }
            }
            return this.bandera;
        }

        public void DispositivoDesconectar()
        {
            if (this.Zkteco == null)
                return;
            this.Zkteco.Disconnect();
        }

        public bool DispositivoConsultar(NumeroDe DatoConsultar)
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            this.b = 0;
            if (this.Zkteco.GetDeviceStatus(1, (int)DatoConsultar, ref this.b))
            {
                this.bandera = true;
            }
            else
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: Consultar) - Error al Consultar: " + DatoConsultar.ToString() + ". Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        public bool DispositivoCambiarEstatus(Estatus Estatus)
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (this.Zkteco.EnableDevice(1, Estatus != Estatus.Deshabilitar))
            {
                this.bandera = true;
            }
            else
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: CambiarEstatus) - Error al " + Estatus.ToString() + " el dispositivo.  Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        public bool DispositivoObtenerRegistrosAsistencias()
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            this.Marcaciones = new List<UsuarioMarcaje>();
            if (!this.Zkteco.ReadGeneralLogData(1))
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: DispositivoObtenerRegistrosAsistencias) - Error al leer el log de marcajes. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
                return this.bandera;
            }
            string empty = string.Empty;
            int num1 = 0;
            int modo = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            int num5 = 0;
            int num6 = 0;
            int num7 = 0;
            int num8 = 0;
            while (Zkteco.SSR_GetGeneralLogData(1, out empty, out num1, out modo, out num2, out num3, out num4, out num5, out num6, out num7, ref num8))
            {
                UsuarioMarcaje usuarioMarcaje = new UsuarioMarcaje();
                Descripciones descripciones = new Descripciones();
                usuarioMarcaje.NumeroCredencial = int.Parse(empty);
                usuarioMarcaje.ModoMarcarcion = modo;
                usuarioMarcaje.DescripcionModoMarcarcion = descripciones.DescipcionAcceso(modo);
                usuarioMarcaje.Anio = num2;
                usuarioMarcaje.Mes = num3;
                usuarioMarcaje.Dia = num4;
                usuarioMarcaje.Hora = num5;
                usuarioMarcaje.Minuto = num6;
                usuarioMarcaje.Segundo = num7;
                this.Marcaciones.Add(usuarioMarcaje);
            }
            this.bandera = true;
            return this.bandera;
        }

        public bool DispositivoBorrarRegistrosAsistencias()
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (this.Zkteco.ClearGLog(1))
            {
                this.bandera = true;
            }
            else
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: DispositivoBorrarRegistrosAsistencias) - Error al borrar los registros de asistencias. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        public bool DispositivoObtenerRegistrosOperativos()
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            this.Marcaciones = new List<UsuarioMarcaje>();
            if (!this.Zkteco.ReadSuperLogData(1))
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: DispositivoObtenerRegistrosOperativos) - Error al leer el log de marcajes operativos. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
                return this.bandera;
            }
            int num1 = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            int num5 = 0;
            int num6 = 0;
            int num7 = 0;
            int operacion = 0;
            int parametro1 = 0;
            int num8 = 0;
            int num9 = 0;
            int num10 = 0;
            while (this.Zkteco.GetSuperLogData(1, ref num2, ref num1, ref num10, ref parametro1, ref num8, ref operacion, ref num9, ref num3, ref num4, ref num5, ref num6, ref num7))
            {
                UsuarioMarcaje usuarioMarcaje = new UsuarioMarcaje();
                Descripciones descripciones = new Descripciones();
                usuarioMarcaje.NumeroCredencial = num1;
                usuarioMarcaje.Anio = num3;
                usuarioMarcaje.Mes = num4;
                usuarioMarcaje.Dia = num5;
                usuarioMarcaje.Hora = num6;
                usuarioMarcaje.Minuto = num7;
                usuarioMarcaje.MarcajeOperativo = new MarcajeOperativo();
                usuarioMarcaje.MarcajeOperativo.NumeroDispositivo = num2;
                usuarioMarcaje.MarcajeOperativo.Operacion = operacion;
                usuarioMarcaje.MarcajeOperativo.DescripcionOperacion = descripciones.Descripcion(operacion);
                usuarioMarcaje.MarcajeOperativo.Parametro1 = parametro1;
                usuarioMarcaje.MarcajeOperativo.DescripcionParametro1 = descripciones.DescipcionParametro1(parametro1);
                usuarioMarcaje.MarcajeOperativo.Parametro2 = num8;
                usuarioMarcaje.MarcajeOperativo.Parametro3 = num9;
                usuarioMarcaje.MarcajeOperativo.Parametro4 = num10;
                this.Marcaciones.Add(usuarioMarcaje);
            }
            this.bandera = true;
            return this.bandera;
        }

        public bool DispositivoBorrarRegistrosOperativos()
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (this.Zkteco.ClearSLog(1))
            {
                this.bandera = true;
            }
            else
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: DispositivoBorrarRegistrosOperativos) - Error al eliminar los registros operativos. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        public bool DispositivoCambiarHoraAutomatico()
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (!this.DispositivoCambiarEstatus(Estatus.Deshabilitar))
                return this.bandera;
            if (this.Zkteco.SetDeviceTime(1))
            {
                if (this.DispositivoCambiarEstatus(Estatus.Habilitar))
                    this.bandera = true;
            }
            else
                this.mensaje = "(Método: DispositivoCambiarHoraAutomatico) - Error al cambiar la hora del dispositivo. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            return this.bandera;
        }

        public bool DispositivoCambiarHoraManual(
          int iDia,
          int iMes,
          int iAnio,
          int iHora,
          int iMinuto,
          int iSegundo)
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (!this.DispositivoCambiarEstatus(Estatus.Deshabilitar))
                return this.bandera;
            if (this.Zkteco.SetDeviceTime2(1, iAnio, iMes, iDia, iHora, iMinuto, iSegundo))
            {
                if (this.DispositivoCambiarEstatus(Estatus.Habilitar))
                    this.bandera = true;
            }
            else
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: DispositivoCambiarHoraManual) - Error al cambiar la hora del dispositivo de forma manual. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        private bool EnviarImagen()
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (!this.Zkteco.SendFile(1, "C:\\Users\\Gabriel\\Desktop\\ad_1.jpg"))
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: DispositivoEnviarImagen) - Error al eliminar los registros operativos. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        public bool UsuarioAgregar(int Numeroidentificacion, string UsuarioNombre, Permiso TipoPermiso)
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (this.Zkteco.SSR_SetUserInfo(1, Numeroidentificacion.ToString(), UsuarioNombre, string.Empty, (int)TipoPermiso, true))
            {
                this.bandera = true;
            }
            else
            {
                this.Zkteco.GetLastError(ref this.h);
                this.mensaje = "(Método: UsuarioEnrolar) - Error al enrolar el usuario. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            }
            return this.bandera;
        }

        public bool UsuarioBorrar(int NumeroCredencial)
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (this.Zkteco.SSR_DeleteEnrollDataExt(1, NumeroCredencial.ToString(), 12))
                this.bandera = true;
            else
                this.mensaje = "(Método: UsuarioBorrar) - Error al eliminar el usuario. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            return this.bandera;
        }

        public bool UsuarioBuscarTodos(bool DeshabilitarDispositivo)
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            if (DeshabilitarDispositivo && !this.DispositivoCambiarEstatus(Estatus.Deshabilitar))
            {
                this.mensaje = "(Método: UsuarioBuscarTodos) - Error al cambiar estatus de dispositivo. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
                return this.bandera;
            }
            if (!this.Zkteco.ReadAllUserID(1))
            {
                this.mensaje = "(Método: UsuarioBuscarTodos) - Error al obtener la información de los usuarios. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
                return this.bandera;
            }
            string empty1 = string.Empty;
            string empty2 = string.Empty;
            string empty3 = string.Empty;
            int num1 = 0;
            bool flag = false;
            string empty4 = string.Empty;
            int num2 = 0;
            int num3 = 0;
            if (!this.Zkteco.ReadAllUserID(1))
            {
                this.mensaje = "(Método: UsuarioBuscarTodos) - No se pudo obtener la información de la memoria. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
                return this.bandera;
            }
            this.lista_usuarios = new List<UsuarioInformacion>();
            while (this.Zkteco.SSR_GetAllUserInfo(1, out empty1, out empty2, out empty3, out num1, out flag))
            {
                this.otra_informacion = new UsuarioInformacion();
                this.otra_informacion.NumeroCredencial = int.Parse(empty1);
                this.otra_informacion.Nombre = empty2;
                this.otra_informacion.Permiso = (Permiso)num1;
                this.otra_informacion.Contrasenia = empty3;
                this.otra_informacion.Activo = flag;
                this.otra_informacion.Huellas = new List<UsuarioHuella>();
                for (int index = 0; index < 10; ++index)
                {
                    if (this.Zkteco.GetUserTmpExStr(1, empty1, index, out num3, out empty4, out num2))
                        this.otra_informacion.Huellas.Add(new UsuarioHuella()
                        {
                            IndexHuella = index,
                            B64Huella = empty4,
                            LongitudHuella = num2
                        });
                }
                this.lista_usuarios.Add(this.otra_informacion);
            }
            if (DeshabilitarDispositivo && !this.DispositivoCambiarEstatus(Estatus.Habilitar))
            {
                this.mensaje = "(Método: UsuarioBuscarTodos) - Error al habilitar el dispositivo. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
                return this.bandera;
            }
            this.bandera = true;
            return this.bandera;
        }

        public bool UsuarioBuscar(int NumeroCredencial)
        {
            this.mensaje = string.Empty;
            this.bandera = false;
            string empty1 = string.Empty;
            string empty2 = string.Empty;
            string empty3 = string.Empty;
            int num1 = 0;
            int num2 = 0;
            bool flag = false;
            if (this.Zkteco.SSR_GetUserInfo(1, NumeroCredencial.ToString(), out empty1, out empty2, out num1, out flag))
            {
                this.informacion_usuario = new UsuarioInformacion();
                this.informacion_usuario.NumeroCredencial = NumeroCredencial;
                this.informacion_usuario.Nombre = empty1;
                this.informacion_usuario.Contrasenia = empty2;
                this.informacion_usuario.Permiso = (Permiso)num1;
                this.informacion_usuario.Activo = flag;
                this.informacion_usuario.Huellas = new List<UsuarioHuella>();
                for (int index = 0; index < 10; ++index)
                {
                    if (this.Zkteco.SSR_GetUserTmpStr(1, NumeroCredencial.ToString(), index, out empty3, out num2))
                        this.informacion_usuario.Huellas.Add(new UsuarioHuella()
                        {
                            IndexHuella = index,
                            B64Huella = empty3,
                            LongitudHuella = num2
                        });
                }
                this.bandera = true;
            }
            else
                this.mensaje = "(Método: UsuarioBuscar) - Error al buscar el usuario. Código de error: " + this.h.ToString() + " - " + this.MensajeError(this.h);
            return this.bandera;
        }
    }
}
