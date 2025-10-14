using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;


[RequireComponent(typeof(NavMeshAgent), typeof(Taker), typeof(Backpack))]
[RequireComponent(typeof(Rotator), typeof(Rigidbody))]
public class Unit : MonoBehaviour
{
    [SerializeField] private GameObject _base;
    [SerializeField] private float _reachDistance;

    private NavMeshAgent _mover;
    private Taker _taker;
    private Backpack _backpack;
    private Rotator _rotator;
    private Rigidbody _rigidbody;

    private List<Item> _targetItems = new List<Item>();

    public int MaxItemCount => _backpack.MaxItemsCount;
    public bool HaveItems => _backpack.ItemsCount > 0;
    public bool HaveTargetItems => _targetItems.Count > 0;

    public bool IsWaiting { get; private set; }

    public event UnityAction<Unit> Collected;
    public event UnityAction<Unit> Released;
    public event UnityAction<Unit> Waiting;

    private void Awake()
    {
        _mover = GetComponent<NavMeshAgent>();
        _taker = GetComponent<Taker>();
        _backpack = GetComponent<Backpack>();
        _rotator = GetComponent<Rotator>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        IsWaiting = true;
        Waiting?.Invoke(this);
    }

    public void SetCollectItems(List<Item> items)
    {
        _targetItems.AddRange(items);
    }

    public IEnumerator CollectItems()
    {
        IsWaiting = false;

        for (int i = 0; i < _targetItems.Count; i++)
        {
            Item item = _targetItems[i];

            if (_backpack.IsFull)
            {
                Collected?.Invoke(this);
                break;
            }

            if (item == null || item.IsCollected)
            {
                continue;
            }

            _taker.SetTargetItem(item);
            MoveToPoint(item.transform);

            while ((transform.position - item.transform.position).sqrMagnitude > Mathf.Sqrt(_reachDistance))
            {
                if (item == null || item.IsCollected)
                    break;

                yield return null;
            }
        }

        _targetItems.Clear();
        Collected?.Invoke(this);
    }

    public void MoveToPoint(Transform target)
    {
        _mover.SetDestination(target.transform.position);
        _rotator.Rotate(target.transform.position);
    }

    public int ReleaseItems()
    {
        int itemsCount = _backpack.ItemsCount;
        _backpack.Pull();
        IsWaiting = true;
        Released?.Invoke(this);

        return itemsCount;
    }

    public void Wait(BoxCollider waitArea)
    {
        Bounds bounds = waitArea.bounds;
        Vector3 nextPoint = new Vector3(Random.Range(bounds.min.x, bounds.max.x), transform.position.y, Random.Range(bounds.min.z, bounds.max.z));

        _mover.SetDestination(nextPoint);
        _rotator.Rotate(nextPoint);

        Waiting?.Invoke(this);
    }
}
