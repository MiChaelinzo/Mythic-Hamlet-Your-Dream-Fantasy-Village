using System;
using System.Collections.Generic;
using UnityEngine;

namespace MythicHamlet.Core.Services
{
    /// <summary>
    /// Service container for dependency injection
    /// </summary>
    public class ServiceContainer : MonoBehaviour
    {
        private Dictionary<Type, object> services = new Dictionary<Type, object>();
        
        public static ServiceContainer Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        public void RegisterService<T>(T service)
        {
            services[typeof(T)] = service;
        }
        
        public T GetService<T>()
        {
            if (services.TryGetValue(typeof(T), out object service))
            {
                return (T)service;
            }
            return default(T);
        }
    }
}