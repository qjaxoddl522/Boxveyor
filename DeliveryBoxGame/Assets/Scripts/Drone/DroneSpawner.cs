using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Pool;

public class DroneSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dronePrefab;
    [SerializeField] private GameObject dangerGroup;
    public static float bombRemainTime;
    public static float normalRemainTime;

    private IObjectPool<Drone> dronePool; //오브젝트 풀
    void Awake()
    {
        //dronePool = new ObjectPool<Drone>(CreateDrone, GetDrone, ReleaseDrone, DestroyDrone, maxSize:10);
    }

    /* 드론 생성 */
    public IEnumerator SpawnDronePrefab(bool isBomb)
    {
        GameManager gm = GameManager.Instance;
        while (gm.GetGameProgress() == 1)
        {
            //대기 시간 설정
            float basicTime;
            float randomRange;
            if (isBomb)
            {
                basicTime = gm.gameInfo.bombDroneSpawnInterval;
                randomRange = basicTime * gm.objSpawnIntervalRandomRange;
                bombRemainTime = basicTime + Random.Range(-randomRange, randomRange);

                while (bombRemainTime > 0)
                {
                    if (!gm.GetIsPause())
                        bombRemainTime -= Time.deltaTime;
                    yield return null;
                }
            }
            else
            {
                basicTime = gm.gameInfo.normalDroneSpawnInterval;
                randomRange = basicTime * gm.objSpawnIntervalRandomRange;
                normalRemainTime = basicTime + Random.Range(-randomRange, randomRange);

                while (normalRemainTime > 0)
                {
                    if (!gm.GetIsPause())
                        normalRemainTime -= Time.deltaTime;
                    yield return null;
                }
            }

            if (gm.GetGameProgress() == 1)
            {
                //드론 생성
                //Drone drone = dronePool.Get();
                Drone drone = Instantiate(dronePrefab, dangerGroup.transform).GetComponent<Drone>();
                drone.transform.position = new Vector3(Random.Range(0, 2) == 0 ? -4 : 4
                    , Random.Range(-(BeltMapManager.height / 2), (BeltMapManager.height / 2)));
                if (isBomb)
                    drone.bombTargetX = Random.Range(-(BeltMapManager.width / 2), (BeltMapManager.width / 2));
            }
        }
    }

    private Drone CreateDrone()
    {
        Drone drone = Instantiate(dronePrefab).GetComponent<Drone>();
        return drone;
    }

    //실제로 사용할 드론 활성화
    private void GetDrone(Drone drone)
    {
        drone.gameObject.SetActive(true);
    }

    //사용이 끝난 드론 비활성화
    private void ReleaseDrone(Drone drone)
    {
        drone.gameObject.SetActive(false);
    }

    //이미 maxSize만큼의 박스가 비활성화되었다면 삭제됨
    private void DestroyDrone(Drone drone)
    {
        Destroy(drone.gameObject);
    }
}
