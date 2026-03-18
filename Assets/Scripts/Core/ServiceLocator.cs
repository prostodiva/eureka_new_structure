using System;
using System.Collections.Generic;
using UnityEngine;

public static class ServiceLocator {

    private static readonly Dictionary<Type, object> services 
        = new Dictionary<Type, object>();

    public static void Register<T>(T service) {
        services[typeof(T)] = service;
    }

    public static void Unregister<T>() {
        services.Remove(typeof(T));
    }

    public static T Get<T>() {
        if (services.TryGetValue(typeof(T), out object service))
            return (T)service;

        throw new Exception($"[ServiceLocator] Service not found: {typeof(T).Name}");
    }

    public static bool TryGet<T>(out T service) {
        if (services.TryGetValue(typeof(T), out object value)) {
            service = (T)value;
            return true;
        }
        service = default;
        return false;
    }
}