namespace GestionDocentePOO
{
    //CLASE ASIGNATURA (Contiene un arreglo de Grupos)
    public class Asignatura
    {
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        private Grupo[] grupos = new Grupo[10];
        private int countGrupos = 0;

        public Asignatura(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
        }

        public OperationResult AgregarGrupo(string codigoGrupo)
        {
            if (string.IsNullOrWhiteSpace(codigoGrupo))
                return new OperationResult(false, "El código del grupo no puede estar vacío.");

            if (countGrupos >= grupos.Length)
                return new OperationResult(false, $"La asignatura {Nombre} alcanzó el máximo de grupos permitidos.");

            for (int i = 0; i < countGrupos; i++)
            {
                if (string.Equals(grupos[i].CodigoGrupo, codigoGrupo, StringComparison.OrdinalIgnoreCase))
                    return new OperationResult(false, $"El grupo '{codigoGrupo}' ya existe en {Nombre}.");
            }

            Grupo nuevo = new Grupo(codigoGrupo);
            grupos[countGrupos++] = nuevo;
            return new OperationResult(true, $"Grupo '{codigoGrupo}' creado en {Nombre}.", nuevo);
        }

        public OperationResult BuscarGrupo(string codigoGrupo)
        {
            for (int i = 0; i < countGrupos; i++)
            {
                if (string.Equals(grupos[i].CodigoGrupo, codigoGrupo, StringComparison.OrdinalIgnoreCase))
                    return new OperationResult(true, "Grupo encontrado.", grupos[i]);
            }
            return new OperationResult(false, $"No existe el grupo '{codigoGrupo}' en la asignatura {Nombre}.");
        }
    }
}