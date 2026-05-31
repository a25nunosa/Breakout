using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{

    
    // Referencia al texto para mostrar la puntuación en la interfaz
    public static int Score { get; private set; } = 0; 
    public static int Lives { get; private set; } = 3;
    public static int[] totalBricks = new int[] {0, 28, 28};



    // Referencia al texto para mostrar la puntuación en la interfaz
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] int lives; 
    [SerializeField] TextMeshProUGUI txtlives; 


    public static void Updatelives()
    {
        Lives--;
    }

        // Método para actualizar la puntuación
    public static void UpdateScore(int points)
    {
        Score += points;
    }

    public static void ResetGame()
{
    Score = 0;

    Lives = 3;

    SceneManager.LoadScene(0);
}

    //Engádese a referencia ao GameManager ao inicio

    
}