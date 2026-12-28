\# Sistema de Gestión Clínica



Aplicación de consola desarrollada en \*\*C# (.NET)\*\* como trabajo práctico de Programación Orientada a Objetos. Permite gestionar médicos, pacientes y distintos tipos de espacios de atención de una clínica, junto con búsquedas, filtros por día y estadísticas en tiempo real.



\## Conceptos aplicados

\- \*\*Programación Orientada a Objetos (POO):\*\* herencia y composición a partir de `EspacioAtencion` (`ConsultorioGeneral`, `ConsultorioEspecializado`, `ConsultorioUrgencias`, `SalaDiagnostico`).

\- \*\*Excepciones personalizadas:\*\* validación de reglas de negocio mediante `MatriculaDuplicadaException`, `DniDuplicadoException`, `EspacioDuplicadoException`, `MedicoNoRegistradoException` y `PacienteNoEncontradoException`.

\- \*\*Verificación de tipos en tiempo de ejecución:\*\* uso de `is` y `as` para filtrar y calcular estadísticas según el tipo de espacio.



\## Funcionalidades

\- Alta de médicos (con validación de matrícula única).

\- Alta de pacientes (con validación de DNI único).

\- Alta de espacios de atención asociados a un médico responsable y, en caso de urgencias ocupadas, a un paciente registrado.

\- Búsqueda de espacio por número de consultorio con visualización de datos específicos por subtipo.

\- Listado de consultorios especializados según el día de la semana (excluyendo sábados y domingos).

\- Estadísticas de atención (totales, porcentajes de urgencias nivel 1 y libres, consultorios generales con receta y salas de diagnóstico con ecografías).

## Diagrama de Clases (UML)
![Diagrama UML - Sistema de Gestión Clínica](docs/diagrama-uml.png)


\## Cómo ejecutarlo

1\. Clonar el repositorio:

&#x20;  ```bash

&#x20;  git clone \[https://github.com/TU-USUARIO/SistemaGestionClinica.git](https://github.com/TU-USUARIO/SistemaGestionClinica.git)

