using System;
using System.Collections.Generic;

class Heap<T> where T :  IComparable<T>
{
    private List<T> _heap =  new List<T>();

    private int Parent(int index) => (index - 1) / 2;
    private int Left(int index) => 2*index;
    private int Right(int index) => 2*index + 1;

    public Heap(List<T> items)
    {
        _heap.AddRange(items);
        BuildHeap();
    }

    public void Insert(T item)
    {
        _heap.Add(item);
        HeapifyUp(_heap.Count - 1);
    }

    // public string Print()
    // {
    //
    // }

    private void HeapifyUp(int index)
    {
        int parent = Parent(index);

        if (_heap[parent].CompareTo(_heap[index]) < 0)
        {
            Swap(parent, index);
            HeapifyUp(parent);
        }
    }

    private void BuildHeap()
    {
        for (int i = (_heap.Count / 2) - 1; i > 0; i--)
        {
            HeapifyDown(i);
        }
    }

    private void HeapifyDown(int index)
    {
        int l = Left(index);
        int r = Right(index);

        int largest = index;

        if (l <= _heap.Count && _heap[l].CompareTo(_heap[index]) > 0)
        {
            largest = l;
        }

        if (r <= _heap.Count && _heap[r].CompareTo(_heap[largest]) > 0)
        {
            largest = r;
        }

        if (largest != index)
        {
            Swap(largest, index);
            HeapifyDown(largest);
        }
    }

    private void Swap(int a, int b)
    {
        (_heap[a], _heap[b]) = (_heap[b], _heap[a]);
    }

}