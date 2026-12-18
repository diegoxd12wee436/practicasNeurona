# Proyecto-Estudio
>**Nota:** En este repo estare subiendo todas mis clases sobre Neuronas y aprendizaje de ia
---
Lista de cosas que he aprendido hasta ahora:
> mi primer motor de calculo hecho desde 0 que dolor de cabeza porfavor xd ( 

### Fundamentos Matemáticos
- **Vectores**
  - Suma y combinación lineal
  - Producto punto
- **Matrices**

### Redes Neuronales
- **Neuronas**
- **Sigmoide** *(función de activación)*
- **Capas neuronales**

### Entrenamiento
- **Propagación hacia adelante** *(Forward Propagation)*
- **Funciones de pérdida** *(Loss)*
- **Error cuadrático medio** *(MSE)*
- **Retropropagación** *(Backpropagation)*
- **Descenso del gradiente** *(Gradient Descent)*
- **Función de entrenamiento** con parámetros:
  - `capas`
  - `objetivos`
  - `inputs`
  - `learningRate`
  - `flops` *(iteraciones)*

---
### Reconocedor de imágenes — MNIST

Nuevo logro: el reconocedor de imágenes con MNIST ya está implementado. Se dilata unos 9 minutos en entrenarlo una eternidad lit porque corre bajo la CPU XD. Falta guardar los parámetros (pesos y sesgo) para que no se tenga que repetir el entrenamiento, una sola vez es suficiente. También falta probar si funciona el reconocedor de imágenes, hasta el momento solo me dio tiempo de entrenarlo. Pronto haré funciones que guarden el resultado del entrenamiento, así los pesos con los que la red neuronal comience sean los ya entrenados con las 60 mil imágenes.

