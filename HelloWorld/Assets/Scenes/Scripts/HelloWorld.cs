using System.Collections;// referencing the system code more specifically a subset collections 
using System.Collections.Generic;//to also reference this subset of collections GEneric 
using UnityEngine;// using the Unity engine reference code 



public class HelloWorld : MonoBehaviour // define a class which is HelloWorld, Public can be accessed outside this class, and MonoBehavior which is a component which needs to be reference 
{
    //start is called before the first frame update and begins the program 
    void Start()
    {//start of void 
        Debug.Log("Hello World"); //Log is apart of Debug class and parenthesis send in the info which is hello world. 
    }//end of void 

    //update is called once per frame 
    void Update()
    {
 
    }
}
