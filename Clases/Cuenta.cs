using System;
using System.Collections.Generic;
using System.Text;

namespace Clases
{
    public class Cuenta
    {
        private static int UltimoId { get; set; } = 1;
        public int Id { get; set; }
        public Persona Titular { get; set; }
        public bool MFA { get; set; }
        public DateTime fechaUltCambioPass { get; set; }

        public Cuenta( Persona titular, bool mFA, DateTime fechaUltCambioPass)
        {
            Id = UltimoId++;
            Titular = titular;
            MFA = mFA;
            this.fechaUltCambioPass = fechaUltCambioPass;
        }
    }
}
