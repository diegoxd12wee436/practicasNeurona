using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics;
using practicasNeurona.Mes1.Clases.PracticaConVectores;
using practicasNeurona.Mes1.Clases.PracticaConVectores.Tools;




List<Vector> entradas = new List<Vector>() { new Vector(0, 0), new Vector(0, 1), new Vector(1, 0), new Vector(1, 1) };
List<Vector> objetivos = new List<Vector>() { new Vector(0), new Vector(1), new Vector(1), new Vector(0) };

var inputs = new Vector(0, 0);
Console.WriteLine("Inputs cantidad: " + inputs.numerosVector.Length);

Matriz NeuronasCapa1 = Matriz.CrearMatriz(2, 2);
Vector SesgosCapa1 = Vector.CrearSesgos(2);

Capa capa1 = new Capa(NeuronasCapa1, SesgosCapa1);

Vector SalidaCapa1 = capa1.CapaOutput(inputs);

Console.WriteLine("Salida Capa 1: " + SalidaCapa1);

//capa 2
Matriz NeuronasCapa2 = Matriz.CrearMatriz(3, 2);
Vector SesgosCapa2 = Vector.CrearSesgos(3);

Capa capa2 = new Capa(NeuronasCapa2, SesgosCapa2);

Vector SalidaCapa2 = capa2.CapaOutput(SalidaCapa1);


Console.WriteLine("Salida Capa 2: " + SalidaCapa2);


//capa Salida Final
Matriz NeuronasCapa3 = Matriz.CrearMatriz(1, 3);
Vector SesgosCapa3 = Vector.CrearSesgos(1);

Capa capa3 = new Capa(NeuronasCapa3, SesgosCapa3);

Vector SalidaFinal = capa3.CapaOutput(SalidaCapa2);


Console.WriteLine("Salida Capa 3 final : " + SalidaFinal);

var capas = new List<Capa> { capa1, capa2, capa3 };
Console.WriteLine(Losses.CalcularLoss(capas, inputs, new Vector(0)));

//practica 3  llevo 7 horas aquiii
//actualizacion 2 dia 
Entrenar.EntrenarRed(capas, entradas, objetivos, 10000, 0.1);


