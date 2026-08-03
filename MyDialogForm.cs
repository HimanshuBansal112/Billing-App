using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Billing
{
	public partial class MyDialogForm : Form
	{
		public MyDialogForm(string title)
		{
			InitializeComponent();

			DialogResult = DialogResult.Cancel;
		}

		public string InputText
		{
			get { return Display_Bill_No.Text; }
			set { Display_Bill_No.Text = value; }
		}

		public System.Windows.Forms.TextBox TextBox1
		{
			get { return Display_Bill_No; }
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.OK;
			Close();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}
		public MyDialogForm()
		{
			InitializeComponent();
		}

		private void Cancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void Ok_Click(object sender, EventArgs e)
		{
			
		}
	}
}
