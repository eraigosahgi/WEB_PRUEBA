using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using DevExtreme.AspNet.Mvc;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//MODIFICAR EL NAMESPACE DEPENDIENTO DEL PROYECTO
namespace HGICtrlAdministrativo
{
	public class Ctrl_DetalleMovCaja1 : BaseObject<TblDetalleMovCaja1>
	{

		#region Constructores 

		public Ctrl_DetalleMovCaja1(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		#endregion

        #region Insertar
        /// <summary>
        /// Agrega un nuevo registro en TblDetalleMovCaja1
        /// </summary>
        /// <param name="objeto">datos del objeto</param>
        /// <returns>objeto_retorno</returns>
		public TblDetalleMovCaja1 Insertar(TblDetalleMovCaja1 objeto)
		{
			TblDetalleMovCaja1 objeto_retorno = null;

			try
			{
				if (objeto == null)
					throw new ApplicationException("No se encontraron datos.");

                objeto.IdDetReg1 = ObtenerUltimo() + 1;

                objeto_retorno = this.Add(objeto);
			}
			catch (Exception e)
			{
				throw new ApplicationException(e.Message, e.InnerException);	
			}

			return objeto_retorno;
		}
        #endregion

        //Captura el ultimo IdDetReg1 de TblDetalleMovCaja1
        public int ObtenerUltimo()
        {
            try
            {

                var ultimo_detalle1 = (from item in context.TblDetalleMovCaja1
                                            select item).OrderByDescending(X => X.IdDetReg1).FirstOrDefault();

                if (ultimo_detalle1 == null)
                {
                    return 0;
                }
                else
                {
                    return ultimo_detalle1.IdDetReg1;
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

    }
}

