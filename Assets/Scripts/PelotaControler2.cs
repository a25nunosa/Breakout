using UnityEngine;

using System.Collections;
using System.Collections.Generic;

using UnityEngine.SceneManagement;

public class PelotaController2 : MonoBehaviour{
    int sceneId; 

  
        
    
    Rigidbody2D rb; 

    [SerializeField] AudioClip sfxPaddel;  // Sonido al chocar con la pala
    [SerializeField] AudioClip sfxBrick;   // Sonido al chocar con un ladrillo
    [SerializeField] AudioClip sfxWall;    // Sonido al chocar con una pared
    [SerializeField] AudioClip sfxFail;    // Sonido al salir por la pared inferior
    [SerializeField] AudioClip sfxNextLevel;
    [SerializeField] float delay;
    [SerializeField] float force;
     int brickCount;
    //Será serializable para poder acceder a través de Unity
 AudioSource sfx;  // Componente AudioSource
int contadorGolpes = 0;
 [SerializeField] GameObject pala;

 [SerializeField] float fuerzaIncrementada;
        // Estructura donde almacenaremos las etiquetas y la puntuación de cada ladrillo

    Dictionary<string,int> ladrillos = new Dictionary<string, int>(){
    {"Ladrillo-Amarillo", 15},
    {"Ladrillo-Verde", 20},
    {"Ladrillo-Naranja", 10},
    {"Ladrillo-Rojo", 25},
};

    void Start()
    {
        sfx = GetComponent<AudioSource>();
        //Inicializamos la variable RigidBody
        rb = GetComponent<Rigidbody2D>();
        Invoke("LanzarPelota", delay);
        sceneId = SceneManager.GetActiveScene().buildIndex;
    }



    private void LanzarPelota(){

        //Reseteamos posición y velocidad
        transform.position = Vector3.zero; //Accedemos directamente a la posición de la pelota y la reseteamos a la posición (0,0,0) 
        //Para resetear la velocidad debemos acceder al componente RigidBody 
        rb.linearVelocity = Vector2.zero;

        //Obtener una dirección aleatoria en el eje X 
        float dirX, dirY = -1; //En el eje y siempre se desplazará hacia abajo 
        //Queremos un ángulo 45º por lo que tiene que ser el mismo valor en eje X y en eje Y. Como en Y es -1 
        dirX = Random.Range(0,2) == 0 ? -1 : 1;  //Como son enteros son exclusivos 
        Vector2 dir = new Vector2(dirX, dirY);
        dir.Normalize(); //Podemos normalizarlo (no es necesario)

        //Aplicamos una fuerza determinando la dirección y una fuerza 
        rb.AddForce(dir * force, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D other) {

        //Almacenamos la etiqueta que tiene el objto con el que estamos colisionando
        string tag = other.gameObject.tag;

     
        if(tag == "ParedDerecha" || tag == "ParedIzquierda" || tag == "ParedSuperior" || tag == "indestructible" ){
        sfx.clip = sfxWall; 
        sfx.Play();
    }
    if(ladrillos.ContainsKey(tag) && tag != "Ladrillo-Naranja"){
        DestroyBrick(other.gameObject);
    }

        //Comprobamos si la etiqueta es un ladrillo 
        if(ladrillos.ContainsKey(tag)){
            sfx.clip = sfxBrick; 
            sfx.Play();
        }

        else if(tag == "Pala"){

            sfx.clip = sfxPaddel; 
            sfx.Play();
        }
    }

    public void DestroyBrick(GameObject obj){
    sfx.clip = sfxBrick; 
    sfx.Play();
    // Actualizamos la puntuación 
    GameManager.UpdateScore(ladrillos[obj.tag]);
    // Se destruye el objeto
    Destroy(obj);
    // Actualizamos el contador de ladrillos destruidos
    ++brickCount;
    // Comprobamos si hemos alcanzado el máximo de ladrillos. Necesitamos el índice de la escena en la que nos encontramos para saber cuántos ladrillos tenemos. 
     if(brickCount == GameManager.totalBricks[sceneId] - 3){
        // Reproducimos el sonido de transición
        sfx.clip = sfxNextLevel;
        sfx.Play();
        // Detenemos el movimiento de la pelota
        rb.linearVelocity = Vector2.zero;
        // Invocamos el método para pasar a la siguiente escena después de 3 segundos
        Invoke("NextScene", 3);
    }
}





private void OnTriggerEnter2D(Collider2D other) {

    //Se comprueba si el objecto que se está atravesando es la pared inferior
    if(other.tag == "ParedAbajo") {
        // Se actualiza el contador de vidas
        GameManager.Updatelives();

  // Si ya no quedan vidas
  if (GameManager.Lives <= 0)
    {
        //Se detiene el movimiento de la pelota
        rb.linearVelocity = Vector2.zero;
        //Se desactiva la pelota
        gameObject.SetActive(false);
        //Se sale del método para que no se relance
        return;
    }

        // Si aún quedan vidas se vuelve a lanzar la pelota
        Invoke("LanzarPelota", delay);
    }
    //...
    if(other.tag=="Ladrillo-Naranja"){
        //Sumamos puntos
        GameManager.UpdateScore(ladrillos[other.tag]);
         DestroyBrick(other.gameObject);
        //Sonido del ladrillo
        sfx.clip = sfxBrick;
        sfx.Play();
        //Se desactiva el collider para que la pelota no detecte el "Trigger" y no sumar puntos
        other.enabled = false;
    }
}

void NextScene(){
    int nextId = sceneId + 1; 
    if(nextId == SceneManager.sceneCountInBuildSettings){
        nextId = 0;
    }
    SceneManager.LoadScene(nextId);
}



}