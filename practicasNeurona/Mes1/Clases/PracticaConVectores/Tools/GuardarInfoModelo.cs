using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;

namespace practicasNeurona.Mes1.Clases.PracticaConVectores.Tools
{
    public class GuardarInfoModelo
    {



        public static void GuardadModelo(List<Capa> capas)
        {


            foreach (var c in capas)
            {
                //filas = neuronas y columnas pesos a recorrer
                //nota usare el numero de filas = neuronas en sesgos porque son equivalentes
                int filas = c.Pesos.M.GetLength(0);                
                //filtros
                if (c.Sesgo.numerosVector.Length != filas) throw new ArgumentException("La cantidad de neuronas no coincide con la cantidad de sesgos");
            }

                //lo guarda en bin 
                using (BinaryWriter writeData = new BinaryWriter(File.Create("modelo.dat")))
            {

                int numcapas = capas.Count;
                writeData.Write(numcapas); //guarda num capas 4 bytes

                foreach (var c in capas)
                {
                    //filas = neuronas y columnas pesos a recorrer
                    //nota usare el numero de filas = neuronas en sesgos porque son equivalentes
                    int filas = c.Pesos.M.GetLength(0);
                    int columnas = c.Pesos.M.GetLength(1);
                    

                    //guado las nueruona de esa capa junto a sus pesos
                    writeData.Write(filas); //neuronas por capa
                    writeData.Write(columnas); //cantidad de pesos por neurona
                     
                    for(int i =0;i <filas;i++)
                    {
                        for(int j = 0; j < columnas; j++)
                        {
                            writeData.Write(c.Pesos.M[i, j]); //guardo los pesos de cada neurona 
                        }                        
                    }

                   

                    //guardo los sesgo de cada neurona 
                    for(int i = 0; i <filas; i++)
                    {
                        double sesgo = c.Sesgo.numerosVector[i];
                        writeData.Write(sesgo);
                    }

                }



                
                


            };

        }

        public List<Capa> CargarModelo(string path)        
        {

            



            List<Capa> c = new List<Capa>();

            using(var model = File.OpenRead(path))
            {
                using(var reader = new BinaryReader(model))
                {
                    //leo primero las capas
                    
                    int numCapas = reader.ReadInt32();


                    for(int i =0;i < numCapas;i++)
                    {

                        int numNeuronas = reader.ReadInt32();
                        int numPesos = reader.ReadInt32();

                        double[,] pesos= new double[numNeuronas, numPesos];

                        

                        for (int l =0; l < numNeuronas; l++)
                        {
                            for(int j =0;j <numPesos;j++)
                            {
                                pesos[l,j] = reader.ReadDouble();
                            }
                        }

                        double[] s = new double[numNeuronas];

                        for(int j = 0; j <numNeuronas;j++)
                        {
                            s[j] = reader.ReadDouble();
                        }

                        Matriz m = new Matriz(pesos);
                        Vector sesgos = new Vector(s);

                        Capa capita = new Capa(m, sesgos);

                        c.Add(capita);
                    }
                    

                }
            }
            return c;


        }


        public bool ArquitecturasCompatibles(List<Capa> capaLocal, List<Capa> capaCargada)
        {
            if(capaCargada.Count != capaLocal.Count)
            {
                return false;
            }  
            for(int i = 0; i < capaCargada.Count;i++ )
            {
                if (capaLocal[i].Pesos.M.GetLength(0) != capaCargada[i].Pesos.M.GetLength(0)) return false;

                if (capaLocal[i].Pesos.M.GetLength(1) != capaCargada[i].Pesos.M.GetLength(1)) return false;

            }
            return true;
        }
        
    }
}
