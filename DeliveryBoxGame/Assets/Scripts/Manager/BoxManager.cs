using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements;

public class BoxManager : MonoBehaviour
{
    public GameObject boxPrefab; //생성할 박스 프리팹

    public Belt[] startBelt; //이 벨트에 박스가 생성됨
    public Belt[] endBelt; //이 벨트에 도착하면 박스가 삭제됨

    public Sprite[] boxSprite;
    public Sprite[] waybillSprite;

    public float boxSpawnInterval; //박스 생성 주기(주위로 랜덤한 시간)

    public IObjectPool<BoxItem> boxPool; //오브젝트 풀

    private void Awake()
    {
        boxPool = new ObjectPool<BoxItem>(CreateBox, GetBox, ReleaseBox, DestroyBox, maxSize:10);
    }

    private void Start()
    {
        foreach (var belt in startBelt)
        {
            StartCoroutine(SpawnBoxPrefab(belt));
        }

        foreach (var belt in endBelt)
        {
            belt.isBeltEnd = true;
        }
    }

    IEnumerator SpawnBoxPrefab(Belt belt)
    {
        yield return new WaitForSeconds(1f); //초기 대기시간
        while (true)
        {
            if (belt.boxItem == null) 
            {
                //올릴 벨트에 박스가 없으면 새 박스 생성(프리팹, 포지션, 각도, 부모 오브젝트)
                //GameObject boxObject = Instantiate(boxPrefab, belt.transform.position, Quaternion.identity, gameObject.transform);
                BoxItem boxItem = boxPool.Get();
                boxItem.box.transform.position = belt.transform.position;
                boxItem.box.transform.parent = gameObject.transform;

                boxItem.boxRenderer.sprite = boxSprite[Random.Range(0, boxSprite.Length)];
                boxItem.waybillRenderer.sprite = waybillSprite[Random.Range(0, waybillSprite.Length)];

                belt.boxItem = boxItem;
            }
            else
            {
                yield return null;
                continue;
            }
            yield return new WaitForSeconds(boxSpawnInterval);
        }
    }

    //오브젝트 풀링에 사용할 박스 생성
    private BoxItem CreateBox()
    {
        BoxItem boxItem = Instantiate(boxPrefab).GetComponent<BoxItem>();
        return boxItem;
    }

    //실제로 사용할 박스 활성화
    private void GetBox(BoxItem boxItem)
    {
        boxItem.box.SetActive(true);
    }

    //사용이 끝난 박스 비활성화
    private void ReleaseBox(BoxItem boxItem)
    {
        boxItem.box.SetActive(false);
    }

    //이미 maxSize만큼의 박스가 비활성화되었다면 삭제됨
    private void DestroyBox(BoxItem boxItem)
    {
        Destroy(boxItem.box);
    }
}
