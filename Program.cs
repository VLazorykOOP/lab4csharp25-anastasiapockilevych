using System;
using System.Collections.Generic;

namespace LabWork4
{
    class Romb
    {
        protected int a;
        protected int d1;
        protected int c;

        public Romb(int side, int diagonal, int color)
        {
            a = side;
            d1 = diagonal;
            c = color;
        }

        public int this[int index]
        {
            get
            {
                if (index == 0) return a;
                if (index == 1) return d1;
                if (index == 2) return c;
                Console.WriteLine("Помилка: невірний індекс.");
                return 0;
            }
            set
            {
                if (index == 0) a = value;
                else if (index == 1) d1 = value;
                else if (index == 2) c = value;
                else Console.WriteLine("Помилка: невірний індекс.");
            }
        }

        public static Romb operator ++(Romb r)
        {
            r.a++;
            r.d1++;
            return r;
        }

        public static Romb operator --(Romb r)
        {
            r.a--;
            r.d1--;
            return r;
        }

        public static bool operator true(Romb r)
        {
            return Math.Abs(r.d1 - r.a * Math.Sqrt(2)) < 0.1;
        }

        public static bool operator false(Romb r)
        {
            return !(Math.Abs(r.d1 - r.a * Math.Sqrt(2)) < 0.1);
        }

        public static Romb operator *(Romb r, int scalar)
        {
            return new Romb(r.a * scalar, r.d1 * scalar, r.c);
        }

        public static implicit operator string(Romb r)
        {
            return $"a={r.a}, d1={r.d1}, колір={r.c}";
        }

        public static explicit operator Romb(string s)
        {
            string[] parts = s.Split(';');
            if (parts.Length == 3 && int.TryParse(parts[0], out int side) &&
                int.TryParse(parts[1], out int diag) && int.TryParse(parts[2], out int color))
            {
                return new Romb(side, diag, color);
            }
            return new Romb(0, 0, 0);
        }

        public override string ToString()
        {
            return $"a={a}, d1={d1}, колір={c}";
        }
    }

    // ЗАВДАННЯ 2.4 - Клас VectorUshort
    class VectorUshort
    {
        protected ushort[] ArrayUShort;
        protected uint num;
        protected int codeError;
        protected static uint num_vs = 0;

        public VectorUshort()
        {
            num = 1;
            ArrayUShort = new ushort[num];
            ArrayUShort[0] = 0;
            num_vs++;
        }

        public VectorUshort(uint size)
        {
            num = size;
            ArrayUShort = new ushort[num];
            for (int i = 0; i < num; i++) ArrayUShort[i] = 0;
            num_vs++;
        }

        public VectorUshort(uint size, ushort initVal)
        {
            num = size;
            ArrayUShort = new ushort[num];
            for (int i = 0; i < num; i++) ArrayUShort[i] = initVal;
            num_vs++;
        }

        ~VectorUshort()
        {
            Console.WriteLine($"Видалено вектор розміром {num}");
        }

        public void Output()
        {
            Console.Write("[ ");
            for (int i = 0; i < num; i++) Console.Write(ArrayUShort[i] + " ");
            Console.WriteLine("]");
        }

        public static uint GetVectorCount()
        {
            return num_vs;
        }

        public ushort this[uint index]
        {
            get
            {
                if (index >= num) { codeError = -1; return 0; }
                return ArrayUShort[index];
            }
            set
            {
                if (index >= num) codeError = -1;
                else ArrayUShort[index] = value;
            }
        }

        public static VectorUshort operator ++(VectorUshort v)
        {
            for (uint i = 0; i < v.num; i++) v[i]++;
            return v;
        }

        public static VectorUshort operator --(VectorUshort v)
        {
            for (uint i = 0; i < v.num; i++) v[i]--;
            return v;
        }

        public static bool operator true(VectorUshort v)
        {
            if (v.num == 0) return false;
            for (uint i = 0; i < v.num; i++)
            {
                if (v[i] != 0) return true;
            }
            return false;
        }

        public static bool operator false(VectorUshort v)
        {
            if (v.num == 0) return true;
            for (uint i = 0; i < v.num; i++)
            {
                if (v[i] != 0) return false;
            }
            return true;
        }

        public static bool operator !(VectorUshort v)
        {
            return v.num != 0;
        }

        public static VectorUshort operator ~(VectorUshort v)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = (ushort)~v[i];
            return res;
        }

