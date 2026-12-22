
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class phonebox : MonoBehaviour
{
    private bool playerClose = false;
    private bool wordsActive = false;

    public TMP_Text textStuff;
    public RawImage textBox;

    private string[] words = {"pick up the package","then come back"};

    private string[] wordsTwo = { "three dudeds", "eliminate them", "pls" };

    private string[] wordsThree = { "package", "car", "bring" };

    private int index = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerClose = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerClose = false;
        }
    }

    void Start()
    {
        textBox.gameObject.SetActive(false);
        textStuff.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerClose == true && wordsActive == false && global.inMission == false)
        {
            wordsActive = true;
            global.inMission = true;
            global.readingText = true;

            index = 0;
            global.mission += 1;
            if (global.mission >= 4)
            {
                global.mission = 1;
            }

            textBox.gameObject.SetActive(true);
            textStuff.gameObject.SetActive(true);

            if (global.mission == 1)
            {
                textStuff.text = words[index];
            }
            if (global.mission == 2)
            {
                textStuff.text = wordsTwo[index];
            }
            if (global.mission == 3)
            {
                textStuff.text = wordsThree[index];
            }
        }

        if (global.mission == 1)
        {
            if (wordsActive == true && Input.GetKeyDown(KeyCode.Space))
            {
                index += 1;

                if (index >= words.Length)
                {

                    wordsActive = false;
                    global.readingText = false;

                    textBox.gameObject.SetActive(false);
                    textStuff.gameObject.SetActive(false);
                }
                else
                {
                    textStuff.text = words[index];
                }
            }
        }
        if (global.mission == 2)
        {
            if (wordsActive == true && Input.GetKeyDown(KeyCode.Space))
            {
                index += 1;

                if (index >= wordsTwo.Length)
                {

                    wordsActive = false;
                    global.readingText = false;

                    textBox.gameObject.SetActive(false);
                    textStuff.gameObject.SetActive(false);
                }
                else
                {
                    textStuff.text = wordsTwo[index];
                }
            }
        }
        if (global.mission == 3)
        {
            if (wordsActive == true && Input.GetKeyDown(KeyCode.Space))
            {
                index += 1;

                if (index >= wordsThree.Length)
                {

                    wordsActive = false;
                    global.readingText = false;

                    textBox.gameObject.SetActive(false);
                    textStuff.gameObject.SetActive(false);
                }
                else
                {
                    textStuff.text = wordsThree[index];
                }
            }
        }
    }
}
