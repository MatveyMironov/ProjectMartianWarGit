using UnityEngine;

public static class CameraShakerSingleton
{
    private static CameraShakerMB _instance;
    public static CameraShakerMB Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject cameraShakerObject = new("Camera Shaker");
                GameObject.DontDestroyOnLoad(cameraShakerObject);
                _instance = cameraShakerObject.AddComponent<CameraShakerMB>();
            }

            return _instance;
        }
        set
        {
            if (value == null) { return; }
            _instance = value;
        }
    }
}