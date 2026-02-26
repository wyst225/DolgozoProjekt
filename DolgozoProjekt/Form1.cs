using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DolgozoProjekt
{
    public partial class Form1 : Form
    {

        List<Dolgozo> dolgozok = new List<Dolgozo>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Feladat2_Beolvasas()
        {
            StreamReader olvaso = new StreamReader("adatok.txt");
            while (!olvaso.EndOfStream)
            {
                string sor = olvaso.ReadLine();

                Dolgozo ujDolgozo = new Dolgozo(sor);
                dolgozok.Add(ujDolgozo);
            }

            olvaso.Close();
        }

        private void Feladat3_DolgozokSzama()
        {
            listBox1.Items.Add("3. feladat:");

            int darab = dolgozok.Count;

            listBox1.Items.Add($"Dolgozók száma: {darab}");
            listBox1.Items.Add("");
        }

        private void Feladat4_FiatalokFizetese()
        {
            listBox1.Items.Add("4. feladat:");

            long osszFizetes = 0;

            foreach (Dolgozo ember in dolgozok)
            {
                if (ember.Eletkor < 25)
                {
                    osszFizetes += ember.Fizetes;
                }
            }

            listBox1.Items.Add($"25 év alattiak összfizetése: {osszFizetes} Ft");
            listBox1.Items.Add("");
        }

        private void Feladat5_LegjobbFizetes()
        {
            listBox1.Items.Add("5. feladat: A legnagyobb fizetésű dolgozó adatai:");

            Dolgozo maxDolgozo = dolgozok[0];

            foreach (Dolgozo ember in dolgozok)
            {
                if (ember.Fizetes > maxDolgozo.Fizetes)
                {
                    maxDolgozo = ember;
                }
            }

            listBox1.Items.Add($"    A dolgozó neve: {maxDolgozo.VezetekNev} {maxDolgozo.KeresztNev}");
            listBox1.Items.Add($"    Neme: {maxDolgozo.Nem}");
            listBox1.Items.Add($"    Életkora: {maxDolgozo.Eletkor}");
            listBox1.Items.Add($"    Fizetése: {maxDolgozo.Fizetes} Ft");
            listBox1.Items.Add("");
        }

        private void Feladat7_DiakokFajlba()
        {
            StreamWriter iro = new StreamWriter("diakok.txt");

            foreach (Dolgozo ember in dolgozok)
            {
                if (ember.Eletkor < 18)
                {
                    iro.WriteLine($"{ember.VezetekNev} {ember.KeresztNev} {ember.Nem} {ember.Eletkor} {ember.Fizetes} Ft");
                }
            }

            iro.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            dolgozok.Clear();

            Feladat2_Beolvasas();
            Feladat3_DolgozokSzama();
            Feladat4_FiatalokFizetese();
            Feladat5_LegjobbFizetes();
            Feladat7_DiakokFajlba();
        }

        private void buttonFeladat6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add($"6. feladat: Kérem adjon meg egy összeget: {textBox1.Text}");

            int bekértÖsszeg;

            bool sikeresSzam = int.TryParse(textBox1.Text, out bekértÖsszeg);

            if (!sikeresSzam)
            {
                listBox1.Items.Add("Nem számot adott meg.");
            }
            else
            {
                bool vanIlyen = false;

                foreach (Dolgozo ember in dolgozok)
                {
                    if (ember.Fizetes > bekértÖsszeg)
                    {
                        vanIlyen = true;
                        break;
                    }
                }

                if (vanIlyen)
                {
                    listBox1.Items.Add($"    Van olyan dolgozó, akinek a fizetése {bekértÖsszeg} Ft felett van");
                }
                else
                {
                    listBox1.Items.Add($"    Nincs olyan dolgozó, akinek a fizetése {bekértÖsszeg} Ft felett van");
                }
            }
            listBox1.Items.Add("");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add($"6. feladat: Kérem adjon meg egy összeget: {textBox1.Text}");

            int bekértÖsszeg;

            bool sikeresSzam = int.TryParse(textBox1.Text, out bekértÖsszeg);

            if (!sikeresSzam)
            {
                listBox1.Items.Add("Nem számot adott meg.");
            }
            else
            {
                bool vanIlyen = false;

                foreach (Dolgozo ember in dolgozok)
                {
                    if (ember.Fizetes > bekértÖsszeg)
                    {
                        vanIlyen = true;
                        break;
                    }
                }

                if (vanIlyen)
                {
                    listBox1.Items.Add($"    Van olyan dolgozó, akinek a fizetése {bekértÖsszeg} Ft felett van");
                }
                else
                {
                    listBox1.Items.Add($"    Nincs olyan dolgozó, akinek a fizetése {bekértÖsszeg} Ft felett van");
                }
            }
            listBox1.Items.Add("");
        }
    }
}
