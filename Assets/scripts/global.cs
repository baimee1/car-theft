using UnityEngine;

public static class global
{
    public static float playerSpd = 0;

    
    public static bool inMission = false;
    public static Vector3 objective = new Vector3(356.007f,0.54f,128.2596f);
    public static Vector3 playerLoc = new Vector3(0f,0f,0f);

    public static bool readingText = false;

    public static int mission = 0;

    //mission 1

    public static bool spawnedStuffOne = false;
    public static bool pickedUpPackage = false;

    public static bool deliveredPackage = false;

    //mission 2

    public static int DudesKilled = 0;


    //mission 3

    public static bool pickedUpPackageTwo = false;

    public static bool pickedUpCar = false;

    public static bool deliveredCar = false;

    public static bool spawnedOne = false;

    public static bool spawnedTwo = false;
}
