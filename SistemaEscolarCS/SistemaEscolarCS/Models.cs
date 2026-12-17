using System.Text.Json.Serialization;

namespace SistemaEscolarCS
{
    public abstract class Persona
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = "";

        [JsonPropertyName("apellido")]
        public string Apellido { get; set; } = "";

        public virtual string Descripcion() => $"{Nombre} {Apellido}";
    }

    public class Alumno : Persona
    {
        [JsonPropertyName("matricula")]
        public string Matricula { get; set; } = "";

        [JsonPropertyName("grado")]
        public string? Grado { get; set; }

        public override string Descripcion() => $"Alumno {Nombre} {Apellido} (Mat: {Matricula})";
    }

    public class Profesor : Persona
    {
        [JsonPropertyName("num_empleado")]
        public string NumEmpleado { get; set; } = "";

        [JsonPropertyName("especialidad")]
        public string? Especialidad { get; set; }

        public override string Descripcion() => $"Prof. {Nombre} {Apellido} ({NumEmpleado})";
        public override string ToString() => $"{Id} - {Nombre} {Apellido}";
    }

    public class Materia
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = "";

        [JsonPropertyName("creditos")]
        public int Creditos { get; set; }

        public override string ToString() => $"{Id} - {Nombre}";
    }

    public class Aula
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("edificio")]
        public string Edificio { get; set; } = "";

        [JsonPropertyName("capacidad")]
        public int Capacidad { get; set; }

        public override string ToString() => $"{Id} - {Edificio} (Cap: {Capacidad})";
    }

    public class Grupo
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre_grupo")]
        public string NombreGrupo { get; set; } = "";

        [JsonPropertyName("id_profesor")]
        public int? IdProfesor { get; set; }

        [JsonPropertyName("id_materia")]
        public int? IdMateria { get; set; }

        [JsonPropertyName("id_aula")]
        public int? IdAula { get; set; }
    }

    public class LoginRequest
    {
        [JsonPropertyName("usuario")]
        public string Usuario { get; set; } = "";

        [JsonPropertyName("password")]
        public string Password { get; set; } = "";
    }

    public class LoginResponse
    {
        [JsonPropertyName("ok")]
        public bool Ok { get; set; }

        [JsonPropertyName("usuario")]
        public string Usuario { get; set; } = "";

        [JsonPropertyName("rol")]
        public string Rol { get; set; } = "";

        [JsonPropertyName("mensaje")]
        public string Mensaje { get; set; } = "";
    }
}