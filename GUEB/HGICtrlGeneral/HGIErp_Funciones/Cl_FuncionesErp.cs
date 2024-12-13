using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.HGIErp_Funciones
{
	public class Cl_FuncionesErp : BaseObject<TblEmpresas>
	{
		public Cl_FuncionesErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }

		public void MensajePeriodoGuardado(int PAno, int PPeriodo, int PAplicacion)
		{
			try
			{
				int IdAplicativo = Cl_VariablesGlobales.IdAplicativo;

				switch (PAplicacion)
				{
					case 1:
						throw new ApplicationException(string.Format("El periodo Administrativo {0} de {1} se encuentra guardado", PPeriodo, PAno));

					case 2:
						throw new ApplicationException(string.Format("El periodo Contable {0} de {1} se encuentra guardado", PPeriodo, PAno));

					case 23:
						throw new ApplicationException(string.Format("El periodo Administrativo {0} de {1} se encuentra guardado", PPeriodo, PAno));

					case 24:
						throw new ApplicationException(string.Format("El periodo Contable {0} de {1} se encuentra guardado", PPeriodo, PAno));

					case 25:
						throw new ApplicationException("El periodo " + PPeriodo + " de " + PAno + " Esta Guardado");

					case 26:
						throw new ApplicationException("El periodo " + PPeriodo + " de " + PAno + " Esta Guardado");

					default:
						break;
				}
			}
			catch (Exception exception)
			{
				throw new ApplicationException(exception.Message, exception.InnerException);
			}
		}


	}
}
