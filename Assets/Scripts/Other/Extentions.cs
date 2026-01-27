using UnityEngine;

public static partial class Extentions
{
    public static T GetChildComponent<T>(this GameObject obj, string path) where T : Component
    {
        return obj.transform.GetChildComponent<T>(path);
    }

    public static T GetChildComponent<T>(this Transform transform, string path) where T : Component
    {
        return transform.Find(path).GetComponent<T>();
    }

    public static GameObject GetChildGameObject(this GameObject obj, string path)
    {
        return obj.GetChildTransform(path).gameObject;
    }

    public static GameObject GetChildGameObject(this Transform transform, string path)
    {
        return transform.GetChildTransform(path).gameObject;
    }

    public static Transform GetChildTransform(this GameObject obj, string path)
    {
        return obj.transform.Find(path);
    }

    public static Transform GetChildTransform(this Transform transform, string path)
    {
        return transform.Find(path);
    }
}