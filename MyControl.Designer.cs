namespace Billing
{
	partial class MyControl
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

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.Quantity = new System.Windows.Forms.TextBox();
			this.Rate = new System.Windows.Forms.TextBox();
			this.Weight = new System.Windows.Forms.TextBox();
			this.Item_Name = new System.Windows.Forms.ComboBox();
			this.Measurement = new System.Windows.Forms.ComboBox();
			this.Amount = new System.Windows.Forms.TextBox();
			this.Item_Subname = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// Quantity
			// 
			this.Quantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Quantity.Location = new System.Drawing.Point(38, 5);
			this.Quantity.Name = "Quantity";
			this.Quantity.Size = new System.Drawing.Size(100, 26);
			this.Quantity.TabIndex = 0;
			this.Quantity.TextChanged += new System.EventHandler(this.Quantity_TextChanged);
			// 
			// Rate
			// 
			this.Rate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Rate.Location = new System.Drawing.Point(934, 3);
			this.Rate.Name = "Rate";
			this.Rate.Size = new System.Drawing.Size(100, 26);
			this.Rate.TabIndex = 1;
			this.Rate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.Rate.TextChanged += new System.EventHandler(this.Rate_TextChanged);
			// 
			// Weight
			// 
			this.Weight.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Weight.Location = new System.Drawing.Point(828, 3);
			this.Weight.Name = "Weight";
			this.Weight.Size = new System.Drawing.Size(100, 26);
			this.Weight.TabIndex = 2;
			this.Weight.TextChanged += new System.EventHandler(this.Weight_TextChanged);
			// 
			// Item_Name
			// 
			this.Item_Name.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
			this.Item_Name.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.Item_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Item_Name.FormattingEnabled = true;
			this.Item_Name.Location = new System.Drawing.Point(144, 3);
			this.Item_Name.Name = "Item_Name";
			this.Item_Name.Size = new System.Drawing.Size(493, 28);
			this.Item_Name.TabIndex = 4;
			this.Item_Name.DropDown += new System.EventHandler(this.Item_Name_DropDown);
			this.Item_Name.SelectedIndexChanged += new System.EventHandler(this.Item_Name_SelectedIndexChanged);
			this.Item_Name.TextChanged += new System.EventHandler(this.Item_Name_TextChanged);
			this.Item_Name.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Item_Name_KeyDown);
			this.Item_Name.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Item_Name_KeyUp);
			// 
			// Measurement
			// 
			this.Measurement.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Measurement.FormattingEnabled = true;
			this.Measurement.Location = new System.Drawing.Point(1040, 1);
			this.Measurement.Name = "Measurement";
			this.Measurement.Size = new System.Drawing.Size(63, 28);
			this.Measurement.TabIndex = 5;
			// 
			// Amount
			// 
			this.Amount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Amount.Location = new System.Drawing.Point(1109, 3);
			this.Amount.Name = "Amount";
			this.Amount.Size = new System.Drawing.Size(130, 26);
			this.Amount.TabIndex = 6;
			this.Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.Amount.TextChanged += new System.EventHandler(this.Amount_TextChanged);
			// 
			// Item_Subname
			// 
			this.Item_Subname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.Item_Subname.Location = new System.Drawing.Point(643, 3);
			this.Item_Subname.Name = "Item_Subname";
			this.Item_Subname.Size = new System.Drawing.Size(179, 26);
			this.Item_Subname.TabIndex = 7;
			this.Item_Subname.TextChanged += new System.EventHandler(this.Item_Subname_TextChanged);
			// 
			// MyControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.Item_Subname);
			this.Controls.Add(this.Amount);
			this.Controls.Add(this.Measurement);
			this.Controls.Add(this.Item_Name);
			this.Controls.Add(this.Weight);
			this.Controls.Add(this.Rate);
			this.Controls.Add(this.Quantity);
			this.Name = "MyControl";
			this.Size = new System.Drawing.Size(1244, 35);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox Quantity;
		private System.Windows.Forms.TextBox Rate;
		private System.Windows.Forms.TextBox Weight;
		private System.Windows.Forms.ComboBox Item_Name;
		private System.Windows.Forms.ComboBox Measurement;
		private System.Windows.Forms.TextBox Amount;
		private System.Windows.Forms.TextBox Item_Subname;
	}
}
