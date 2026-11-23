using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics;
using practicasNeurona.Mes1.Clases.PracticaConVectores;
using practicasNeurona.Mes1.Clases.PracticaConVectores.Tools;



var inputs = new Vector(3, 4, 2);
Console.WriteLine("Inputs cantidad: " + inputs.numerosVector.Length);

Matriz NeuronasCapa1 = Matriz.CrearMatriz(4, 3);
Vector SesgosCapa1 = Vector.CrearSesgos(4);

Capa capa1 = new Capa(NeuronasCapa1, SesgosCapa1);

Vector SalidaCapa1 = capa1.CapaOutput(inputs);

Console.WriteLine("Salida Capa 1: " + SalidaCapa1);

//capa 2
Matriz NeuronasCapa2 = Matriz.CrearMatriz(3, 4);
Vector SesgosCapa2 = Vector.CrearSesgos(3);

Capa capa2 = new Capa(NeuronasCapa2, SesgosCapa2);

Vector SalidaCapa2 = capa2.CapaOutput(SalidaCapa1);


Console.WriteLine("Salida Capa 2: " + SalidaCapa2);


//capa Salida Final
Matriz NeuronasCapa3 = Matriz.CrearMatriz(4, 3);
Vector SesgosCapa3 = Vector.CrearSesgos(4);

Capa capa3 = new Capa(NeuronasCapa3, SesgosCapa3);

Vector SalidaFinal = capa3.CapaOutput(SalidaCapa2);


Console.WriteLine("Salida Capa 3 final : " + SalidaFinal);



Console.WriteLine("ERROR LOSS DE LA SALIDA MSE: " + Losses.LossMSE(SalidaFinal, new Vector(0, 0, 0, 0)));





var capas = new List<Capa> { capa1, capa2, capa3 };
Console.WriteLine(Losses.CalcularLoss(capas, inputs, new Vector(0, 0, 0, 0)));


///practica nueva
///
var gradientes = Losses.CalcularGradientesPesos(capas, inputs, new Vector(0, 0, 0, 0));

//for(int count = 0; count < capas.Count; count++ )
//{
//    Console.WriteLine($"Datos de la capa : {count + 1}");

//    Console.WriteLine("--Matriz de gradients--");

//    int filas = gradientes[count].M.GetLength(0);
//    int columnas = gradientes[count].M.GetLength(1);

//    //ahora muestro los gradientes de cada neurona de la capa
//    for(int i = 0; i < filas; i++)
//    {
//        Console.WriteLine($"Peso de neurona {i + 1}");
//        for(int j = 0; j <columnas;j++)
//        {

//            Console.WriteLine($"Columna{j} {gradientes[count].M[i, j]} ");
//        }
//        Console.WriteLine();
//    }

    
//}


//practica 3  llevo 7 horas aquiii
Console.WriteLine("Loss antes de hacer el decenso gradiente: " + Losses.CalcularLoss(capas,inputs, new Vector(0, 0, 0, 0)));

var (gp, gs) = Losses.BackPropagation(capas, inputs, new Vector(0, 0, 0, 0));
for (int c = 0; c < capas.Count; c++)
    Console.WriteLine($"Capa {c + 1}: backprop {gp[c].M[0, 0]}  vs  numérico {gradientes[c].M[0, 0]}");

Losses.ActualizarPesos(capas, gradientes, 0.1);


Console.WriteLine("Loss DESPUES de hacer el decenso gradiente: " + Losses.CalcularLoss(capas, inputs, new Vector(0, 0, 0, 0)));

Console.WriteLine(Losses.BackPropagation(capas, inputs, new Vector(0, 0, 0, 0)));