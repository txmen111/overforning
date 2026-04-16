using System;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int[] rolls = Dierolling();

        Array.Sort(rolls);

        for (int i = 0; i < 5; i++)
        {
           Debug.Log("Roll " + (i + 1) + ": " + rolls[i]);
        }
    }

    int[] Dierolling()
    {
        int[] valuecount = new int[5];
        System.Random die = new System.Random();
        for (int i = 0; i < 5; i++)
        {
            valuecount[i] = die.Next(1, 7);
        }
        return valuecount;
    }
    }
