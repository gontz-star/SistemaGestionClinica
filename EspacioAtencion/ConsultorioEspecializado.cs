/*
 * Created by SharpDevelop.
 * User: logfk
 * Date: 21/10/2026
 * Time: 16:51
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Clinica
{
	/// <summary>
	/// Description of ConsultorioEspecializado.
	/// </summary>
	public class ConsultorioEspecializado:EspacioAtencion
	{
		private string especialidad;
		private string horarioAtencion;
		
		public string Especialidad
		{
			get {return especialidad;}
			set {this.especialidad = value;}
		}
		
		public string HorarioAtencion
		{
			get {return horarioAtencion;}
			set {this.horarioAtencion = value;}
		}
		
		
		public ConsultorioEspecializado(int num, int p, string a, string e, string h, Medico med):base(num,p,a, med)
		{
			this.especialidad = e;
			this.horarioAtencion = h;
		}
		/*
		public void Imprimir()
        {
            Console.WriteLine("Consultorio Nro: " + numeroConsultorio + "  Piso: " + piso + "  Ala: " + ala);
            Console.WriteLine("Médico Responsable: " + medicoResponsable.Apellido + ", " + medicoResponsable.Nombre);
            Console.WriteLine("Especialidad: " + especialidad + "  Horario: " + horarioAtencion);
            Console.WriteLine("---------------------------------");
        }
        */
	}
}
