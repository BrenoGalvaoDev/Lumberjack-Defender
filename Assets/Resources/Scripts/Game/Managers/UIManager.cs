using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("UI Text")]
    [SerializeField] Text woodText;
    [SerializeField] Text coinText;

    [Header("UI Buttons")]
    [SerializeField] UpdateButtonUI[] buttons;

    [Header("UI Bars")]
    [SerializeField] Image playerLifeBar;
    [SerializeField] Image gateLifeBar;

    [Header("Panels")]
    [SerializeField] GameObject storePanel;
    [SerializeField] GameObject noMoneyPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;

    [Header("Components")]
    [SerializeField] PlayerResources playerResources;
    [SerializeField] StoreManager storeManager;
    [SerializeField] PlayerLife playerLife;
    [SerializeField] GameManager gameManager;
    [SerializeField] GateLife gateLife;


    private void OnEnable()
    {
        playerResources.onWoodChange += UpdateWoodText;
        playerResources.onCoinChange += UpdateCoinText;
        playerLife.onHealthChanged += UpdatePlayerLifeBar;
        gateLife.gateCurrentLife += UpdateGateLifeBar;
        storeManager.updateCostEvent += UpdateButtonCostText;
        storeManager.StorePanel += OpenStorePanel;
        storeManager.noMoney += OpenNoMoneyPanel;
        gameManager.onPauseGame += OpenPausePanel;
        gameManager.gameOver += OpenGameOverPanel;
    }
    private void OnDisable()
    {
        playerResources.onWoodChange -= UpdateWoodText;
        playerResources.onCoinChange -= UpdateCoinText;
        playerLife.onHealthChanged -= UpdatePlayerLifeBar;
        gateLife.gateCurrentLife -= UpdateGateLifeBar;
        storeManager.updateCostEvent -= UpdateButtonCostText;
        storeManager.StorePanel -= OpenStorePanel;
        storeManager.noMoney -= OpenNoMoneyPanel;
        gameManager.onPauseGame -= OpenPausePanel;
        gameManager.gameOver -= OpenGameOverPanel;
    }

    #region Updates
    void UpdateWoodText(int wood)
    {
        woodText.text = "" + wood;
    }

    void UpdateCoinText(int coin)
    {
        coinText.text = "" + coin;
    }

    void UpdateButtonCostText()
    {
        foreach (var i in buttons)
        {
            i.UpdateButtonInfo();
        }
    }

    #endregion

    #region Panels

    public void OpenPausePanel(bool value)
    {
        pausePanel.SetActive(value);
    }

    public void OpenStorePanel(bool value)
    {
        storePanel.SetActive(value);
    }
    public void OpenNoMoneyPanel()
    {
        noMoneyPanel.SetActive(true);
        StartCoroutine(RestartPanel());
    }

    public void OpenGameOverPanel()
    {
        StartCoroutine(OpenGameOverPanelCoroutine(2f));
    }
    IEnumerator RestartPanel()
    {
        yield return new WaitForSeconds(1f);
        noMoneyPanel.SetActive(false);
    }

    IEnumerator OpenGameOverPanelCoroutine(float time)
    {
        yield return new WaitForSeconds(time);
        gameOverPanel.SetActive(true);
    }
    #endregion

    #region Bars

    void UpdatePlayerLifeBar(float current, float max)
    {
        playerLifeBar.fillAmount = current / max;
    }

    void UpdateGateLifeBar(float current, float max)
    {
        gateLifeBar.fillAmount = current / max;
    }
    #endregion
}