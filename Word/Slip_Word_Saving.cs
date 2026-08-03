using Spire.Doc.Documents;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Section = Spire.Doc.Section;
using Table = Spire.Doc.Table;
using TableCell = Spire.Doc.TableCell;
using TableRow = Spire.Doc.TableRow;
using Spire.Doc.Fields;

namespace Billing.Word
{
	internal class Slip_Word_Saving
	{
		static float SIZE_USED;
		static float SIZE_USED_AMOUNT;
		static float NET_SIZE_USED;
		static int paragraph_count = 0;

		public static void PreDefined(Document document)
		{
			// Set the page size to A4 (8.27 x 11.69 inches)
			document.Sections[0].PageSetup.PageSize = PageSize.A4;

			// Set the margins to 1 inch on all sides
			document.Sections[0].PageSetup.Margins.Left = 24f;
			document.Sections[0].PageSetup.Margins.Right = 24f;
			document.Sections[0].PageSetup.Margins.Top = 24f;
			document.Sections[0].PageSetup.Margins.Bottom = 24f;
		}

		public static void ParagraphMaker(Document document, String Heading, List<List<List<string>>> Item_info)
		{
			paragraph_count = 0;
			List<string> Main_Item = Item_info[0][0];
			List<List<string>> Sub_Item = Item_info[1];
			List<List<string>> Item_Quantity = Item_info[2];
			List<List<string>> Item_Rate = Item_info[3];
			List<List<string>> Item_Amount = Item_info[4];

			document.Sections[0].AddParagraph();
			document.Sections[0].Paragraphs[paragraph_count].Text = Heading;

			ParagraphStyle style = new ParagraphStyle(document);
			Spire.Doc.Documents.Paragraph p = document.Sections[0].Paragraphs[paragraph_count];

			style.CharacterFormat.FontName = "Courier New";
			style.CharacterFormat.FontSize = 10.5f;
			style.CharacterFormat.Bold = false;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);

			ParagraphStyle style2 = new ParagraphStyle(document);

			style2.CharacterFormat.FontName = "Courier New";
			style2.CharacterFormat.FontSize = 10.5f;
			style2.CharacterFormat.Bold = false;
			style2.CharacterFormat.UnderlineStyle = UnderlineStyle.Thick;
			document.Styles.Add(style2);

			TextSelection selection = document.FindString(Heading, true, true);
			Font font = selection.GetAsOneRange().CharacterFormat.Font;
			Image fakeImage = new Bitmap(1, 1);
			Graphics graphics = Graphics.FromImage(fakeImage);

			SizeF size = graphics.MeasureString("", font);

			List<float> sizes = new List<float>();

			foreach (List<String> Item_Sub_Name_1 in Sub_Item)
			{
				foreach (String Item_Sub_Name in Item_Sub_Name_1)
				{
					size = graphics.MeasureString(Item_Sub_Name, font);
					sizes.Add(size.Width);
				}
			}

			//foreach (String Item_Name in Main_Item)
			//{
			//	size = graphics.MeasureString(Item_Name, font);
			//	sizes.Add(size.Width);
			//}

			float desired_size_1 = sizes.Max();

			sizes = new List<float>();

			foreach (List<String> Item_Quantity_1 in Item_Quantity)
			{
				foreach (String Individual_quantity in Item_Quantity_1)
				{
					size = graphics.MeasureString(Individual_quantity, font);
					sizes.Add(size.Width);
				}
			}

			float desired_size_2 = sizes.Max();

			sizes = new List<float>();

			foreach (List<String> Item_Rate_1 in Item_Rate)
			{
				foreach (String Individual_rate in Item_Rate_1)
				{
					size = graphics.MeasureString(Individual_rate, font);
					sizes.Add(size.Width);
				}
			}

			float desired_size_3 = sizes.Max();

			sizes = new List<float>();

			foreach (List<String> Item_Amount_1 in Item_Amount)
			{
				foreach (String Individual_amount in Item_Amount_1)
				{
					size = graphics.MeasureString(Individual_amount, font);
					sizes.Add(size.Width);
				}
			}

			float desired_size_4 = sizes.Max();
			SIZE_USED_AMOUNT = desired_size_4;

			//if indexes are equal of sub item, quantity, etc.
			for (int i = 0; i < Sub_Item.Count(); i++)
			{
				for (int j = 0; j < Sub_Item[i].Count; j++)
				{
					size = graphics.MeasureString(Sub_Item[i][j], font);

					while (size.Width < desired_size_1+20)
					{
						Sub_Item[i][j] += "\t";
						size = graphics.MeasureString(Sub_Item[i][j] + "A", font);
					}
					
					size = graphics.MeasureString(Item_Quantity[i][j], font);

					while (size.Width < desired_size_2)
					{
						Item_Quantity[i][j] = " " + Item_Quantity[i][j];
						size = graphics.MeasureString(Item_Quantity[i][j], font);
					}

					size = graphics.MeasureString(Item_Rate[i][j], font);

					while (size.Width < desired_size_3)
					{
						Item_Rate[i][j] = " " + Item_Rate[i][j];
						size = graphics.MeasureString(Item_Rate[i][j], font);
					}

					size = graphics.MeasureString(Item_Amount[i][j], font);

					while (size.Width < desired_size_4)
					{
						Item_Amount[i][j] = " " + Item_Amount[i][j];
						size = graphics.MeasureString(Item_Amount[i][j], font);
					}
				}
			}

