using System;
using System.Collections;
using System.Collections.Generic;

namespace voaterapp
{
    public abstract class ListItem
    {
        public abstract string DisplayText { get; }

        public override string ToString()
        {
            return DisplayText;
        }
    }

    public class Voater : ListItem
    {
        public string Fullname { get; set; }
        public int Pasportnamb { get; set; }
        public string Address { get; set; }

        public override string DisplayText => $"ФИО: {Fullname} | Паспорт: {Pasportnamb} | Адрес: {Address}";

        public Voater(string fullname, int pasportnamb, string address)
        {
            Fullname = fullname;
            Pasportnamb = pasportnamb;
            Address = address;
        }
    }

   
    public class VoterCollection : IEnumerable<ListItem>
    {
        private List<ListItem> items = new List<ListItem>();

        public ListItem this[int index]
        {
            get => items[index];
            set => items[index] = value;
        }

        public int Count => items.Count;

        public void Add(ListItem item)
        {
            items.Add(item);
        }

        public void SortByFullName()
        {
            for (int i = 0; i < items.Count - 1; i++)
            {
                for (int j = 0; j < items.Count - i - 1; j++)
                {
                    var v1 = this[j] as Voater;
                    var v2 = this[j + 1] as Voater;

                    if (v1 != null && v2 != null)
                    {
                        if (string.Compare(v1.Fullname, v2.Fullname, StringComparison.CurrentCultureIgnoreCase) > 0)
                        {
                            ListItem temp = this[j];
                            this[j] = this[j + 1];
                            this[j + 1] = temp;
                        }
                    }
                }
            }
        }

        public List<ListItem> ToList()
        {
            return new List<ListItem>(items);
        }

        public IEnumerator<ListItem> GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}