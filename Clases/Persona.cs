using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Clases
{
    public class Persona
    {
        private static int UltimoId { get; set; } = 1;
        public int Id { get; set; }
        public string Cedula { get; set; }
        public string Nombre  { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Telefono { get; set; }

        public Persona( string cedula, string nombre, string email, string password, string telefono)
        {
            Id = UltimoId++;
            Cedula = cedula;
            Nombre = nombre;
            Email = email;
            Password = password;
            Telefono = telefono;
        }
    }





}
