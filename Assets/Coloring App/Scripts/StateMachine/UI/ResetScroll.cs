using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ResetScroll : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;


    private void OnValidate()
    {
        scrollRect = GetComponent<ScrollRect>();
    }


    private void OnEnable()
    {
        scrollRect.horizontalNormalizedPosition = 0;
    }
}