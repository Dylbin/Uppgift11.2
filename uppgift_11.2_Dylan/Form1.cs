using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uppgift_11._2_Dylan
{
    public partial class Form1 : Form
    {
        Resa[] resor = new Resa[1000];
        int antalResor = 0;
        private object lst_Info;

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Boka_Click(object sender, EventArgs e)
        {
            string kund = tbx_Kund.Text;
            string destination = tbx_Dest.Text;
            int antalDagar = int.Parse(tbx_Dagar.Text);
            //::::::::::::::::::::::::::::::::::::::://
            Resa nyResa = new Resa(kund, destination, antalDagar);
            resor[AntalResor] = nyResa;
            //::::::::::::::::::::::::::::::::::::::://
            MessageBox.Show("Resa bokad!", "Bekräftelse", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //:::::::::::::::::::::::::::::::::::::::://
            tbx_Kund.Text = "";
            tbx_Dest.Text = "";
            tbx_Dagar.Text = "";
        }

        private int AntalResor { get; }

        public class Resa
        {
            public string Kund { get; private set; }        // Changed to public property
            public string Destination { get; private set; } // Changed to public property
            public int AntalDagar { get; private set; }     // Changed to public property

            public Resa(string kund, string destination, int antalDagar)
            {
                Kund = kund;
                Destination = destination;
                AntalDagar = antalDagar;
            }

            public override string ToString()
            {
                return $"{Kund} - {Destination} ({AntalDagar} dagar)";
            }
        }

        private Resa[] GetResor()
        {
            return resor;
        }

        private void button1_Click(object sender, EventArgs e, Resa[] resor )
        {
            Lst_Info.Items.Clear();
            string kundNamn = tbx_kundSök.Text;

            for (int i = 0; i < AntalResor; i++)
            {
                // Compare the Kund property of the Resa object to kundNamn
                if (resor[i].Kund == kundNamn)
                {
                    Lst_Info.Items.Add(resor[i] );
                }
            }
        }


    }
}
