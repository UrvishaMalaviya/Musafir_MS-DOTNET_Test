using System;
using System.Collections.Generic;
using System.Text;

namespace Musafir_MS_DOTNET_Test
{
    public class Task3
    {
    }

    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }

    public class SinglyLinkedList
    {
        private ListNode head;

        public SinglyLinkedList()
        {
            head = null;
        }

        public void Add(int data)
        {
            ListNode newNode = new ListNode(data);
            if (head == null)
            {
                head = newNode;
                return;
            }
            ListNode current = head;
            while (current.next != null)
            {
                current = current.next;
            }
            current.next = newNode;
        }

        public int Find_N(int N)
        {
            if (head == null || N <= 0)
            {
                throw new ArgumentException("List is empty or N is invalid.", nameof(N));
            }

            ListNode front = head;
            ListNode rear = head;

            for (int i = 0; i < N; i++)
            {
                if (front == null)
                {
                    throw new IndexOutOfRangeException("N is greater than the length of the list.");
                }
                front = front.next;
            }

            while (front != null)
            {
                front = front.next;
                rear = rear.next;
            }

            return rear.val;
        }
    }

    public class Program
    {
        public static void Main()
        {
            SinglyLinkedList list = new SinglyLinkedList();
            list.Add(10);
            list.Add(20);
            list.Add(30);
            list.Add(40);
            list.Add(50);

            int nFromEnd = 2;
            try
            {
                int value = list.Find_N(nFromEnd);
                Console.WriteLine($"The {nFromEnd}-th node from the end is: {value}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
