using UnityEngine;
using TMPro;
using UnityEngine.UI; // Krävs för Button och Image
using System.Reflection;

public class DiceManager : MonoBehaviour
{
    [Header("UI Referenser")]
    public TextMeshProUGUI[] diceTexts; // Dra in dina 5 Text-objekt här
    public Button[] diceButtons;       // Dra in dina 5 Knapp-objekt här

    [SerializeField] int diceButtonsCount = 3;
    private int[] currentRolls = new int[5];
    [SerializeField] public bool[] isHeld = new bool[5];

    public void OnRollDiceClick()
    {
        if (diceButtonsCount <= 0)
        {
            Debug.Log("Du har inga kast kvar!");
            return;
        }
        for (int i = 0; i < 5; i++)
        {
            // Slå bara om tärningen inte är "stoppad" (held)
            if (!isHeld[i])
            {
                currentRolls[i] = Random.Range(1, 7);
                diceTexts[i].text = currentRolls[i].ToString();
            }
        }
        diceButtonsCount--;
    }
    // Denna metod körs när man klickar på tärnings-knappen
    public void ToggleHold(int index)
    {
        // Växla mellan true/false
        isHeld[index] = !isHeld[index];

        // Ändra färg på knappen för att visa att den är vald
        if (isHeld[index])
        {
            diceButtons[index].GetComponent<Image>().color = Color.gray; // Markerad
        }
        else
        {
            diceButtons[index].GetComponent<Image>().color = Color.white; // Avmarkerad
        }
    }

    public void ResetGame()
    {
        diceButtonsCount = 3;
        for (int i = 0; i < 5; i++)
        {
            isHeld[i] = false;
            currentRolls[i] = 0;
            diceTexts[i].text = "0";    
            diceButtons[i].GetComponent<Image>().color = Color.white; // Återställ färg
        }
    }
}