using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using SS.UI;

public class PopupYesNo : PopupBase
{
    public static PopupYesNo instance;

    private void Awake()
    {
        instance = this;
    }

    CreateItemReward Data;

    [SerializeField] Button m_btnMoney, m_btnAds;

    public void Setup(CreateItemReward data)
    {
        User.EnsureLoaded();
        Data = data;

        int price = NTGH.Economy.CurrencyConfig.GetItemPrice(Data.ItemReward.ID, Data.ItemReward.Price);
        m_btnMoney.interactable = price <= User.data.gold;

        m_btnAds.interactable = AdsController.EnsureInstance().checkReward();
        NTGH.UI.RewardedAdButtonState.Apply(m_btnAds, !m_btnAds.interactable);
    }

    public void OnClickBuyItemByMoney()
    {
        User.EnsureLoaded();
        int price = NTGH.Economy.CurrencyConfig.GetItemPrice(Data.ItemReward.ID, Data.ItemReward.Price);
        if (!User.data.TrySpendGold(price))
        {
            return;
        }
        Callback();
    }

    public void OnClickBuyItemByAds()
    {
        AdsController.EnsureInstance().UserChoseToWatchAd(Callback);
    }

    void Callback()
    {
        User.EnsureLoaded();
        User.data.UnlockItem(Data.ItemReward.ID);
        User.data.SetCurrentWeapon(Data.ItemReward.ID);
        User.Save();
        ShopWeapon.instance.Setup();
        OnClickClose();
    }

    void buySucced()
    {
        SS.UI.Core.Load<SceneComplete>("SceneComplete", LoadSceneMode.Additive);
    }
}
