
using System;

namespace Clinica
{
	/// <summary>
	/// Description of SalaDIagnostico.
	/// </summary>
	public class SalaDiagnostico:EspacioAtencion
	{
		private string tipoEstudio;
		
		public string TipoEstudio
		{
			get {return tipoEstudio;}
			set {this.tipoEstudio = value;}
		}
		
		
		public SalaDiagnostico(int num, int p , string a, string t, Medico med):base(num, p, a, med)
		{
			this.tipoEstudio = t;
		}
		
	}
}
