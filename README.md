# ProyectoFinal_Christopher_Pablo

**Proyecto Final – CCOM 4302**

## Participantes

- Christopher Rodríguez Hernández
- Pablo Alexander Muñoz López

<img width="239" height="178" alt="image" src="https://github.com/user-attachments/assets/2ef25096-9cd9-47ba-94f0-da82b929876d" />

# How to play

Controles:

WASD: Movimiento  

Space bar: Brinco  

Mouse: Mover Camara

# Juego de Captura de Objetos

## 1. Creación de Assets

**Objetivo (esfera):** Su representación dentro del juego consiste en una esfera de color, que funciona como uno de los objetos que el jugador debe recolectar.

**Objetivo**

<img width="343" height="226" alt="image" src="https://github.com/user-attachments/assets/aaf0db3a-2f69-493e-b980-4b1c56b04870" />
<img width="313" height="221" alt="image" src="https://github.com/user-attachments/assets/a8dc4ff9-b084-4010-877c-3b5045f1a36b" />

**Escaleras:** Se utilizan para permitir que el jugador acceda a áreas elevadas. Fueron creadas utilizando la opción de escaleras disponible en ProBuilder.

**Escaleras**

<img width="233" height="237" alt="image" src="https://github.com/user-attachments/assets/a7952c9a-9ba7-4cf1-a60c-c2ed36242933" />

**Jugador:** Debido a la perspectiva en primera persona, se decidió representar al jugador mediante una cápsula sencilla.

**Jugador**

<img width="607" height="228" alt="image" src="https://github.com/user-attachments/assets/b40a528d-e108-4403-897d-9a76693e6c68" />

**Contador de tiempo y puntuación (Score):** El objetivo del juego es recolectar los objetos designados dentro de un tiempo límite de X minutos, establecido mediante el Game Manager. El tiempo restante se muestra en la parte superior izquierda de la pantalla del jugador. Por otro lado, la puntuación (*Score*) representa numéricamente la cantidad de objetos recolectados.

**Tiempo y puntuación**

<img width="852" height="322" alt="image" src="https://github.com/user-attachments/assets/e1df3a82-6e57-404e-89c2-ad2972469985" />

**Escena de derrota:** El jugador pierde si se agota el tiempo disponible sin haber recolectado todos los objetivos.

**Escena de derrota**

<img width="811" height="345" alt="Screenshot 2026-12-17 224352" src="https://github.com/user-attachments/assets/14e15522-7ca8-4290-8d5d-e27ce49f98eb" />

**Escena de victoria:** Si el jugador consigue recolectar los cuatro objetivos, que se colocan aleatoriamente en el mapa, se presenta una escena de victoria.

**Escena de victoria**

<img width="844" height="290" alt="image" src="https://github.com/user-attachments/assets/361b4313-9c85-4e6b-8cba-b5d7129fb039" />

## 2. Assets adquiridos

**Casas:** Se adquirieron assets de casas para representar viviendas dentro del mapa y evitar que hubiera demasiado espacio vacío.
Referencia: https://assetstore.unity.com/packages/3d/environments/wooden-house-free-low-poly-270889

**Casas**

<img width="277" height="196" alt="image" src="https://github.com/user-attachments/assets/18495d99-91ff-42bc-a6d2-f64b2deec494" />

## 3. Diseño del curso del juego

El recorrido por el que se desplaza el jugador tiene una estructura cíclica, de manera que, al llegar al final del mapa sin haber recolectado todos los objetivos disponibles, este vuelve a comenzar el recorrido. Se utilizaron guías de color verde en el suelo para indicar la dirección que debe seguir el jugador. Los bordes del mapa se diseñaron elevando el terreno a una altura que impide que el jugador pueda saltarlos, manteniéndolo dentro del área de juego. Además, se incorporaron plataformas elevadas distribuidas de forma circular, con el propósito de ofrecer diferentes oportunidades de *plataformeo* y añadir un nivel de desafío mediante saltos entre plataformas, donde también pueden encontrarse objetivos para recolectar.

**Mapa cíclico (vista superior)**

<img width="851" height="424" alt="image" src="https://github.com/user-attachments/assets/ec6ceaf5-6e58-4084-a2d3-babc03a5b80e" />

**Plataforma de desafío de salto (posible ubicación de un objetivo)**

<img width="1313" height="463" alt="image" src="https://github.com/user-attachments/assets/4c35965e-5c47-4234-8ff7-459aa4c777f7" />

## 4. Código

**Codigo del Jugador**

Para el jugador el codigo de movimento horizontal de la camara y el movimeinto del jugador fueron similares a lo visto en clase. en cuanto al movimiento vertical de la camara se decidio que la camara misma rotaria verticalmente mientras que el modelo del jugador se encarga de la rotacion horizontal. El codigo de brinco es similar a el challenge 3 excepto por el cooldown que se le dio al brinco para evitar ciertas cosas en el mapa. 

**Posiciones de items**

Para las posiciones de los items  que se recolectan se creo un ItemPlacer y las posiciones posibles se le asignaron como children. Luego se añadieron a una lista y se escogieron al azar de esa lista posiciones y se colocó un preset del item  en esa posicion.

**codigo de los items**

Para los items simplemente se hizo codigo para enviarle el puntaje asignado a los items y eliminar el item recolectado cuando el jugador le pasa por encima.

**codigo para game manager**

El codigo del game manager se encarga de decidir si el jugador gana o pierde. si consigues todos los objetos posibles ganas. Si se acaba el tiempo pierdes. El game manager tambien se encarga de calcular el puntaje total y el tiempo. 

**codigo para el canvas**

El texto de tiempo y score tiene un codigo simple que agarra los valores de los otros scripts para enseñarselos al jugador.

## 5. Experiencia obtenida

**Christopher Rodríguez Hernández:** Esta fue mi primera experiencia asumiendo el rol de diseñador de niveles, por lo que fue un proceso novedoso y una experiencia que disfruté. Me gustó tener la oportunidad de pensar en cómo construir el mapa y diseñarlo tomando en cuenta la experiencia de un posible jugador. Además, encontré un reto particular al considerar las alturas y las distancias entre las plataformas, ya que era importante crear un nivel que fuera desafiante, pero que también resultara manejable para otros jugadores. En general, fue una experiencia interesante que me permitió apreciar mejor el proceso de diseño de videojuegos y la planificación que requiere.

**Pablo Alexander Muñoz López:** Diseñar las mecanicas del jugador teniendo en cuenta que debe se ser capaz de completar todos  los brincos sin que pase por areas que no deberia fue interesante. Lo mas complicado fue jugar on los valores de las variables hasta que  llegaran a un punto satisfactorio. Fue divertido averiguar una forma de colocar objetos al azar a travez del mapa aprobechando el diseño del mapa.
