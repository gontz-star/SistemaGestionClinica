/*
 * Created by SharpDevelop.
 * User: logfk
 * Date: 21/10/2026
 * Time: 17:01
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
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
		/*
		public void Imprimir()
        {
            Console.WriteLine("Sala Nro: " + numeroConsultorio + "  Piso: " + piso + "  Ala: " + ala);
            Console.WriteLine("Médico Responsable: " + medicoResponsable.Apellido + ", " + medicoResponsable.Nombre);
            Console.WriteLine("Tipo de estudio que realiza: " + tipoEstudio);
            Console.WriteLine("---------------------------");
        }
        */
	}
}
