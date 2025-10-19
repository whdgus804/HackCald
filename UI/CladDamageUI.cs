using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CladDamageUI : MonoBehaviour
{
    [SerializeField]TextMeshProUGUI damageCountText;
    private void Awake()
    {
        damageCountText = GetComponent<TextMeshProUGUI>();
    }
    public void OnDamageUISet(int damamge)
    {
        damageCountText.text= damamge.ToString();
    }
}
