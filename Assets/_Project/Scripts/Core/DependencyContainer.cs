using System;
using System.Collections.Generic;
using UnityEngine;

namespace UndergroundBusinessGame.Core
{
    public class DependencyContainer
    {
        private readonly Dictionary<Type, object> _services = new();

        public void Register<T>(T service)
        {
            Type type = typeof(T);
            if (!_services.TryAdd(type, service))
            {
                Debug.LogError($"[DI] Failed to register service: {type.Name} is already registered.");
            }
        }

        public T Resolve<T>()
        {
            Type type = typeof(T);
            if (_services.TryGetValue(type, out object service))
            {
                return (T)service;
            }

            Debug.LogError($"[DI] Failed to resolve service: {type.Name} not found.");
            throw new Exception($"[DI] Missing dependency: {type.Name}");
        }

        public void Clear()
        {
            _services.Clear();
        }
    }
}
