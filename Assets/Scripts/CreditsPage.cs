using UnityEngine;
using UnityEngine.UIElements;

public class CreditsPage : MonoBehaviour
{
    [SerializeField]
    GameObject menuPage;
    void OnEnable()
    {
        Button backButton = GetComponent<UIDocument>().rootVisualElement.Q("Atras") as Button;
        backButton.clicked += ChangePage;

        Button soundButton = GetComponent<UIDocument>().rootVisualElement.Q("Sonido") as Button;
        soundButton.clicked += ChangeSound;

        Button readButton = GetComponent<UIDocument>().rootVisualElement.Q("Escuchar") as Button;
        readButton.clicked += ReadText;
    }

void ChangePage()
    {
        gameObject.SetActive(false);
        menuPage.SetActive(true);
    }

    void ChangeSound()
    {
        Debug.Log("Has activado/desactivado el sonido");
    }

    void ReadText()
    {
        Debug.Log("Leer en voz alta");
    }


}
