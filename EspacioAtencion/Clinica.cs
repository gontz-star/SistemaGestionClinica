/*
 * Created by SharpDevelop.
 * User: santi
 * Date: 21/10/2026
 * Time: 21:19
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;

namespace Clinica
{
	/// <summary>
	/// Description of Clinica.
	/// </summary>
	public class Clinica
	{
		private string nombreClinica;
		private List<Medico> medicos;
		private List<Paciente> pacientes;
		private List<EspacioAtencion> espacios;
		public Clinica(string nombre)
		{
			this.nombreClinica = nombre;
			this.medicos = new List<Medico>();
			this.pacientes = new List<Paciente>();
			this.espacios = new List<EspacioAtencion>();
		}
		//Propiedades:
		public string NombreClinica{
			get{return nombreClinica;}
			set{nombreClinica = value;}
		}
		public List<Medico>	Medicos{
			get{return medicos;}
		}
		public List<Paciente> Pacientes{
			get{return pacientes;}
		}
		public List<EspacioAtencion> Espacios{
			get{return espacios;}
		}
		
		//Metodos para manejo de Medicos:
		public void AgregarMedico(Medico medico){
			medicos.Add(medico);
		}
		public void EliminarMedico(Medico medico){
		    medicos.Remove(medico);
		}
		
		public int CantidadMedicos(){
		    return medicos.Count;
		}
		
		public bool ExisteMedico(Medico medico){
		    return medicos.Contains(medico);
		}
			
		public Medico RetornarMedico(int posicion){
		    return medicos[posicion];
		}
		// Metodos para manejo de Pacientes:
		public void AgregarPaciente(Paciente paciente){
		    pacientes.Add(paciente);
		}
		public void EliminarPaciente(Paciente paciente){
		    pacientes.Remove(paciente);
		}
		public int CantidadPacientes(){
		    return pacientes.Count;
		}
		public bool ExistePaciente(Paciente paciente){
		    return pacientes.Contains(paciente);
		}
		public Paciente RetornarPaciente(int posicion){
		    return pacientes[posicion];
		}
		
		
		// Metodos para manejo de Espacios:
		public void AgregarEspacio(EspacioAtencion espacio){
		    espacios.Add(espacio);
		}
		public void EliminarEspacio(EspacioAtencion espacio){
		    espacios.Remove(espacio);
		}
		public int CantidadEspacios(){
		    return espacios.Count;
		}
		public bool ExisteEspacio(EspacioAtencion espacio){
		    return espacios.Contains(espacio);
		}
		public EspacioAtencion RetornarEspacio(int posicion){
		    return espacios[posicion];
		}
		
	}
}
