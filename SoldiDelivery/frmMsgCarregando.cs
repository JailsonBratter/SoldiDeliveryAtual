using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class MsgCarregando : Form
    {
        public bool Started;
        public int count { get; set; }
        Form Fundo = new Form();

        public MsgCarregando()
        {
            InitializeComponent();

        }

        /// <summary>
        /// Arredondar os objt da tela
        /// </summary>
        private void ArredondarOBJ()
        {
            this.Region = new Region(Funcoes.BorderRadius(this.Width, this.Height, true, true));
        }

        /// <summary>
        /// Metodo para definir os parametro de layout do form
        /// </summary>
        private void CriaLayout()
        {
            try
            {
                this.FormBorderStyle = FormBorderStyle.None;
                this.StartPosition = FormStartPosition.CenterScreen;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Opacity = 1;
                ArredondarOBJ();

            }
            catch (Exception err)
            {

                throw err;
            }
        }

        /// <summary>
        /// Exibe o form como dialog
        /// </summary>
        public void ShowDiag()
        {
            try
            {
                //Layout de inicialização

                CriaLayout();

                Application.DoEvents();
                ShowDialog();


            }
            catch (Exception err)
            {
                if (err.Message == "O thread estava sendo anulado.")
                {
                    this.DialogResult = DialogResult.Abort;
                    return;
                }
            }
        }

        /// <summary>
        /// Raises the <see cref="E:System.Windows.Forms.Form.Shown"/> event.
        /// </summary>
        /// <param name="e">A <see cref="T:System.EventArgs"/> that contains the event data. </param>
        protected override void OnShown(EventArgs e)
        {
            try
            {
                base.OnShown(e);
                Application.DoEvents();
                BringToFront();
                Started = true;

            }
            catch (Exception)
            {
                return;
            }

        }



        private void MsgCarregando_Load(object sender, EventArgs e)
        {
            try
            {
                //timer1.Start();


            }
            catch (Exception err)
            {

                throw err;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {

                //timer1.Stop();
            }
            catch (Exception err)
            {

                throw err;
            }
        }
    }
}
