using System;
using System.Collections.Generic;

class Program
{
    static bool IsBalanced(string text)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char ch in text)
        {
            if (ch == '(' || ch == '{' || ch == '[')
            {
                stack.Push(ch);
            }
            else if (ch == ')' || ch == '}' || ch == ']')
            {
                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();

                if (ch == ')' && top != '(')
                    return false;

                if (ch == '}' && top != '{')
                    return false;

                if (ch == ']' && top != '[')
                    return false;
            }
        }

        return stack.Count == 0;
    }

    static void Main()
    {
        Stack<int> stack = new Stack<int>();

        stack.Push(10);
        stack.Push(20);
        Console.WriteLine(stack.Peek());
        Console.WriteLine(stack.Pop());

        Queue<int> queue = new Queue<int>();

        queue.Enqueue(100);
        queue.Enqueue(200);
        Console.WriteLine(queue.Peek());
        Console.WriteLine(queue.Dequeue());

        Console.WriteLine(IsBalanced("({[]})"));
        Console.WriteLine(IsBalanced("([)]"));
    }
}

// Stack: Last In, First Out (LIFO).
// Queue: First In, First Out (FIFO).
// Stack methods: Push, Pop, Peek.
// Queue methods: Enqueue, Dequeue, Peek.