			for (int i = 0; i < Sub_Item.Count(); i++)
			{
				document.Sections[0].AddParagraph();
				paragraph_count++;
				p = document.Sections[0].Paragraphs[paragraph_count];
				p.Text = Main_Item[i];

				p.ApplyStyle(style2.Name);
				
				for (int j = 0; j < Sub_Item[i].Count; j++)
				{
					document.Sections[0].AddParagraph();
					paragraph_count++;
					p = document.Sections[0].Paragraphs[paragraph_count];
					if (i != Sub_Item.Count - 1 || j != Sub_Item[i].Count - 1)
					{
						p.Text = Sub_Item[i][j] + "\t" + Item_Quantity[i][j] + "  x  " + Item_Rate[i][j] + " \t" + Item_Amount[i][j];
					}
					else
					{
						p.Text = Sub_Item[i][j] + "\t" + Item_Quantity[i][j] + "  x  " + Item_Rate[i][j] + " ";
					}
					style.CharacterFormat.UnderlineStyle = UnderlineStyle.None;
					p.ApplyStyle(style.Name);
					if (i == Sub_Item.Count - 1 && j == Sub_Item[i].Count - 1)
					{
						SIZE_USED = graphics.MeasureString(p.Text, font).Width;
						TextRange textRange = p.AppendText("\t" + Item_Amount[i][j]);
						textRange.CharacterFormat.UnderlineStyle = UnderlineStyle.Double;
						NET_SIZE_USED = graphics.MeasureString(p.Text, font).Width;
					}
				}
			}
		}

		public static void ParagraphMaker2(Document document, String Heading, List<List<List<string>>> Item_total)
		{
			List<string> Total_with_discount = Item_total[5][0];
			List<string> Total_with_gst = Item_total[5][1];
			List<string> Gross_total = Item_total[5][2];

			TextSelection selection = document.FindString(Heading, true, true);
			Font font = selection.GetAsOneRange().CharacterFormat.Font;
			Image fakeImage = new Bitmap(1, 1);
			Graphics graphics = Graphics.FromImage(fakeImage);

			SizeF size = graphics.MeasureString("", font);

			List<string> sizes = new List<string>();

			Spire.Doc.Documents.Paragraph p;
			TextRange textRange;

			ParagraphStyle style = new ParagraphStyle(document);

			style.CharacterFormat.FontName = "Courier New";
			style.CharacterFormat.FontSize = 10.5f;
			style.CharacterFormat.Bold = false;
			document.Styles.Add(style);

			if (Total_with_discount.Count != 0)
			{
				p = document.Sections[0].AddParagraph();
				paragraph_count++;
				p.Text = "\t" + Total_with_discount[0];
				
				size = graphics.MeasureString(p.Text, font);

				while (size.Width < NET_SIZE_USED)
				{
					p.Text = " " + p.Text;
					size = graphics.MeasureString(p.Text, font);
				}

				p.ApplyStyle(style.Name);

				p = document.Sections[0].AddParagraph();
				paragraph_count++;
				p.Text = Total_with_discount[1] + "\t"+Total_with_discount[2];

				size = graphics.MeasureString(p.Text, font);

				while (size.Width < SIZE_USED)
				{
					p.Text = p.Text + " ";
					size = graphics.MeasureString(p.Text+"A", font);
				}

				p.Text = p.Text + "  ";

				p.ApplyStyle(style.Name);

				size = graphics.MeasureString(Total_with_discount[3], font);

				while (size.Width < SIZE_USED_AMOUNT)
				{
					Total_with_discount[3] = " " + Total_with_discount[3];
					size = graphics.MeasureString(Total_with_discount[3], font);
				}

				textRange = p.AppendText("\t" + Total_with_discount[3]);
				textRange.CharacterFormat.UnderlineStyle = UnderlineStyle.Double;
			}

			p = document.Sections[0].AddParagraph();
			p.Text = "";

			size = graphics.MeasureString(p.Text + "A", font);

			while (size.Width < SIZE_USED)
			{
				p.Text = p.Text + " ";
				size = graphics.MeasureString(p.Text + "A", font);
			}

			p.ApplyStyle(style.Name);

			size = graphics.MeasureString(Gross_total[0], font);

			while (size.Width < SIZE_USED_AMOUNT)
			{
				Gross_total[0] = " " + Gross_total[0];
				size = graphics.MeasureString(Gross_total[0], font);
			}

			textRange = p.AppendText("\t" + Gross_total[0]);
			textRange.CharacterFormat.UnderlineStyle = UnderlineStyle.Double;
		}

		public static void SlipWordSaver(List<List<List<string>>> Item_info_main)
		{
			List<int> item = new List<int>();
			Document document = new Document();
			Section section = document.AddSection();

			List<string> sizes = new List<string>();

			foreach (List<String> Item_Amount_1 in Item_info_main[4])
			{
				foreach (String Individual_amount in Item_Amount_1)
				{
					sizes.Add(Individual_amount);
				}
			}
			int maxLength = sizes.Max(str => str == null ? 0 : str.Length);

			if (Item_info_main[5][2][0].Length > maxLength)
			{
				string add = " ";
				add = String.Concat(Enumerable.Repeat(add, (Item_info_main[5][2][0].Length - maxLength)));
				for (int i = 0; i < Item_info_main[4].Count;i++)
				{
					for (int j = 0; j < Item_info_main[4][i].Count; j++)
					{
						Item_info_main[4][i][j] = add + Item_info_main[4][i][j];
					}
				}
			}

			PreDefined(document);
			ParagraphMaker(document, Item_info_main[6][0][0], Item_info_main);
			ParagraphMaker2(document, Item_info_main[6][0][0], Item_info_main);

			document.SaveToFile(@"D:\Document Slip.doc", FileFormat.Doc);
			document.Close();
		}
	}
}
