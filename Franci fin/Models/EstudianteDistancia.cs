namespace GestionDocentePOO
{
    // CLASES DERIVADAS (Herencia y Sobrescritura de Métodos)

    public class EstudianteDistancia : Estudiante
    {
        public string Plataforma { get; private set; }

        public EstudianteDistancia(string matricula, string nombre, string plataforma)
            : base(matricula, nombre)
        {
            Plataforma = plataforma;
        }

        public override string ObtenerModalidad() => "A Distancia";

        // Modalidad A Distancia: 40% exámenes, 60% prácticas (mayor peso a asignaciones prácticas)
        public override double CalcularNotaFinal()
        {
            if (TieneExamenes() && TienePracticas())
                return (ObtenerPromedioExamenes() * 0.40) + (ObtenerPromedioPracticas() * 0.60);
            if (TieneExamenes()) return ObtenerPromedioExamenes();
            if (TienePracticas()) return ObtenerPromedioPracticas();
            return 0;
        }

        public override string MostrarInformacion()
        {
            return $"{base.MostrarInformacion()} | Plataforma: {Plataforma}";
        }
    }
}