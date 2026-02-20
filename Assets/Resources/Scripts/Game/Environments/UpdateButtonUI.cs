using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpdateButtonUI : MonoBehaviour
{
    [SerializeField] Text valueTxt;
    [SerializeField] Text updateTxt;
    [SerializeField] UpgradeData data;

    private void Start()
    {
        UpdateButtonInfo();
    }

    public void UpdateButtonInfo()
    {
        if(data.maxUpdates <= 0)
        {
            gameObject.GetComponent<Button>().interactable = false;

            valueTxt.text = "Max";
            updateTxt.text = "Update";
            return;
        }
        valueTxt.text = data.baseCost.ToString();
        updateTxt.text = data.effectValue.ToString();
    }
}
