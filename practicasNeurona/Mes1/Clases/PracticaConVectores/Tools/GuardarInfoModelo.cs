using System;
using System.Collections.Generic;
using System.Text;

namespace practicasNeurona.Mes1.Clases.PracticaConVectores.Tools
{
    public class GuardarInfoModelo
    {



        public static void GuardadModelo(List<Capa> capas)
        {
            //lo guarda en bin 
            using (BinaryWriter writeData = new BinaryWriter(File.Create("modelo.dat")))
            {

                foreach(var c in capas)
                {
                    //filas = neuronas y columnas pesos a recorrer
                    //nota usare el numero de filas = neuronas en sesgos porque son equivalentes
                    int filas = c.Pesos.M.GetLength(0);
                    int columnas = c.Pesos.M.GetLength(1);
                     
                    for(int i =0;i <filas;i++)
                    {
                        for(int j = 0; j < columnas; j++)
                        {
                            writeData.Write(c.Pesos.M[i, j]);
                        }
                    }
                }

            };

        }

        public static void CargarModelo()
        {


        }
    }
}
