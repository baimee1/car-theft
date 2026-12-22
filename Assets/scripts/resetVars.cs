using UnityEngine;

public class resetVars : MonoBehaviour
{
 
    //make sure global vars are reset
    void Start() { 

    global.playerSpd = 0;
    global.inMission = false;
    global.objective = new Vector3(356.007f, 0.54f, 128.2596f);
    global.playerLoc = new Vector3(0f, 0f, 0f);

    global.readingText = false;

    global.mission = 2;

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
}


}
