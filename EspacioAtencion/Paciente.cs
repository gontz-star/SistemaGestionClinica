
using System;

namespace Clinica
{
	/// <summary>
	/// Description of Paciente.
	/// </summary>
	public class Paciente : Persona
	{
		private int dni;
		private int telefono;
		public Paciente(string nombre, string apellido, int dni, int tel) : base(nombre, apellido)
		{
			this.dni = dni;
			this.telefono = tel;
			
		}
		
		public int Dni{
			get{return dni;}
			set{dni = value;}
		}
		public int Telefono{
			get{return telefono;}
			set{telefono = value;}
		}
		/*
		public void Imprimir()
        {
            Console.WriteLine("Paciente: " + apellido + ", " + nombre + "  DNI: " + dni + "  Tel: " + telefono);
        }
        */
	}
}
