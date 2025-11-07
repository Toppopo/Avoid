using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] float pos1;
    [SerializeField] float pos2;
    [SerializeField] GameObject obj;

    Vector3 pos;

    [SerializeField] float currentTime;
    [SerializeField] float durationTime;

    private void Update()
    {
        RandomSpawn();
    }

    void RandomSpawn()
    {
        pos = new Vector3(Random.Range(pos1, pos2), 7.0f, 0.0f);
        currentTime += Time.deltaTime;
        if (currentTime >= durationTime)
        {
            Instantiate(obj, pos, Quaternion.identity);
            currentTime = 0;
        }
    }
}
