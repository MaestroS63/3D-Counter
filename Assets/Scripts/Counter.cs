using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(InputHandler))]
public class Counter : MonoBehaviour
{
    private WaitForSeconds _waitInterval;
    private Coroutine _countingCoroutine;

    private int _counter = 0;
    private bool _isCounting = false;

    public event Action<int> CounterChanged;

    private void Awake()
    {
        _waitInterval = new WaitForSeconds(0.5f);
    }

    private void OnEnable()
    {
        if (TryGetComponent(out InputHandler inputHandler))
            inputHandler.InteractionTriggered += ToggleCounter;
    }

    private void OnDisable()
    {
        if (TryGetComponent(out InputHandler inputHandler))
            inputHandler.InteractionTriggered -= ToggleCounter;
    }

    public void ToggleCounter()
    {
        if (_isCounting)
        {
            StopCoroutine(_countingCoroutine);
            _isCounting = false;
        }
        else
        {
            _countingCoroutine = StartCoroutine(CountCoroutine());
            _isCounting = true;
        }
    }

    private IEnumerator CountCoroutine()
    {
        while (enabled)
        {
            _counter++;
            CounterChanged?.Invoke(_counter);
            yield return _waitInterval;
        }
    }
}