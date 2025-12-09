using System;

namespace RRHH.Demo.Api.Models
{
    public class Colaborador
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public string DocumentoIdentidad { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal SueldoBruto { get; set; }
        public int TipoEmpleado { get; set; }
        public string? Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int? UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public bool? RowStatus { get; set; }
        public Guid? RowGUID { get; set; }
    }
}
