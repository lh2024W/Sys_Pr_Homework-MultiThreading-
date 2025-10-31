using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sys_Pr_Homework_MultiThreading_
{
    public partial class Form1 : Form
    {
        private Thread primeThread;
        private Thread fiboThread;


        private volatile bool stopPrimes = false;
        private volatile bool stopFibo = false;

        private volatile bool pausePrimes = false;
        private volatile bool pauseFibo = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStartPrimes_Click(object sender, EventArgs e)
        {
            // чтобы при повторном нажатии не запускать второй поток одновременно
            if (primeThread != null && primeThread.IsAlive)
            {
                MessageBox.Show("Генерация уже запущена.");
                return;
            }

            // очищаем список перед новым запуском
            lstPrimes.Items.Clear();

            // создаём поток
            primeThread = new Thread(GeneratePrimes);
            primeThread.IsBackground = true; // чтобы поток не мешал закрыть приложение
            primeThread.Start();
        }

        private void btnStartFibo_Click(object sender, EventArgs e)
        {
            // не даём запустить второй раз, если поток уже идёт
            if (fiboThread != null && fiboThread.IsAlive)
            {
                MessageBox.Show("Генерация Фибоначчи уже запущена.");
                return;
            }

            // можно очистить список при новом старте
            lstFibo.Items.Clear();

            fiboThread = new Thread(GenerateFibo);
            fiboThread.IsBackground = true; // чтобы не блокировал закрытие программы
            fiboThread.Start();
        }

        private void btnStopPrimes_Click(object sender, EventArgs e)
        {
            stopPrimes = true;
        }

        private void btnStopFibo_Click(object sender, EventArgs e)
        {
            stopFibo = true;
        }

        private void btnPausePrimes_Click(object sender, EventArgs e)
        {
            pausePrimes = true;
        }

        private void btnResumePrimes_Click(object sender, EventArgs e)
        {
            pausePrimes = false;
        }

        private void btnPauseFibo_Click(object sender, EventArgs e)
        {
            pauseFibo = true;
        }

        private void btnResumeFibo_Click(object sender, EventArgs e)
        {
            pauseFibo = false;
        }

        private void btnRestartPrimes_Click(object sender, EventArgs e)
        {
            // 1. сказать старому потоку "остановись"
            stopPrimes = true;
            pausePrimes = false; // на всякий случай снимаем паузу, чтобы не завис в while(pause)

            // 2. подождём чуть-чуть, чтобы поток имел шанс выйти
            Thread.Sleep(100);

            // 3. сбрасываем флаги для нового запуска
            stopPrimes = false;

            // 4. чистим список
            lstPrimes.Items.Clear();

            // 5. запускаем новый поток
            primeThread = new Thread(GeneratePrimes);
            primeThread.IsBackground = true;
            primeThread.Start();
        }

        private void btnRestartFibo_Click(object sender, EventArgs e)
        {
            // 1. остановить текущий поток
            stopFibo = true;
            pauseFibo = false; // если была пауза — снимаем, чтобы не завис

            // 2. немного подождать, чтобы поток корректно завершился
            Thread.Sleep(100);

            // 3. сбрасываем флаг, чтобы можно было запустить новый поток
            stopFibo = false;

            // 4. очищаем список
            lstFibo.Items.Clear();

            // 5. запускаем новый поток
            fiboThread = new Thread(GenerateFibo);
            fiboThread.IsBackground = true;
            fiboThread.Start();
        }


        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                    return false;
            }
            return true;
        }

        private void GeneratePrimes()
        {
            int start;
            int end;

            if (string.IsNullOrWhiteSpace(txtFrom.Text))
                start = 2;
            else
                start = int.Parse(txtFrom.Text);

            bool hasEnd = !string.IsNullOrWhiteSpace(txtTo.Text);
            if (hasEnd)
                end = int.Parse(txtTo.Text);
            else
                end = int.MaxValue;

            for (int n = start; n <= end; n++)
            {
                if (stopPrimes)
                    break;

                // пауза
                while (pausePrimes)
                {
                    if (stopPrimes) break;
                    Thread.Sleep(50);
                }
                if (stopPrimes)
                    break;

                if (IsPrime(n))
                {
                    int primeNumber = n;

                    this.BeginInvoke((Action)(() =>
                    {
                        lstPrimes.Items.Add(primeNumber);
                    }));

                    Thread.Sleep(50);
                }
            }
        }


        private void GenerateFibo()
        {
            long a = 0;
            long b = 1;

            while (true)
            {
                if (stopFibo)
                    break;

                // пауза
                while (pauseFibo)
                {
                    if (stopFibo) break;
                    Thread.Sleep(50);
                }
                if (stopFibo)
                    break;

                long current = a;

                this.BeginInvoke((Action)(() =>
                {
                    lstFibo.Items.Add(current);
                }));

                long next = a + b;
                a = b;
                b = next;

                Thread.Sleep(100);
            }
        }


        private void lstFibo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFrom_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTo_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstPrimes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
    }
}
