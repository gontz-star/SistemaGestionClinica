/*
 * Created by SharpDevelop.
 * User: logfk
 * Date: 21/10/2026
 * Time: 16:56
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Clinica
{
	/// <summary>
	/// Description of ConsultorioUrgencias.
	/// </summary>
	public class ConsultorioUrgencias:EspacioAtencion
	{
					
		private bool estado;
		private int nivelUrgencia;
		private Paciente pacienteAtendido;
		public bool Estado
		{
			get {return estado;}
			set {this.estado = value;}
		}
		
		public int NivelUrgencia
		{
			get {return nivelUrgencia;}
			set {this.nivelUrgencia = value;}
		}
		public Paciente PacienteAtendido
		{
			get {return pacienteAtendido;}
			set {this.pacienteAtendido = value;}
		}
		//agregar la propiedad para el paciente atendido
		
		public ConsultorioUrgencias(int num, int p, string a, bool e, int n, Medico med, Paciente pac):base(num, p, a, med) //falta el paciente atendido
		{
			this.estado = e;
			this.nivelUrgencia = n;
			this.pacienteAtendido = pac;
		}
		/*
		public void Imprimir()
        {
            Console.WriteLine("--- Consultorio de Urgencias ---");
            Console.WriteLine("Consultorio Nro: " + numeroConsultorio + "  Piso: " + piso + "  Ala: " + ala);
            Console.WriteLine("Médico Responsable: " + medicoResponsable.Apellido + ", " + medicoResponsable.Nombre);
            
            string textoEstado = estado ? "Ocupado" : "Libre";
            Console.WriteLine("Estado: " + textoEstado + "  Nivel de urgencia: " + nivelUrgencia);

            if (estado == true && pacienteAtendido != null)
            {
                Console.WriteLine("Paciente actual: " + pacienteAtendido.Apellido + " (DNI: " + pacienteAtendido.Dni + ")");
            }
            Console.WriteLine("--------------------------------");
        }
        */
	}
}
