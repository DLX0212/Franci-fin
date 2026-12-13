namespace GestionDocentePOO
{
    // CLASE GRUPO (Almacena Estudiante[] de forma polimórfica)
    public class Grupo
    {
        public string CodigoGrupo { get; private set; }
        private Estudiante[] estudiantes = new Estudiante[40];
        private int countEstudiantes = 0;

        public Grupo(string codigoGrupo)
        {
            CodigoGrupo = codigoGrupo;
        }

        public OperationResult AgregarEstudiante(Estudiante estudiante)
        {
            if (estudiante == null)
                return new OperationResult(false, "El estudiante no puede ser nulo.");

            if (countEstudiantes >= estudiantes.Length)
                return new OperationResult(false, $"El grupo {CodigoGrupo} alcanzó su capacidad máxima.");

            // Validar que no exista la misma matrícula en el grupo
            for (int i = 0; i < countEstudiantes; i++)
            {
                if (string.Equals(estudiantes[i].Matricula, estudiante.Matricula, StringComparison.OrdinalIgnoreCase))
                    return new OperationResult(false, $"Ya existe un estudiante con la matrícula {estudiante.Matricula} en este grupo.");
            }

            estudiantes[countEstudiantes++] = estudiante;
            return new OperationResult(true, $"Estudiante {estudiante.Nombre} ({estudiante.ObtenerModalidad()}) inscrito en el grupo {CodigoGrupo}.", estudiante);
        }

        public OperationResult BuscarEstudiante(string matricula)
        {
            for (int i = 0; i < countEstudiantes; i++)
            {
                if (string.Equals(estudiantes[i].Matricula, matricula, StringComparison.OrdinalIgnoreCase))
                    return new OperationResult(true, "Estudiante encontrado.", estudiantes[i]);
            }
            return new OperationResult(false, $"No se encontró ningún estudiante con matrícula '{matricula}' en el grupo {CodigoGrupo}.");
        }

        // Genera el listado completo aprovechando el polimorfismo de MostrarInformacion()
        public OperationResult ObtenerListadoCalificaciones()
        {
            if (countEstudiantes == 0)
                return new OperationResult(false, $"El grupo {CodigoGrupo} no tiene estudiantes inscritos.");

            string[] lineas = new string[countEstudiantes];
            for (int i = 0; i < countEstudiantes; i++)
            {
                lineas[i] = $"{i + 1}. {estudiantes[i].MostrarInformacion()}";
            }

            return new OperationResult(true, $"Listado de calificaciones - Grupo {CodigoGrupo} ({countEstudiantes} estudiantes):", lineas);
        }

        // Calcula el porcentaje de estudiantes con nota final >= 70
        public OperationResult CalcularPorcentajeAprobados()
        {
            if (countEstudiantes == 0)
                return new OperationResult(false, $"No se puede calcular el porcentaje: el grupo {CodigoGrupo} está vacío.");

            int aprobados = 0;
            for (int i = 0; i < countEstudiantes; i++)
            {
                if (estudiantes[i].EstaAprobado())
                    aprobados++;
            }

            double porcentaje = ((double)aprobados / countEstudiantes) * 100.0;
            string resumen = $"Grupo {CodigoGrupo}: {aprobados} de {countEstudiantes} aprobados ({porcentaje:F2}%).";
            return new OperationResult(true, resumen, porcentaje);
        }
    }
}