using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;


public class SliderScripts : MonoBehaviour, IEndDragHandler
{
    public Slider slider;                       // Sliderreference
    public CM_Change_Trigger changeTrigger;     // Countrymanager reference
    public TextMeshProUGUI sliderText;          // Slider value display
    public Play_Button_Script PBScript;         // play/pause script
    public GameObject Table;                    // reference for table

    private bool sliderReleased = false;        // this flag tracks if the slider is held


    private void Start()
    {
        // adding listener to track value changes from the slider
        slider.onValueChanged.AddListener(delegate { SliderValueChanged(); });

        slider.onValueChanged.AddListener((v) =>
        {
            Table.GetComponent<Table_Manager>().ChangeData((int)v);
            sliderText.text = v.ToString("0");
        });
    }

    // SliderValueChanged() changes values if the Button is dropped
    private void SliderValueChanged()
    {
        // value == 1f represents dhe button being dropped for the first time
        if (!sliderReleased && slider.value == 1f)
        {
            sliderReleased = true;
        }
        // value < 1f represents the next new press
        else if (sliderReleased && slider.value < 1f)
        {
            sliderReleased = false;
        }
    }

    //obsolete function; ChangechildrenColors does everything itself
    //Changed for efficency
    private void OnSliderReleased(int value)
    {
        changeTrigger.ChangeChildrenColors(value);
        
        if(Table)
        {Table.GetComponent<Table_Manager>().ChangeData(value);}
    }
    
    // OnEndDrag() prints the current value once the slider is released
    public void OnEndDrag(PointerEventData eventData)
    {
        // Get the current value of the slider
        float sliderValue = slider.value;
        int nVal = (int) sliderValue;

        // Check if the manager GameObject is assigned
        if (changeTrigger != null)
        {             
            //if Slider was realeased we can trigger an Update
            PBScript.UpdateCurrentNumber(nVal);
            changeTrigger.ChangeChildrenColors(nVal);

            // Triggers a change in the table based on the current value
            if(Table)
            {Table.GetComponent<Table_Manager>().ChangeData(nVal);}
        }
        else
        {
            Debug.LogError("CM_Change_Trigger GameObject is not assigned to the SliderScripts!");
        }
    }
}

