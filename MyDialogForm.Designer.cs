namespace Billing
{
	partial class MyDialogForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.Display_Bill_No = new System.Windows.Forms.TextBox();
			this.Cancel = new System.Windows.Forms.Button();
			this.OK = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label1.Location = new System.Drawing.Point(329, 105);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(96, 20);
			this.label1.TabIndex = 0;
			this.label1.Text = "Enter Bill No";
			// 
			// Display_Bill_No
			// 
			this.Display_Bill_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Display_Bill_No.Location = new System.Drawing.Point(239, 142);
			this.Display_Bill_No.Name = "Display_Bill_No";
			this.Display_Bill_No.Size = new System.Drawing.Size(309, 26);
			this.Display_Bill_No.TabIndex = 1;
			// 
			// Cancel
			// 
			this.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Cancel.Location = new System.Drawing.Point(239, 174);
			this.Cancel.Name = "Cancel";
			this.Cancel.Size = new System.Drawing.Size(146, 28);
			this.Cancel.TabIndex = 2;
			this.Cancel.Text = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
			// 
			// OK
			// 
			this.OK.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.OK.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.OK.Location = new System.Drawing.Point(391, 174);
			this.OK.Name = "OK";
			this.OK.Size = new System.Drawing.Size(157, 28);
			this.OK.TabIndex = 3;
			this.OK.Text = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new System.EventHandler(this.Ok_Click);
			// 
			// MyDialogForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ButtonShadow;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.OK);
			this.Controls.Add(this.Cancel);
			this.Controls.Add(this.Display_Bill_No);
			this.Controls.Add(this.label1);
			this.Name = "MyDialogForm";
			this.Text = "MyDialogForm";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox Display_Bill_No;
		private System.Windows.Forms.Button Cancel;
		private System.Windows.Forms.Button OK;
	}
}