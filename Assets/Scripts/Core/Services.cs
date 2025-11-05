using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A static service locator for accessing core global systems.
/// </summary>
public static class Services {
    private static readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

    /// <summary>
    /// Registers a service instance.
    /// </summary>
    public static void Register<T>(T service) {
        Type type = typeof(T);
        if(services.ContainsKey(type)) {
            Debug.LogWarning($"[Services] Service of type {type} is already registered.");
            return;
        }
        services[type] = service;
        Debug.Log($"[Services] Registered service: {type}");
    }

    /// <summary>
    /// Gets a service instance.
    /// </summary>
    public static T Get<T>() {
        Type type = typeof(T);
        if(!services.TryGetValue(type, out object service)) {
            Debug.LogError($"[Services] Service not found: {type}. Make sure it's registered.");
            return default(T);
        }
        return (T)service;
    }

    /// <summary>
    /// Removes all registered services.
    /// </summary>
    public static void Clear() {
        services.Clear();
        Debug.Log("[Services] All services cleared.");
    }
}