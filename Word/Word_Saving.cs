using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

using Table = Spire.Doc.Table;
using TableCell = Spire.Doc.TableCell;
using TableRow = Spire.Doc.TableRow;
using Section = Spire.Doc.Section;

namespace Billing.Word
{
	internal class Word_Saving
	{
		static void PreDefined(Spire.Doc.Document document, int page_no)
		{
			// Set the page size to A4 (8.27 x 11.69 inches)
			document.Sections[page_no].PageSetup.PageSize = PageSize.A4;

			// Set the margins to 1 inch on all sides
			document.Sections[page_no].PageSetup.Margins.Left = 24f;
			document.Sections[page_no].PageSetup.Margins.Right = 24f;
			document.Sections[page_no].PageSetup.Margins.Top = 24f;
			document.Sections[page_no].PageSetup.Margins.Bottom = 24f;

			var table = document.Sections[page_no].AddTable(true);
			table.ResetCells(1, 1);

			table = document.Sections[page_no].AddTable(true);
			table.ResetCells(1, 3);

			table = document.Sections[page_no].AddTable(true);
			table.ResetCells(2, 6);

			table = document.Sections[page_no].AddTable(true);
			table.ResetCells(1, 4);

			table = document.Sections[page_no].AddTable(true);
			table.ResetCells(2, 1);
		}

		static void Cell_1_maker(Document document, List<List<String>> content, int page_no)
		{
			List<String> content1 = content[0];
			List<String> content2 = content[1];
			List<String> content3 = content[2];
			List<String> content4 = content[3];
			List<String> content5 = content[4];

			String total_content;
			int len;
			List<int> segment_len;
			var table = document.Sections[page_no].Tables[0];
			ParagraphStyle style;
			Spire.Doc.Documents.Paragraph p;
			TableCell cell = cell = table.Rows[0].Cells[0];
			TableRow row = row = table.Rows[0];
			TextSelection selection;
			Font font;
			Image fakeImage;
			Graphics graphics;
			SizeF size;
			int size_demand = 740;
			string[] phrases;

			int paragraph_no = 0;

			cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
			row.Height = 1.1f * 72f;

			//content1
			if (!(String.IsNullOrEmpty(content1[2]) || String.IsNullOrWhiteSpace(content1[2])))
			{
				//formatting starts
				total_content = "";
				len = 86 - content1[0].Length - content1[1].Length - content1[2].Length;
				segment_len = new List<int>();
				segment_len.Add(content1[0].Length);
				segment_len.Add((int)(195 - (content1[0].Length + content1[1].Length + content1[2].Length) * (195 / 86)) / (content1.Count() - 1));

				segment_len.Add(content1[1].Length);
				segment_len.Add((int)(195 - ((content1[0].Length + content1[1].Length + content1[2].Length) * (195 / 86)) - segment_len[1]));
				segment_len.Add(content1[2].Length);

				total_content = total_content + content1[0] + "  " + content1[1] + "  " + content1[2];
				//formating end

				cell.AddParagraph();
				style = new ParagraphStyle(document);
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				cell.Paragraphs[paragraph_no].Text = total_content;

				selection = document.FindString(total_content, true, true);
				font = selection.GetAsOneRange().CharacterFormat.Font;
				fakeImage = new Bitmap(1, 1);
				graphics = Graphics.FromImage(fakeImage);

				size = graphics.MeasureString(total_content, font);

				if (String.IsNullOrEmpty(content1[0]) || String.IsNullOrWhiteSpace(content1[0]))
				{
					p.Format.HorizontalAlignment = HorizontalAlignment.Right;
					size_demand = 450;
				}

				while ((int)((size.Width) / 10) * 10 != size_demand)
				{
					if ((int)((size.Width) / 10) * 10 > size_demand)
					{
						if (total_content[content1[0].Length] == ' ' && content1[0].Length != 0)
						{
							total_content = total_content.Remove(content1[0].Length, 1);
						}
						if (total_content[total_content.Length - content1[2].Length - 1] == ' ')
						{
							total_content = total_content.Remove(total_content.Length - content1[2].Length - 1, 1);
						}
						if (total_content[content1[0].Length] != ' ' && total_content[total_content.Length - content1[2].Length - 1] != ' ')
						{
							break;
						}
						size = graphics.MeasureString(total_content, font);
					}
					else
					{
						if (content1[0].Length != 0)
						{
							total_content = total_content.Insert(content1[0].Length, " ");
						}
						total_content = total_content.Insert(total_content.Length - content1[2].Length, " ");
						size = graphics.MeasureString(total_content, font);
					}
				}
				cell.Paragraphs[paragraph_no].Text = total_content;

				/*foreach (DocumentObject obj in cell.Paragraphs[paragraph_no].ChildObjects)
				{
					if (obj is TextRange)
					{
						TextRange range = obj as TextRange;
						if (range.Text == content1[1])
						{
							range.CharacterFormat.Bold = true;
						}
					}
				}*/
				phrases = cell.Paragraphs[paragraph_no].Text.Split(new string[] { content1[1] }, StringSplitOptions.None);
				cell.Paragraphs[paragraph_no].Text = "";
				for (int i = 0; i < phrases.Length; i++)
				{
					cell.Paragraphs[paragraph_no].AppendText(phrases[i]);
					if (i < phrases.Length - 1)
					{
						TextRange text = cell.Paragraphs[paragraph_no].AppendText(content1[1]);
						text.CharacterFormat.Bold = true;
					}
				}
				paragraph_no++;
			}
			else if (!(String.IsNullOrEmpty(content1[1]) || String.IsNullOrWhiteSpace(content1[1])))
			{
				//formatting starts
				total_content = "";
				len = 86 - content1[0].Length - content1[1].Length;
				segment_len = new List<int>();
				segment_len.Add(content1[0].Length);
				segment_len.Add((int)(195 - (content1[0].Length + content1[1].Length) * (195 / 86)));

				segment_len.Add(content1[1].Length);

				total_content = total_content + content1[0] + String.Concat(Enumerable.Repeat(" ", segment_len[1])) + content1[1];
				//formating end

				cell.AddParagraph();
				style = new ParagraphStyle(document);
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				cell.Paragraphs[paragraph_no].Text = total_content;

				selection = document.FindString(total_content, true, true);
				font = selection.GetAsOneRange().CharacterFormat.Font;
				fakeImage = new Bitmap(1, 1);
				graphics = Graphics.FromImage(fakeImage);

				size = graphics.MeasureString(total_content, font);

				size_demand = 900;

				while ((int)((size.Width) / 10) * 10 != size_demand / 2)
				{
					if ((int)((size.Width) / 10) * 10 > size_demand / 2)
					{
						if (total_content[content1[0].Length] == ' ')
						{
							total_content = total_content.Remove(content1[0].Length, 1);
						}
						if (total_content[total_content.Length - content1[1].Length - 1] == ' ')
						{
							total_content = total_content.Remove(total_content.Length - content1[1].Length - 1, 1);
						}
						if (total_content[content1[0].Length] != ' ' && total_content[total_content.Length - content1[1].Length - 1] != ' ')
						{
							break;
						}
						size = graphics.MeasureString(total_content, font);
					}
					else
					{
						total_content = total_content.Insert(content1[0].Length, " ");
						total_content = total_content.Insert(total_content.Length - content1[1].Length, " ");
						size = graphics.MeasureString(total_content, font);
					}
				}
				cell.Paragraphs[paragraph_no].Text = total_content;

				phrases = cell.Paragraphs[paragraph_no].Text.Split(new string[] { content1[1] }, StringSplitOptions.None);
				cell.Paragraphs[paragraph_no].Text = "";
				for (int i = 0; i < phrases.Length; i++)
				{
					cell.Paragraphs[paragraph_no].AppendText(phrases[i]);
					if (i < phrases.Length - 1)
					{
						TextRange text = cell.Paragraphs[paragraph_no].AppendText(content1[1]);
						text.CharacterFormat.Bold = true;
					}
				}
				paragraph_no++;
			}
			else if (!(String.IsNullOrEmpty(content1[0]) || String.IsNullOrWhiteSpace(content1[0])))
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				cell.Paragraphs[paragraph_no].Text = content1[0];
				paragraph_no++;
			}

