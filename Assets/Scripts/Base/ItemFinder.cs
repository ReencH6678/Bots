using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ItemFinder : MonoBehaviour
{
    [SerializeField] private float _searchAreaRadius;
    [SerializeField] private float _searchRate;

    private bool _isOn = true;

    public event UnityAction<Queue<Item>> Found;

    private void Start()
    {
        StartCoroutine(SearchItems());
    }

    public IEnumerator SearchItems()
    {
        var waitForSeconds = new WaitForSeconds(_searchRate);

        while (_isOn)
        {
            Collider[] colliders = Physics.OverlapSphere(transform.position, _searchAreaRadius);
            Queue<Item> items = new Queue<Item>();

            foreach (Collider collider in colliders)
            {
                if (collider.gameObject.TryGetComponent<Item>(out Item item))
                    if (item.IsReserve == false && item.IsCollected == false)
                        items.Enqueue(item);
            }

            if (items.Count > 0)
                Found?.Invoke(items);

            yield return waitForSeconds;
        }
    }
}
