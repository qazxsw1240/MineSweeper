using System;

using UnityEngine;

namespace MineSweeper.Utility
{
    public abstract class BaseSingleton<TSelf> : MonoBehaviour where TSelf : MonoBehaviour
    {
        private static TSelf s_Self;

        public static TSelf Instance
        {
            get
            {
                EnsureGameObjectInstantiation();
                return s_Self;
            }
        }

        private static void EnsureGameObjectInstantiation()
        {
            if (s_Self != null)
            {
                return;
            }
            Type type = typeof(TSelf);
            GameObject gameObject = new(type.Name, type);
            s_Self = gameObject.GetComponent<TSelf>();
            DontDestroyOnLoad(gameObject);
        }
    }
}
