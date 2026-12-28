/*
 * Created by SharpDevelop.
 * User: santi
 * Date: 21/10/2026
 * Time: 21:15
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Clinica
{
	/// <summary>
	/// Description of Medico.
	/// </summary>
	public class Medico : Persona
	{
		private int matricula;
		private string especialidad;
		
		public Medico(string nombre, string apellido, int matricula, string especialidad) : base(nombre, apellido)
		{
			this.matricula = matricula;
			this.especialidad = especialidad;	
		}
		//Propiedades
		public int Matricula{
			get{return matricula;}
			set{matricula = value;}
		}
		public string Especialidad{
			get{return especialidad;}
			set{especialidad = value;}
		}
		/*
		public void Imprimir()
        {
            Console.WriteLine("Médico: " + apellido + ", " + nombre + "  Matrícula: " + matricula + "  Especialidad: " + especialidad);
        }
        */
	}
}
