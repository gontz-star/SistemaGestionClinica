/*
 * Created by SharpDevelop.
 * User: logfk
 * Date: 21/10/2026
 * Time: 16:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Clinica
{
	class Program
	{
		public static void Main(string[] args)
		{
			Clinica miClinica = new Clinica("Clínica Central");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("SISTEMA DE GESTIÓN CLÍNICA");
                Console.WriteLine("1 Alta de médicos");
                Console.WriteLine("2 Alta de pacientes");
                Console.WriteLine("3 Alta de espacios de atención");
                Console.WriteLine("4 Búsqueda de un espacio");
                Console.WriteLine("5 Listado de consultorios especializados");
                Console.WriteLine("6 Estadísticas de atención");
                Console.WriteLine("7 Salir del sistema");
                Console.Write("\nElija una opción: ");
                
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                		agregarMedico(miClinica);
                        break;
                        
                   case "2":
                        agregarPaciente(miClinica);
                        break;

                    case "3":
                        agregarEspacio(miClinica);
                        break;

                        case "4":
                        
                        Console.WriteLine("\n--- BÚSQUEDA DE UN ESPACIO ---");
			            Console.Write("Ingrese el número de consultorio a buscar: ");
			            int busqNum = int.Parse(Console.ReadLine());
						
			            buscarEspacio(miClinica, busqNum);
                        break;

                    case "5":
                        listaEspecializados(miClinica);
                        break;

                        case "6":
                        	estadisticas (miClinica);
                            break;
                    case "7":
                        Console.WriteLine("Saliendo del sistema...");
                        return; 
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar.");
                        Console.ReadKey();
                        break;
                }
            }
        }
		
		public static void agregarMedico(Clinica miClinica)
		{
			Console.WriteLine("\n--- ALTA DE MÉDICO ---");
            Console.Write("Ingrese matrícula: ");
            int matriculaMed = int.Parse(Console.ReadLine()); // pide la matri

            bool matriculaRepetida = false; 
            for (int i = 0; i < miClinica.CantidadMedicos(); i++) //recorre los medicos registrados
            {
                Medico m = miClinica.RetornarMedico(i);
                if (m.Matricula == matriculaMed) // compara la matri si esta repetida
                {
                    matriculaRepetida = true; 
                    break;
                }
            }
			try 
			{
	            if (matriculaRepetida)
	            {
	            	throw new MatriculaDuplicadaException();
	            }
	            else
	            {
	                Console.Write("Ingrese nombre: "); // pide resto datos
	                string nombreMed = Console.ReadLine();
	                
	                Console.Write("Ingrese apellido: ");
	                string apellidoMed = Console.ReadLine();
	                
	                Console.Write("Ingrese especialidad del medico: ");
	                string especialidadMed = Console.ReadLine();
	
	                Medico nuevoMedico = new Medico(nombreMed, apellidoMed, matriculaMed, especialidadMed);
	                miClinica.AgregarMedico(nuevoMedico); 
	
	                Console.WriteLine("\n¡Médico registrado con éxito!");
	            }
			}
			
			catch(MatriculaDuplicadaException)
			{
				Console.WriteLine("\nError: Ya existe un médico registrado con esa matrícula.");
			}
        	Console.WriteLine("\nPresione una tecla para continuar..."); 
       	 	Console.ReadKey();
		}
		
		public static void agregarPaciente(Clinica miClinica)
		{
			Console.WriteLine("\n--- ALTA DE PACIENTE ---");
            Console.Write("Ingrese DNI: ");
            int dniPac = int.Parse(Console.ReadLine());

            bool dniRepetido = false;
            for (int i = 0; i < miClinica.CantidadPacientes(); i++) // valida el evitar pacientes duplicados por DNI
            {
                Paciente p = miClinica.RetornarPaciente(i);
                if (p.Dni == dniPac)
                {
                    dniRepetido = true;
                    break;
                }
            }
			try
			{
	            if (dniRepetido)
	            {
	            	throw new DniDuplicadoException();
	            }
	            else
	            {
	                Console.Write("Ingrese nombre: ");
	                string nombrePac = Console.ReadLine();
	                
	                Console.Write("Ingrese apellido: ");
	                string apellidoPac = Console.ReadLine();
	                
	                Console.Write("Ingrese teléfono: ");
	                int telPac = int.Parse(Console.ReadLine());
					
	                // almacena el nuevo paciente
	                Paciente nuevoPaciente = new Paciente(nombrePac, apellidoPac, dniPac, telPac);
	                miClinica.AgregarPaciente(nuevoPaciente);
	
	                Console.WriteLine("\n¡Paciente registrado con éxito!");
	            }
	         
            }
			catch(DniDuplicadoException)
			{
				Console.WriteLine("\nError: Ya existe un paciente registrado con ese DNI.");
			}
            Console.WriteLine("\nPresione una tecla para continuar..."); 
           	 Console.ReadKey();
		}
		
		
		public static void agregarEspacio(Clinica miClinica)
		{
			Console.WriteLine("\n--- ALTA DE ESPACIO DE ATENCIÓN ---");
		    Console.Write("Ingrese número de consultorio: ");
		    int numCons = int.Parse(Console.ReadLine());
		
		    bool espacioRepetido = false;
		    for (int i = 0; i < miClinica.CantidadEspacios(); i++)// valida que el número de espacio no se repita
		    {
		        EspacioAtencion espActual = miClinica.RetornarEspacio(i);
		        if (espActual.NumeroConsultorio == numCons)
		        {
		            espacioRepetido = true;
		            break;
		        }
		    }
			try
				{
			    if (espacioRepetido)
			    {
			    	throw new EspacioDuplicadoException();
			    }
			    else
			    {
			        Console.Write("Ingrese piso: ");
			        int pisoCons = int.Parse(Console.ReadLine());
			        
			        Console.Write("Ingrese ala: ");
			        string alaCons = Console.ReadLine();
			
			        Console.Write("Ingrese matrícula del médico responsable: ");
			        int matResp = int.Parse(Console.ReadLine());
			
			        Medico medResp = null;
			        for (int i = 0; i < miClinica.CantidadMedicos(); i++) // busca y valida la existencia del medico responsable
			        {
			            Medico m = miClinica.RetornarMedico(i);
			            if (m.Matricula == matResp)
			            {
			                medResp = m;
			                break;
			            }
			        }
					
			        if (medResp == null)
			        {
			        	throw new MedicoNoRegistradoException();
			        }
			        else
			        {
			            Console.WriteLine("\nSeleccione el tipo de espacio:");
			            Console.WriteLine("1. Consultorio General");
			            Console.WriteLine("2. Consultorio Especializado");
			            Console.WriteLine("3. Consultorio de Urgencias");
			            Console.WriteLine("4. Sala de Diagnóstico");
			            Console.Write("Opción de espacio: ");
			            int tipoEspacio = int.Parse(Console.ReadLine());
			
			            EspacioAtencion nuevoEspacio = null;
			//  de 1 a 4 los tipos de opciones posibles
			            if (tipoEspacio == 1)
			            {	// Solicita el valor booleano de true o false
			                Console.Write("¿Generó receta? (escriba true si es que genero la receta o false es no): ");
			                bool recetaGen = bool.Parse(Console.ReadLine());
			                nuevoEspacio = new ConsultorioGeneral(numCons, pisoCons, alaCons, medResp, recetaGen);
			            }
			            else if (tipoEspacio == 2)
			            {
			                Console.Write("Ingrese especialidad del consultorio: ");
			                string espCons = Console.ReadLine();
			                Console.Write("Ingrese horario de atención: ");
			                string horarioCons = Console.ReadLine();
			                nuevoEspacio = new ConsultorioEspecializado(numCons, pisoCons, alaCons, espCons, horarioCons, medResp);
			            }
			            else if (tipoEspacio == 3)
			            {
			                Console.WriteLine("\nEstado del consultorio de urgencias:");
			                Console.WriteLine("1. Libre");
			                Console.WriteLine("2. Ocupado");
			                Console.Write("Seleccione estado: ");
			                int optEstado = int.Parse(Console.ReadLine());
			
			                bool estaOcupado = (optEstado == 2);
			                Paciente pacienteAsociado = null;
			
			                if (estaOcupado) // si está ocupado, asocia un paciente existente mediante su DNI
			                {
			                    Console.Write("Ingrese el DNI del paciente a asociar: ");
			                    int dniBusq = int.Parse(Console.ReadLine());
			
			                    for (int p = 0; p < miClinica.CantidadPacientes(); p++) //recorre los pacientes
			                    {
			                        Paciente pacActual = miClinica.RetornarPaciente(p);
			                        if (pacActual.Dni == dniBusq)
			                        {
			                            pacienteAsociado = pacActual;
			                            break;
			                        }
			                    }
			
			                    if (pacienteAsociado == null)
			                    {
			                        throw new PacienteNoEncontradoException();
			                    }
			                }
			
			                Console.Write("Ingrese nivel de urgencia (ej. 1, 2, 3): ");
			                int nivelUrgencia = int.Parse(Console.ReadLine());
			
			                nuevoEspacio = new ConsultorioUrgencias(numCons, pisoCons, alaCons, estaOcupado, nivelUrgencia, medResp, pacienteAsociado);
			            }
			            else if (tipoEspacio == 4)
			            {
			                Console.Write("Ingrese tipo de estudio (ej. Ecografía, Radiografía): ");
			                string tipoEstudio = Console.ReadLine();
			               nuevoEspacio = new SalaDiagnostico(numCons, pisoCons, alaCons, tipoEstudio, medResp);
			            }
			
			            if (nuevoEspacio != null)
			            {
			                miClinica.AgregarEspacio(nuevoEspacio);
			                Console.WriteLine("\n¡Espacio de atención registrado con éxito!");
			            }
			            else
			            {
			                Console.WriteLine("\nError: Opción de tipo de espacio no válida.");
			            }
			            
			          }
			       }
			        
			    }
			catch(EspacioDuplicadoException)
			{
				Console.WriteLine("\nError: Ya existe un espacio registrado con ese número.");
			}
			catch(MedicoNoRegistradoException)
			{
				Console.WriteLine("\nError: No se encontró un médico con esa matrícula. Registre al médico primero.");
			}
			catch(PacienteNoEncontradoException)
			{
				Console.WriteLine("\nError: No se puede asignar a urgencias un paciente no registrado (DNI inexistente).");
			}
            Console.WriteLine("\nPresione una tecla para continuar..."); 
           	 Console.ReadKey();
		}
	
		public static void buscarEspacio(Clinica miClinica, int busqNum)
		{
			
		    EspacioAtencion espEncontrado = null; // busqueda lineal del espacio de atencion por numero de consultorio
			            for (int i = 0; i < miClinica.CantidadEspacios(); i++)
			            {
			                EspacioAtencion esp = miClinica.RetornarEspacio(i);
			                if (esp.NumeroConsultorio == busqNum)
			                {
			                    espEncontrado = esp;
			                    break;
			                }
			            }
			
			           if (espEncontrado != null)
						{
						    Console.WriteLine("\n¡Espacio encontrado!");
						    Console.WriteLine("N° Consultorio: {0} | Piso: {1} | Ala: {2}", espEncontrado.NumeroConsultorio, espEncontrado.Piso, espEncontrado.Ala);
						    Console.WriteLine("Médico responsable: {0} {1}", espEncontrado.MedicoResponsable.Nombre, espEncontrado.MedicoResponsable.Apellido);
							
				            if (espEncontrado is ConsultorioUrgencias)
                            {
                                ConsultorioUrgencias urgencia = (ConsultorioUrgencias)espEncontrado;
                                Console.WriteLine("Tipo de espacio: Consultorio de Urgencias");
                                
                                if (urgencia.Estado == true)
                                {
                                    Console.WriteLine("Nivel de Urgencia: {0} | Estado: Ocupado", urgencia.NivelUrgencia);
                                    if (urgencia.PacienteAtendido != null)
                                    {
                                        Console.WriteLine("Paciente Atendido: {0} {1} (DNI: {2})", urgencia.PacienteAtendido.Nombre, urgencia.PacienteAtendido.Apellido, urgencia.PacienteAtendido.Dni);
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Nivel de Urgencia: {0} | Estado: Libre", urgencia.NivelUrgencia);
                                }
                            }
                            else if (espEncontrado is ConsultorioEspecializado)
                            {
                                ConsultorioEspecializado especializado = (ConsultorioEspecializado)espEncontrado;
                                Console.WriteLine("Tipo de espacio: Consultorio Especializado");
                                Console.WriteLine("Especialidad: {0} | Horario: {1}", especializado.Especialidad, especializado.HorarioAtencion);
                            }
                            else if (espEncontrado is ConsultorioGeneral)
                            {
                                ConsultorioGeneral general = (ConsultorioGeneral)espEncontrado;
                                Console.WriteLine("Tipo de espacio: Consultorio General");
                                
                                if (general.Receta == true)
                                {
                                    Console.WriteLine("Generó Receta: Sí");
                                }
                                else
                                {
                                    Console.WriteLine("Generó Receta: No");
                                }
                            }
                            else if (espEncontrado is SalaDiagnostico)
                            {
                                SalaDiagnostico sala = (SalaDiagnostico)espEncontrado;
                                Console.WriteLine("Tipo de espacio: Sala de Diagnóstico");
                                Console.WriteLine("Tipo de Estudio: {0}", sala.TipoEstudio);
                            }
						}
			            else
			            {
			                Console.WriteLine("\nNo se encontró ningún espacio con ese número.");
			            }
			            Console.WriteLine("\nPresione una tecla para continuar..."); 
			           	Console.ReadKey();
		}
	
		public static void listaEspecializados(Clinica miClinica)
		{
			Console.WriteLine("\n--- LISTADO DE CONSULTORIOS ESPECIALIZADOS ---");
            Console.Write("Ingrese el día de la semana: ");
            string diaSemana = Console.ReadLine().Trim().ToLower();

            if (diaSemana == "sabado" || diaSemana == "sábado" || diaSemana == "domingo") // valida la regla de la clinica: no se labura de fines de semana
            {
                Console.WriteLine("\nNo existen consultorios especializados disponibles ese día.");
            }
            else
				{
				    Console.WriteLine("\nConsultorios especializados para el día {0}:", diaSemana);
				    bool hayEspecializados = false;
				
				    for (int i = 0; i < miClinica.CantidadEspacios(); i++) //recorre los espacios de atencion
				    {
				        EspacioAtencion esp = miClinica.RetornarEspacio(i);
						ConsultorioEspecializado ce = esp as ConsultorioEspecializado;
						if (ce != null) // verifica si el espacio actual es  un consultorio especializado
						{
						    hayEspecializados = true;
						    Console.WriteLine("- Consultorio N°: {0} | Piso: {1} | Especialidad: {2}", ce.NumeroConsultorio, ce.Piso, ce.Especialidad);
						}
				    }
				
				    if (!hayEspecializados)
				    {
				        Console.WriteLine("No hay consultorios especializados registrados.");
				    }
				}
            Console.WriteLine("\nPresione una tecla para continuar..."); 
           	Console.ReadKey();
		}
		
		
		public static void estadisticas(Clinica miClinica){
			Console.WriteLine("\n--- ESTADÍSTICAS DE ATENCIÓN ---");
            int totalEspacios = miClinica.CantidadEspacios();
		    int totalMedicos = miClinica.CantidadMedicos();
		    int totalPacientes = miClinica.CantidadPacientes();
		
		    int totalUrgencias = 0;
		    int urgenciasNivel1 = 0;
		    int urgenciasLibres = 0;
		
		    int totalGenerales = 0;
		    int generalesConReceta = 0;
		
		    int totalSalasDiag = 0;
		    int ecografiasSalas = 0;
		
		    for (int i = 0; i < totalEspacios; i++) // para poder clasificar y contar cada subtipo de espacio
		    {
		        EspacioAtencion EsA = miClinica.RetornarEspacio(i);
		
		        ConsultorioUrgencias cu = EsA as ConsultorioUrgencias; // estadisticas de consultorios de urgencias
		        if (cu != null)
		        {
		            totalUrgencias++;
		            if (cu.NivelUrgencia == 1)
		            {
		                urgenciasNivel1++;
		            }
		            if (!cu.Estado) 
		            {
		                urgenciasLibres++;
		            }
		        }
		
		        ConsultorioGeneral cg = EsA as ConsultorioGeneral; // estadisticas de consultorios de generales
		        if (cg != null)
		        {
		            totalGenerales++;
		            if (cg.Receta)
		            {
		                generalesConReceta++;
		            }
		        }
		
		        SalaDiagnostico sd = EsA as SalaDiagnostico; // estadisticas de salas de diagnostico
		        if (sd != null)
		        {
		            totalSalasDiag++;
		            if (sd.TipoEstudio != null && (sd.TipoEstudio.ToLower().Contains("ecografía") || sd.TipoEstudio.ToLower().Contains("ecografia")))
		            {
		                ecografiasSalas++;
		            }
		        }
		    }
		    
            double porcUrgenciasN1 = totalUrgencias > 0 ? (double)urgenciasNivel1 / totalUrgencias * 100 : 0;

            double porcUrgenciasLibres = totalUrgencias > 0 ? (double)urgenciasLibres / totalUrgencias * 100 : 0;

            double promedioGeneralesReceta = totalGenerales > 0 ? (double)generalesConReceta / totalGenerales * 100 : 0;

            double porcEcografias = totalSalasDiag > 0 ? (double)ecografiasSalas / totalSalasDiag * 100 : 0;

			// cuentas con (> 0 ?) para las realize cuando son mayores a cero para evitar la % 0
            // impresión de las estadisticas 
            Console.WriteLine("• Cantidad total de espacios registrados: {0}", totalEspacios);

            Console.WriteLine("• Porcentaje de consultorios de urgencias con nivel 1: {0}", porcUrgenciasN1);

            Console.WriteLine("• Cantidad de médicos registrados: {0}", totalMedicos);

            Console.WriteLine("• Cantidad de pacientes registrados: {0}", totalPacientes);

            Console.WriteLine("• Promedio / Porcentaje de consultorios generales que realizaron recetas: {0}", promedioGeneralesReceta);

            Console.WriteLine("• Porcentaje de ecografías realizadas en salas de diagnósticos: {0}", porcEcografias);

            Console.WriteLine("• Porcentaje de consultorios de urgencias libres: {0}", porcUrgenciasLibres);
            
            Console.WriteLine("\nPresione una tecla para continuar...");
           	 Console.ReadKey();
           	 
		}
		
	}
	
	public class MedicoNoRegistradoException : Exception { }
	public class EspacioDuplicadoException : Exception { }
	public class MatriculaDuplicadaException : Exception { }
	public class DniDuplicadoException : Exception { }
	public class PacienteNoEncontradoException : Exception { } 
}
