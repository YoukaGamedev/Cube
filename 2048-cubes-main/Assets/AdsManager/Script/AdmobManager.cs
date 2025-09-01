
using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using DG.Tweening;

public class AdmobManager : MonoBehaviour
{
     public AdmobOpenApp openApp;
     public AdmobBanner banner;
     public AdmobInter inter;
     public AdmobReward reward;
     public bool isShowBanner;
     public static AdmobManager instance;
     public GameObject full;
     public Image fill;
     public Text CDtxt;
     void Start()
     {
          instance = this;
          // Initialize the Google Mobile Ads SDK.
          MobileAds.Initialize(initStatus => { });
          if (isShowBanner)
               banner.LoadAd();
          Invoke("DelayShowAppOpen", 3f);
          StartCoroutine(delayshowInter());
          DontDestroyOnLoad(this);
     }

     IEnumerator delayshowInter()
     {
          yield return new WaitForSeconds(60f);
          float t = 5f;
          fill.fillAmount = 1;
          while (t > 0)
          {
               full.SetActive(true);
               fill.DOFillAmount(t / 5, 1f);
               CDtxt.text = t.ToString();
               t--;
               yield return new WaitForSeconds(1f);
          }
          full.SetActive(false);
          ShowAdInter();
          StartCoroutine(delayshowInter());
     }

     void DelayShowAppOpen()
     {
          openApp.LoadAd();
     }
     public void ShowAdReward(Action complete, Action fail)
     {
          // #if UNITY_EDITOR
          //           complete?.Invoke();
          // #endif
          reward.ShowRewardedAd(complete, fail);
     }
     public void ShowAdInter()
     {
          inter.ShowAd();
     }
}

