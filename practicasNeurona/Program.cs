using practicasNeurona.Mes1.Clases.PracticaConVectores;
using practicasNeurona.Mes1.Clases.PracticaConVectores.Tools;
using practicasNeurona.MNIST.Data;
using practicasNeurona.MNIST.Process;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Intrinsics;



//Red neuronal Construida
var NeuronasCapa1 = Matriz.CrearMatriz(128, 784);
var sesgosCapa1 = Vector.CrearSesgos(128);
var capa1 = new Capa(NeuronasCapa1, sesgosCapa1);


var NeuronasCapa2 = Matriz.CrearMatriz(64, 128);
var sesgosCapa2 = Vector.CrearSesgos(64);
var capa2 = new Capa(NeuronasCapa2, sesgosCapa2);



var NeuronasCapa3 = Matriz.CrearMatriz(10, 64);
var sesgosCapa3 = Vector.CrearSesgos(10);
var capaSalida = new Capa(NeuronasCapa3, sesgosCapa3);

//capas
var capas = new List<Capa>()
{
    capa1,
    capa2,
    capaSalida
};
//Train 
double LearningRate = 0.01;







//ahora le MNIST
//PRUEBA 1
const string IMAGES_FILE_TRAIN = "C:\\Users\\pirat\\source\\repos\\practicasNeurona\\practicasNeurona\\MNIST\\Data\\train-images-idx3-ubyte.gz";
const string IMAGE_FILE_LABELS = "C:\\Users\\pirat\\source\\repos\\practicasNeurona\\practicasNeurona\\MNIST\\Data\\train-labels-idx1-ubyte.gz";

Console.WriteLine("Prueba 1 MNIST");

var testMnist = new MnistLoader();

var datos = testMnist.LoadMnistData(IMAGES_FILE_TRAIN, IMAGE_FILE_LABELS);

Console.WriteLine(datos.Count);

//primer paso normalizar los labels y pixels
//despue slo convierto en llop para reocrre todas las imagenes

List<Vector> inputs = new List<Vector>();
List<Vector> objetivos = new List<Vector>();

for (int c = 0; c < datos.Count; c++)
{
    MnistImage image = datos[c];

    double[] objetivo = new double[10];
    objetivo[image.Label] = 1.0;

    double[] pixeles = new double[image.Pixels.Length];

    for (int i = 0; i < pixeles.Length; i++)
    {
        pixeles[i] = image.Pixels[i] / 255.0;
    }
    //convierto el arrar a vector para que lo lea bien y tambien el numero que trai el label para que se lea
    Vector vectorPixeles = new Vector(pixeles);
    Vector vectorObjetivo = new Vector(objetivo);


    //los guardo en la lista
    inputs.Add(vectorPixeles);
    objetivos.Add(vectorObjetivo);
}


//verificar si aprendio
int indice = 0;

Console.WriteLine("Resultado antes de entrenas :" +Losses.ForwardPropagation(capas, inputs[indice]));
Console.WriteLine("Resusltado Loss antes de entrenar : " + Losses.CalcularLoss(capas, inputs[indice], objetivos[indice]));

GuardarInfoModelo load = new GuardarInfoModelo();
//lugar de la carpeta

string localPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

string dirPath = Path.Combine(localPath, "practicasNeurona");

Directory.CreateDirectory(dirPath);
string modelPath = Path.Combine(dirPath, "modelo.dat");





if (File.Exists("modelo.dat"))
{    
        List<Capa> capasLoaded = new List<Capa>();
        capasLoaded =  load.CargarModelo(modelPath);

    if (load.ArquitecturasCompatibles(capas, capasLoaded))
    {
        capas = capasLoaded;
    }
    else
    {
        throw new ArgumentException("LAS RED NEURONAL CARGADA ES INCOMPATIBLE CON LA ACTUAL ");
    }
}
else
{
    Entrenar.EntrenarRed(capas, inputs, objetivos, 5, LearningRate);
    GuardarInfoModelo.GuardadModelo(capas, modelPath);

}




Console.WriteLine("Resultado despues de entrenas :" + Losses.ForwardPropagation(capas, inputs[indice]));
Console.WriteLine("Resusltado Loss despues de entrenar : " + Losses.CalcularLoss(capas, inputs[indice], objetivos[indice]));




