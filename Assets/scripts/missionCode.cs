using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class missionCode : MonoBehaviour
{
    public GameObject package;
    public GameObject enemy;

    public GameObject Dude;

    public GameObject health;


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
        else if (global.mission == 2 && global.inMission == true)
        {
            if (global.DudesKilled == 0)
            {
                timer = 3f;
                Instantiate(Dude, new Vector3(33.59781f, -0.1999999f, 2.745315f), Quaternion.identity);
                Instantiate(enemy, new Vector3(41.54299f, -0.1999999f, 1.479845f), Quaternion.identity);
                Instantiate(enemy, new Vector3(35.10704f, -0.1999999f, 11.09f), Quaternion.identity);
                Instantiate(health, new Vector3(59.68045f, -0.2000011f, 12.13496f), Quaternion.identity);
                Instantiate(health, new Vector3(42.61263f, -0.2000011f, 21.70481f), Quaternion.identity);
                global.objective = new Vector3(33.59781f, -0.1999999f, 2.745315f);
                global.DudesKilled += 1;
            }
            if (global.DudesKilled == 2)
            {
                timer = 3f;
                Instantiate(Dude, new Vector3(-339.547f, -0.1999999f, 354.0686f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-337.2395f, -0.1999999f, 347.1254f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-337.2886f, -0.1999999f, 359.5824f), Quaternion.identity);
                Instantiate(health, new Vector3(-336.803f, -0.2000011f, 333.9986f), Quaternion.identity);
                Instantiate(health, new Vector3(-336.7075f, -0.2000011f, 367.9179f), Quaternion.identity);
                global.objective = new Vector3(-339.547f, -0.1999999f, 354.0686f);
                global.DudesKilled += 1;
            }
            if (global.DudesKilled == 4)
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
