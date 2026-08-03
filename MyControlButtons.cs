using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billing
{
	public partial class MyControlButtons : UserControl
	{
		public event EventHandler ButtonClicked;
		public event EventHandler ButtonClicked2;
		public MyControlButtons()
		{
			InitializeComponent();
		}

		private void PreviousPage_Click(object sender, EventArgs e)
		{
			if (ButtonClicked != null)
			{
				ButtonClicked(this, EventArgs.Empty);
			}
		}

		private void NextPage_Click(object sender, EventArgs e)
		{
			if (ButtonClicked2 != null)
			{
				ButtonClicked2(this, EventArgs.Empty);
			}
		}
	}
}
