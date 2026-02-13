using UnityEngine;
using UnityEngine.UIElements;

public class EventHandler : MonoBehaviour
{
    [SerializeField]
    GameObject creditsPage;

    [SerializeField]
    Texture2D backgroundImage;

    VisualElement panel;


    int monster = 90;
    float fish = 60;
    float textocajas = 20;


    void OnEnable()
    {
        Button playButton = GetComponent<UIDocument>().rootVisualElement.Q("NuevaPartida") as Button;
        playButton.clicked += StartGame;

        Button continueButton = GetComponent<UIDocument>().rootVisualElement.Q("ContinuarPartida") as Button;
        continueButton.clicked += ContinueGame;

        Button configurationButton = GetComponent<UIDocument>().rootVisualElement.Q("Configuracion") as Button;
        configurationButton.clicked += GameConfiguration;

        Button creditsButton = GetComponent<UIDocument>().rootVisualElement.Q("Creditos") as Button;
        creditsButton.clicked += ChangePage;

        Button quitButton = GetComponent<UIDocument>().rootVisualElement.Q("Salir") as Button;
        quitButton.clicked += QuitGame;

        Button soundButton = GetComponent<UIDocument>().rootVisualElement.Q("Sonido") as Button;
        soundButton.clicked += ChangeSound;

        Button accessibilityButton = GetComponent<UIDocument>().rootVisualElement.Q("Accesibilidad") as Button;
        accessibilityButton.clicked += ChangeAccessibility;

        Toggle toggle = GetComponent<UIDocument>().rootVisualElement.Q("Toggle") as Toggle;
        toggle.RegisterValueChangedCallback(ChangeContrast);

        Button moreButton = GetComponent<UIDocument>().rootVisualElement.Q("MayorTamano") as Button;
        moreButton.clicked += IncreaseFont;

        Button lessButton = GetComponent<UIDocument>().rootVisualElement.Q("MenorTamano") as Button;
        lessButton.clicked += ReduceFont;
    }

    void StartGame()
    {
        gameObject.SetActive(false);
    }

    void ChangePage()
    {
        gameObject.SetActive(false);
        creditsPage.SetActive(true);
    }

    void ContinueGame()
    {
        //gameObject.SetActive(false);
        Debug.Log("Hay una partida guardada para continuar");
    }

    void GameConfiguration()
    {
        //gameObject.SetActive(false);
        Debug.Log("Un momento, abriendo la página de configuración...");
    }

    void ChangeAccessibility()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        panel = root.Q<VisualElement>("VentanaAccesibilidad");

        if (panel.style.visibility == Visibility.Hidden)
        {
            VisualElement display = GetComponent<UIDocument>().rootVisualElement.Q("VentanaAccesibilidad");
            display.style.visibility = Visibility.Visible;
        }
        else
        {
            VisualElement display = GetComponent<UIDocument>().rootVisualElement.Q("VentanaAccesibilidad");
            display.style.visibility = Visibility.Hidden;
        }
    }

    void ChangeSound()
    {
        Debug.Log("Has activado/desactivado el sonido");
    }

    void IncreaseFont()
    {
        GetComponent<UIDocument>().rootVisualElement.Query<Button>();
        GetComponent<UIDocument>().rootVisualElement.Query<Button>().Where(b => b.ClassListContains("boton"));
        var buttonsToResize = GetComponent<UIDocument>().rootVisualElement.Query<Button>().Where(b => b.ClassListContains("boton")).ToList();

        if (monster < 96 && textocajas < 28)
        {
            VisualElement titlemonster = GetComponent<UIDocument>().rootVisualElement.Q("TituloMonster");
            titlemonster.style.fontSize = monster + 3;

            VisualElement titlefish = GetComponent<UIDocument>().rootVisualElement.Q("TituloFish");
            titlefish.style.fontSize = fish + 3;

            VisualElement newgame = GetComponent<UIDocument>().rootVisualElement.Q("NuevaPartida");
            newgame.style.fontSize = textocajas++;

            VisualElement continuegame = GetComponent<UIDocument>().rootVisualElement.Q("ContinuarPartida");
            continuegame.style.fontSize = textocajas++;

            VisualElement configurationgame = GetComponent<UIDocument>().rootVisualElement.Q("Configuracion");
            configurationgame.style.fontSize = textocajas++;

            VisualElement creditsgame = GetComponent<UIDocument>().rootVisualElement.Q("Creditos");
            creditsgame.style.fontSize = textocajas++;

            VisualElement quitgame = GetComponent<UIDocument>().rootVisualElement.Q("Salir");
            quitgame.style.fontSize = textocajas++;


        }

    }

    void ReduceFont()
    {
        
        if (monster > 84 && textocajas > 12)
        {
            VisualElement titlemonster = GetComponent<UIDocument>().rootVisualElement.Q("TituloMonster");
            titlemonster.style.fontSize = monster - 3;

            VisualElement titlefish = GetComponent<UIDocument>().rootVisualElement.Q("TituloFish");
            titlefish.style.fontSize = fish - 3;

            VisualElement newgame = GetComponent<UIDocument>().rootVisualElement.Q("NuevaPartida");
            newgame.style.fontSize = textocajas--;

            VisualElement continuegame = GetComponent<UIDocument>().rootVisualElement.Q("ContinuarPartida");
            continuegame.style.fontSize = textocajas--;

            VisualElement configurationgame = GetComponent<UIDocument>().rootVisualElement.Q("Configuracion");
            configurationgame.style.fontSize = textocajas--;

            VisualElement creditsgame = GetComponent<UIDocument>().rootVisualElement.Q("Creditos");
            creditsgame.style.fontSize = textocajas--;

            VisualElement quitgame = GetComponent<UIDocument>().rootVisualElement.Q("Salir");
            quitgame.style.fontSize = textocajas--;

        }

    }
    
    void ChangeContrast(ChangeEvent<bool> evt)
    {
        if (evt.newValue)
        {
            VisualElement background = GetComponent<UIDocument>().rootVisualElement.Q("Background");
            background.style.backgroundImage = null;
            background.style.backgroundColor = Color.black;
        }
        else
        {
            VisualElement background = GetComponent<UIDocument>().rootVisualElement.Q("Background");
            background.style.backgroundImage = new StyleBackground(backgroundImage);
        }
    }

    void QuitGame()
    {
        
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

}
