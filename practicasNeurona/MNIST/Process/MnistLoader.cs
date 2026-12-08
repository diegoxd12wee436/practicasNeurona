using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Buffers.Binary;
using System.Security.Cryptography;
using practicasNeurona.MNIST.Data;

namespace practicasNeurona.MNIST.Process
{
    public class MnistLoader
    {

        public string IMAGES_FILE_TRAIN = "train-images-idx3-ubyte.gz";


        public MnistLoader()
        {
          
        }

        public void LoadMnistData(string path)
        {
            using (var openFile = File.OpenRead(path))
            {
                using (var DescompressData = new GZipStream(openFile, CompressionMode.Decompress))
                {
                    using (var DataRead = new BinaryReader(DescompressData))
                    {
                        //aqui voy a leerlo supongo que con un for each que pase cada 4 bytes pero nose como hacerlo

                        //el encabezado 
                        byte[] magicNumber = DataRead.ReadBytes(4);

                        int numeroMagicoEncabezado = BinaryPrimitives.ReadInt32BigEndian(magicNumber);

                        //numero de imagenes
                        byte[] numberImages = DataRead.ReadBytes(4);
                        int numberOfImages = BinaryPrimitives.ReadInt32BigEndian(numberImages);

                        //filas el ancho de las imagenes 
                        byte[] numberBytesFilas = DataRead.ReadBytes(4);
                        int NumberRows = BinaryPrimitives.ReadInt32BigEndian(numberBytesFilas);

                        //el largo o altura DE LAS IMAGENES
                        byte[] numberBytesColumns = DataRead.ReadBytes(4);
                        int numberColumns = BinaryPrimitives.ReadInt32BigEndian(numberBytesColumns);

                        //ahora leer las imagenss

                        //lista de imagenes 
                        List<MnistImage> Images = new List<MnistImage>();

                        for(int i = 0; i <numberOfImages; i++)
                        {
                            byte[] pixelsImage = DataRead.ReadBytes(NumberRows *  numberColumns);

                        }



                        
                    }



                }
                

            }
        }
    }
}
