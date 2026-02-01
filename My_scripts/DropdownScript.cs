using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;

public class DropdownScript : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    private string county_index_list = "../Country_Index.txt";  // reference tothe indexlist

    private CM_Change_Trigger CMTScript;

    public Canvas CountryManager;       
    public TMP_Text Label;
    private GameObject Display;

    public GameObject parentObject;
    public GameObject GraphComm;

    int lastIndex;
    string lastName;
    string[] lines;

    void Start()
    {
        CMTScript = CountryManager.GetComponent<CM_Change_Trigger>();

        LoadDropdownOptions();
    }


    void LoadDropdownOptions()
    {
        // Parent Object is CanvasCountrys
        if (parentObject != null)
        {
            // Create a dictionary to store dropdown options and their countryIDs
            Dictionary<string, int> optionsWithIDs = new Dictionary<string, int>();

            // Add each child GameObject's name (after "Country_") and countryID to the dictionary
            foreach (Transform child in parentObject.transform)
            {
                // Get the name and remove "Country_"
                string countryName = child.gameObject.name.StartsWith("Country_") ? child.gameObject.name.Substring("Country_".Length) : child.gameObject.name;

                // Get the countryID
                int countryID = child.GetComponent<Color_Change_Country>().countryID;

                optionsWithIDs.Add(countryName, countryID);
            }

            // Populate the dropdown with options
            dropdown.ClearOptions();
            dropdown.AddOptions(new List<string>(optionsWithIDs.Keys));

            // Listener for the dropdown
            dropdown.onValueChanged.AddListener(delegate
            {
                OnDropdownValueChanged(optionsWithIDs[dropdown.options[dropdown.value].text]);
            });

        }
        else
        {
            Debug.LogError("Parent object not found.");
        }

    }

    // Function that calls the CountryManager if some option is selected
    // index is country index or the place in the list
    void OnDropdownValueChanged(int countryID)
    {
        // Save the name and the index so it can be
        lastIndex = countryID;

        // Call the function with the selected option
        CMTScript.ChildrenValues(countryID);

        // Change current Graph
        GraphComm.GetComponent<Graph_Controller>().GraphUpdate();
    }

    // Getting selected country index
    public int LIndex()
    {
        return lastIndex;
    }

    //Getting selected countrys name
    public string LName()
    {
        string ret = Label.text;

        return ret;
    }

    // ChangeDisplay() changes the country display based on the current Country
    // obsolete function
    public void ChangeDisplay()
    {
        Debug.Log("Started Display Change");
        GameObject CurrentCountry = GameObject.Find("Country_"+Label.text);
        Debug.Log("Change Display to: " + "Country_"+Label.text);

        Sprite newSprite = CurrentCountry.GetComponent<SpriteRenderer>().sprite;

        Debug.Log("Found Sprite: "+newSprite);
        Display.GetComponent<SpriteRenderer>().sprite = newSprite;
    }
}

