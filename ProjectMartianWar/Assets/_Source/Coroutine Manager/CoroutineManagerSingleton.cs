using UnityEngine;

public static class CoroutineManagerSingleton
{
    private static CoroutineManagerMB _instance;
    public static CoroutineManagerMB Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new("Coroutine");
                GameObject.DontDestroyOnLoad(go);
                _instance = go.AddComponent<CoroutineManagerMB>();
            }

            return _instance;
        }
    }
}