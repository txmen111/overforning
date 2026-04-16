using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DieOne : MonoBehaviour
    

{
    bool roll = false;
    void Start()
    {
        Debug.Log(Dierolling());
    }

    public void Update()
    {
        if (roll == true)
        {
            Debug.Log(Dierolling());
        }
    }
    public void Roll()
    {
        roll = true;
    }

    public int Dierolling()
    {
        System.Random die1 = new System.Random();
        int roll1 = die1.Next(1, 7);
        roll = false;
        return roll1;
    }
}
