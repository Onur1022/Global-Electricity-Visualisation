using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Play_Button_Script : MonoBehaviour
{
    public Button playButton;
    private bool isPlaying = false;
    private int currentNumber;
    public TextMeshProUGUI sliderText;
    public Slider slider;
    public CM_Change_Trigger countryManagerScript;
    public TextMeshProUGUI buttonText;
    bool ffClicked = false;

    int currentValue = 1980;

    void Start()
    {
        playButton.onClick.AddListener(TogglePlayPause);
    }

    // Starts and stops the playing years
    void TogglePlayPause()
    {
        if (isPlaying)
        {
            StopCoroutine("PlayPause");
            buttonText.text = "Play";
        }
        else
        {
            StartCoroutine("PlayPause");
            buttonText.text = "Pause";
        }

        // Toggle the flag only if starting a new coroutine
        isPlaying = !isPlaying;
    }

    IEnumerator PlayPause()
    {
        // Start from the currentNumber or initialize to some default value
        int Number = currentValue;

        //Increase the year
        for (; ; Number++)
        {

            // Save the current number for later
            currentValue = Number;
            sliderText.text = Number.ToString("0");
            slider.value = Number;
            countryManagerScript.ChangeChildrenColors(Number);

            //Fast forward option
            if (ffClicked == true)
            {
                yield return new WaitForSeconds(0.2f);
            }
            else { yield return new WaitForSeconds(1f); }

            //So our years loop
            if (Number == 2021)
            {
                Number = 1979;
            }
        }


    }

    // Function for other objects to use if needed
    // Updates the current year
    public void UpdateCurrentNumber(int newNumber)
    {
        currentValue = newNumber;
    }

    // FastForward calls this function to speed up the play 
    public void UpdateffClicked()
    {
        ffClicked = !ffClicked;
    }

}