namespace GestionDocentePOO
{
    // CLASE BASE ABSTRACTA: ESTUDIANTE (Encapsulamiento y Abstracción)
    public abstract class Estudiante
    {
        public string Matricula { get; private set; }
        public string Nombre { get; private set; }

        // Arreglos en memoria para almacenar notas de exámenes y prácticas
        private double[] notasExamenes = new double[10];
        private int countExamenes = 0;

        private double[] notasPracticas = new double[10];
        private int countPracticas = 0;

        protected Estudiante(string matricula, string nombre)
        {
            Matricula = matricula;
            Nombre = nombre;
        }

        // Registrar calificación de examen con validación mediante OperationResult
        public OperationResult RegistrarExamen(double nota)
        {
            if (nota < 0 || nota > 100)
                return new OperationResult(false, "La calificación del examen debe estar entre 0 y 100.");

            if (countExamenes >= notasExamenes.Length)
                return new OperationResult(false, "Se alcanzó el límite máximo de exámenes para este estudiante.");

            notasExamenes[countExamenes++] = nota;
            return new OperationResult(true, $"Examen ({nota:F1}) registrado correctamente para {Nombre}.", nota);
        }

        // Registrar calificación de práctica con validación mediante OperationResult
        public OperationResult RegistrarPractica(double nota)
        {
            if (nota < 0 || nota > 100)
                return new OperationResult(false, "La calificación de la práctica debe estar entre 0 y 100.");

            if (countPracticas >= notasPracticas.Length)
                return new OperationResult(false, "Se alcanzó el límite máximo de prácticas para este estudiante.");

            notasPracticas[countPracticas++] = nota;
            return new OperationResult(true, $"Práctica ({nota:F1}) registrada correctamente para {Nombre}.", nota);
        }

        public double ObtenerPromedioExamenes()
        {
            if (countExamenes == 0) return 0;
            double suma = 0;
            for (int i = 0; i < countExamenes; i++) suma += notasExamenes[i];
            return suma / countExamenes;
        }

        public double ObtenerPromedioPracticas()
        {
            if (countPracticas == 0) return 0;
            double suma = 0;
            for (int i = 0; i < countPracticas; i++) suma += notasPracticas[i];
            return suma / countPracticas;
        }

        protected bool TieneExamenes() => countExamenes > 0;
        protected bool TienePracticas() => countPracticas > 0;

        // Métodos abstractos que obligan a las clases derivadas a definir su propio comportamiento
        public abstract string ObtenerModalidad();
        public abstract double CalcularNotaFinal();

        // Método común basado en polimorfismo (invoca CalcularNotaFinal de la subclase real)
        public bool EstaAprobado() => CalcularNotaFinal() >= 70.0;

        // Método virtual que puede ser sobrescrito por las clases derivadas
        public virtual string MostrarInformacion()
        {
            double notaFinal = CalcularNotaFinal();
            string estado = EstaAprobado() ? "APROBADO" : "REPROBADO";
            return $"[{Matricula}] {Nombre} | Modalidad: {ObtenerModalidad()} | " +
                   $"Exámenes: {ObtenerPromedioExamenes():F1} | Prácticas: {ObtenerPromedioPracticas():F1} | " +
                   $"Nota Final: {notaFinal:F2} ({estado})";
        }
    }
}