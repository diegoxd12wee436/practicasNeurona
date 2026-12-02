using System;
using System.Collections.Generic;
using System.Text;

namespace practicasNeurona.Mes1.Clases.PracticaConVectores.Tools
{
    public class Entrenar
    {
        public static void EntrenarRed(List<Capa> capas, List<Vector> entradas, List<Vector> Objetivos, int Iteraciones, double LearningRate)
        {
            for(int count  = 0; count < Iteraciones; count++)
            {
                //recorrer todas las entradas y objetivos de la red y hacer backpropagation para cada uno de ellos
                for (int i = 0; i <entradas.Count; i++)
                {
                    var (gp,gs) = Losses.BackPropagation(capas, entradas[i], Objetivos[i]);

                    Losses.ActualizarPesos(capas, gp, LearningRate);
                    Losses.ActualizarSesgos(capas, gs, LearningRate);

                    if(count == 0 || count == Iteraciones -1 )
                    {
                        Console.WriteLine($"Iteración: {count} \n" +
                            $"Forward Propagation resultado : {Losses.ForwardPropagation(capas, entradas[i])} \n" +
                            $"BackPropagation resultado el loss  : {Losses.CalcularLoss(capas, entradas[i], Objetivos[i])}");
                    }


                }
            }
        }
    }
}
