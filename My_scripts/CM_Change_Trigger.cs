using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CM_Change_Trigger : MonoBehaviour
{
    // list of all country object scripts
    private List<Color_Change_Country> childrenScripts = new List<Color_Change_Country>();

    private GameObject CSV_Script;              // reference to the datamanager
    private CSV_Reader_Script CSVScript;        // datamanager script
    
    private string currentMode;                 // string should be changable but not public to ensure correct changes
    private int lastYear;                       // stores the last transfered year value

    //Text fields for the scala
    public TextMeshProUGUI MaxText;
    public TextMeshProUGUI MinText;
    public TextMeshProUGUI MidText;


    private void Start()
    {
        // collect all spriterendererfrom children
        Color_Change_Country[] children = GetComponentsInChildren<Color_Change_Country>();
        childrenScripts.AddRange(children);

        // assing CSV references
        CSV_Script = GameObject.Find("CSVReader");
        CSVScript = CSV_Script.GetComponent<CSV_Reader_Script>();

        // ensure safe startup with set data
        currentMode = "net generation";
        lastYear = 1980;
    }


    // ChangeMode() allows for mode change
    public void ChangeMode(string mode)
    {
        currentMode = mode;
    }

    // ChangeChildrenColors() triggers a color change for all countries
    public void ChangeChildrenColors(int year)
    {
        //saving the inputted year
        lastYear = year;

        //calling min max at this point for effeciency
        var result = CSVScript.MinMaxVal(currentMode, year);

        // Access the individual values
        float min = result.Item1;
        float max = result.Item2;

        // Calculates and shows the values of max min mid in heatscale
        MaxText.text = max.ToString("0");
        MinText.text = min.ToString("0");

        if (min < 0)
        {
            float mid = (max + min) / 2;
            MidText.text = mid.ToString("0");
        }
        else {
            
            float mid = (max - min) / 2;
            MidText.text = mid.ToString("0");

        }
        

        // initialising color change
        foreach (Color_Change_Country childScript in childrenScripts)
        {
            childScript.ChangeColor(year, currentMode, min, max);
        }
    }

    // ChangeChildrenColorsFromMode() initializes a color update after a mode change
    public void ChangeChildrenColorsFromMode()
    {
        ChangeChildrenColors(lastYear);
    }

    // ChildrenValues() controls children with the index and then run the function in them that gives the values to the graph
    // Index is country index
    // obsolete funtion
    public void ChildrenValues(int index) {

        foreach (Color_Change_Country childScript in childrenScripts)
        {
            if (index == childScript.countryID) 
            {
                childScript.GetAllValues();
            } 
        }
    }
}