			//content2
			if (!(String.IsNullOrEmpty(content2[1]) || String.IsNullOrWhiteSpace(content2[1])))
			{
				//formatting starts
				total_content = "";
				len = 86 - content2[0].Length - content2[1].Length;
				segment_len = new List<int>();
				segment_len.Add(content2[0].Length);
				segment_len.Add((int)(195 - (content2[0].Length + content2[1].Length) * (195 / 86)));

				segment_len.Add(content2[1].Length);

				total_content = total_content + content2[0] + String.Concat(Enumerable.Repeat(" ", segment_len[1])) + content2[1];
				//formating end

				style = new ParagraphStyle(document);

				cell.AddParagraph();
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				cell.Paragraphs[paragraph_no].Text = total_content;

				selection = document.FindString(total_content, true, true);
				font = selection.GetAsOneRange().CharacterFormat.Font;
				fakeImage = new Bitmap(1, 1);
				graphics = Graphics.FromImage(fakeImage);

				size = graphics.MeasureString(total_content, font);

				size_demand = 740;

				while ((int)((size.Width) / 10) * 10 != size_demand)
				{
					if ((int)((size.Width) / 10) * 10 > size_demand)
					{
						if (total_content[content2[0].Length] == ' ')
						{
							total_content = total_content.Remove(content2[0].Length, 1);
						}
						if (total_content[total_content.Length - content2[1].Length - 1] == ' ')
						{
							total_content = total_content.Remove(total_content.Length - content2[1].Length - 1, 1);
						}
						if (total_content[content2[0].Length] != ' ' && total_content[total_content.Length - content2[1].Length - 1] != ' ')
						{
							break;
						}
						size = graphics.MeasureString(total_content, font);
					}
					else
					{
						total_content = total_content.Insert(content2[0].Length, " ");
						total_content = total_content.Insert(total_content.Length - content2[1].Length, " ");
						size = graphics.MeasureString(total_content, font);
					}
				}
				cell.Paragraphs[paragraph_no].Text = total_content;
				paragraph_no++;
			}
			else if (!(String.IsNullOrEmpty(content2[0]) || String.IsNullOrWhiteSpace(content2[0])))
			{
				style = new ParagraphStyle(document);

				cell.AddParagraph();
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				cell.Paragraphs[paragraph_no].Text = content2[0];
				paragraph_no++;
			}

			//content3
			cell.AddParagraph();
			style = new ParagraphStyle(document);
			p = cell.Paragraphs[paragraph_no];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 24;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			p.Format.HorizontalAlignment = HorizontalAlignment.Center;
			cell.Paragraphs[paragraph_no].Text = content3[0];
			paragraph_no++;

			//content4
			if (!(String.IsNullOrEmpty(content4[0]) || String.IsNullOrWhiteSpace(content4[0])))
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 16;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				p.Format.HorizontalAlignment = HorizontalAlignment.Center;
				cell.Paragraphs[paragraph_no].Text = content4[0];
				paragraph_no++;
			}

