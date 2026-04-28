using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanConstructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mahasiswa mhs1 = new Mahasiswa();
            CetakHasil(mhs1);

            Console.WriteLine();

            Mahasiswa mhs2 = new Mahasiswa("12345", "Paijo");
            CetakHasil(mhs2);

            Console.WriteLine();

            Mahasiswa mhs3 = new Mahasiswa("12345", "rahmat", 4.0);
            CetakHasil(mhs3);

            Console.ReadKey();
        }
        static void CetakHasil(Mahasiswa mhs)
        {
            Console.WriteLine("Nim: {0}", mhs.Nim);
            Console.WriteLine("Nama: {0}", mhs.Nama);
            Console.WriteLine("IPK: {0}", mhs.Ipk);
        }
    }
}
