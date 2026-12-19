using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class Path : SaiMonoBehaviour
{
    [SerializeField] protected List<Point> points = new();
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPoints();
    }
    public virtual void LoadPoints()
    {
        // Luon nap lai tu dau: them/xoa/doi thu tu point trong Hierarchy thi tu cap nhat,
        // khong bi ket danh sach cu da luu trong scene
        this.points.Clear();
        foreach (Transform child in transform)
        {
            Point point = child.GetComponent<Point>();
            if (point == null) continue;
            point.LoadNextPoint();
            this.points.Add(point);
        }
        Debug.Log(transform.name + " LoadPoints: " + this.points.Count + " point", gameObject);
    }
    public virtual Point GetPoint(int index)
    {
        return this.points[index];
    }
}
