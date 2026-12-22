using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class missionCode : MonoBehaviour
{
    public GameObject package;
    public GameObject enemy;

    public GameObject Dude;

    public GameObject health;

    public GameObject sportsCar;

    public GameObject normalCar;

    public GameObject packDrop;

    public GameObject carDrop;

    public RawImage radioIcon;

    private float timer = 3f;
    public TMP_Text missionCompleteText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        missionCompleteText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (global.mission == 1 && global.inMission == true)
        {

            if (global.spawnedStuffOne == false)
            {
                timer = 3f;
                Instantiate(package, new Vector3(-29.3f, -0.36f, 208.1f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-36.09f, -0.26f, 203.96f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-27.384f, -0.26f, 209.22f), Quaternion.identity);
                global.objective = new Vector3(-29.3f, -0.36f, 208.1f);
                global.spawnedStuffOne = true;
            }

            if (global.pickedUpPackage == true)
            {
                global.objective = new Vector3(-51.46f, 1.82f, 42.43f);
                packDrop.SetActive(true);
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
        else if (global.mission == 3 && global.inMission == true)
        {
            if (global.spawnedOne == false)
            {
                timer = 3f;
                Instantiate(enemy, new Vector3(-88.80276f, -0.2f, 5.484969f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-96.34723f, -0.2f, 2.442816f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-94.19215f, -0.2f, -6.896474f), Quaternion.identity);
                Instantiate(package, new Vector3(-91.7411f, -0.2f, -0.7260019f), Quaternion.identity);
                Instantiate(health, new Vector3(-79.60477f, -0.2f, -6.322452f), Quaternion.identity);
                Instantiate(health, new Vector3(-79.92629f, -0.2f, 7.482558f), Quaternion.identity);
                Instantiate(health, new Vector3(-104.3191f, -0.2f, 8.652898f), Quaternion.identity);
                global.objective = new Vector3(-91.7411f, -0.2f, -0.7260019f);
                global.spawnedOne = true;
            }
            if (global.pickedUpPackageTwo == true)
            {
                radioIcon.gameObject.SetActive(true);
                Instantiate(sportsCar, new Vector3(-260.0827f, 0.08520406f, 96.5046f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-254.0966f, -0.2f, 95.83268f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-258.9186f, -0.2f, 106.68f), Quaternion.identity);
                Instantiate(enemy, new Vector3(-255.2298f, -0.2f, 113.5832f), Quaternion.identity);
                Instantiate(health, new Vector3(-259.5224f, -0.2f, 111.0608f), Quaternion.identity);
                Instantiate(health, new Vector3(-246.1526f, -0.2f, 95.60738f), Quaternion.identity);
                Instantiate(health, new Vector3(-246.4011f, -0.2f, 113.3918f), Quaternion.identity);
                global.objective = new Vector3(-260.0827f, 0.08520406f, 96.5046f);
                radioIcon.gameObject.SetActive(false);
                global.pickedUpPackageTwo = false;
            }
            if (global.pickedUpCar == true)
            {
                carDrop.SetActive(true);
                global.objective = new Vector3(358f, 1.82f, 110f);
            }
            if (global.deliveredCar == true)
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
            packDrop.SetActive(false);
            carDrop.SetActive(false);
            //mission 1

            global.spawnedStuffOne = false;
            global.pickedUpPackage = false;

            global.deliveredPackage = false;

            //mission 2

            global.DudesKilled = 0;

            //mission3
            global.pickedUpPackageTwo = false;

            global.pickedUpCar = false;

            global.deliveredCar = false;

            global.spawnedOne = false;

            global.spawnedTwo = false;
            global.objective = new Vector3(356.007f, 0.54f, 128.2596f);
        }
    }
}
