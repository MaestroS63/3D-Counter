using TMPro;
using UnityEngine;

[RequireComponent(typeof(Counter))]
public class CounterView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _counterText;
    [SerializeField] private Counter counter;

    private void OnEnable()
    {
        if (counter != null)
            counter.CounterChanged += UpdateCounterDisplay;
    }

    private void OnDisable()
    {
        if (counter != null)
            counter.CounterChanged -= UpdateCounterDisplay;
    }
    public void UpdateCounterDisplay(int value)
    {
        if (_counterText != null)
            _counterText.text = value.ToString();
    }
}