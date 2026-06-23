using System.Collections;
using UnityEngine;

public interface ICoroutineManager
{
    Coroutine StartCoroutine(IEnumerator enumerator);
    void StopCoroutine(Coroutine coroutine);
}