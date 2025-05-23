using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.Utilitarios
{
    public class Aplicativos : AplicativosBase
    {
        public string Tercero { get; set; }
        public string Aplicativo { get; set; }
        public int Edicion { get; set; }
        public List<Estaciones> Estaciones { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="objeto_bd">objeto de servicios</param>
        /// <returns type="TblAplicativos">objeto de base de datos</returns>

        public Aplicativos Convertir(TblAplicativos objeto_bd)
        {
            try
            {
                Aplicativos retorno = new Aplicativos();
                AplicacionesDetallada objeto = new AplicacionesDetallada();

                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblAplicativos"));
                  

                retorno.Aplicativo = objeto_bd.IntAplicativo;
                retorno.Codigo = objeto_bd.StrCod;
                retorno.Edicion = objeto_bd.IntEdicion;
                retorno.CodigoAplicativo = objeto_bd.IntIdAplicativo;
                retorno.Empresa = (objeto_bd.IntEmpresa.HasValue) ? objeto_bd.IntEmpresa.Value : 0;
                retorno.Estado = objeto_bd.IntEstado;
                retorno.Sesion = objeto_bd.IntEtapa;
                retorno.FechaRegistro = objeto_bd.DatFecha;
                retorno.FechaRetiro = objeto_bd.DatFechaFin;
                retorno.Ip = objeto_bd.StrIp;
                retorno.NumeroAccesos = objeto_bd.IntNroAccesos;
                retorno.NumeroCompanias = objeto_bd.IntNroCompanias;
                retorno.NumeroEmpresas = objeto_bd.IntNroEmpresas;
                retorno.NumeroEstaciones = objeto_bd.IntNroEstaciones;
                retorno.Serial = objeto_bd.StrSerial;
                retorno.Tipo = objeto_bd.IntTipo;
                //retorno.NombreEdicion = ConexionDatosHGInet.HGInet.Version.ObtenerNombreEdicion(objeto_bd.IntEdicion);
                //retorno.NombreAplicativo = ConexionDatosHGInet.HGInet.Version.ObtenerNombreAplicacion(Convert.ToInt32(objeto_bd.IntAplicativo));

                Tercero tercero = new Tercero();

                //objeto.Tercero = tercero.ObtenerTercero(objeto_bd.StrTercero);

                //objeto.TipoIdentificacion = objeto.Tercero.TipoIdentificacion;
                //objeto.RazonSocial = objeto.Tercero.NombreComercial;
                //objeto.Dv = objeto.Tercero.DigitoVerificacion;
                //objeto.NitTercero = objeto.Tercero.NumeroIdentificacion;

                string pin_estacion = "*";
                Estaciones estaciones = new Estaciones();

                if (objeto_bd.TblEstacionesLic.Any())
                {
                    objeto.Estaciones = (from estacion in objeto_bd.TblEstacionesLic
                                         where estacion.StrPIN.Equals(pin_estacion) || pin_estacion.Equals("*")
                                         select estaciones.Convertir(estacion)).ToList();
                }

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_bd">Objeto de servicios</param>
        /// <returns type="TblAplicativos">Objeto de base de datos</returns>
        public TblAplicativos Convertir(Aplicativos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "Aplicaciones"));

                TblAplicativos retorno = new TblAplicativos();

                retorno.IntAplicativo = objeto_bd.Aplicativo;
                retorno.StrCod = objeto_bd.Codigo;
                retorno.IntIdAplicativo = objeto_bd.CodigoAplicativo;
                retorno.IntEdicion = objeto_bd.Edicion;
                retorno.IntEmpresa = objeto_bd.Empresa;
                retorno.IntEstado = objeto_bd.Estado;
                retorno.IntEtapa = objeto_bd.Sesion;
                retorno.DatFecha = objeto_bd.FechaRegistro;
                retorno.DatFechaFin = objeto_bd.FechaRetiro;
                retorno.StrIp = objeto_bd.Ip;
                retorno.IntNroAccesos = objeto_bd.NumeroAccesos;
                retorno.IntNroCompanias = objeto_bd.NumeroCompanias;
                retorno.IntNroEmpresas = objeto_bd.NumeroEmpresas;
                retorno.IntNroEstaciones = objeto_bd.NumeroEstaciones;
                retorno.StrSerial = objeto_bd.Serial;
                retorno.StrTercero = objeto_bd.Tercero;
                retorno.IntTipo = objeto_bd.Tipo;

                Estaciones estaciones = new Estaciones();
                if (objeto_bd.Estaciones.Any())
                {
                    foreach (var estacion in objeto_bd.Estaciones)
                    {
                        retorno.TblEstacionesLic.Add(estaciones.Convertir(estacion));
                    }
                }
                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
