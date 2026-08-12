using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMenu : Form, IGeneral
{
	[CompilerGenerated]
	internal class _Closure_0024__4
	{
		public Panel _0024VB_0024Local_dbRecordPanel;

		[DebuggerNonUserCode]
		public _Closure_0024__4(_Closure_0024__4 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_dbRecordPanel = other._0024VB_0024Local_dbRecordPanel;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__4()
		{
		}
	}

	[CompilerGenerated]
	internal class _Closure_0024__5
	{
		public LinkLabel _0024VB_0024Local_lnkExpandSubgroup;

		public TableLayoutPanel _0024VB_0024Local_productsPanel;

		public Image _0024VB_0024Local_rotatedExpandIcon;

		public frmMenu _0024VB_0024Me;

		[DebuggerNonUserCode]
		public _Closure_0024__5()
		{
		}

		[DebuggerNonUserCode]
		public _Closure_0024__5(_Closure_0024__5 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_lnkExpandSubgroup = other._0024VB_0024Local_lnkExpandSubgroup;
				_0024VB_0024Local_rotatedExpandIcon = other._0024VB_0024Local_rotatedExpandIcon;
				_0024VB_0024Me = other._0024VB_0024Me;
				_0024VB_0024Local_productsPanel = other._0024VB_0024Local_productsPanel;
			}
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("BackgroundWorker1")]
	private BackgroundWorker _BackgroundWorker1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("flpDisplayGroups")]
	private FlowLayoutPanel _flpDisplayGroups;

	private NameValueCollection mobjControlList;

	private SystemConfiguration mobjSysConfg;

	private ArrayList objModelArray;

	private ToolTip toolTipForDisplayGroup;

	private ToolTip toolTipForDisplaySubGroup;

	private string iconPath;

	private Image originalImage;

	private Bitmap rotatedImage;

	private DataTable dt;

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual BackgroundWorker BackgroundWorker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWorker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BackgroundWorker1 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual FlowLayoutPanel flpDisplayGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _flpDisplayGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_flpDisplayGroups = value;
		}
	}

	public frmMenu()
	{
		base.KeyDown += Form1_KeyDown;
		base.Load += frmMenu_Load;
		__ENCAddToList(this);
		objModelArray = new ArrayList();
		toolTipForDisplayGroup = new ToolTip
		{
			AutoPopDelay = 5000,
			InitialDelay = 500,
			ReshowDelay = 200
		};
		toolTipForDisplaySubGroup = new ToolTip
		{
			AutoPopDelay = 5000,
			InitialDelay = 500,
			ReshowDelay = 200
		};
		iconPath = Application.StartupPath + "\\Images\\Previous.ico";
		originalImage = Image.FromFile(iconPath);
		rotatedImage = new Bitmap(originalImage.Height, originalImage.Width);
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		this.flpDisplayGroups = new System.Windows.Forms.FlowLayoutPanel();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(200, 100);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.Panel1.Controls.Add(this.btnExit);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 551);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1372, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(1301, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.flpDisplayGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.flpDisplayGroups.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.flpDisplayGroups;
		location = new System.Drawing.Point(2, 4);
		flowLayoutPanel.Location = location;
		this.flpDisplayGroups.Name = "flpDisplayGroups";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.flpDisplayGroups;
		size = new System.Drawing.Size(1367, 547);
		flowLayoutPanel2.Size = size;
		this.flpDisplayGroups.TabIndex = 10;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1370, 605);
		this.ClientSize = size;
		this.Controls.Add(this.flpDisplayGroups);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmMenu";
		this.Text = "Menu Designer";
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	private Image RotateImage(Image image, float angle)
	{
		Bitmap bitmap = new Bitmap(image.Width, image.Height);
		checked
		{
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.TranslateTransform((float)((double)bitmap.Width / 2.0), (float)((double)bitmap.Height / 2.0));
				graphics.RotateTransform(angle);
				graphics.TranslateTransform((float)((double)(-image.Width) / 2.0), (float)((double)(-image.Height) / 2.0));
				Point point = new Point(0, 0);
				graphics.DrawImage(image, point);
			}
			return bitmap;
		}
	}

	private void LoadDisplayGroups()
	{
		flpDisplayGroups.BackColor = Color.FromArgb(168, 226, 238);
		flpDisplayGroups.AutoScroll = true;
		flpDisplayGroups.HorizontalScroll.Enabled = false;
		flpDisplayGroups.HorizontalScroll.Visible = false;
		flpDisplayGroups.AutoScroll = true;
		flpDisplayGroups.Controls.Clear();
		Panel panel = new Panel();
		checked
		{
			panel.Width = flpDisplayGroups.Width - 30;
			panel.Height = 60;
			panel.BorderStyle = BorderStyle.FixedSingle;
			Panel panel2 = panel;
			Padding margin = new Padding(5);
			panel2.Margin = margin;
			Panel panel3 = panel;
			Label label = new Label();
			label.Text = "Sale And Return";
			Label label2 = label;
			System.Drawing.Size size = new System.Drawing.Size(400, 40);
			label2.Size = size;
			Label label3 = label;
			Point location = new Point(10, 20);
			label3.Location = location;
			label.Font = new Font(label.Font.FontFamily, 13f, FontStyle.Bold);
			Label value = label;
			LinkLabel linkLabel = new LinkLabel();
			linkLabel.Text = "Add Display Group";
			LinkLabel linkLabel2 = linkLabel;
			location = new Point(490, 20);
			linkLabel2.Location = location;
			linkLabel.Font = new Font(linkLabel.Font.FontFamily, 13f, FontStyle.Bold);
			LinkLabel linkLabel3 = linkLabel;
			size = new System.Drawing.Size(400, 40);
			linkLabel3.Size = size;
			LinkLabel linkLabel4 = linkLabel;
			linkLabel4.LinkClicked += lnk_AddDisplayGroup_LinkClicked;
			panel3.Controls.Add(value);
			panel3.Controls.Add(linkLabel4);
			flpDisplayGroups.Controls.Add(panel3);
			TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
			DataTable touchGroups = touchScreenDAL.GetTouchGroups();
			IEnumerator enumerator = touchGroups.Rows.GetEnumerator();
			try
			{
				_Closure_0024__4 obj = default(_Closure_0024__4);
				while (enumerator.MoveNext())
				{
					obj = new _Closure_0024__4(obj);
					DataRow dataRow = (DataRow)enumerator.Current;
					string text = dataRow["Touch_Group_Name"].ToString().Trim();
					string text2 = dataRow["Color"].ToString().Trim();
					string text3 = dataRow["Product_Pic"].ToString().Trim();
					panel = new Panel();
					panel.Width = flpDisplayGroups.Width - 30;
					panel.Height = 0;
					panel.BorderStyle = BorderStyle.FixedSingle;
					Panel panel4 = panel;
					margin = new Padding(5);
					panel4.Margin = margin;
					obj._0024VB_0024Local_dbRecordPanel = panel;
					obj._0024VB_0024Local_dbRecordPanel.ControlAdded += delegate
				{
					obj._0024VB_0024Local_dbRecordPanel.Height = obj._0024VB_0024Local_dbRecordPanel.GetPreferredSize(new System.Drawing.Size(obj._0024VB_0024Local_dbRecordPanel.Width, 0)).Height + 10;
				};
					label = new Label();
					label.Text = text;
					label.AutoSize = true;
					location = (label.Location = new Point(10, 20));
					label.Font = new Font(label.Font.FontFamily, 13f, FontStyle.Bold);
					Label value2 = label;
					panel = new Panel();
					Panel panel5 = panel;
					size = new System.Drawing.Size(60, 60);
					panel5.Size = size;
					location = (panel.Location = new Point(350, 10));
					panel.BorderStyle = BorderStyle.FixedSingle;
					panel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
					panel.BackColor = ((!string.IsNullOrWhiteSpace(text2)) ? ColorTranslator.FromHtml(text2) : Color.FromArgb(36, 99, 163));
					Panel value3 = panel;
					PictureBox pictureBox = new PictureBox();
					size = new System.Drawing.Size(60, 60);
					pictureBox.Size = size;
					location = (pictureBox.Location = new Point(420, 10));
					pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
					pictureBox.BorderStyle = BorderStyle.FixedSingle;
					pictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
					pictureBox.ImageLocation = ((!string.IsNullOrWhiteSpace(text3)) ? Path.Combine(Application.StartupPath, "images\\Groups", text3) : Path.Combine(Application.StartupPath, "images\\noImageAvailable.jpg"));
					PictureBox value4 = pictureBox;
					Image image = RotateImage(originalImage, 270f);
					linkLabel = new LinkLabel();
					linkLabel.Image = image;
					location = (linkLabel.Location = new Point(800, 25));
					linkLabel.Font = new Font(linkLabel.Font.FontFamily, 14f, FontStyle.Bold);
					LinkLabel linkLabel5 = linkLabel;
					size = new System.Drawing.Size(30, 20);
					linkLabel5.Size = size;
					linkLabel.LinkColor = Color.FromArgb(0, 120, 215);
					linkLabel.VisitedLinkColor = Color.FromArgb(255, 100, 0);
					linkLabel.TextAlign = ContentAlignment.MiddleCenter;
					LinkLabel linkLabel6 = linkLabel;
					toolTipForDisplayGroup.SetToolTip(linkLabel6, "Expand");
					linkLabel6.Click += ExpandDetails;
					Button button = new Button();
					button.Text = "Edit";
					location = (button.Location = new Point(840, 20));
					button.Width = 80;
					button.Height = 30;
					button.BackColor = Color.FromArgb(0, 120, 215);
					button.ForeColor = Color.White;
					button.FlatStyle = FlatStyle.Flat;
					button.Font = new Font(button.Font.FontFamily, 10f, FontStyle.Bold);
					Button button2 = button;
					button2.Click += EditDisplayGroup;
					button = new Button();
					button.Text = "Delete";
					location = (button.Location = new Point(930, 20));
					button.Width = 80;
					button.Height = 30;
					button.BackColor = Color.FromArgb(209, 38, 38);
					button.ForeColor = Color.White;
					button.FlatStyle = FlatStyle.Flat;
					button.Font = new Font(button.Font.FontFamily, 10f, FontStyle.Bold);
					Button button3 = button;
					button3.Click += DeleteDisplayGroup;
					button = new Button();
					button.Text = "Add Products";
					location = (button.Location = new Point(1020, 20));
					button.Width = 120;
					button.Height = 30;
					button.BackColor = Color.MediumSeaGreen;
					button.ForeColor = Color.White;
					button.FlatStyle = FlatStyle.Flat;
					button.Font = new Font(button.Font.FontFamily, 10f, FontStyle.Bold);
					Button button4 = button;
					button4.Click += AddDisplayGroup;
					button = new Button();
					button.Text = "Add Sub Group";
					location = (button.Location = new Point(1150, 20));
					button.Width = 150;
					button.Height = 30;
					button.BackColor = Color.FromArgb(0, 150, 255);
					button.ForeColor = Color.White;
					button.FlatStyle = FlatStyle.Flat;
					button.Font = new Font(button.Font.FontFamily, 10f, FontStyle.Bold);
					Button button5 = button;
					button5.Click += AddSubGroup;
					if (Screen.PrimaryScreen.Bounds.Width < 1025)
					{
						location = (linkLabel6.Location = new Point(520, 10));
						location = (button2.Location = new Point(560, 10));
						location = (button3.Location = new Point(650, 10));
						location = (button4.Location = new Point(730, 10));
						location = (button5.Location = new Point(860, 10));
					}
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(value2);
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(value3);
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(value4);
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(linkLabel6);
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(button2);
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(button3);
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(button4);
					obj._0024VB_0024Local_dbRecordPanel.Controls.Add(button5);
					flpDisplayGroups.Controls.Add(obj._0024VB_0024Local_dbRecordPanel);
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			if (Screen.PrimaryScreen.Bounds.Width < 1025)
			{
				flpDisplayGroups.Width = 1024;
				location = (flpDisplayGroups.Location = new Point(10, ClientSize.Height - flpDisplayGroups.Height - 10));
				Button button6 = btnExit;
				location = new Point(flpDisplayGroups.Width - btnExit.Width - 20, unchecked(checked(flpDisplayGroups.Height - btnExit.Height) / 2));
				button6.Location = location;
				btnExit.Anchor = AnchorStyles.Right;
			}
		}
	}

	private void lnk_AddDisplayGroup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		frmAddDisplayGroup frmAddDisplayGroup2 = new frmAddDisplayGroup();
		frmAddDisplayGroup2.ShowDialog();
		LoadDisplayGroups();
	}

	private void AddSubGroup(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		Panel panel = (Panel)button.Parent;
		Label label = panel.Controls.OfType<Label>().FirstOrDefault([SpecialName] (Label lbl) =>
		{
			Point location = lbl.Location;
			Point point = new Point(10, 20);
			return location == point;
		});
		string text = label.Text;
		int? groupIdByDisplayGroupName = TouchScreenDAL.GetGroupIdByDisplayGroupName(text);
		if (!groupIdByDisplayGroupName.HasValue)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Group not found for the provided display group name.");
			return;
		}
		if (TouchScreenDAL.CheckProductsWithoutSubgroup(groupIdByDisplayGroupName.Value))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please delete items in this group that have no assigned subgroup before adding a new sub group.");
			return;
		}
		frmAddDisplayGroup frmAddDisplayGroup2 = new frmAddDisplayGroup();
		frmAddDisplayGroup2.SourceButton = button.Text;
		frmAddDisplayGroup2.groupname = text;
		frmAddDisplayGroup frmAddDisplayGroup3 = frmAddDisplayGroup2;
		frmAddDisplayGroup3.ShowDialog();
		LoadDisplayGroups();
	}

	private void EditDisplayGroup(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		Panel panel = (Panel)button.Parent;
		Label label = panel.Controls.OfType<Label>().FirstOrDefault([SpecialName] (Label lbl) =>
		{
			Point location = lbl.Location;
			Point point = new Point(10, 20);
			return location == point;
		});
		string displayGroupName = label.Text;
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		Tuple<string, int, string, string> displayGroupDetails = touchScreenDAL.GetDisplayGroupDetails(displayGroupName);
		if (displayGroupDetails != null)
		{
			frmAddDisplayGroup frmAddDisplayGroup2 = new frmAddDisplayGroup();
			frmAddDisplayGroup2.IsEditMode = true;
			frmAddDisplayGroup2.DisplayGroupName = displayGroupDetails.Item1;
			frmAddDisplayGroup2.SortOrder = displayGroupDetails.Item2;
			frmAddDisplayGroup2.GroupColor = displayGroupDetails.Item3;
			frmAddDisplayGroup2.GroupPic = displayGroupDetails.Item4;
			frmAddDisplayGroup frmAddDisplayGroup3 = frmAddDisplayGroup2;
			if (displayGroupDetails != null)
			{
				frmAddDisplayGroup3.SetDisplayGroupDetails(displayGroupDetails.Item1, displayGroupDetails.Item2, displayGroupDetails.Item3, displayGroupDetails.Item4);
			}
			frmAddDisplayGroup3.ShowDialog();
			LoadDisplayGroups();
		}
		else
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Display group not found");
		}
	}

	private void DeleteDisplayGroup(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		Panel panel = (Panel)button.Parent;
		Label label = panel.Controls.OfType<Label>().FirstOrDefault([SpecialName] (Label lbl) =>
		{
			Point location = lbl.Location;
			Point point = new Point(10, 20);
			return location == point;
		});
		global::Utility.Utility.CurrentDisplayGroupName = label.Text;
		int? groupIdByDisplayGroupName = TouchScreenDAL.GetGroupIdByDisplayGroupName(global::Utility.Utility.CurrentDisplayGroupName);
		if (!groupIdByDisplayGroupName.HasValue)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Group ID not found.");
		}
		else if (TouchScreenDAL.CheckSubgroup(groupIdByDisplayGroupName.Value))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please delete Sub Group in this group first");
		}
		else
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2) != DialogResult.Yes)
			{
				return;
			}
			try
			{
				TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
				TouchScreen touchScreen = new TouchScreen();
				touchScreen.TouchGroupID = groupIdByDisplayGroupName.Value;
				if (touchScreenDAL.Deleted(touchScreen))
				{
					LoadDisplayGroups();
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("Error Deleteting Display Group"));
				ProjectData.ClearProjectError();
			}
		}
	}

	private void AddDisplayGroup(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		Panel panel = (Panel)button.Parent;
		Label label = panel.Controls.OfType<Label>().FirstOrDefault([SpecialName] (Label lbl) =>
		{
			Point location = lbl.Location;
			Point point = new Point(10, 20);
			return location == point;
		});
		if (label != null)
		{
			global::Utility.Utility.CurrentDisplayGroupName = label.Text;
		}
		frmAddItem frmAddItem2 = new frmAddItem();
		frmAddItem2.ShowDialog();
		LoadDisplayGroups();
	}

	private void ExpandDetails(object sender, EventArgs e)
	{
		LinkLabel linkLabel = (LinkLabel)sender;
		Panel panel = (Panel)linkLabel.Parent;
		panel.AutoScroll = true;
		FlowLayoutPanel flowLayoutPanel = panel.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();
		if (flowLayoutPanel == null)
		{
			FlowLayoutPanel flowLayoutPanel2 = new FlowLayoutPanel();
			Point location = new Point(10, 60);
			flowLayoutPanel2.Location = location;
			flowLayoutPanel2.AutoSize = true;
			flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
			flowLayoutPanel2.WrapContents = false;
			flowLayoutPanel = flowLayoutPanel2;
			panel.Controls.Add(flowLayoutPanel);
		}
		checked
		{
			using (Graphics graphics = Graphics.FromImage(rotatedImage))
			{
				graphics.TranslateTransform((float)((double)rotatedImage.Width / 2.0), (float)((double)rotatedImage.Height / 2.0));
				graphics.RotateTransform(270f);
				graphics.TranslateTransform((float)((double)(-originalImage.Width) / 2.0), (float)((double)(-originalImage.Height) / 2.0));
				Image image = originalImage;
				Point location = new Point(0, 0);
				graphics.DrawImage(image, location);
			}
			if (panel.Height <= 100)
			{
				Label label = panel.Controls.OfType<Label>().FirstOrDefault([SpecialName] (Label lbl) =>
				{
					Point location2 = lbl.Location;
					Point point = new Point(10, 20);
					return location2 == point;
				});
				if (label != null)
				{
					Image image2 = RotateImage(originalImage, 90f);
					linkLabel.Image = image2;
					string displayGroupName = label.Text;
					DisplayGroupItems(displayGroupName, flowLayoutPanel);
					panel.Height = flowLayoutPanel.Height + 120;
					toolTipForDisplayGroup.SetToolTip(linkLabel, "Collapse");
				}
				flpDisplayGroups.Width = 1367;
			}
			else
			{
				panel.Height = 90;
				Image image3 = RotateImage(originalImage, 270f);
				linkLabel.Image = image3;
				ClearGroupItems(flowLayoutPanel);
				toolTipForDisplayGroup.SetToolTip(linkLabel, "Expand");
			}
		}
	}

	private void DisplayGroupItems(string displayGroupName, FlowLayoutPanel itemFlowPanel)
	{
		itemFlowPanel.Controls.Clear();
		itemFlowPanel.BackColor = Color.FromArgb(168, 226, 238);
		checked
		{
			using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			int value = TouchScreenDAL.GetGroupIdByDisplayGroupName(displayGroupName).Value;
			string cmdText = "SELECT DISTINCT Touch_SubGroup_ID, Touch_SubGroup_Name, Color, Product_Pic FROM tblDefTouchSubGroups WHERE Touch_Group_ID = @DisplayGroupId";
			using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@DisplayGroupId", value);
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			object value2 = sqlDataReader.HasRows;
			if (Conversions.ToBoolean(value2))
			{
				_Closure_0024__5 obj = default(_Closure_0024__5);
				while (sqlDataReader.Read())
				{
					obj = new _Closure_0024__5(obj);
					obj._0024VB_0024Me = this;
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["Touch_SubGroup_ID"]));
					string text = sqlDataReader["Touch_SubGroup_Name"].ToString();
					string text2 = sqlDataReader["Color"].ToString();
					string text3 = sqlDataReader["Product_Pic"].ToString().Trim();
					Panel panel = new Panel();
					panel.Height = 1;
					panel.BackColor = Color.Gray;
					panel.Dock = DockStyle.Top;
					Panel panel2 = panel;
					Padding margin = new Padding(0, 15, 0, 0);
					panel2.Margin = margin;
					Panel value3 = panel;
					TableLayoutPanel tlPanel = new TableLayoutPanel();
					tlPanel.ColumnCount = 5;
					tlPanel.RowCount = 1;
					TableLayoutPanel tableLayoutPanel2 = tlPanel;
					margin = new Padding(8, 15, 8, 0);
					tableLayoutPanel2.Margin = margin;
					tlPanel.Height = 50;
					TableLayoutPanel tableLayoutPanel3 = tlPanel;
					itemFlowPanel.Width = flpDisplayGroups.Width - 300;
					tableLayoutPanel3.Width = flpDisplayGroups.Width - 300;
					tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
					tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10f));
					tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
					tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15f));
					tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15f));
					obj._0024VB_0024Local_rotatedExpandIcon = RotateImage(originalImage, 270f);
					LinkLabel linkLabel = new LinkLabel();
					linkLabel.Image = obj._0024VB_0024Local_rotatedExpandIcon;
					linkLabel.Font = new Font("Arial", 12f, FontStyle.Bold);
					System.Drawing.Size size = new System.Drawing.Size(30, 20);
					linkLabel.Size = size;
					linkLabel.LinkColor = Color.FromArgb(0, 120, 215);
					linkLabel.VisitedLinkColor = Color.FromArgb(255, 100, 0);
					linkLabel.TextAlign = ContentAlignment.MiddleCenter;
					obj._0024VB_0024Local_lnkExpandSubgroup = linkLabel;
					toolTipForDisplaySubGroup.SetToolTip(obj._0024VB_0024Local_lnkExpandSubgroup, "Expand");
					Label label = new Label();
					label.Text = text;
					label.AutoSize = true;
					label.Font = new Font("Arial", 11f, FontStyle.Bold);
					label.TextAlign = ContentAlignment.MiddleLeft;
					Label control = label;
					panel = new Panel();
					Panel panel3 = panel;
					size = new System.Drawing.Size(80, 40);
					panel3.Size = size;
					panel.BorderStyle = BorderStyle.FixedSingle;
					panel.Anchor = AnchorStyles.Top;
					Panel panel4 = panel;
					panel = new Panel();
					Panel panel5 = panel;
					size = new System.Drawing.Size((int)Math.Round((double)panel4.Width / 2.0), panel4.Height);
					panel5.Size = size;
					panel.BorderStyle = BorderStyle.FixedSingle;
					panel.Anchor = AnchorStyles.Top;
					Panel panel6 = panel;
					if (!string.IsNullOrWhiteSpace(text2))
					{
						panel6.BackColor = ColorTranslator.FromHtml(text2);
					}
					else
					{
						panel6.BackColor = Color.FromArgb(36, 99, 163);
					}
					PictureBox pictureBox = new PictureBox();
					size = new System.Drawing.Size((int)Math.Round((double)panel4.Width / 2.0), panel4.Height);
					pictureBox.Size = size;
					Point location = new Point((int)Math.Round((double)panel4.Width / 2.0), 0);
					pictureBox.Location = location;
					pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
					pictureBox.BorderStyle = BorderStyle.FixedSingle;
					PictureBox pictureBox2 = pictureBox;
					if (!string.IsNullOrWhiteSpace(text3))
					{
						pictureBox2.ImageLocation = Path.Combine(Application.StartupPath, "images\\Groups", text3);
					}
					else
					{
						pictureBox2.ImageLocation = Path.Combine(Application.StartupPath, "images\\noImageAvailable.jpg");
					}
					panel4.Controls.Add(panel6);
					panel4.Controls.Add(pictureBox2);
					Button button = new Button();
					button.Text = "Edit";
					button.Tag = num;
					button.AutoSize = true;
					button.BackColor = Color.FromArgb(0, 120, 215);
					button.ForeColor = Color.White;
					button.FlatStyle = FlatStyle.Flat;
					button.Font = new Font("Arial", 9f, FontStyle.Bold);
					button.Cursor = Cursors.Hand;
					button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
					Button button2 = button;
					button2.FlatAppearance.BorderSize = 0;
					button2.Click += EditDisplaySubGroup;
					button = new Button();
					button.Text = "Delete";
					button.Tag = num;
					button.AutoSize = true;
					button.BackColor = Color.FromArgb(209, 38, 38);
					button.ForeColor = Color.White;
					button.FlatStyle = FlatStyle.Flat;
					button.Font = new Font("Arial", 9f, FontStyle.Bold);
					button.Cursor = Cursors.Hand;
					button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
					Button button3 = button;
					button3.FlatAppearance.BorderSize = 0;
					button3.Click += Subgroup_DeleteItem_Click;
					itemFlowPanel.Controls.Add(value3);
					tableLayoutPanel3.Controls.Add(obj._0024VB_0024Local_lnkExpandSubgroup, 0, 0);
					tableLayoutPanel3.Controls.Add(control, 1, 0);
					tableLayoutPanel3.Controls.Add(panel4, 2, 0);
					tableLayoutPanel3.Controls.Add(button3, 4, 0);
					tableLayoutPanel3.Controls.Add(button2, 3, 0);
					itemFlowPanel.Controls.Add(tableLayoutPanel3);
					tlPanel = new TableLayoutPanel();
					tlPanel.ColumnCount = 2;
					tlPanel.Height = 0;
					tlPanel.Width = 403;
					TableLayoutPanel tableLayoutPanel4 = tlPanel;
					margin = new Padding(20, 5, 5, 5);
					tableLayoutPanel4.Margin = margin;
					tlPanel.Visible = false;
					obj._0024VB_0024Local_productsPanel = tlPanel;
					obj._0024VB_0024Local_productsPanel.ControlAdded += delegate
					{
						obj._0024VB_0024Local_productsPanel.Height = obj._0024VB_0024Local_productsPanel.GetPreferredSize(new System.Drawing.Size(obj._0024VB_0024Local_productsPanel.Width, 0)).Height;
					};
					obj._0024VB_0024Local_productsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80f));
					obj._0024VB_0024Local_productsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
					using (SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR))
					{
						sqlConnection2.Open();
						string cmdText2 = "SELECT TouchProduct_Name, TouchProduct_Item_ID FROM tblDefTouchGroupProduct WHERE Touch_SubGroup_ID = @SubGroupId";
						using SqlCommand sqlCommand2 = new SqlCommand(cmdText2, sqlConnection2);
						sqlCommand2.Parameters.AddWithValue("@SubGroupId", num);
						using SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader();
						while (sqlDataReader2.Read())
						{
							string text4 = sqlDataReader2["TouchProduct_Name"].ToString();
							int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader2["TouchProduct_Item_ID"]));
							label = new Label();
							label.Text = text4;
							label.AutoSize = true;
							Label label2 = label;
							margin = new Padding(6);
							label2.Padding = margin;
							Label label3 = label;
							Padding margin2 = new Padding(5);
							label3.Margin = margin2;
							label.Font = new Font("Arial", 10f);
							label.TextAlign = ContentAlignment.MiddleRight;
							Label control2 = label;
							button = new Button();
							button.Tag = num2;
							button.AutoSize = true;
							button.BackColor = Color.Transparent;
							button.FlatStyle = FlatStyle.Flat;
							button.Cursor = Cursors.Hand;
							button.Anchor = AnchorStyles.Right;
							Button button4 = button;
							button4.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
							button4.ImageAlign = ContentAlignment.MiddleCenter;
							size = new System.Drawing.Size(30, 30);
							button4.Size = size;
							button4.FlatAppearance.BorderSize = 0;
							button4.Click += DeleteItem_Click;
							obj._0024VB_0024Local_productsPanel.Controls.Add(control2, 0, obj._0024VB_0024Local_productsPanel.RowCount);
							obj._0024VB_0024Local_productsPanel.Controls.Add(button4, 1, obj._0024VB_0024Local_productsPanel.RowCount);
							obj._0024VB_0024Local_productsPanel.RowCount++;
						}
					}
					itemFlowPanel.Controls.Add(obj._0024VB_0024Local_productsPanel);
					obj._0024VB_0024Local_lnkExpandSubgroup.Click += delegate
				{
					Image rotatedImage = obj._0024VB_0024Me.RotateImage(obj._0024VB_0024Me.originalImage, 90f);
					bool isVisible = obj._0024VB_0024Local_productsPanel.Visible;
					if (isVisible)
					{
						obj._0024VB_0024Local_lnkExpandSubgroup.Image = obj._0024VB_0024Local_rotatedExpandIcon;
						obj._0024VB_0024Local_productsPanel.Visible = false;
						obj._0024VB_0024Me.toolTipForDisplaySubGroup.SetToolTip(obj._0024VB_0024Local_lnkExpandSubgroup, "Expand");
					}
					else
					{
						obj._0024VB_0024Local_lnkExpandSubgroup.Image = rotatedImage;
						obj._0024VB_0024Local_productsPanel.Visible = true;
						obj._0024VB_0024Me.toolTipForDisplaySubGroup.SetToolTip(obj._0024VB_0024Local_lnkExpandSubgroup, "Collapse");
					}
				};
				}
				return;
			}
			using SqlConnection sqlConnection3 = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection3.Open();
			string cmdText3 = "SELECT TouchProduct_Name, TouchProduct_Item_ID FROM tblDefTouchGroupProduct WHERE Touch_Group_ID = @GroupId";
			using SqlCommand sqlCommand3 = new SqlCommand(cmdText3, sqlConnection3);
			sqlCommand3.Parameters.AddWithValue("@GroupId", value);
			using SqlDataReader sqlDataReader3 = sqlCommand3.ExecuteReader();
			TableLayoutPanel tableLayoutPanel = new TableLayoutPanel();
			tableLayoutPanel.ColumnCount = 2;
			tableLayoutPanel.Height = 0;
			tableLayoutPanel.Width = 423;
			TableLayoutPanel tableLayoutPanel5 = tableLayoutPanel;
			Padding margin2b = new Padding(20, 15, 5, 5);
			tableLayoutPanel5.Margin = margin2b;
			TableLayoutPanel tableLayoutPanel6 = tableLayoutPanel;
			tableLayoutPanel6.ControlAdded += [SpecialName] [DebuggerStepThrough] (object obj2, ControlEventArgs e4) =>
			{
				((VB_0024AnonymousDelegate_3)([SpecialName] () =>
				{
					TableLayoutPanel tableLayoutPanel7 = tableLayoutPanel6;
					TableLayoutPanel tableLayoutPanel8 = tableLayoutPanel6;
					System.Drawing.Size proposedSize = new System.Drawing.Size(tableLayoutPanel6.Width, 0);
					tableLayoutPanel7.Height = tableLayoutPanel8.GetPreferredSize(proposedSize).Height;
				}))();
			};
			tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80f));
			tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
			while (sqlDataReader3.Read())
			{
				string text5 = sqlDataReader3["TouchProduct_Name"].ToString();
				int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader3["TouchProduct_Item_ID"]));
				Label label = new Label();
				label.Text = text5;
				label.AutoSize = true;
				Label label4 = label;
				margin2b = new Padding(6);
				label4.Padding = margin2b;
				Label label5 = label;
				Padding margin = new Padding(5);
				label5.Margin = margin;
				label.Font = new Font("Arial", 10f);
				label.TextAlign = ContentAlignment.MiddleRight;
				Label control3 = label;
				Button button = new Button();
				button.Tag = num3;
				button.AutoSize = true;
				button.BackColor = Color.Transparent;
				button.FlatStyle = FlatStyle.Flat;
				button.Cursor = Cursors.Hand;
				button.Anchor = AnchorStyles.Right;
				Button button5 = button;
				button5.FlatAppearance.BorderSize = 0;
				button5.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
				button5.ImageAlign = ContentAlignment.MiddleCenter;
				System.Drawing.Size size = new System.Drawing.Size(30, 30);
				button5.Size = size;
				button5.Click += DeleteItem_Click;
				tableLayoutPanel6.Controls.Add(control3, 0, tableLayoutPanel6.RowCount);
				tableLayoutPanel6.Controls.Add(button5, 1, tableLayoutPanel6.RowCount);
				tableLayoutPanel6.RowCount++;
			}
			itemFlowPanel.Controls.Add(tableLayoutPanel6);
		}
	}

	private void EditDisplaySubGroup(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		Panel panel = (Panel)button.Parent;
		Label label = (Label)panel.Controls[1];
		string subGroupName = label.Text;
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		Tuple<string, int, string, string> displaySubGroupDetails = touchScreenDAL.GetDisplaySubGroupDetails(subGroupName);
		frmAddDisplayGroup frmAddDisplayGroup2 = new frmAddDisplayGroup();
		frmAddDisplayGroup2.IsSubGroupEditMode = true;
		frmAddDisplayGroup frmAddDisplayGroup3 = frmAddDisplayGroup2;
		if (displaySubGroupDetails != null)
		{
			frmAddDisplayGroup3.SetDisplaySubGroupDetails(displaySubGroupDetails.Item1, displaySubGroupDetails.Item2, displaySubGroupDetails.Item3, displaySubGroupDetails.Item4);
		}
		frmAddDisplayGroup3.ShowDialog();
		LoadDisplayGroups();
	}

	private void DeleteItem_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		int productId = Conversions.ToInteger(button.Tag);
		if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2) != DialogResult.Yes)
		{
			return;
		}
		string groupNameByProductId = TouchScreenDAL.GetGroupNameByProductId(productId);
		if (TouchScreenDAL.DeleteProductById(productId))
		{
			TableLayoutPanel tableLayoutPanel = (TableLayoutPanel)button.Parent;
			FlowLayoutPanel flowLayoutPanel = (FlowLayoutPanel)tableLayoutPanel.Parent;
			Panel panel = (Panel)flowLayoutPanel.Parent;
			Label label = panel.Controls.OfType<Label>().FirstOrDefault([SpecialName] (Label lbl) =>
			{
				Point location = lbl.Location;
				Point point = new Point(10, 20);
				return location == point;
			});
			if (groupNameByProductId != null)
			{
				DisplayGroupItems(groupNameByProductId, flowLayoutPanel);
			}
			ModUtlGlobalFunctions.ShowInformationMessage("Product deleted successfully.");
		}
		else
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Error deleting Product.");
		}
	}

	private void Subgroup_DeleteItem_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		int num = Conversions.ToInteger(button.Tag);
		if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2) != DialogResult.Yes)
		{
			return;
		}
		if (TouchScreenDAL.HasAssociatedProducts(num))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Cannot delete this SubGroup. Please delete the associated products first.");
			return;
		}
		TouchScreen touchScreen = new TouchScreen();
		touchScreen.TouchSubGroupID = num;
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		if (touchScreenDAL.DeletedSub(touchScreen))
		{
			FlowLayoutPanel flowLayoutPanel = ((button.Parent is TableLayoutPanel tableLayoutPanel) ? (tableLayoutPanel.Parent as FlowLayoutPanel) : null);
			string text = (((flowLayoutPanel != null) ? (flowLayoutPanel.Parent as Panel) : null)?.Controls.OfType<Label>().FirstOrDefault([SpecialName] (Label lbl) =>
			{
				Point location = lbl.Location;
				Point point = new Point(10, 20);
				return location == point;
			}))?.Text;
			if (text != null)
			{
				DisplayGroupItems(text, flowLayoutPanel);
			}
			ModUtlGlobalFunctions.ShowInformationMessage("Sub Group deleted successfully.");
		}
		else
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Error deleting Sub Group.");
		}
	}

	private void ClearGroupItems(FlowLayoutPanel itemFlowPanel)
	{
		itemFlowPanel.Controls.Clear();
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	private void Form1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
		if ((e.Control && e.KeyCode == Keys.X) ? true : false)
		{
			Close();
		}
	}

	private void frmMenu_Load(object sender, EventArgs e)
	{
		try
		{
			BackColor = Color.FromArgb(168, 226, 238);
			KeyPreview = true;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			LoadDisplayGroups();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
