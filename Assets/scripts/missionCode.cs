using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class missionCode : MonoBehaviour
{
    public GameObject package;
    public GameObject enemy;
    private float timer = 3f;
    public TMP_Text missionCompleteText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        missionCompleteText.gameObject.SetActive(false);
    }


        private 
        
        
        
    

    // Update is called once per frame
    void Update()
    {
        if (global.mission == 1 && global.inMission == true)
        {
            
            if (global.spawnedStuffOne == false)
            {
                timer = 3f;
                Instantiate(package, new Vector3(-29.3f,-0.36f,208.1f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-36.09f, -0.26f, 203.96f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-27.384f, -0.26f, 209.22f), Quaternion.identity);
                global.objective = new Vector3(-29.3f, -0.36f, 208.1f);
                global.spawnedStuffOne = true;
            }

            if (global.pickedUpPackage == true)
            {
                global.objective = new Vector3(-51.46f, 1.82f, 42.43f);
            }

            if (global.deliveredPackage == true)
            {
                
                
                missionCompleteText.gameObject.SetActive(true);
                timer -= 1f * Time.deltaTime;
                if (timer <= 0)
                {
                    missionCompleteText.gameObject.SetActive(false);
                    global.inMission = false;
                }
            }
        }
        else if (global.inMission == false)
        {
            global.objective = new Vector3(356.007f, 0.54f, 128.2596f);
        }
    }
}
