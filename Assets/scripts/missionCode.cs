using UnityEngine;

public class missionCode : MonoBehaviour
{
    public GameObject package;
    public GameObject enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (global.mission == 1 && global.inMission == true)
        {
            if (global.spawnedStuffOne == false)
            {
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
                global.inMission = false;
            }
        }
    }
}
