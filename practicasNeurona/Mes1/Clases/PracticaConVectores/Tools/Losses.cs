using System;
using System.Collections.Generic;
using System.Text;

namespace practicasNeurona.Mes1.Clases.PracticaConVectores.Tools
{
    public static class Losses
    {
        //backpropagation
        public static (List<Matriz> GradientPesos, List<Vector> GradientSesgos) BackPropagation(List<Capa> capas, Vector inputs, Vector objetivo)
        {

            //numero de capas de la red
            int numeroCapas = capas.Count;

            //variables a retornar los ocntenedores del los gradientes por capa

            List<Matriz> Gpesos = new List<Matriz>();
            List<Vector> Gsesgos = new List<Vector>();

            //guarda las salidas de cada capa

            List<Vector> SalidasCapas = new List<Vector>() { inputs };
            Vector salidacapasTemp = inputs;

            //recorre todas las capas uuy guarda cada salida en un lista
            foreach(Capa c in capas)
            {
                salidacapasTemp = c.CapaOutput(salidacapasTemp);
                SalidasCapas.Add(salidacapasTemp);
            }

            //el delta por cada neurona
            Vector salidaFinal = SalidasCapas[numeroCapas];

            int cantidadNeuronas = salidaFinal.numerosVector.Length;

            double[] delta = new double[cantidadNeuronas];

            //cLACULO DEL DELTA DE LA CAPA SALIDA

            for (int i = 0; i < cantidadNeuronas; i++)
            {
                double salidaPeso = salidaFinal.numerosVector[i];

                double diff = salidaPeso - objetivo.numerosVector[i];

                delta[i] = 2 * diff / cantidadNeuronas * Activaciones.Derivada(salidaPeso);


            }



            //AHORA EL CALCULO DE LAS DEMAS CAPAS sus gradientes
            for(int nCapa = numeroCapas- 1; nCapa >=0;nCapa-- )
            {
                double[,] W = capas[nCapa].Pesos.M;
                Vector entradaCapa = SalidasCapas[nCapa];
                int rows = W.GetLength(0); //filas de la matriz de pesos sus neuronas
                int columns = W.GetLength(1); //columnas osea sus pesos

                

                double[,] gw = new double[rows, columns];

                //gradients de pesos
                for(int i =0;i<rows;i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        gw[i, j] = delta[i] * entradaCapa.numerosVector[j];
                       
                    }

                }
                Gpesos.Insert(0, new Matriz(gw));

                Gsesgos.Insert(0, new Vector((double[])delta.Clone()));

                //solo como seguridad si hay ptra capa atras avanza si no no xd
                if(nCapa > 0 )
                {
                    double[] nuevodelta = new double[columns];

                    for(int j = 0; j < columns; j++)
                    {
                        double sum = 0;
                        for(int i = 0; i <rows;i++)
                        {
                            sum += W[i, j] * delta[i];  
                        }

                        nuevodelta[j] = sum * Activaciones.Derivada(entradaCapa.numerosVector[j]);
                    }
                    delta = nuevodelta;
                }
            }
   

            return (Gpesos,Gsesgos);
        }

        

        //propagacion adelante

        public static Vector ForwardPropagation(List<Capa> capas, Vector inputs)
        {
            Vector salida = inputs;
            foreach (Capa c in capas)
            {
                salida = c.CapaOutput(salida);
            }
            return salida;
        }
        //
        public static double CalcularLoss (List<Capa> capas, Vector inputs,Vector objetivo)
        {
            //propagacion hacia adelante

            Vector salida = ForwardPropagation(capas, inputs);
           
            //calcular el loss
            double loss = LossMSE(salida, objetivo);
            return loss;
        }


        //loss de error cuadratico medio
        public static double LossMSE(Vector Salida , Vector Objetivo)
        {
            if(Salida.numerosVector.Length != Objetivo.numerosVector.Length)
            {
                throw new ArgumentException("Error los valors de Salida no coinciden con los de Objetivo por ende no se puede calcular el loss");
            }

            int cantVector = Salida.numerosVector.Length;

            double loss = 0;

            for (int i = 0; i < cantVector; i++)
            {
                
                double diff = Salida.numerosVector[i] - Objetivo.numerosVector[i];
                loss += diff * diff;
            }

            return loss / cantVector;

        }



        //calcular derivada de todos los weigth de todas las capas

        public static List<Matriz> CalcularGradientesPesos(List<Capa> capas, Vector input , Vector Objetivo , double h  = 0.001)
        {

            //el loss original 
            double lossBase = Losses.CalcularLoss(capas, input, Objetivo);

            List<Matriz> Gradients = new List<Matriz>();

            //sacar los valores originales de los pesos y del loss
            //recorres las capas y guardas los pesos originales en una lista de matrices

            foreach(Capa c in capas)
            {
                int filas  = c.Pesos.M.GetLength(0); //equivaldria a una neurona cada fila
                int columnas = c.Pesos.M.GetLength(1);


                double[,] GradientesCapa = new double[filas, columnas];




                for (int i = 0; i < filas; i++)
                {
                    for(int j = 0; j < columnas; j++)
                    {
                        //comento porque si no la canteo 
                        //aqui guardo el valor actual del peso (w)
                        double actualWeight = c.Pesos.M[i, j];


                        //lo modifico como un temp
                        c.Pesos.M[i, j] = actualWeight + h;

                        double nuevoLoss = CalcularLoss(capas, input, Objetivo);

                        //lo regreso a la normalidad
                        c.Pesos.M[i, j] = actualWeight;

                        //saco la derivada (gradientes) 
                        GradientesCapa[i, j] = (nuevoLoss - lossBase) / h;                    
                    }

                }
                Gradients.Add(new Matriz(GradientesCapa));
            }            
            return Gradients;


        }

        //actualizar pesos
        public static void ActualizarPesos(List<Capa>  capas , List<Matriz> gradientes , double LearningRate)
        {
            if (capas.Count != gradientes.Count)
                throw new ArgumentException("La cantidad de capas no coinside con la cantidad de gradientes (osea su conjunto de derviads parcial no es la correcta)");

            //recorrer cada capa
            for(int c = 0; c < capas.Count; c++)
            {
                int rows = capas[c].Pesos.M.GetLength(0);
                int columns = capas[c].Pesos.M.GetLength(1);

                for(int i = 0; i < rows; i++)
                {
                    for(int j = 0; j < columns; j++)
                    {
                        capas[c].Pesos.M[i, j] -= gradientes[c].M[i, j] * LearningRate;
                    }
                }
            }
        }

        //actualizar sesgos
        public static void ActualizarSesgos(List<Capa> capas, List<Vector> gradientes, double LearningRate)
        {
            if(capas.Count != gradientes.Count)
            {
                throw new ArgumentException("Las capas no coinciden con el numero de gradientes o capas que tuvo la anterios propagacion");
            }

            int vueltas = 0;
            //recorrer las capas y actualizar los sesgos de cada neurona con su respectivo gradiente

            foreach (var capa in capas)
            {          
                //recorre cada neurona de la capa y ponerle el nuevo sesgo 
                for(int i = 0; i < capa.Sesgo.numerosVector.Length; i++)
                {
                    capa.Sesgo.numerosVector[i] -= gradientes[vueltas].numerosVector[i] * LearningRate;
                }
                vueltas += 1;
            }
            
        }



    }
}
