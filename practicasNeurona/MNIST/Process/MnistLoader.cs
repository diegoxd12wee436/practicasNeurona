using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Buffers.Binary;
using System.Security.Cryptography;
using practicasNeurona.MNIST.Data;
using System.Data;

namespace practicasNeurona.MNIST.Process
{
    public class MnistLoader
    {

        


        public MnistLoader()
        {
          
        }

        public List<MnistImage> LoadMnistData(string pathTrain,string pathLabel)
        {
            //lista de imagenes 
            List<MnistImage> Images = new List<MnistImage>();
            using (var openFile = File.OpenRead(pathTrain))
            {
                using (var DescompressData = new GZipStream(openFile, CompressionMode.Decompress))
                {
                    using (var DataRead = new BinaryReader(DescompressData))
                    {
                        //aqui voy a leerlo supongo que con un for each que pase cada 4 bytes pero nose como hacerlo

                        //el encabezado 
                        byte[] magicNumber = DataRead.ReadBytes(4);

                        

                        int numeroMagicoEncabezado = BinaryPrimitives.ReadInt32BigEndian(magicNumber);
                        //Comporbar que sea el archivo correcto
                        if (numeroMagicoEncabezado != 2051)
                        {
                            throw new ArgumentException("La ruta de imagenes a leer no es la correcta");
                        }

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
                        //leo los datos de label
                        using (var openfile = File.OpenRead(pathLabel))
                        {
                            using (var decompress = new GZipStream(openfile, CompressionMode.Decompress))
                            {
                                using (var labelsRead = new BinaryReader(decompress))
                                {
                                    byte[] magicsNumber = labelsRead.ReadBytes(4);
                                    int numeroMagico = BinaryPrimitives.ReadInt32BigEndian(magicsNumber);
                                    if(numeroMagico != 2049)
                                    {
                                        throw new ArgumentException("La ruta del archivo de etiquetas no coicide ");
                                    }


                                    byte[] LabelNumber = labelsRead.ReadBytes(4);
                                    int numeroLabels = BinaryPrimitives.ReadInt32BigEndian(LabelNumber);





                                    

                                    for (int i = 0; i < numberOfImages; i++)
                                    {
                                        byte[] pixelsImage = DataRead.ReadBytes(NumberRows * numberColumns);
                                        byte label = labelsRead.ReadByte();

                                        var imagen = new MnistImage(pixelsImage, label);
                                        Images.Add(imagen);


                                    }

                                }
                            }
                        }

                      



                        
                    }



                }
                

            }

            return Images;
        }
    }
}
