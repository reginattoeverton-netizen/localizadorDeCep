using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Text.RegularExpressions;
using System.IO;
using System.Diagnostics.Eventing.Reader;

namespace appBuscacep
{
    public partial class frmBuscaCep : Form
    {
        public frmBuscaCep()
        {
            InitializeComponent();
        }

        private void frmBuscaCep_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txtcep;
        }

        private void txtcep_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl (e.KeyChar)&& !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Digite apenas numeros no campo CEP.","Entrada Invalida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnfechar_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnPESQUISAR_Click(object sender, EventArgs e)
        {
            string cep = txtcep.Text.Trim();
            if (cep.Length > 8 || cep.Length < 8)
            {
                MessageBox.Show("CEP inválido! O CEP tem oito digitos.", "CEP Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcep.Text = string.Empty;
                txtcep.Focus();
                return;
            }
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create($"https://viacep.com.br/ws/{cep}/json/");
            request.AllowAutoRedirect = false;
            HttpWebResponse ChecaServidor = (HttpWebResponse)request.GetResponse();
            if (ChecaServidor.StatusCode != HttpStatusCode.OK)
            {
                MessageBox.Show("Servidor indisponível!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (Stream webstream = ChecaServidor.GetResponseStream())
            {
                if (webstream != null)
                {
                    using (StreamReader responseReader = new StreamReader(webstream))
                    {
                        string response = responseReader.ReadToEnd();
                        response = Regex.Replace(response, "[{},]", string.Empty);
                        response = response.Replace("\"", "");
                        string[] substrings = response.Split('\n');
                        int cont = 0;
                        foreach (var substring in substrings)
                        {
                            if (cont == 1)
                            {
                                if (substring.Contains(":"))
                                {
                                    string[] valor = substring.Split(':');
                                    if (valor.Length > 2 && valor[0].Trim().Replace("\"", "") == "erro")
                                    {
                                        MessageBox.Show("CEP não encontrado!", "Não encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        txtcep.Text = string.Empty;
                                        txtcep.Focus();
                                        return;
                                    }
                                }
                            }
                            if (cont == 2)
                            {
                                string[] valor = substring.Split(":".ToCharArray());
                                lblendereco.Text = valor[1];
                            }
                            if (cont == 3)
                            {
                                string[] valor = substring.Split(":".ToCharArray());
                                string comp = valor[1];
                                if (comp != "null")
                                {
                                    lblcomplemento.Text = comp;
                                }
                                else
                                {
                                    lblcomplemento.Text = "Sem complemento";
                                }
                            }
                            if (cont == 5)
                            {
                                string[] valor = substring.Split(":".ToCharArray());
                                lblbairro.Text = valor[1];
                            }
                            if (cont == 6)
                            {
                                string[] valor = substring.Split(":".ToCharArray());
                                lblcidade.Text = valor[1];
                            }
                            if (cont == 7)
                            {
                                string[] valor = substring.Split(":".ToCharArray());
                               lbluf.Text = valor[1];
                            }
                            cont++;
                            txtcep.Text = string.Empty;
                                this.ActiveControl = txtcep;
                        }
                    }
                }
            }
        }

        private void txtcep_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
