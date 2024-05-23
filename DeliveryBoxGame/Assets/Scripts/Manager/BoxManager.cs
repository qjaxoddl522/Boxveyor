using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements;

public class BoxManager : MonoBehaviour
{
    [SerializeField]private GameObject _boxPrefab; //생성할 박스 프리팹

    public float boxSpawnInterval; //박스 생성 주기
    public float boxSpawnIntervalRandomRange; //박스 생성 주기 랜덤 시간

    public List<BeltStart> startBeltList; //이 벨트에 박스가 생성됨
    public List<Belt> endBeltList; //이 벨트에 도착하면 박스가 삭제됨

    public Sprite[] boxSprite;
    public Sprite[] waybillSprite;
    public Sprite[] noFuncDefectSprite; //아무기능 없는 불량물

    public IObjectPool<BoxItem> boxPool; //오브젝트 풀

    void Awake()
    {
        boxPool = new ObjectPool<BoxItem>(CreateBox, GetBox, ReleaseBox, DestroyBox, maxSize:10);
    }

    void Start()
    {
        if (startBeltList.Count > 0)
        {
            foreach (var belt in startBeltList)
            {
                StartCoroutine(SpawnBoxPrefab(belt, belt.createBoxIDArray));
            }
        }

        if (endBeltList.Count > 0)
        {
            foreach (var belt in endBeltList)
            {
                belt.isBeltEnd = true;
            }
        }
    }

    public IEnumerator SpawnBoxPrefab(Belt belt, int[] boxIDArray)
    {
        while (true)
        {
            yield return new WaitForSeconds(boxSpawnInterval + Random.Range(-boxSpawnIntervalRandomRange, boxSpawnIntervalRandomRange));

            if (belt.boxItem == null)
            {
                //올릴 벨트에 박스가 없으면 새 박스 생성(프리팹, 포지션, 각도, 부모 오브젝트)
                //GameObject boxObject = Instantiate(boxPrefab, belt.transform.position, Quaternion.identity, gameObject.transform);
                BoxItem boxItem = boxPool.Get();
                boxItem.box.transform.position = belt.transform.position;
                boxItem.box.transform.parent = gameObject.transform;

                boxItem.boxID = boxIDArray[Random.Range(0, boxIDArray.Length)];

                var id = boxItem.boxID;
                if (id < 10)
                { //일반 박스
                    boxItem.boxRenderer.sprite = boxSprite[Random.Range(0, boxSprite.Length)];
                    boxItem.waybillRenderer.sprite = waybillSprite[Random.Range(0, waybillSprite.Length)];
                    boxItem.waybillRenderer.sortingOrder = boxItem.boxRenderer.sortingOrder + 1; //운송장은 박스보다 1 앞에 보이게
                }
                else if (id >= 10 && id < 20)
                { //불량물
                    boxItem.boxRenderer.sprite = noFuncDefectSprite[id - 10];
                    boxItem.waybillRenderer.sprite = null;
                    boxItem.waybillRenderer.sortingOrder = 0;
                }
                else
                { //그 외
                    Debug.Log(boxItem.name + "는 잘못된 박스를 생성함");
                }

                belt.boxItem = boxItem;
            }
            else
            {
                //생성할 벨트에 다른 박스가 있으면 사라질 때까지 대기
                yield return null;
                continue;
            }
        }
    }

    //오브젝트 풀링에 사용할 박스 생성
    private BoxItem CreateBox()
    {
        BoxItem boxItem = Instantiate(_boxPrefab).GetComponent<BoxItem>();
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
