using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneBody : MonoBehaviour
{
    public void OnAnimationEnd()
    {
        //부모에게서 스크립트 가져와서 삭제 호출
        Drone drone = GetComponentInParent<Drone>();
        if (drone != null)
        {
            drone.PoolDestroy();
        }
    }
}
