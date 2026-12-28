/*
 * Created by SharpDevelop.
 * User: santi
 * Date: 21/10/2026
 * Time: 21:00
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Clinica
{
	/// <summary>
	/// Description of Persona.
	/// </summary>
	public class Persona
	{
		protected string nombre;
		protected string apellido;
		
		public Persona(string nom, string ape)
		{
			this.nombre = nom;
			this.apellido = ape;
		}
		
		//Propiedades:
		public string Nombre{
			get{return nombre;}
			set{nombre = value;}
		}
		public string Apellido{
			get{return apellido;}
			set{apellido = value;}
		}
		
		
	}
}
