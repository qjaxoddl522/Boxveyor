using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements;

public class BoxManager : MonoBehaviour
{
    [SerializeField]private GameObject _boxPrefab; //생성할 박스 프리팹

    private int speedUpBoxNum; //이 박스의 수가 되면 벨트 속도 올라감
    private float speedUpBelt; //조정되는 벨트 속도

    public List<BeltStart> startBeltList; //이 벨트에 박스가 생성됨

    public Sprite[] boxSprite;
    public Sprite[] patternNormalSprite; //일반 문양
    public Sprite[] patternHidedSprite; //스캐너를 통해서만 확인 가능한 문양
    public Sprite[] noFuncDefectSprite; //아무기능 없는 불량물

    public IObjectPool<BoxItem> boxPool; //오브젝트 풀

    void Awake()
    {
        boxPool = new ObjectPool<BoxItem>(CreateBox, GetBox, ReleaseBox, DestroyBox, maxSize:10);
    }

    public void StartSpawnBox()
    {
        if (GameManager.Instance.isIngameScene)
        {
            Debug.Log("게임 시작");
            (speedUpBoxNum, speedUpBelt) = GameManager.Instance.gameInfo.PopBeltSpeedQueue();
            GameManager.Instance.SetGameProgress(1);
            GameManager.Instance.GameStart();
        }
        foreach (var belt in startBeltList)
        {
            StartCoroutine(SpawnBoxPrefab(belt, belt.createBoxIDArray));
        }
    }

    public IEnumerator SpawnBoxPrefab(Belt belt, int[] boxIDArray)
    {
        GameManager gm = GameManager.Instance;
        while (gm.GetBoxNum() > 0)
        {
            if (belt.boxItem == null)
            {
                //올릴 벨트에 박스가 없으면 새 박스 생성(프리팹, 포지션, 각도, 부모 오브젝트)
                //GameObject boxObject = Instantiate(boxPrefab, belt.transform.position, Quaternion.identity, gameObject.transform);
                BoxItem boxItem = boxPool.Get();
                boxItem.box.transform.position = belt.transform.position;
                boxItem.box.transform.rotation = Quaternion.Euler(0, 0, Random.Range(-10, 10));
                boxItem.box.transform.parent = gameObject.transform;

                boxItem.boxID = boxIDArray[Random.Range(0, boxIDArray.Length)];

                var id = boxItem.boxID;
                if (id < 10)
                { //일반 박스
                    boxItem.boxRenderer.sprite = boxSprite[Random.Range(0, boxSprite.Length)];
                    boxItem.patternRenderer.sprite = patternNormalSprite[id];
                    boxItem.patternRenderer.sortingOrder = boxItem.boxRenderer.sortingOrder + 1; //문양은 박스보다 1 앞에 보이게
                }
                else if (id < 20)
                { //문양이 숨겨진 박스
                    boxItem.boxRenderer.sprite = boxSprite[Random.Range(0, boxSprite.Length)];
                    boxItem.patternRenderer.sprite = null;
                    boxItem.patternRenderer.sortingOrder = boxItem.boxRenderer.sortingOrder + 1; //문양은 박스보다 1 앞에 보이게
                }
                else if (id < 30)
                { //박스가 아닌 물건
                    boxItem.boxRenderer.sprite = noFuncDefectSprite[id - 20];
                    boxItem.patternRenderer.sprite = null;
                    boxItem.patternRenderer.sortingOrder = 0;
                }
                else
                { //에러
                    Debug.Log(boxItem.name + "는 잘못된 박스를 생성함");
                }

                belt.boxItem = boxItem;
                if (gm.isIngameScene)
                {
                    gm.SetBoxNum(-1, false);
                    if (gm.GetBoxNum() == speedUpBoxNum)
                    {
                        gm.SetBeltSpeed(speedUpBelt);
                        (speedUpBoxNum, speedUpBelt) = gm.gameInfo.PopBeltSpeedQueue();
                    }
                }
            }
            else
            {
                //생성할 벨트에 다른 박스가 있으면 사라질 때까지 대기
                yield return null;
                continue;
            }

            //대기 시간 설정
            float randomRange = gm.objSpawnIntervalRandomRange * gm.boxSpawnInterval;
            float remainTime = gm.boxSpawnInterval + Random.Range(-randomRange, randomRange);
            while (remainTime > 0)
            {
                if (!gm.GetIsPause())
                    remainTime -= Time.deltaTime;
                yield return null;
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
