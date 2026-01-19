using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Tooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    public GameObject tooltip;

    public void OnPointerEnter(PointerEventData eventData) {
        tooltip.SetActive(true);
        tooltip.transform.position = eventData.position;
        tooltip.GetComponentInChildren<Text>().text = name;
    }

    public void OnPointerExit(PointerEventData eventData) {
        tooltip.SetActive(false);
    }
}
