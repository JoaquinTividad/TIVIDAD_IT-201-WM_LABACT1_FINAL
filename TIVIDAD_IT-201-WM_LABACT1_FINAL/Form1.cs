using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TIVIDAD_IT_201_WM_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        public string Slot;

        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        public void registerbutton_Click(object sender, EventArgs e)
        {
            string plate;
            plate = PlateNum_textBox.Text;
            string Slot = slot_textBox.Text;
            string newSlot;

            
            newSlot = slot_textBox.Text;
            OccupySlot(newSlot);
        }

        public void  OccupySlot(string Slot)
        {

            Button selected = (Button)
            this.Controls.Find("button" + Slot, true)[0];
            selected.BackColor = Color.Red;

            selected.Text = Slot;
        }
    }
}
