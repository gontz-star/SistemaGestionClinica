/*
 * Created by SharpDevelop.
 * User: logfk
 * Date: 21/10/2026
 * Time: 16:43
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Clinica
{
	/// <summary>
	/// Description of ConsultorioGeneral.
	/// </summary>
	public class ConsultorioGeneral:EspacioAtencion
	{
		
		private bool receta;
		
		public bool Receta 
		{
			get{return receta;}
			set{this.receta = value;}
		}
		
		
		public ConsultorioGeneral(int num, int p, string a,Medico med, bool rec) :base(num,p,a, med)
		{
			this.receta = rec;
			
		}
		/*
		public void Imprimir()
        {
            Console.WriteLine("Consultorio Nro: " + numeroConsultorio + "  Piso: " + piso + "  Ala: " + ala);
            Console.WriteLine("Médico Responsable: " + medicoResponsable.Apellido + ", " + medicoResponsable.Nombre);
  
            Console.WriteLine("---------------------------");
        }
        */
	}
}
