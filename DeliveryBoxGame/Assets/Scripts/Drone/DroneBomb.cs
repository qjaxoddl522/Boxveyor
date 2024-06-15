using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DroneBomb : MonoBehaviour
{
    private Animator bombAnimator;

    void Awake()
    {
        bombAnimator = GetComponent<Animator>();
    }

    //ÆøÅº ¶³¾îÁü
    public void Drop(float targetY)
    {
        transform.DOMoveY(targetY, 1).SetEase(Ease.InCubic).OnComplete(() =>
        {
            //Æø¹ß ¹× ¾ÏÀü
            DarknessManager.Instance.Darkness(3);
            SoundManager.Instance.PlaySfx(SoundManager.Sfx.empExplode);
            bombAnimator.SetTrigger("explode");

            //¸ðµç µå·Ð ÆÄ±«
            Drone[] drones = FindObjectsOfType<Drone>();
            foreach (Drone drone in drones)
            {
                drone.ExplodeDrone();
            }
        });
    }

    //¾Ö´Ï¸ÞÀÌ¼Ç Á¾·á ÈÄ »èÁ¦
    public void DestoryBomb()
    {
        Destroy(gameObject);
    }
}
