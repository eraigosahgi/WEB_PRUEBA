using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb.Objetos.Utilitarios;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class AplicacionesDetallada : AplicativosBase
    {
        public Tercero Tercero { get; set; }
        public string TipoIdentificacion { get; set; }
        public short Dv { get; set; }
        public string RazonSocial { get; set; }
        public string NitTercero { get; set; }
        public string NombreAplicativo { get; set; }
        public string NombreEdicion { get; set; }
        public string Aplicativo { get; set; }
        public int Edicion { get; set; }
        public List<Estaciones> Estaciones { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="objeto_bd">objeto de servicios</param>
        /// <returns type="TblAplicativos">objeto de base de datos</returns>
        public AplicacionesDetallada Convertir(TblAplicativos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "aplicaciones", "TblAplicativos"));

                AplicacionesDetallada objeto = new AplicacionesDetallada();

                string pin_estacion = "*";

                objeto.Aplicativo = objeto_bd.IntAplicativo;
                objeto.Codigo = objeto_bd.StrCod;
                objeto.Edicion = objeto_bd.IntEdicion;
                objeto.CodigoAplicativo = objeto_bd.IntIdAplicativo;
                objeto.Empresa = (objeto_bd.IntEmpresa.HasValue) ? objeto_bd.IntEmpresa.Value : 0;
                objeto.Estado = objeto_bd.IntEstado;
                objeto.Sesion = objeto_bd.IntEtapa;
                objeto.FechaRegistro = objeto_bd.DatFecha;
                objeto.FechaRetiro = objeto_bd.DatFechaFin;
                objeto.Ip = objeto_bd.StrIp;
                objeto.NumeroAccesos = objeto_bd.IntNroAccesos;
                objeto.NumeroCompanias = objeto_bd.IntNroCompanias;
                objeto.NumeroEmpresas = objeto_bd.IntNroEmpresas;
                objeto.NumeroEstaciones = objeto_bd.IntNroEstaciones;
                objeto.Serial = objeto_bd.StrSerial;
                objeto.Tipo = objeto_bd.IntTipo;
                objeto.NombreEdicion = Cl_Version.ObtenerNombreEdicion(objeto_bd.IntEdicion);
                objeto.NombreAplicativo = Cl_Version.ObtenerNombreAplicacion(Convert.ToInt32(objeto_bd.IntAplicativo));

                /*EJEMPLOS DE SOLUCIÓN PARA RELLENAR ESTOS DATOS
                Api/Terceros/BusquedaCompleto
                Api/Aplicativos/ObtenerVigentes
                Api/Empresas/Obtener
                Api/Aplicativos/Obtener
                */

                //objeto.TipoIdentificacion = objeto.Tercero.TipoIdentificacion;
                //objeto.RazonSocial = objeto.Tercero.NombreComercial;
                //objeto.Dv = objeto.Tercero.DigitoVerificacion;
                //objeto.NitTercero = objeto.Tercero.NumeroIdentificacion;

                Estaciones estaciones = new Estaciones();

                if (objeto_bd.TblEstacionesLic.Any())
                {
                    objeto.Estaciones = (from estacion in objeto_bd.TblEstacionesLic
                                         where estacion.StrPIN.Equals(pin_estacion) || pin_estacion.Equals("*")
                                         select estaciones.Convertir(estacion)).ToList();
                }

                return objeto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios 
        /// </summary>
        /// <param name="_objeto_serv" type="AreaBD">objeto de servicios</param>
        /// <returns type="TblEventos">objeto de base de datos</returns>
        public TblAplicativos Convertir(Aplicativos _objeto_serv)
        {
            try
            {
                if (_objeto_serv == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "Aplicaciones"));

                TblAplicativos aplicaciones = new TblAplicativos();

                aplicaciones.IntAplicativo = _objeto_serv.Aplicativo;
                aplicaciones.StrCod = _objeto_serv.Codigo;
                aplicaciones.IntIdAplicativo = _objeto_serv.CodigoAplicativo;
                aplicaciones.IntEdicion = _objeto_serv.Edicion;
                aplicaciones.IntEmpresa = _objeto_serv.Empresa;
                aplicaciones.IntEstado = _objeto_serv.Estado;
                aplicaciones.IntEtapa = _objeto_serv.Sesion;
                aplicaciones.DatFecha = _objeto_serv.FechaRegistro;
                aplicaciones.DatFechaFin = _objeto_serv.FechaRetiro;
                aplicaciones.StrIp = _objeto_serv.Ip;
                aplicaciones.IntNroAccesos = _objeto_serv.NumeroAccesos;
                aplicaciones.IntNroCompanias = _objeto_serv.NumeroCompanias;
                aplicaciones.IntNroEmpresas = _objeto_serv.NumeroEmpresas;
                aplicaciones.IntNroEstaciones = _objeto_serv.NumeroEstaciones;
                aplicaciones.StrSerial = _objeto_serv.Serial;
                aplicaciones.StrTercero = _objeto_serv.Tercero;
                aplicaciones.IntTipo = _objeto_serv.Tipo;

                Estaciones estaciones = new Estaciones();

                //if (_objeto_serv.Estaciones.Any())
                //    aplicaciones.TblEstacionesLic.AddRange(from estacion in _objeto_serv.Estaciones select estaciones.Convertir(estacion));

                //Solución de lo que esta comentado.
                if (_objeto_serv.Estaciones != null && _objeto_serv.Estaciones.Any())
                {
                    var estacionesConvertidas = _objeto_serv.Estaciones
                        .Select(estacion => estaciones.Convertir(estacion))
                        .ToList();

                    foreach (var estacion in estacionesConvertidas)
                    {
                        aplicaciones.TblEstacionesLic.Add(estacion);
                    }
                }

                return aplicaciones;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }


    }
}
