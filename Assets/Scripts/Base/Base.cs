using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ItemFinder))]
public class Base : MonoBehaviour
{
    [SerializeField] private List<Unit> _units;
    [SerializeField] private BoxCollider _waitArea;
    [SerializeField] private Storage _storage;

    private ItemFinder _itemFinder;

    private Queue<Item> _items = new Queue<Item>();

    private void Awake()
    {
        _itemFinder = GetComponent<ItemFinder>();
    }

    private void OnEnable()
    {
        foreach (Unit unit in _units)
        {
            unit.Collected += OnUnitCollected;
            unit.Released += OnUnitReleased;
            unit.Waiting += OnUnitWaiting;
        }

        _itemFinder.Found += SetFoundItems;
    }

    private void OnDisable()
    {
        foreach (Unit unit in _units)
        {
            unit.Collected -= OnUnitCollected;
            unit.Released -= OnUnitReleased;
            unit.Waiting -= OnUnitWaiting;
        }

        _itemFinder.Found -= SetFoundItems;
    }

    private void SetFoundItems(Queue<Item> items)
    {
        foreach (Item item in items)
        {
            if (_items.Contains(item) == false)
                _items.Enqueue(item);
        }

        foreach (Unit unit in _units)
            if (unit.IsWaiting && _items.Count > 0)
                SendUnitToCollect(unit);
    }

    private void OnUnitCollected(Unit unit)
    {
        if (unit.HaveItems)
            unit.MoveToPoint(_storage.transform);
        else
            unit.Wait(_waitArea);
    }

    private void OnUnitReleased(Unit unit)
    {
        if (_items.Count > 0)
            SendUnitToCollect(unit);
        else
            unit.Wait(_waitArea);
    }

    private void OnUnitWaiting(Unit unit)
    {
        if (unit.IsWaiting && _items.Count > 0)
            SendUnitToCollect(unit);
    }

    private void SendUnitToCollect(Unit unit)
    {
        SetUnitItems(unit);
        StartCoroutine(unit.CollectItems());
    }

    private void SetUnitItems(Unit unit)
    {
        List<Item> unitItems = new List<Item>();

        for (int i = 0; i < unit.MaxItemCount; i++)
        {
            if (_items.Count > 0)
            {
                Item item = _items.Peek();

                if (item != null && item.IsReserve == false)
                {
                    item.SetReserve();
                    unitItems.Add(_items.Dequeue());
                }
            }
        }

        unit.SetCollectItems(unitItems);
    }
}
