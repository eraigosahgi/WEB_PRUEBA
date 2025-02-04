using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HGICtrlCrm.Servicio
{
    public class Ctrl_DocumentosGestion : BaseObject<TblDocumentosGestion>
    {

        public Ctrl_DocumentosGestion(ModeloAutenticacion autenticacion)
            : base(autenticacion)
        {
        }

        /// Consultar lista de Documentos Gestion     
        public List<TblDocumentosGestion> ConsultarDocumentosGestion(string codigo_transaccion, int? codigo_documento)
        {
            var datos = (from item in context.TblDocumentosGestion
                         where item.IntTransaccion == codigo_transaccion
                         && (codigo_documento == null || item.IntDocumento == codigo_documento)
                         && item.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                         select item).ToList();

            return datos;
        }

        /// Insertar  Documentos Gestion 
        public TblDocumentosGestion InsertarDocumentosGestion(TblDocumentosGestion documentoGestion)
        {
            TblDocumentosGestion objeto_retorno = null;

            try
            {
                if (documentoGestion == null)
                {
                    throw new ApplicationException("No se encontraron datos.");
                }


                documentoGestion.DatFecha = DateTime.Now;
                documentoGestion.IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                documentoGestion.StrUsuario = autenticacion.App_Usuario;
                objeto_retorno = this.Add(documentoGestion);
            }

            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }

            return objeto_retorno;
        }


        /// Consultar por idSeguridad Documentos Gestion 
        public TblDocumentosGestion ConsultarPorIdSeguridad(Guid idSeguridad)
        {

            if (idSeguridad == null)
                throw new ApplicationException("No se encontró el IdSeguridad.");


            var datos = (from item in context.TblDocumentosGestion
                         where item.IdSeguridad == idSeguridad
                         select item).FirstOrDefault();


            return datos;
        }

        /// Actualizar por idSeguridad el detalle Documentos Gestion 
        public TblDocumentosGestion ActualizarDocumentosGestione(TblDocumentosGestion objeto)
        {
            TblDocumentosGestion objeto_retorno = null;
            try
            {

                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                objeto_retorno = ConsultarPorIdSeguridad(objeto.IdSeguridad);

                if (objeto_retorno == null)
                    throw new ApplicationException("Registro No encontrado.");

                objeto_retorno.StrDetalle = objeto.StrDetalle;


                objeto_retorno = this.Edit(objeto_retorno);
            }
            catch (Exception ex)
            {
                // Manejo de errores
                throw new ApplicationException("Error al actualizar el detalle del documento: " + ex.Message, ex);
            }
            return objeto_retorno;
        }


        #region Eliminar

        ///Eliminar  Documentos Gestion 
        public TblDocumentosGestion Eliminar(TblDocumentosGestion objeto)
        {
            TblDocumentosGestion objeto_retorno = null;

            try
            {
                if (objeto == null)
                    throw new ApplicationException("No se encontraron datos.");

                this.Delete(objeto);
                objeto_retorno = objeto;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }

            return objeto_retorno;
        }

        #endregion Eliminar

    }
}
