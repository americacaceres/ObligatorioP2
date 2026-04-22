using System;
using System.Collections.Generic;
using System.Text;

namespace Clases
{
    public abstract class Incidente
    {
    private static int UltimoId { get; set; } = 1;
    public int Id { get; set; }
    public DateTime FechaReportado { get; set; }
    public Activo ActivoAfectado { get; set; }
    public string Descripcion { get; set; }
    public Estado Estado { get; set; }
    public int Impacto { get; set; }
    public int Probabilidad { get; set; }

        protected Incidente( DateTime fechaReportado, Activo activoAfectado, string descripcion, Estado estado, int impacto, int probabilidad)
        {
            Id = UltimoId++;
            FechaReportado = fechaReportado;
            ActivoAfectado = activoAfectado;
            Descripcion = descripcion;
            Estado = estado;
            Impacto = impacto;
            Probabilidad = probabilidad;
        }
    }
}
