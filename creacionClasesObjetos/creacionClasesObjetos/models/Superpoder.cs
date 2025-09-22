using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creacionClasesObjetos.models
{
    /*diferencias entre internal y public
     * internal puede ejecutar en este codigo donde sea
     * pero si se le hace referencia a este proyecto en otro proyecto
     * esta clase no se sera visible
     */

    class Superpoder
    {
        public String nombre, descripcion;
        public Nivelpoder Nivel;

        public Superpoder()
        {
            Nivel = Nivelpoder.Niveluno;
        }
    }

}