			//content5
			if (!(String.IsNullOrEmpty(content5[0]) || String.IsNullOrWhiteSpace(content5[0])))
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 12;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				p.Format.HorizontalAlignment = HorizontalAlignment.Center;
				cell.Paragraphs[paragraph_no].Text = content5[0];
				paragraph_no++;
			}

			if (paragraph_no == 5)
			{
				cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
				row.Height = 1.1f * 72f;
			}
			else if (paragraph_no == 4)
			{
				cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
				row.Height = 1.1f * 72f;
			}
			else if (paragraph_no == 3)
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);
				p = cell.Paragraphs[paragraph_no];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);

				cell.Paragraphs[paragraph_no].Text = "";

				cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
				row.Height = 1.1f * 72f;
			}
			else if (paragraph_no == 2)
			{
				cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
				row.Height = 0.6f * 72f;
			}
			else if (paragraph_no == 1)
			{
				cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
				row.Height = 0.3f * 72f;
			}
		}

		static void Cell_2_maker(Document document, List<List<String>> content_with_property, int page_no)
		{
			List<String> content = content_with_property[0];
			List<String> unbold_content = content_with_property[1];
			//content1.1
			var table = document.Sections[page_no].Tables[1];

			TableCell cell = table.Rows[0].Cells[0];
			TableRow row = table.Rows[0];

			cell.SetCellWidth(7.87f * 72f * 0.4f, CellWidthType.Point);
			row.Height = 1f * 72f;

			cell.AddParagraph();
			ParagraphStyle style = new ParagraphStyle(document);
			Spire.Doc.Documents.Paragraph p = cell.Paragraphs[0];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 10;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.Paragraphs[0].Text = content[0];

			string[] phrases = cell.Paragraphs[0].Text.Split(new string[] { unbold_content[0] }, StringSplitOptions.None);
			cell.Paragraphs[0].Text = "";
			for (int i = 0; i < phrases.Length; i++)
			{
				cell.Paragraphs[0].AppendText(phrases[i]);
				if (i < phrases.Length - 1)
				{
					TextRange text = cell.Paragraphs[0].AppendText(unbold_content[0]);
					text.CharacterFormat.Bold = false;
				}
			}

			//content1.2
			cell.AddParagraph();
			style = new ParagraphStyle(document);
			p = cell.Paragraphs[1];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 10;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.Paragraphs[1].Text = content[1];

			TextSelection selection = document.FindString(content[1], true, true);
			Font font = selection.GetAsOneRange().CharacterFormat.Font;
			Image fakeImage = new Bitmap(1, 1);
			Graphics graphics = Graphics.FromImage(fakeImage);

			SizeF size = graphics.MeasureString(content[1], font);

			int size_demand = 290;

			string[] temp = content[1].Split(',');
			string temp3 = "";
			string temp4 = "";
			string temp5 = "";
			int count_temp = 0;
			int max_try = 1;

			foreach (string temp2 in temp)
			{
				temp3 = temp3 + temp2 + ",";
				temp5 = temp5 + temp2 + ",";

				if (count_temp != 0 && max_try < 3)
				{
					size = graphics.MeasureString(temp5, font);
					if (size.Width > size_demand)
					{
						if (temp2[0] == ' ')
						{
							temp5 = "          " + temp2 + ",";
							temp3 = temp4 + "\n          " + temp2 + ",";
							temp4 += "\n";
						}
						else
						{
							temp5 = "           " + temp2 + ",";
							temp3 = temp4 + "\n           " + temp2 + ",";
							temp4 += "\n";
						}
						count_temp = 0;
						max_try++;
					}
				}
				if (temp5.Contains(' '))
				{
					size = graphics.MeasureString(temp5, font);
					if (size.Width > size_demand)
					{
						string temp2_1 = "";
						string temp3_1 = temp4;
						string[] temp0_1 = temp5.Split(' ');
						temp3 = temp4;
						int count_temp_2 = 0;
						foreach (string temp1_1 in temp0_1)
						{
							temp3 = temp3 + temp1_1 + " ";
							temp3_1 = temp3_1 + temp1_1 + " ";
							if (count_temp_2 != 0)
							{
								size = graphics.MeasureString(temp3_1, font);

								if (size.Width > size_demand)
								{
									if (temp1_1[0] == ' ')
									{
										temp3_1 = "          " + temp1_1 + " ";
										temp3 = temp2_1 + "\n          " + temp1_1 + " ";
									}
									else
									{
										temp3_1 = "           " + temp1_1 + " ";
										temp3 = temp2_1 + "\n           " + temp1_1 + " ";
									}
									max_try++;
									count_temp_2 = 0;
								}
							}
							temp2_1 = temp3;
							count_temp_2++;
						}
						if (temp0_1.Count() != 0)
						{
							temp3 = temp3.Remove(temp3.Length - 1);
						}
					}
				}
				temp4 = temp3;
				count_temp++;
			}
			if (temp.Count() != 0)
			{
				temp3 = temp3.Remove(temp3.Length - 1);
			}
			cell.Paragraphs[1].Text = temp3;

			//content1.3
			cell.AddParagraph();
			style = new ParagraphStyle(document);
			p = cell.Paragraphs[2];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 10;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.Paragraphs[2].Text = content[2];

			//empty line
			//fourth paragraph at index 3
			cell.AddParagraph();
			style = new ParagraphStyle(document);
			p = cell.Paragraphs[3];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 10;
			style.CharacterFormat.Bold = false;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.Paragraphs[3].Text = "";

			//content1.4
			cell.AddParagraph();
			style = new ParagraphStyle(document);
			p = cell.Paragraphs[4];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 10;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.Paragraphs[4].Text = content[3];

			phrases = cell.Paragraphs[4].Text.Split(new string[] { unbold_content[1] }, StringSplitOptions.None);
			cell.Paragraphs[4].Text = "";
			for (int i = 0; i < phrases.Length; i++)
			{
				cell.Paragraphs[4].AppendText(phrases[i]);
				if (i < phrases.Length - 1)
				{
					TextRange text = cell.Paragraphs[4].AppendText(unbold_content[1]);
					text.CharacterFormat.Bold = false;
				}
			}

			//content1.5
			cell.AddParagraph();
			style = new ParagraphStyle(document);
			p = cell.Paragraphs[5];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 10;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			string total_content = content[4] + "    " + content[5];
			cell.Paragraphs[5].Text = total_content;

			selection = document.FindString(total_content, true, true);
			font = selection.GetAsOneRange().CharacterFormat.Font;
			fakeImage = new Bitmap(1, 1);
			graphics = Graphics.FromImage(fakeImage);

			size = graphics.MeasureString(total_content, font);

			size_demand = 290;

			while ((int)((size.Width) / 10) * 10 != size_demand)
			{
				if ((int)((size.Width) / 10) * 10 > size_demand)
				{
					break;
				}
				else
				{
					total_content = total_content.Insert(content[4].Length, " ");
					total_content = total_content.Insert(total_content.Length - content[5].Length, " ");
					size = graphics.MeasureString(total_content, font);
				}
			}
			cell.Paragraphs[5].Text = total_content;

			int check = 0;

			phrases = cell.Paragraphs[5].Text.Split(new string[] { unbold_content[2], unbold_content[3] }, StringSplitOptions.None);
			cell.Paragraphs[5].Text = "";
			for (int i = 0; i < phrases.Length; i++)
			{
				cell.Paragraphs[5].AppendText(phrases[i]);
				if (i < phrases.Length - 1)
				{
					if (check == 0)
					{
						TextRange text = cell.Paragraphs[5].AppendText(unbold_content[2]);
						text.CharacterFormat.Bold = false;
					}
					else if (check == 1)
					{
						TextRange text = cell.Paragraphs[5].AppendText(unbold_content[3]);
						text.CharacterFormat.Bold = false;
					}
					check++;
				}
			}
		}

		static void Cell_3_maker(Document document, List<List<String>> content_with_property, int page_no)
		{
			List<String> content = content_with_property[0];
			List<String> unbold_content = content_with_property[1];

			var table = document.Sections[page_no].Tables[1];

			TableCell cell = table.Rows[0].Cells[1];
			TableRow row = table.Rows[0];

			cell.SetCellWidth(7.87f * 72f * 0.4f, CellWidthType.Point);
			row.Height = 1f * 72f;

			ParagraphStyle style;
			Spire.Doc.Documents.Paragraph p;
			string[] phrases;

			//content 2.1 and content 2.2
			for (int paragraph_count = 0; paragraph_count < 2; paragraph_count++)
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);

				p = cell.Paragraphs[paragraph_count];

				if (paragraph_count == 0)
				{
					p = cell.Paragraphs[paragraph_count];
				}
				else if (paragraph_count == 1)
				{
					cell.AddParagraph();
					p = cell.Paragraphs[paragraph_count + 1];
				}

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = true;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				if (paragraph_count == 0)
				{
					cell.Paragraphs[paragraph_count].Text = content[paragraph_count];
				}
				else if (paragraph_count == 1)
				{
					cell.Paragraphs[paragraph_count].Text = "";
					cell.Paragraphs[paragraph_count + 1].Text = content[paragraph_count];
				}

				phrases = p.Text.Split(new string[] { unbold_content[paragraph_count] }, StringSplitOptions.None);
				p.Text = "";
				for (int i = 0; i < phrases.Length; i++)
				{
					p.AppendText(phrases[i]);
					if (i < phrases.Length - 1)
					{
						TextRange text = p.AppendText(unbold_content[paragraph_count]);
						text.CharacterFormat.Bold = false;
					}
				}
			}

			//content 2.3
			//formating starts
			String total_content = "";
			int len = 86 - content[2].Length - content[3].Length;
			List<int> segment_len = new List<int>();
			segment_len.Add(content[2].Length);
			segment_len.Add((int)(195 - (content[2].Length + content[3].Length) * (195 / 86)));

			segment_len.Add(content[3].Length);

			total_content = total_content + content[2] + String.Concat(Enumerable.Repeat(" ", segment_len[1])) + content[3];
			//formating ends

			cell.AddParagraph();
			style = new ParagraphStyle(document);
			p = cell.Paragraphs[3];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 10;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.Paragraphs[3].Text = total_content;

			int size_demand = 270;

			//spacing asjutement starts
			TextSelection selection = document.FindString(total_content, true, true);
			Font font = selection.GetAsOneRange().CharacterFormat.Font;
			Image fakeImage = new Bitmap(1, 1);
			Graphics graphics = Graphics.FromImage(fakeImage);

			SizeF size = graphics.MeasureString(total_content, font);

			while ((int)((size.Width) / 10) * 10 != size_demand)
			{
				if ((int)((size.Width) / 10) * 10 > size_demand)
				{
					if (total_content[content[2].Length] == ' ')
					{
						total_content = total_content.Remove(content[2].Length, 1);
					}
					if (total_content[total_content.Length - content[3].Length - 1] == ' ')
					{
						total_content = total_content.Remove(total_content.Length - content[3].Length - 1, 1);
					}
					if (total_content[content[2].Length] != ' ' && total_content[total_content.Length - content[3].Length - 1] != ' ')
					{
						break;
					}
					size = graphics.MeasureString(total_content, font);
				}
				else
				{
					total_content = total_content.Insert(content[2].Length, " ");
					total_content = total_content.Insert(total_content.Length - content[3].Length, " ");
					size = graphics.MeasureString(total_content, font);
				}
			}
			cell.Paragraphs[3].Text = total_content;
			//spacing asjustement ends


			int check = 0;

			phrases = cell.Paragraphs[3].Text.Split(new string[] { unbold_content[2], unbold_content[3] }, StringSplitOptions.None);
			cell.Paragraphs[3].Text = "";
			for (int i = 0; i < phrases.Length; i++)
			{
				cell.Paragraphs[3].AppendText(phrases[i]);
				if (i < phrases.Length - 1)
				{
					if (check == 0)
					{
						TextRange text = cell.Paragraphs[3].AppendText(unbold_content[2]);
						text.CharacterFormat.Bold = false;
					}
					else if (check == 1)
					{
						TextRange text = cell.Paragraphs[3].AppendText(unbold_content[3]);
						text.CharacterFormat.Bold = false;
					}
					check++;
				}
			}
			//content 2.4 and 2.5
			for (int paragraph_count = 4; paragraph_count < 6; paragraph_count++)
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);

				p = cell.Paragraphs[paragraph_count];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = true;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				cell.Paragraphs[paragraph_count].Text = content[paragraph_count];

				phrases = p.Text.Split(new string[] { unbold_content[paragraph_count] }, StringSplitOptions.None);
				p.Text = "";
				for (int i = 0; i < phrases.Length; i++)
				{
					p.AppendText(phrases[i]);
					if (i < phrases.Length - 1)
					{
						TextRange text = p.AppendText(unbold_content[paragraph_count]);
						text.CharacterFormat.Bold = false;
					}
				}
			}
		}

		static void Cell_4_maker(Document document, List<List<String>> content_with_property, int page_no)
		{
			List<String> content = content_with_property[0];
			List<String> bold_content = content_with_property[1];

			var table = document.Sections[page_no].Tables[1];

			TableCell cell = table.Rows[0].Cells[2];
			TableRow row = table.Rows[0];

			cell.SetCellWidth(7.87f * 72f * 0.2f, CellWidthType.Point);
			row.Height = 1f * 72f;

			ParagraphStyle style;
			Spire.Doc.Documents.Paragraph p;
			string[] phrases;
			for (int paragraph_count = 0; paragraph_count < 3; paragraph_count++)
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);

				p = cell.Paragraphs[paragraph_count];

				if (paragraph_count == 0)
				{
					p = cell.Paragraphs[paragraph_count];
				}
				else if (paragraph_count == 2)
				{
					cell.AddParagraph();
					p = cell.Paragraphs[paragraph_count + 1];
				}

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 10;
				style.CharacterFormat.Bold = true;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);

				if (paragraph_count == 0)
				{
					cell.Paragraphs[paragraph_count].Text = content[paragraph_count] + "  " + content[paragraph_count + 1];
				}
				else if (paragraph_count == 2)
				{
					cell.Paragraphs[paragraph_count].Text = "";
					cell.Paragraphs[paragraph_count + 1].Text = content[paragraph_count];
				}

				phrases = p.Text.Split(new string[] { bold_content[paragraph_count] }, StringSplitOptions.None);
				p.Text = "";
				for (int i = 0; i < phrases.Length; i++)
				{
					p.AppendText(phrases[i]);
					if (i < phrases.Length - 1)
					{
						TextRange text = p.AppendText(bold_content[paragraph_count]);
						text.CharacterFormat.Bold = true;
						text.CharacterFormat.FontSize = 13;
					}
				}
			}
		}

		static void Row_3_maker(Document document, List<List<String>> content_parent, int page_no)
		{
			List<String> content = content_parent[0];
			var table = document.Sections[page_no].Tables[2];
			TableRow row = table.Rows[0];
			row.Height = 0.2f * 72f;

			for (int i = 0; i < 6; i++)
			{
				TableCell cell = table.Rows[0].Cells[i];

				if (i == 0)
				{
					cell.SetCellWidth(0.1f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 1)
				{
					cell.SetCellWidth(0.4f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 2)
				{
					cell.SetCellWidth(0.128f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 3)
				{
					cell.SetCellWidth(0.102f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 4)
				{
					cell.SetCellWidth(0.07f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 5)
				{
					cell.SetCellWidth(0.2f * 7.87f * 72f, CellWidthType.Point);
				}

				ParagraphStyle style;
				Spire.Doc.Documents.Paragraph p;

				cell.AddParagraph();
				style = new ParagraphStyle(document);

				p = cell.Paragraphs[0];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 12;
				style.CharacterFormat.Bold = true;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				p.Format.HorizontalAlignment = HorizontalAlignment.Center;

				cell.Paragraphs[0].Text = content[i];
			}
		}

		static void Row_4_maker(Document document, List<List<String>> content, int page_no)
		{
			var table = document.Sections[page_no].Tables[2];
			TableRow row = table.Rows[1];
			row.Height = 5.5f * 72f;

			for (int i = 0; i < 6; i++)
			{
				TableCell cell = table.Rows[1].Cells[i];

				if (i == 0)
				{
					cell.SetCellWidth(0.1f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 1)
				{
					cell.SetCellWidth(0.4f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 2)
				{
					cell.SetCellWidth(0.128f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 3)
				{
					cell.SetCellWidth(0.102f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 4)
				{
					cell.SetCellWidth(0.07f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 5)
				{
					cell.SetCellWidth(0.2f * 7.87f * 72f, CellWidthType.Point);
				}

				for (int j = 0; j < content[i].Count(); j++)
				{
					ParagraphStyle style;
					Spire.Doc.Documents.Paragraph p;

					cell.AddParagraph();
					style = new ParagraphStyle(document);

					p = cell.Paragraphs[j];

					style.CharacterFormat.FontName = "Calibri";
					style.CharacterFormat.FontSize = 12;
					style.CharacterFormat.Bold = false;
					document.Styles.Add(style);
					p.ApplyStyle(style.Name);

					cell.Paragraphs[j].Text = content[i][j];

					if (i == 1)
					{
						cell.Paragraphs[j].Text = content[i][j] + "      " + content[6][j];
						String temp_content = content[i][j] + "      " + content[6][j];

						TextSelection selection = document.FindString(temp_content, true, true);
						Font font = selection.GetAsOneRange().CharacterFormat.Font;
						Image fakeImage = new Bitmap(1, 1);
						Graphics graphics = Graphics.FromImage(fakeImage);

						SizeF size = graphics.MeasureString(temp_content, font);
						SizeF size2 = graphics.MeasureString(content[6][j], font);

						int size_demand = 220;
						if (!(String.IsNullOrWhiteSpace(content[6][j]) || String.IsNullOrEmpty(content[6][j])))
						{
							while ((int)((size.Width - size2.Width) / 10) * 10 != size_demand)
							{
								if ((int)((size.Width - size2.Width) / 10) * 10 > size_demand)
								{
									temp_content = temp_content.Insert(content[i][j].Length, " ");
									break;
								}
								else
								{
									temp_content = temp_content.Insert(content[i][j].Length, " ");
									size = graphics.MeasureString(temp_content, font);
									size2 = graphics.MeasureString(content[6][j], font);
								}
							}
						}
						cell.Paragraphs[j].Text = temp_content;
					}
					else if (i == 5 || i == 3)
					{
						p.Format.HorizontalAlignment = HorizontalAlignment.Right;
					}
					else if (i == 4 || i == 2)
					{
						p.Format.HorizontalAlignment = HorizontalAlignment.Center;
					}
				}
			}
		}

		static void Row_5_maker(Document document, List<List<String>> content, int page_no)
		{
			var table = document.Sections[page_no].Tables[3];
			TableRow row = table.Rows[0];
			row.Height = 1.6f * 72f;

			for (int i = 0; i < 4; i++)
			{
				TableCell cell = table.Rows[0].Cells[i];

				if (i == 0)
				{
					cell.SetCellWidth(0.324f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 1)
				{
					cell.SetCellWidth(0.274f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 2)
				{
					cell.SetCellWidth(0.202f * 7.87f * 72f, CellWidthType.Point);
				}
				else if (i == 3)
				{
					cell.SetCellWidth(0.2f * 7.87f * 72f, CellWidthType.Point);
				}

				for (int j = 0; j < content[i].Count(); j++)
				{
					ParagraphStyle style;

					if (!(i == 3 && j == 6))
					{
						cell.AddParagraph();
					}
					Spire.Doc.Documents.Paragraph p = cell.Paragraphs[j];
					style = new ParagraphStyle(document);
					if (i == 2 && j == 0)
					{
						cell.AddParagraph();
						p = cell.Paragraphs[j + 1];
					}
					if (i == 2 && j == 4)
					{
						cell.AddParagraph();
						p = cell.Paragraphs[j + 2];
					}
					else if (i == 2 && j > 4)
					{
						p = cell.Paragraphs[j + 2];
					}
					else if (i == 2 && j > 0)
					{
						p = cell.Paragraphs[j + 1];
					}

					if (i == 3 && j == 5)
					{
						cell.AddParagraph();
						p = cell.Paragraphs[j + 1];
					}
					else if (i == 3 && j > 5)
					{
						if (!(i == 3 && j == 6))
						{
							p = cell.Paragraphs[j + 1];
						}
					}

					style.CharacterFormat.FontName = "Calibri";
					style.CharacterFormat.FontSize = 12;
					style.CharacterFormat.Bold = false;
					if (i == 2 || i == 3)
					{
						style.CharacterFormat.Bold = true;
					}
					/*if (i == 3 && (j == 1 || j == 5))
					{
						style.CharacterFormat.UnderlineStyle = UnderlineStyle.Thick;
					}*/
					if (i == 3 && j == 1)
					{
						style.CharacterFormat.UnderlineStyle = UnderlineStyle.Thick;
					}
					document.Styles.Add(style);
					p.ApplyStyle(style.Name);

					if (i == 2)
					{
						p.Format.HorizontalAlignment = HorizontalAlignment.Center;
					}
					else if (i == 3)
					{
						p.Format.HorizontalAlignment = HorizontalAlignment.Right;
					}
					if (!(i == 3 && j == 6))
					{
						p.Text = content[i][j];
					}
					/*if (i == 3 && j == 5)
					{
						TextSelection selection = document.FindString(content[i][j], true, true);
						Font font = selection.GetAsOneRange().CharacterFormat.Font;
						Image fakeImage = new Bitmap(1, 1);
						Graphics graphics = Graphics.FromImage(fakeImage);

						SizeF size = graphics.MeasureString(content[i][j], font);

						int size_demand = 120;

						while ((int)((size.Width) / 10) * 10 != size_demand)
						{
							content[i][j] = "_" + content[i][j];
							size = graphics.MeasureString(content[i][j], font);
						}
						p.Text = content[i][j];
					}*/
					if (i == 3 && j == 6)
					{
						var table2 = table[0, 3].AddTable(true);
						row.RowFormat.Paddings.Left = 0f;
						row.RowFormat.Paddings.Right = 0f;
						table2.ResetCells(1, 1);
						table2.Rows[0].Height = 0.22f * 72f;
						table2.Rows[0].Cells[0].SetCellWidth(0.22f * 7.87f * 72f, CellWidthType.Point);
						table2.Rows[0].RowFormat.Paddings.Right = 0f;
						Spire.Doc.Documents.Paragraph p1 = table2.Rows[0].Cells[0].AddParagraph();

						p1.ApplyStyle(style.Name);

						p1.Text = content[i][j];
						p1.Format.HorizontalAlignment = HorizontalAlignment.Right;
					}
				}
			}
		}

		static void Row_6_maker(Document document, List<List<String>> content_parent, int page_no)
		{
			List<String> content = content_parent[0];

			var table = document.Sections[page_no].Tables[4];

			TableCell cell = table.Rows[0].Cells[0];
			TableRow row = table.Rows[0];

			cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
			row.Height = 0.3f * 72f;

			//content

			ParagraphStyle style = new ParagraphStyle(document);

			cell.AddParagraph();
			Spire.Doc.Documents.Paragraph p = cell.Paragraphs[0];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 12;
			style.CharacterFormat.Bold = true;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.CellFormat.VerticalAlignment = VerticalAlignment.Middle;
			cell.Paragraphs[0].Text = content[0];
		}

		static void Row_7_maker(Document document, List<List<String>> content, int page_no)
		{
			List<String> content1 = content[0];
			List<String> bold_content = content[1];

			var table = document.Sections[page_no].Tables[4];

			TableCell cell = table.Rows[1].Cells[0];
			TableRow row = table.Rows[1];

			cell.SetCellWidth(7.87f * 72f, CellWidthType.Point);
			row.Height = 0.8f * 72f;
			//content
			//formatting starts
			String total_content = "";
			int len = 86 - content1[0].Length - content1[1].Length;
			List<int> segment_len = new List<int>();
			segment_len.Add(content1[0].Length);
			segment_len.Add((int)(195 - (content1[0].Length + content1[1].Length) * (195 / 86)));

			segment_len.Add(content1[1].Length);

			total_content = total_content + content1[0] + String.Concat(Enumerable.Repeat(" ", segment_len[1])) + content1[1];
			//formating end

			ParagraphStyle style = new ParagraphStyle(document);

			cell.AddParagraph();
			Spire.Doc.Documents.Paragraph p = cell.Paragraphs[0];

			style.CharacterFormat.FontName = "Calibri";
			style.CharacterFormat.FontSize = 8;
			style.CharacterFormat.Bold = false;
			document.Styles.Add(style);
			p.ApplyStyle(style.Name);
			cell.Paragraphs[0].Text = total_content;

			TextSelection selection = document.FindString(total_content, true, true);
			Font font = selection.GetAsOneRange().CharacterFormat.Font;
			Image fakeImage = new Bitmap(1, 1);
			Graphics graphics = Graphics.FromImage(fakeImage);

			SizeF size = graphics.MeasureString(total_content, font);

			int size_demand = 740;
			if (!(String.IsNullOrEmpty(content1[1]) || String.IsNullOrWhiteSpace(content1[1])))
			{
				while ((int)((size.Width) / 10) * 10 != size_demand)
				{
					if ((int)((size.Width) / 10) * 10 > size_demand)
					{
						total_content = total_content.Remove(content1[0].Length, 1);
						total_content = total_content.Remove(total_content.Length - content1[1].Length - 1, 1);
						size = graphics.MeasureString(total_content, font);
					}
					else
					{
						total_content = total_content.Insert(content1[0].Length, " ");
						total_content = total_content.Insert(total_content.Length - content1[1].Length, " ");
						size = graphics.MeasureString(total_content, font);
					}
				}
			}
			cell.Paragraphs[0].Text = total_content;

			string[] phrases = cell.Paragraphs[0].Text.Split(new string[] { bold_content[0] }, StringSplitOptions.None);
			cell.Paragraphs[0].Text = "";
			int i;

			for (i = 0; i < phrases.Length; i++)
			{
				cell.Paragraphs[0].AppendText(phrases[i]);
				if (i < phrases.Length - 1)
				{
					TextRange text = cell.Paragraphs[0].AppendText(bold_content[0]);
					text.CharacterFormat.Bold = true;
				}
			}

			for (i = 1; i < content1.Count - 3; i++)
			{
				cell.AddParagraph();
				style = new ParagraphStyle(document);

				p = cell.Paragraphs[i];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 8;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);

				cell.Paragraphs[i].Text = content1[i + 1];
			}

			//content
			//formatting starts
			if (!(String.IsNullOrEmpty(content1[content1.Count - 1]) || String.IsNullOrWhiteSpace(content1[content1.Count - 1])))
			{
				total_content = "";
				len = 86 - content1[content1.Count - 2].Length - content1[content1.Count - 1].Length;
				segment_len = new List<int>();
				segment_len.Add(content1[content1.Count - 2].Length);
				segment_len.Add((int)(230 - (content1[content1.Count - 2].Length + content1[content1.Count - 1].Length) * (195 / 86)));

				segment_len.Add(content1[content1.Count - 1].Length);

				total_content = total_content + content1[content1.Count - 2] + String.Concat(Enumerable.Repeat(" ", segment_len[1])) + content1[content1.Count - 1];
				//formating end

				style = new ParagraphStyle(document);

				cell.AddParagraph();
				p = cell.Paragraphs[i];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 8;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);
				cell.Paragraphs[i].Text = total_content;

				selection = document.FindString(total_content, true, true);
				font = selection.GetAsOneRange().CharacterFormat.Font;
				fakeImage = new Bitmap(1, 1);
				graphics = Graphics.FromImage(fakeImage);

				size = graphics.MeasureString(total_content, font);

				while ((int)((size.Width) / 10) * 10 != size_demand)
				{
					if ((int)((size.Width) / 10) * 10 > size_demand)
					{
						total_content = total_content.Remove(content1[content1.Count - 2].Length, 1);
						total_content = total_content.Remove(total_content.Length - content1[content1.Count - 1].Length - 1, 1);
						size = graphics.MeasureString(total_content, font);
					}
					else
					{
						total_content = total_content.Insert(content1[content1.Count - 2].Length, " ");
						total_content = total_content.Insert(total_content.Length - content1[content1.Count - 1].Length, " ");
						size = graphics.MeasureString(total_content, font);
					}
				}
				cell.Paragraphs[i].Text = total_content;
			}
			else if (!(String.IsNullOrEmpty(content1[content1.Count - 2]) || String.IsNullOrWhiteSpace(content1[content1.Count - 2])))
			{
				style = new ParagraphStyle(document);

				cell.AddParagraph();
				p = cell.Paragraphs[i];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 8;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);

				cell.Paragraphs[i].Text = content1[content1.Count - 2];
			}
			else
			{
				style = new ParagraphStyle(document);

				cell.AddParagraph();
				p = cell.Paragraphs[i];

				style.CharacterFormat.FontName = "Calibri";
				style.CharacterFormat.FontSize = 8;
				style.CharacterFormat.Bold = false;
				document.Styles.Add(style);
				p.ApplyStyle(style.Name);

				cell.Paragraphs[i].Text = "";
			}
		}

		/*static void Test()
		{
			Document document = new Document();
			Section section = document.AddSection();
			PreDefined(document);
			List<List<List<String>>> result = new List<List<List<string>>>();
			List<List<String>> result_child = new List<List<String>>();

			List<String> result_child_temp = new List<String>();
			result_child_temp.Add("11111111111111111111111");
			result_child_temp.Add("111111111111111111111111");
			result_child_temp.Add("111111111111111111111");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("1111111112");
			result_child_temp.Add("111111111");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("AAAAAAAAAAA");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("AAAAAAAAAAAAAAAAAAAAAA");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("AAAAAAAAAAAAAAAAAAaaA");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("M/s\tA");
			result_child_temp.Add("\tB");
			result_child_temp.Add("\tC");
			result_child_temp.Add("D a");
			result_child_temp.Add("E a b c");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("M");
			result_child_temp.Add("D");
			result_child_temp.Add("E");
			result_child_temp.Add("b");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("A B");
			result_child_temp.Add("test 1");
			result_child_temp.Add("test1 1");
			result_child_temp.Add("test2 2");
			result_child_temp.Add("test3 2");
			result_child_temp.Add("test4");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("A");
			result_child_temp.Add("test");
			result_child_temp.Add("test1");
			result_child_temp.Add("test2");
			result_child_temp.Add("test3");
			result_child_temp.Add("test4");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<string>>();
			result_child_temp = new List<string>();

			result_child_temp.Add("B 200");
			result_child_temp.Add("D 14");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("200");
			result_child_temp.Add("14");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<string>>();
			result_child_temp = new List<string>();

			result_child_temp.Add("  Qty.");
			result_child_temp.Add("  Description of goods");
			result_child_temp.Add("  HSN Code");
			result_child_temp.Add("  Rate");
			result_child_temp.Add("  Per");
			result_child_temp.Add("  Amount");
			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<string>>();
			result_child_temp = new List<string>();

			result_child_temp.Add("1 Kg");
			result_child_temp.Add("2 Kg");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("Leaf Springs");
			result_child_temp.Add("Leaf Springs");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("00000000");
			result_child_temp.Add("00000000");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("58.00");
			result_child_temp.Add("64.00");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("Kg");
			result_child_temp.Add("Kg");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("8584.00");
			result_child_temp.Add("4160.00");

			result_child.Add(result_child_temp);
			
			result_child_temp = new List<string>();

			result_child_temp.Add("Test");
			result_child_temp.Add("Test2");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<string>>();
			result_child_temp = new List<string>();

			result_child_temp.Add("Test");
			result_child_temp.Add(" ");
			result_child_temp.Add(" ");
			result_child_temp.Add("Test2");
			result_child_temp.Add("Test3");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("No");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add(" ");
			result_child_temp.Add(" ");
			result_child_temp.Add("Sggg 9%");
			result_child_temp.Add("cggg 9%");
			result_child_temp.Add("Round off");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("12744.00");
			result_child_temp.Add(" ");
			result_child_temp.Add(" ");
			result_child_temp.Add("1146.96");
			result_child_temp.Add("1146.96");
			result_child_temp.Add("0.08");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<string>>();
			result_child_temp = new List<string>();

			result_child_temp.Add("Amount In Word: Fifteen Thousand Thirty Eight Only");
			result_child_temp.Add("15038.00");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<string>>();
			result_child_temp = new List<string>();

			result_child_temp.Add("Ter");
			result_child_temp.Add("F");
			result_child_temp.Add("1. test");
			result_child_temp.Add("2. test");
			result_child_temp.Add("3. test");
			result_child_temp.Add("4. test");
			result_child_temp.Add("Auth");

			result_child.Add(result_child_temp);

			result_child_temp = new List<string>();

			result_child_temp.Add("Ter");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			Cell_1_maker(document, result[0]);
			Cell_2_maker(document, result[1]);
			Cell_3_maker(document, result[2]);
			Cell_4_maker(document, result[3]);
			Row_3_maker(document, result[4]);
			Row_4_maker(document, result[5]);
			Row_5_maker(document, result[6]);
			Row_6_maker(document, result[7]);
			Row_7_maker(document, result[8]);
			document.SaveToFile("D:/Document.doc", FileFormat.Doc);
		}*/
		public static void Word_Saver(List<List<List<List<String>>>> data)
		{
			Document document = new Document();

			for (int i = 0; i < data.Count(); i++)
			{
				Section section = document.AddSection();
				PreDefined(document, i);
				if (data[i].Count < 8)
				{
					return;
				}
				Cell_1_maker(document, data[i][0], i);
				Cell_2_maker(document, data[i][1], i);
				Cell_3_maker(document, data[i][2], i);
				Cell_4_maker(document, data[i][3], i);
				Row_3_maker(document, data[i][4], i);
				Row_4_maker(document, data[i][5], i);
				Row_5_maker(document, data[i][6], i);
				Row_6_maker(document, data[i][7], i);
				Row_7_maker(document, data[i][8], i);
			}
			document.SaveToFile(@"D:\Document.doc", FileFormat.Doc);
			document.Close();
			return;
		}
	}
}
