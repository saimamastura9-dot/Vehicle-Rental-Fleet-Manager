using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Lab06_24_59783_3_i
{
    public class Fleet
    {
        // BindingList tells the DataGridView when items change
        public BindingList<Vehicle> Items { get; } = new BindingList<Vehicle>();

        public Vehicle Find(string regNo)
        {
            if (regNo == null) return null;
            string key = regNo.Trim().ToUpper();
            return Items.FirstOrDefault(v => v.RegNo == key);
        }

        public void Add(Vehicle v)
        {
            if (Find(v.RegNo) != null)
                throw new InvalidOperationException("A vehicle with RegNo " + v.RegNo + " already exists.");
            Items.Add(v);
        }

        public void Update(Vehicle v)
        {
            Vehicle old = Find(v.RegNo);
            if (old == null)
                throw new InvalidOperationException("Vehicle " + v.RegNo + " was not found.");
            Items[Items.IndexOf(old)] = v;
        }

        public void Remove(string regNo)
        {
            Vehicle v = Find(regNo);
            if (v == null)
                throw new InvalidOperationException("Vehicle " + regNo + " was not found.");
            Items.Remove(v);
        }

        public int AvailableCount
        {
            get { return Items.Count(v => v.IsAvailable); }
        }

        // LINQ search
        public List<Vehicle> Search(string key)
        {
            key = key.Trim().ToLower();
            return Items.Where(v => v.RegNo.ToLower().Contains(key)
                                 || v.Model.ToLower().Contains(key)
                                 || v.Type.ToLower().Contains(key)).ToList();
        }
    }
}
