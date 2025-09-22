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
    class Superheroe
    {
        public int id;
        public string nombre, identidad, ciudad;
        public List<Superpoder> poderes;
        public bool volar;

        //creamos un metodo
        public Superheroe()
        {
            id = 1;
            poderes = new List<Superpoder>();
            volar = false;
        }

        public String UsarSuperPoderes()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in poderes)
            {
                sb.AppendLine($"{nombre} esta usando el superpoder {item.nombre}!!");
            }
            return sb.ToString();
        }
    }

}
