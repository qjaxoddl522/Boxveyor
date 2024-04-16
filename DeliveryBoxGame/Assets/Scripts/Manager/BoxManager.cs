using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BoxManager : MonoBehaviour
{
    public GameObject boxPrefab; //생성할 박스 프리팹

    public Belt[] startBelt; //이 벨트에 박스가 생성됨
    public Belt[] endBelt; //이 벨트에 도착하면 박스가 삭제됨

    public float boxSpawnInterval = 3f; //박스 생성 주기(이 주위로 랜덤한 시간)

    private void Start()
    {
        foreach (var b in startBelt)
        {
            StartCoroutine(SpawnBoxPrefab(b));
        }

        foreach (var b in endBelt)
        {
            StartCoroutine(DestroyBox(b));
        }
    }

    IEnumerator SpawnBoxPrefab(Belt belt)
    {
        while (true)
        {
            GameObject boxObject = Instantiate(boxPrefab, belt.transform.position, Quaternion.identity, gameObject.transform);
            belt.boxItem = boxObject.GetComponent<BoxItem>();

            yield return new WaitForSeconds(boxSpawnInterval);
        }
    }

    IEnumerator DestroyBox(Belt belt)
    {
        while (true)
        {
            if (belt.boxItem != null)
            {
                Destroy(belt.boxItem.box);
                belt.boxItem = null;
                belt.isBoxOn = false;
            }
            yield return null;
        }
    }
}
