using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Elemento //la clase tiene que ser publica para que el otro proyecto la pueda usar
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }

        public override string ToString()
        {
            //tengo que modificar este metodo porque sino me retornaba erroneamente la descripcion
            return Descripcion;
        }

    }
}