        public static VectorUshort operator +(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)0;
                ushort val2 = i < v2.num ? v2[i] : (ushort)0;
                res[i] = (ushort)(val1 + val2);
            }
            return res;
        }

        public static VectorUshort operator +(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = (ushort)(v[i] + scalar);
            return res;
        }

        public static VectorUshort operator -(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)0;
                ushort val2 = i < v2.num ? v2[i] : (ushort)0;
                res[i] = (ushort)(val1 - val2);
            }
            return res;
        }

        public static VectorUshort operator -(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = (ushort)(v[i] - scalar);
            return res;
        }

        public static VectorUshort operator *(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)1;
                ushort val2 = i < v2.num ? v2[i] : (ushort)1;
                res[i] = (ushort)(val1 * val2);
            }
            return res;
        }

        public static VectorUshort operator *(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = (ushort)(v[i] * scalar);
            return res;
        }

        public static VectorUshort operator /(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)0;
                ushort val2 = i < v2.num ? v2[i] : (ushort)1;
                res[i] = val2 == 0 ? (ushort)0 : (ushort)(val1 / val2);
            }
            return res;
        }

        public static VectorUshort operator /(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = scalar == 0 ? (ushort)0 : (ushort)(v[i] / scalar);
            return res;
        }

        public static VectorUshort operator %(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)0;
                ushort val2 = i < v2.num ? v2[i] : (ushort)1;
                res[i] = val2 == 0 ? (ushort)0 : (ushort)(val1 % val2);
            }
            return res;
        }

        public static VectorUshort operator %(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = scalar == 0 ? (ushort)0 : (ushort)(v[i] % scalar);
            return res;
        }

        public static VectorUshort operator |(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)0;
                ushort val2 = i < v2.num ? v2[i] : (ushort)0;
                res[i] = (ushort)(val1 | val2);
            }
            return res;
        }

        public static VectorUshort operator |(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = (ushort)(v[i] | scalar);
            return res;
        }

        public static VectorUshort operator ^(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)0;
                ushort val2 = i < v2.num ? v2[i] : (ushort)0;
                res[i] = (ushort)(val1 ^ val2);
            }
            return res;
        }

        public static VectorUshort operator ^(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = (ushort)(v[i] ^ scalar);
            return res;
        }

        public static VectorUshort operator &(VectorUshort v1, VectorUshort v2)
        {
            uint maxSize = Math.Max(v1.num, v2.num);
            VectorUshort res = new VectorUshort(maxSize);
            for (uint i = 0; i < maxSize; i++)
            {
                ushort val1 = i < v1.num ? v1[i] : (ushort)0;
                ushort val2 = i < v2.num ? v2[i] : (ushort)0;
                res[i] = (ushort)(val1 & val2);
            }
            return res;
        }

        public static VectorUshort operator &(VectorUshort v, ushort scalar)
        {
            VectorUshort res = new VectorUshort(v.num);
            for (uint i = 0; i < v.num; i++) res[i] = (ushort)(v[i] & scalar);
            return res;
        }

        public static VectorUshort operator >>(VectorUshort v1, int shift)
        {
            VectorUshort res = new VectorUshort(v1.num);
            for (uint i = 0; i < v1.num; i++) res[i] = (ushort)(v1[i] >> shift);
            return res;
        }

        public static VectorUshort operator <<(VectorUshort v1, int shift)
        {
            VectorUshort res = new VectorUshort(v1.num);
            for (uint i = 0; i < v1.num; i++) res[i] = (ushort)(v1[i] << shift);
            return res;
        }

        public static bool operator ==(VectorUshort v1, VectorUshort v2)
        {
            if (v1.num != v2.num) return false;
            for (uint i = 0; i < v1.num; i++)
            {
                if (v1[i] != v2[i]) return false;
            }
            return true;
        }

        public static bool operator !=(VectorUshort v1, VectorUshort v2)
        {
            return !(v1 == v2);
        }

        public static bool operator >(VectorUshort v1, VectorUshort v2)
        {
            uint minSize = Math.Min(v1.num, v2.num);
            for (uint i = 0; i < minSize; i++)
            {
                if (v1[i] <= v2[i]) return false;
            }
            return true;
        }

        public static bool operator <(VectorUshort v1, VectorUshort v2)
        {
            uint minSize = Math.Min(v1.num, v2.num);
            for (uint i = 0; i < minSize; i++)
            {
                if (v1[i] >= v2[i]) return false;
            }
            return true;
        }

        public static bool operator >=(VectorUshort v1, VectorUshort v2)
        {
            uint minSize = Math.Min(v1.num, v2.num);
            for (uint i = 0; i < minSize; i++)
            {
                if (v1[i] < v2[i]) return false;
            }
            return true;
        }

        public static bool operator <=(VectorUshort v1, VectorUshort v2)
        {
            uint minSize = Math.Min(v1.num, v2.num);
            for (uint i = 0; i < minSize; i++)
            {
                if (v1[i] > v2[i]) return false;
            }
            return true;
        }

        public override bool Equals(object obj)
        {
            if (obj is VectorUshort v) return this == v;
            return false;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }

    public struct StadiumStruct
    {
        public string Name;
        public string Address;
        public int Capacity;
        public string Sports;

        public StadiumStruct(string name, string address, int capacity, string sports)
        {
            Name = name;
            Address = address;
            Capacity = capacity;
            Sports = sports;
        }

        public override string ToString()
        {
            return $"{Name}, {Address}, {Capacity}, {Sports}";
        }
    }

    public record StadiumRecord(string Name, string Address, int Capacity, string Sports);

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ЗАВДАННЯ 1.4
            Console.WriteLine("=== ЗАВДАННЯ 1.4 ===");
            Romb r = new Romb(5, 7, 1);
            Console.WriteLine($"Створення: {r}");
            r++;
            Console.WriteLine($"Інкремент: {r}");
            r = r * 3;
            Console.WriteLine($"Множення: {r}");
            Console.WriteLine($"Чи квадрат?: {(r ? "Так" : "Ні")}");
            Romb fromStr = (Romb)"10;14;3";
            Console.WriteLine($"З рядка: {fromStr}");

            // ЗАВДАННЯ 2.4
            Console.WriteLine("\n=== ЗАВДАННЯ 2.4 ===");
            VectorUshort v1 = new VectorUshort(3, 10);
            VectorUshort v2 = new VectorUshort(4, 5);
            Console.Write("v1: "); v1.Output();
            Console.Write("v2: "); v2.Output();
            Console.Write("v1 + v2: "); (v1 + v2).Output();
            Console.Write("v1 * 2: "); (v1 * 2).Output();
            Console.WriteLine($"v1 == v2: {v1 == v2}");
            Console.WriteLine($"Векторів створено: {VectorUshort.GetVectorCount()}");

            // ЗАВДАННЯ 3.14
            Console.WriteLine("\n=== ЗАВДАННЯ 3.14 ===");
            Task314_Struct();
            Task314_Tuple();
            Task314_Record();

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void Task314_Struct()
        {
            Console.WriteLine("[Структура]");
            List<StadiumStruct> list = new List<StadiumStruct>
            {
                new StadiumStruct("Олімпійський", "Київ", 70000, "Футбол"),
                new StadiumStruct("Арена Львів", "Львів", 34000, "Футбол"),
                new StadiumStruct("Чорноморець", "Одеса", 34000, "Футбол"),
                new StadiumStruct("Металіст", "Харків", 40000, "Футбол")
            };

            Console.WriteLine("До видалення:");
            list.ForEach(s => Console.WriteLine(s));

            string nameToDelete = "Арена Львів";
            list.RemoveAll(s => s.Name == nameToDelete);
            Console.WriteLine($"Після видалення '{nameToDelete}':");
            list.ForEach(s => Console.WriteLine(s));

            int index = 1;
            var new1 = new StadiumStruct("Новий 1", "Дніпро", 30000, "Регбі");
            var new2 = new StadiumStruct("Новий 2", "Дніпро", 30000, "Легка атлетика");
            if (index < list.Count)
            {
                list.Insert(index + 1, new1);
                list.Insert(index + 2, new2);
            }
            Console.WriteLine($"Після додавання 2 елементів після індексу {index}:");
            list.ForEach(s => Console.WriteLine(s));
        }

        static void Task314_Tuple()
        {
            Console.WriteLine("[Кортеж]");
            List<(string Name, string Address, int Capacity, string Sports)> list = new List<(string, string, int, string)>
            {
                ("Олімпійський", "Київ", 70000, "Футбол"),
                ("Арена Львів", "Львів", 34000, "Футбол"),
                ("Чорноморець", "Одеса", 34000, "Футбол"),
                ("Металіст", "Харків", 40000, "Футбол")
            };

            Console.WriteLine("До видалення:");
            list.ForEach(s => Console.WriteLine($"{s.Name}, {s.Address}"));

            string nameToDelete = "Арена Львів";
            list.RemoveAll(s => s.Name == nameToDelete);
            Console.WriteLine($"Після видалення '{nameToDelete}':");
            list.ForEach(s => Console.WriteLine($"{s.Name}, {s.Address}"));

            int index = 1;
            var new1 = ("Новий 1", "Дніпро", 30000, "Регбі");
            var new2 = ("Новий 2", "Дніпро", 30000, "Легка атлетика");
            if (index < list.Count)
            {
                list.Insert(index + 1, new1);
                list.Insert(index + 2, new2);
            }
            Console.WriteLine($"Після додавання 2 елементів після індексу {index}:");
            list.ForEach(s => Console.WriteLine($"{s.Name}, {s.Address}"));
        }

        static void Task314_Record()
        {
            Console.WriteLine("[Запис]");
            List<StadiumRecord> list = new List<StadiumRecord>
            {
                new StadiumRecord("Олімпійський", "Київ", 70000, "Футбол"),
                new StadiumRecord("Арена Львів", "Львів", 34000, "Футбол"),
                new StadiumRecord("Чорноморець", "Одеса", 34000, "Футбол"),
                new StadiumRecord("Металіст", "Харків", 40000, "Футбол")
            };

            Console.WriteLine("До видалення:");
            list.ForEach(s => Console.WriteLine(s));

            string nameToDelete = "Арена Львів";
            list.RemoveAll(s => s.Name == nameToDelete);
            Console.WriteLine($"Після видалення '{nameToDelete}':");
            list.ForEach(s => Console.WriteLine(s));

            int index = 1;
            var new1 = new StadiumRecord("Новий 1", "Дніпро", 30000, "Регбі");
            var new2 = new StadiumRecord("Новий 2", "Дніпро", 30000, "Легка атлетика");
            if (index < list.Count)
            {
                list.Insert(index + 1, new1);
                list.Insert(index + 2, new2);
            }
            Console.WriteLine($"Після додавання 2 елементів після індексу {index}:");
            list.ForEach(s => Console.WriteLine(s));
        }
    }
}
