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
    public GameObject winMusic;

    int[] used = new int[5];

    int coin,diamond;
    public TextMeshProUGUI cointxt , diamondtxt;

    void Start()
    {
        coin = PlayerPrefs.GetInt("Coin");
        diamond = PlayerPrefs.GetInt("Diamond");
        for (int i = 0; i < used.Length; i++)
        {
            used[i] = PlayerPrefs.GetInt("code" + i);
        }
    }

    public void check()
    {
        string QrCode = inputField.text;
        inputField.text = "";

        if (QrCode == code1 && used[0] == 0)
        {
            winMusic.GetComponent<AudioSource>().Play();
            PlayerPrefs.SetInt("code0", 1);
            used[0] = 1;

            coin += 500;
            PlayerPrefs.SetInt("Coin", coin);
            cointxt.text = coin.ToString();

        }
        else if (QrCode == code2 && used[1] == 0)
        {
            winMusic.GetComponent<AudioSource>().Play();
            PlayerPrefs.SetInt("code1", 1);
            used[1] = 1;

            diamond += 20;
            PlayerPrefs.SetInt("Coin", diamond);
            diamondtxt.text = diamond.ToString();

        }
        else if (QrCode == code3 && used[2] == 0)
        {
            winMusic.GetComponent<AudioSource>().Play();
            PlayerPrefs.SetInt("code2", 1);
            used[2] = 1;

            coin += 200;
            PlayerPrefs.SetInt("Coin", coin);
            cointxt.text = coin.ToString();
        }
        else if (QrCode == code4 && used[3] == 0)
        {
            winMusic.GetComponent<AudioSource>().Play();
            PlayerPrefs.SetInt("code3", 1);
            used[3] = 1;

            diamond += 10;
            coin += 300;
            PlayerPrefs.SetInt("Coin", diamond);
            diamondtxt.text = diamond.ToString();
            PlayerPrefs.SetInt("Coin", coin);
            cointxt.text = coin.ToString();
        }
        else if (QrCode == code5 && used[4] == 0)
        {
            winMusic.GetComponent<AudioSource>().Play();
            PlayerPrefs.SetInt("code4", 1);
            used[4] = 1;

            diamond += 10;
            PlayerPrefs.SetInt("Coin", diamond);
            diamondtxt.text = diamond.ToString();

        }    
    }

}
