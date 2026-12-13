using System;

namespace GestionDocentePOO
{
    // PROGRAMA PRINCIPAL (Interfaz de Consola)
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("   SISTEMA DE CONTROL DOCENTE Y CALIFICACIONES (POO)");
            Console.Write("Ingrese el nombre del docente: ");
            string nombreDocente = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(nombreDocente)) nombreDocente = "Docente Universitario";

            Docente docente = new Docente(nombreDocente);
            int opcion;

            do
            {
                Console.WriteLine($"\n--- MENÚ PRINCIPAL (Docente: {docente.Nombre}) ---");
                Console.WriteLine("1. Registrar nueva asignatura");
                Console.WriteLine("2. Crear grupo en una asignatura");
                Console.WriteLine("3. Agregar estudiante a un grupo (Presencial / A Distancia)");
                Console.WriteLine("4. Registrar calificación (Examen o Práctica)");
                Console.WriteLine("5. Mostrar listado de calificaciones por grupo");
                Console.WriteLine("6. Calcular porcentaje de estudiantes aprobados por grupo");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;

                switch (opcion)
                {
                    case 1:
                        Console.Write("Código de asignatura (ej. TDS-001): ");
                        string codAsig = Console.ReadLine()?.Trim();
                        Console.Write("Nombre de asignatura: ");
                        string nomAsig = Console.ReadLine()?.Trim();
                        MostrarResultado(docente.AgregarAsignatura(codAsig, nomAsig));
                        break;

                    case 2:
                        var resAsig = SolicitarAsignatura(docente);
                        if (!resAsig.Success) { MostrarResultado(resAsig); break; }

                        Console.Write("Código del nuevo grupo (ej. G01): ");
                        string codGrupo = Console.ReadLine()?.Trim();
                        Asignatura asig = resAsig.Data;
                        MostrarResultado(asig.AgregarGrupo(codGrupo));
                        break;

                    case 3:
                        var resGrupoAdd = SolicitarGrupo(docente);
                        if (!resGrupoAdd.Success) { MostrarResultado(resGrupoAdd); break; }

                        Grupo grupoAdd = resGrupoAdd.Data;
                        Console.Write("Matrícula del estudiante: ");
                        string mat = Console.ReadLine()?.Trim();
                        Console.Write("Nombre completo del estudiante: ");
                        string nomEst = Console.ReadLine()?.Trim();

                        if (string.IsNullOrWhiteSpace(mat) || string.IsNullOrWhiteSpace(nomEst))
                        {
                            MostrarResultado(new OperationResult(false, "La matrícula y el nombre son obligatorios."));
                            break;
                        }

                        Console.Write("Modalidad (1 = Presencial, 2 = A Distancia): ");
                        string mod = Console.ReadLine()?.Trim();

                        Estudiante nuevoEst = null;
                        if (mod == "1")
                        {
                            Console.Write("Aula asignada (ej. B-204): ");
                            string aula = Console.ReadLine()?.Trim();
                            nuevoEst = new EstudiantePresencial(mat, nomEst, string.IsNullOrWhiteSpace(aula) ? "Sin asignar" : aula);
                        }
                        else if (mod == "2")
                        {
                            Console.Write("Plataforma virtual (ej. Teams / Moodle): ");
                            string plat = Console.ReadLine()?.Trim();
                            nuevoEst = new EstudianteDistancia(mat, nomEst, string.IsNullOrWhiteSpace(plat) ? "Plataforma Virtual" : plat);
                        }
                        else
                        {
                            MostrarResultado(new OperationResult(false, "Modalidad inválida. Debe elegir 1 o 2."));
                            break;
                        }

                        MostrarResultado(grupoAdd.AgregarEstudiante(nuevoEst));
                        break;

                    case 4:
                        var resGrupoNota = SolicitarGrupo(docente);
                        if (!resGrupoNota.Success) { MostrarResultado(resGrupoNota); break; }

                        Grupo grupoNota = resGrupoNota.Data;
                        Console.Write("Matrícula del estudiante: ");
                        string matBuscar = Console.ReadLine()?.Trim();
                        var resEst = grupoNota.BuscarEstudiante(matBuscar);
                        if (!resEst.Success) { MostrarResultado(resEst); break; }

                        Estudiante est = resEst.Data;
                        Console.Write("Tipo de calificación (1 = Examen, 2 = Práctica): ");
                        string tipoNota = Console.ReadLine()?.Trim();
                        Console.Write("Calificación (0 - 100): ");

                        if (!double.TryParse(Console.ReadLine(), out double nota))
                        {
                            MostrarResultado(new OperationResult(false, "Debe ingresar un valor numérico válido."));
                            break;
                        }

                        if (tipoNota == "1")
                            MostrarResultado(est.RegistrarExamen(nota));
                        else if (tipoNota == "2")
                            MostrarResultado(est.RegistrarPractica(nota));
                        else
                            MostrarResultado(new OperationResult(false, "Tipo de calificación inválido. Elija 1 o 2."));
                        break;

                    case 5:
                        var resGrupoList = SolicitarGrupo(docente);
                        if (!resGrupoList.Success) { MostrarResultado(resGrupoList); break; }

                        Grupo grupoList = resGrupoList.Data;
                        var resListado = grupoList.ObtenerListadoCalificaciones();
                        MostrarResultado(resListado);
                        if (resListado.Success)
                        {
                            string[] lineas = resListado.Data;
                            for (int i = 0; i < lineas.Length; i++)
                                Console.WriteLine("  " + lineas[i]);
                        }
                        break;

                    case 6:
                        var resGrupoPorc = SolicitarGrupo(docente);
                        if (!resGrupoPorc.Success) { MostrarResultado(resGrupoPorc); break; }

                        Grupo grupoPorc = resGrupoPorc.Data;
                        MostrarResultado(grupoPorc.CalcularPorcentajeAprobados());
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        MostrarResultado(new OperationResult(false, "Opción no válida. Intente nuevamente."));
                        break;
                }
            } while (opcion != 0);
        }

        static OperationResult SolicitarAsignatura(Docente docente)
        {
            Console.Write("Código de la asignatura: ");
            string cod = Console.ReadLine()?.Trim();
            return docente.BuscarAsignatura(cod);
        }

        static OperationResult SolicitarGrupo(Docente docente)
        {
            var resAsig = SolicitarAsignatura(docente);
            if (!resAsig.Success) return resAsig;

            Asignatura asig = resAsig.Data;
            Console.Write("Código del grupo: ");
            string codGrupo = Console.ReadLine()?.Trim();
            return asig.BuscarGrupo(codGrupo);
        }

        static void MostrarResultado(OperationResult result)
        {
            string estado = result.Success ? "[OK]" : "[ERROR]";
            Console.WriteLine($"\n{estado} {result.Message}");
        }
    }
}