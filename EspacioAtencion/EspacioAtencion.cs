/*
 * Created by SharpDevelop.
 * User: logfk
 * Date: 21/10/2026
 * Time: 16:27
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Clinica
{
	/// <summary>
	/// Description of EspacioAtencion.
	/// </summary>
	public class EspacioAtencion
	{
		
		
		protected int numeroConsultorio;
		protected  int piso;
		protected string ala;
		//medico responsable
		protected Medico medicoResponsable;
		public int NumeroConsultorio
		{
			get{return numeroConsultorio;}
			set{this.numeroConsultorio = value;}
		}
		public int Piso
		{
			get{return piso;}
			set{this.piso = value;}
		}
		public string Ala
		{
			get {return ala;}
			set {this.ala = value;}
		}
		
		public Medico MedicoResponsable
		{
			get {return medicoResponsable;}
			set {this.medicoResponsable = value;}
		}
		//agregar las propiedades del medico reesponsable
		
		public EspacioAtencion(int num, int p, string a, Medico med)
		{
			this.numeroConsultorio = num;
			this.piso = p;
			this.ala = a;
			this.medicoResponsable = med;
		}
	}
}
