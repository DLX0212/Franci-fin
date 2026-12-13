namespace GestionDocentePOO
{
    // CLASE DOCENTE (Contiene un arreglo de Asignaturas)
    public class Docente
    {
        public string Nombre { get; private set; }
        private Asignatura[] asignaturas = new Asignatura[10];
        private int countAsignaturas = 0;

        public Docente(string nombre)
        {
            Nombre = nombre;
        }

        public OperationResult AgregarAsignatura(string codigo, string nombre)
        {
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
                return new OperationResult(false, "El código y nombre de la asignatura son obligatorios.");

            if (countAsignaturas >= asignaturas.Length)
                return new OperationResult(false, "El docente alcanzó el límite máximo de asignaturas.");

            for (int i = 0; i < countAsignaturas; i++)
            {
                if (string.Equals(asignaturas[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                    return new OperationResult(false, $"La asignatura con código '{codigo}' ya está registrada.");
            }

            Asignatura nueva = new Asignatura(codigo, nombre);
            asignaturas[countAsignaturas++] = nueva;
            return new OperationResult(true, $"Asignatura '{codigo} - {nombre}' registrada correctamente.", nueva);
        }

        public OperationResult BuscarAsignatura(string codigo)
        {
            for (int i = 0; i < countAsignaturas; i++)
            {
                if (string.Equals(asignaturas[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                    return new OperationResult(true, "Asignatura encontrada.", asignaturas[i]);
            }
            return new OperationResult(false, $"No se encontró ninguna asignatura con el código '{codigo}'.");
        }
    }
}