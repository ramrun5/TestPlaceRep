using System.Runtime.InteropServices.WindowsRuntime;
using Mono.Cecil;
using UnityEngine;

public class TestScript : MonoBehaviour
{

    public int yepThatsAVariable = 1;
    int[] yepThatsAnArray = new int[5];

    void Start()
    {
        if (yepThatsAVariable == 1) //Om vår variabel motsvarar 1, (vilket den gör på start) printa "Hello World!".
            print("Hello World!");
    }

    
    void Update()
    {
        foreach (int i in yepThatsAnArray)
        {
            print("Goodbye World.");
        }
    }

   void dataTypOchFunktion()
   {
      
   }

}
