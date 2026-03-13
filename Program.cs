using System;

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
            if (parts.Length == 3 && int.TryParse(parts[0], out int side) && int.TryParse(parts[1], out int diag) && int.TryParse(parts[2], out int color))
            {
                return new Romb(side, diag, color);
            }
            return new Romb(0, 0, 0);
        }
    }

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

        ~VectorUshort() { }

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
            uint minSize = Math.Min(v1.num, v2.num);
            for (uint i = 0; i < minSize; i++)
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

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("================ РОМБ ================");
            Romb r = new Romb(5, 7, 1);
            Console.WriteLine($"[Створення] Початковий ромб: {r}");

            r++;
            Console.WriteLine($"[Операція ++] Збільшення полів: {r}");

            r--;
            Console.WriteLine($"[Операція --] Зменшення полів: {r}");

            r = r * 3;
            Console.WriteLine($"[Операція * скаляр 3] Множення сторін: {r}");

            Console.WriteLine($"[Оператор true/false] Чи є квадратом?: {(r ? "Так" : "Ні")}");

            Romb fromStr = (Romb)"10;14;3";
            Console.WriteLine($"[Явне перетворення string -> Romb] З рядка '10;14;3': {fromStr}");


            Console.WriteLine("\n\n=============== ВЕКТОР ===============");
            VectorUshort v1 = new VectorUshort(3, 10);
            VectorUshort v2 = new VectorUshort(4, 5);

            Console.Write("Вектор v1 (розмір 3, значення 10): "); v1.Output();
            Console.Write("Вектор v2 (розмір 4, значення 5):  "); v2.Output();

            Console.WriteLine("\n--- 1. Арифметичні операції ---");
            Console.Write("[v1 + v2] Додавання:      "); (v1 + v2).Output();
            Console.Write("[v1 + 2]  Дод. скаляра 2: "); (v1 + 2).Output();
            Console.Write("[v1 - v2] Віднімання:     "); (v1 - v2).Output();
            Console.Write("[v1 * v2] Множення:       "); (v1 * v2).Output();
            Console.Write("[v1 / v2] Ділення:        "); (v1 / v2).Output();
            Console.Write("[v1 % v2] Остача:         "); (v1 % v2).Output();

            Console.WriteLine("\n--- 2. Побітові операції ---");
            Console.Write("[v1 | v2] Або (OR):       "); (v1 | v2).Output();
            Console.Write("[v1 ^ v2] XOR:            "); (v1 ^ v2).Output();
            Console.Write("[v1 & v2] І (AND):        "); (v1 & v2).Output();
            Console.Write("[v1 >> 1] Зсув вправо:    "); (v1 >> 1).Output();
            Console.Write("[v1 << 1] Зсув вліво:     "); (v1 << 1).Output();
            Console.Write("[~v1]     Заперечення:    "); (~v1).Output();

            Console.WriteLine("\n--- 3. Унарні операції ---");
            v1++;
            Console.Write("[v1++] Збільшення на 1:   "); v1.Output();
            v1--;
            Console.Write("[v1--] Зменшення на 1:    "); v1.Output();
            Console.WriteLine($"[!v1]  Заперечення (!):   {!v1}");
            Console.WriteLine($"[true] Чи містить не 0?:  {(v1 ? "Так" : "Ні")}");

            Console.WriteLine("\n--- 4. Операції порівняння ---");
            Console.WriteLine($"[v1 == v2] Рівність:         {v1 == v2}");
            Console.WriteLine($"[v1 != v2] Нерівність:       {v1 != v2}");
            Console.WriteLine($"[v1 > v2]  Більше:           {v1 > v2}");
            Console.WriteLine($"[v1 < v2]  Менше:            {v1 < v2}");

            Console.WriteLine($"\n[Статистика] Всього створено векторів у пам'яті: {VectorUshort.GetVectorCount()}");

            Console.ReadLine();
        }
    }
}