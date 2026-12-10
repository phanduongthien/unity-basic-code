using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathsManager : SaiSingleton<PathsManager>
{
    [SerializeField]protected List<Path> paths = new ();
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPaths();
    }
    protected void LoadPaths()
    {
        this.paths.Clear();

        foreach (Transform child in transform)
        {
            Path path = child.GetComponent<Path>();

            if (path == null)
            {
                Debug.LogWarning(child.name + " không có Path component!", child.gameObject);
                continue;
            }

            path.LoadPoints();
            this.paths.Add(path);

        //    Debug.Log("Add Path: " + path.name + " | Index: " + (this.paths.Count - 1),path.gameObject );
        }

       // Debug.Log(transform.name + " LoadPaths", gameObject);
    }
    public virtual Path GetPath(int index)
    {
       // Debug.Log("GetPath index = " + index);

        if (index < 0 || index >= this.paths.Count)
        {
            Debug.LogError(
                "Index không h?p l?: " + index +
                " / Count: " + this.paths.Count
            );

            return null;
        }

        Path path = this.paths[index];

        if (path == null)
        {
            Debug.LogError("paths[" + index + "] ?ang NULL!");
            return null;
        }

        Debug.Log("Return Path: " + path.name, path.gameObject);

        return path;
    }
    public virtual Path GetPath(string pathName)
    {
        foreach (Path path in this.paths)
        {
            if (path.name == pathName) return path;
        }
        return null;
    }
    public int GetPathsCount()
    {
        return this.paths.Count;
    }
}
