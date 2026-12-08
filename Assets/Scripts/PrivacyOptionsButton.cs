using UnityEngine;

public class PrivacyOptionsButton : MonoBehaviour
{
    void OnEnable() { gameObject.SetActive(ConsentFlow.PrivacyOptionsRequired); }
}