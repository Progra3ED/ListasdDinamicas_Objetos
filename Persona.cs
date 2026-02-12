using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasdDinamicas_Objetos
{
    internal class Persona
    {
        //Propiedades
        //Privadas
        string dpi;
        string nombre;
        string apellido;
        DateTime fechaNacimiento;
        


        //Publicas
        public string Dpi { get => dpi; set => dpi = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        
    }
}
