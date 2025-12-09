using System;
using System.Collections.Generic;

namespace RRHH.Demo.Api.Models
{
    public class TipoColaborador
    {
        public int Id { get; set; }
        public string? Descripcion { get; set; }
        public string? TipoSalario { get; set; }
        public string? Estado { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int? UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public bool? RowStatus { get; set; }
        public Guid? RowGUID { get; set; }

        public ICollection<Colaborador>? Colaboradores { get; set; }
    }
}
