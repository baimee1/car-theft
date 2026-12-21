using UnityEngine;

public class dudeScript : MonoBehaviour
{
    private GameObject target;
    private GameObject bulletObj;
    private Transform firePoint;
    private GameObject enemy;

    public int hp = 10;

    private float timer = 0.75f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player"); //find player
        bulletObj = GameObject.FindGameObjectWithTag("bullet"); //find bullet
        enemy = this.gameObject;
        firePoint = enemy.transform.Find("firePoint");
    }


    void Shoot()
    {
        GameObject spawnedBullet = Instantiate(bulletObj, firePoint.position, firePoint.rotation);

        spawnedBullet.GetComponent<bullet>().SetOwner(transform);
        spawnedBullet.GetComponent<bullet>().speed = 35f;
    }


    public void takeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Destroy(gameObject);
            global.DudesKilled += 1;
        }

    }
    // Update is called once per frame
    void Update()
    {

        transform.LookAt(target.transform); //unity discussion board is better than reddit for finding stuff 
        timer -= 0.5f * Time.deltaTime;

        if (timer <= 0f)
        {
            Shoot();
            timer = 1f;

        }
        if (global.inMission == false)
        {
            Destroy(gameObject);
        }

    }
}

