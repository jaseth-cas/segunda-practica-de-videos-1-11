
using System.Text;
using creacionClasesObjetos.models;

var poderaraña = new Superpoder();
poderaraña.nombre = "lanza telaraña";
poderaraña.descripcion = "capacidad de lanzar telarañas";
poderaraña.Nivel = Nivelpoder.Niveldos;

var superFuerza = new Superpoder();
superFuerza.nombre = "fuerza";
superFuerza.descripcion = "capacidad de tener mas fuerza de lo normal";
superFuerza.Nivel = Nivelpoder.Niveltres;


//crea la clase
var spiderman = new Superheroe();


spiderman.id = 1;
spiderman.nombre = "Spiderman";
spiderman.identidad = "Peter Parker";
spiderman.ciudad = "Brooklyn";
spiderman.volar = false;

var spiderman2 = new Superheroe();


spiderman2.id = 1;
spiderman2.nombre = "Spiderman";
spiderman2.identidad = "Peter Parker";
spiderman2.ciudad = "Brooklyn";
spiderman2.volar = false;

Console.WriteLine(spiderman == spiderman2); //no son iguales

Superherorecord superherorecord = new(1, "Spiderman", " Peter Parker");
Superherorecord superherorecord2 = new(1, "Spiderman", " Peter Parker");

Console.WriteLine(superherorecord == superherorecord2); // son iguales

List<Superpoder> poderesSpiderman = new List<Superpoder> ();
poderesSpiderman.Add(superFuerza);
poderesSpiderman.Add(poderaraña);
spiderman.poderes = poderesSpiderman;
String result = spiderman.UsarSuperPoderes();//se llama al metodo de la clase superheore
Console.WriteLine(result);

//enumeracion para el nivel de poder
enum Nivelpoder
{
    Niveluno,
    Niveldos,
    Niveltres,
}

public record Superherorecord(int id, string nombre, string identidad);