using System;

namespace TP_MODUL4_103022400079
{
    public class KodePos
    {
        public enum Kelurahan
        {
            BATUNUNGGAL, KUJANGSARI, MENGGER, WATES, CIJAURA,
            JATISARI, MARGASARI, SEKEJATI, KEBONWARU, MALEER
        }

        public static int getKodePos(Kelurahan kelurahan)
        {
            int[] postCode = { 40266, 40287, 40267, 40256, 40287, 40286, 40286, 40286, 40272, 40274 };
            return postCode[(int)kelurahan];
        }
    }
    public class DoorMachine
    {
        public enum State { TERKUNCI, TERBUKA }

        public static void Start()
        {
            State currentState = State.TERKUNCI;
            string[] conditionName = { "TERKUNCI", "TERBUKA" };

            Console.WriteLine("Kondisi awal: " + conditionName[(int)currentState]);
            while (true)
            {
                Console.Write("Masukkan kondisi (BukaPintu/KunciPintu): ");
                string getInputCondition = Console.ReadLine();

                if (string.IsNullOrEmpty(getInputCondition))
                {
                    break;
                }

                getInputCondition = getInputCondition.ToUpper();

                switch (currentState)
                {
                    case State.TERKUNCI:
                        if (getInputCondition == "BUKAPINTU")
                        {
                            currentState = State.TERBUKA;
                        }
                        else
                        {
                            currentState = State.TERKUNCI;
                        }
                        break;
                    case State.TERBUKA:
                        if (getInputCondition == "KUNCIPINTU")
                        {
                            currentState = State.TERKUNCI;
                        }
                        else
                        {
                            currentState = State.TERBUKA;
                        }
                        break;
                }
                Console.WriteLine("Kondisi pintu sekarang: " + conditionName[(int)currentState]);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cari kode pos mu");
            Console.Write("Masukkan kelurahan: ");
            string kelurahan = Console.ReadLine().ToUpper();

            KodePos.Kelurahan chosePlace = (KodePos.Kelurahan)Enum.Parse(typeof(KodePos.Kelurahan), kelurahan);
            int res = KodePos.getKodePos(chosePlace);
            Console.WriteLine("Kelurahan " + kelurahan + " memiliki kode " + res.ToString());

            Console.WriteLine();

            DoorMachine.Start();
        }
    }
}