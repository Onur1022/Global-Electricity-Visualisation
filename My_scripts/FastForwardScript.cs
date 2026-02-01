using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FastForwardScript : MonoBehaviour
{
    public Button ffButton;
    public TextMeshProUGUI buttonText;
    public Play_Button_Script PBScript;
    private bool isPlaying = false;

    // Start is called before the first frame update
    void Start()
    {
        ffButton.onClick.AddListener(TogglePlayPause);
    }

    // Update is called once per frame
    void TogglePlayPause()
    {
        if (isPlaying)
        {
            PBScript.UpdateffClicked();
            buttonText.text = "x1.0";

        }
        else
        {
            PBScript.UpdateffClicked();
            buttonText.text = "x5.0";
        }

        // Toggle the flag only if starting a new coroutine
        isPlaying = !isPlaying;
    }
}
