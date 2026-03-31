using System;
using System.Collections.Generic;
using System.Text;

namespace StacksAngQueues.Backend;

public class StacksUsingList<T> : IStack<T>
{
    private List<T> _stack = [];

    public T Peek()
    {
        throw new NotImplementedException();
    }

    public T Pop()
    {
        if (_stack.Count == 0)
        {
            throw new InvalidOperationException("Stack is empty");
        }
        T item = _stack[_stack.Count - 1];
        _stack.RemoveAt(_stack.Count - 1);
        return item;
    }

    public void Push(T item)
    {
        _stack.Add(item);
    }
}
 