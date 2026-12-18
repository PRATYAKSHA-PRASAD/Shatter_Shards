using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartScreenManager : MonoBehaviour
{
    
    public GameObject mainMenuPanel;      
    public GameObject instructionsPanel; 
    public GameObject nameInputPanel;     
    public TMP_InputField nameInputField;
    
    public static string playerName = "Player";
    
    void Start()
    {
        ShowMainMenu();
    }
    

    void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        instructionsPanel.SetActive(false);
        
        nameInputPanel.SetActive(false);
    }
    

    public void ShowInstructions()
    {
        mainMenuPanel.SetActive(false);
        instructionsPanel.SetActive(true);

        nameInputPanel.SetActive(false);
    }
    

    public void BackToMainMenu()
    {
        ShowMainMenu();
    }
    

    public void ShowNameInput()
    {
        mainMenuPanel.SetActive(false);

        instructionsPanel.SetActive(false);
        nameInputPanel.SetActive(true);
    }
    
 
    public void StartGame()
    {
        string name = nameInputField.text;
        
        if (string.IsNullOrEmpty(name))
        {
            playerName = "Player";
        }
        else
        {
            playerName = name;
        }
        
        SceneManager.LoadScene(1); 
    }

}