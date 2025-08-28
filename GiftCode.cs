using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GiftCode : MonoBehaviour
{
    string code1 = "welcomeCoup";
    string code2 = "COUP#21X";
    string code3 = "Bank3@LIE";
    string code4 = "Hogwards#studio";
    string code5 = "ASS4$SIN";

    public TMP_InputField inputField;

    int[] used = new int[5];

    void Start()
    {
        for (int i = 0; i < used.Length; i++)
        {
            used[i] = PlayerPrefs.GetInt("code" + i);
        }
    }

    public void check()
    {
        string QrCode = inputField.text;
        inputField.text = "";
        print(QrCode);
        if (QrCode == code1 && used[0] == 0)
        {
            PlayerPrefs.SetInt("code0", 1);
            used[0] = 1;
             
        }
        else if (QrCode == code2 && used[1] == 0)
        {
            PlayerPrefs.SetInt("code1", 1);
            used[1] = 1;

        }
        else if (QrCode == code3 && used[2] == 0)
        {
            PlayerPrefs.SetInt("code2", 1);
            used[2] = 1;
        }
        else if (QrCode == code4 && used[3] == 0)
        {
            PlayerPrefs.SetInt("code3", 1);
            used[3] = 1;
        }
        else if (QrCode == code5 && used[4] == 0)
        {
            PlayerPrefs.SetInt("code4", 1);
            used[4] = 1;
        }    
    }

}
