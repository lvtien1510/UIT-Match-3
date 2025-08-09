using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrayManager : MonoBehaviour
{
    private List<Item> trayItems = new List<Item>();
    private List<Transform> traySlots;

    public void Init(List<Transform> slots)
    {
        traySlots = slots;
    }

    public bool IsFull() => traySlots != null && trayItems.Count >= traySlots.Count;

    // Trả về true nếu đã thêm thành công (caller sẽ xóa item gốc trên board)
    public bool AddItem(Item sourceItem)
    {
        if (sourceItem == null)
        {
            return false;
        }

        if (traySlots == null || traySlots.Count == 0)
        {
            return false;
        }

        if (IsFull())
        {
            return false;
        }

        if (sourceItem.View == null)
        {
            return false;
        }

        // Instantiate view clone AT the correct slot position
        Vector3 slotPos = traySlots[trayItems.Count].position;
        GameObject go = GameObject.Instantiate(sourceItem.View.gameObject, slotPos, Quaternion.identity);

        // Tạo instance logic Item cùng loại với sourceItem
        Item newItem = null;
        try
        {
            newItem = (Item)Activator.CreateInstance(sourceItem.GetType());
        }
        catch (Exception e)
        {
            newItem = new Item();
        }

        // Gán view cho instance logic (SetViewFromClone sẽ set Type dựa trên view)
        newItem.SetViewFromClone(go.transform);

        
        trayItems.Add(newItem);

        CheckForTripleMatch();

        return true;
    }

    private void CheckForTripleMatch()
    {
        if (trayItems == null || trayItems.Count < 3) return;

        bool removedAny;

        // Lặp cho đến khi không còn bộ 3 nào có thể xóa
        do
        {
            removedAny = false;

            // Build mapping type -> indices in current tray order
            var map = new Dictionary<string, List<int>>();
            for (int i = 0; i < trayItems.Count; i++)
            {
                string t = trayItems[i].Type ?? "";
                if (!map.ContainsKey(t)) map[t] = new List<int>();
                map[t].Add(i);
            }

            // scan map in order of first appearance in trayItems (to preserve left-first priority)
            var orderedTypes = trayItems.Select(i => i.Type).Distinct().ToList();

            foreach (var type in orderedTypes)
            {
                if (!map.ContainsKey(type)) continue;
                var indices = map[type];
                if (indices.Count >= 3)
                {
                    // remove first 3 occurrences (left-most) -> remove from highest index to lowest
                    var toRemove = indices.Take(3).OrderByDescending(x => x).ToList();
                    foreach (int idx in toRemove)
                    {
                        var it = trayItems[idx];
                        if (it.View != null)
                            GameObject.Destroy(it.View.gameObject);
                        trayItems.RemoveAt(idx);
                    }

                    removedAny = true;
                    break; // restart the outer do-while since trayItems changed
                }
            }

        } while (removedAny);

        // Dồn lại vị trí các item còn lại sang các slot đầu
        for (int i = 0; i < trayItems.Count; i++)
        {
            if (trayItems[i].View != null && traySlots != null && i < traySlots.Count)
            {
                trayItems[i].View.position = traySlots[i].position;
            }
        }

    }

    public bool IsEmpty()
    {
        return trayItems.Count == 0;
    }
}
