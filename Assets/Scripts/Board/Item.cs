using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[Serializable]
public class Item
{
    public Cell Cell { get; private set; }

    public Transform View { get; private set; }

    //Do
    private string _type = "Default";
    public virtual string Type
    {
        get => _type;
        protected set => _type = value;
    }

    public void SetViewFromClone(Transform view)
    {
        this.View = view;
        UpdateTypeFromView(view);
    }

    //Done
    public virtual void SetView()
    {
        string prefabname = GetPrefabName();

        if (!string.IsNullOrEmpty(prefabname))
        {
            GameObject prefab = Resources.Load<GameObject>(prefabname);
            if (prefab)
            {
                View = GameObject.Instantiate(prefab).transform;
                
                //Update
                UpdateTypeFromView(View);

            }
        }
    }

    protected virtual string GetPrefabName() { return string.Empty; }


    public virtual void SetCell(Cell cell)
    {
        Cell = cell;
    }

    protected void UpdateTypeFromView(Transform view)
    {
        if (view == null)
        {
            Type = "Default";
            return;
        }

        // ưu tiên sprite name nếu có
        var sr = view.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null && !string.IsNullOrEmpty(sr.sprite.name))
        {
            Type = sr.sprite.name.Replace("(Clone)", "").Trim();
            return;
        }

        // fallback: dùng tên object (loại bỏ "(Clone)")
        Type = view.gameObject.name.Replace("(Clone)", "").Trim();
    }

    internal void AnimationMoveToPosition()
    {
        if (View == null) return;

        View.DOMove(Cell.transform.position, 0.2f);
    }

    public void SetViewPosition(Vector3 pos)
    {
        if (View)
        {
            View.position = pos;
        }
    }

    public void SetViewRoot(Transform root)
    {
        if (View)
        {
            View.SetParent(root);
        }
    }

    public void SetSortingLayerHigher()
    {
        if (View == null) return;

        SpriteRenderer sp = View.GetComponent<SpriteRenderer>();
        if (sp)
        {
            sp.sortingOrder = 1;
        }
    }


    public void SetSortingLayerLower()
    {
        if (View == null) return;

        SpriteRenderer sp = View.GetComponent<SpriteRenderer>();
        if (sp)
        {
            sp.sortingOrder = 0;
        }

    }

    internal void ShowAppearAnimation()
    {
        if (View == null) return;

        Vector3 scale = View.localScale;
        View.localScale = Vector3.one * 0.1f;
        View.DOScale(scale, 0.1f);
    }

    // So sánh Type mặc định
    internal virtual bool IsSameType(Item other)
    {
        if (other == null) return false;
        return string.Equals(this.Type, other.Type, StringComparison.Ordinal);
    }

    internal virtual void ExplodeView()
    {
        if (View)
        {
            View.DOScale(0.1f, 0.1f).OnComplete(
                () =>
                {
                    GameObject.Destroy(View.gameObject);
                    View = null;
                }
                );
        }
    }



    internal void AnimateForHint()
    {
        if (View)
        {
            View.DOPunchScale(View.localScale * 0.1f, 0.1f).SetLoops(-1);
        }
    }

    internal void StopAnimateForHint()
    {
        if (View)
        {
            View.DOKill();
        }
    }

    internal void Clear()
    {
        Cell = null;

        if (View)
        {
            GameObject.Destroy(View.gameObject);
            View = null;
        }
    }
}
