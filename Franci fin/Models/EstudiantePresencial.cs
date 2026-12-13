namespace GestionDocentePOO
{
    // CLASES DERIVADAS (Herencia y Sobrescritura de Métodos)
    public class EstudiantePresencial : Estudiante
    {
        public string Aula { get; private set; }

        public EstudiantePresencial(string matricula, string nombre, string aula)
            : base(matricula, nombre)
        {
            Aula = aula;
        }

        public override string ObtenerModalidad() => "Presencial";

        // Modalidad Presencial: 60% exámenes, 40% prácticas (si solo hay un tipo, toma ese promedio)
        public override double CalcularNotaFinal()
        {
            if (TieneExamenes() && TienePracticas())
                return (ObtenerPromedioExamenes() * 0.60) + (ObtenerPromedioPracticas() * 0.40);
            if (TieneExamenes()) return ObtenerPromedioExamenes();
            if (TienePracticas()) return ObtenerPromedioPracticas();
            return 0;
        }

        public override string MostrarInformacion()
        {
            return $"{base.MostrarInformacion()} | Aula: {Aula}";
        }
    }
}