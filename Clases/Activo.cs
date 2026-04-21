using System;
using System.Collections.Generic;
using System.Text;

namespace Clases
{
    public class Activo
    {
        private static int UltimoId { get; set; } = 1;
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public TipoActivo TipoActivo { get; set; }
        public int Criticidad { get; set; }
        public Cuenta Cuenta { get; set; }
        public bool Backup { get; set; }

        public Activo(int id, string codigo, string nombre, TipoActivo tipoActivo, int criticidad, Cuenta cuenta, bool backup)
        {
            Id = id;
            Codigo = codigo;
            Nombre = nombre;
            TipoActivo = tipoActivo;
            Criticidad = criticidad;
            Cuenta = cuenta;
            Backup = backup;
        }
    }
}
