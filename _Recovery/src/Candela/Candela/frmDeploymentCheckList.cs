using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Xml;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDeploymentCheckList : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	private XmlDocument doc1;

	private XmlDocument doc2;

	private string Doc1Path;

	public frmDeploymentCheckList()
	{
		base.Load += frmDeploymentCheckList_Load;
		__ENCAddToList(this);
		doc1 = new XmlDocument();
		doc2 = new XmlDocument();
		Doc1Path = "C:\\\\XmlDoc1.xml";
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.SuspendLayout();
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Size clientSize = new System.Drawing.Size(845, 382);
		this.ClientSize = clientSize;
		this.Name = "frmDeploymentCheckList";
		this.Text = "frmDeploymentCheckList";
		this.ResumeLayout(false);
	}

	private void frmDeploymentCheckList_Load(object sender, EventArgs e)
	{
		DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()]).Copy();
		dataTable.WriteXml("c:\\data.xml");
		dataTable.WriteXml("c:\\data1.xml");
		doc1.Load("c:\\data.xml");
		doc2.Load("c:\\data1.xml");
		Compare();
		doc1.Save(Doc1Path);
	}

	private void Compare()
	{
		foreach (XmlNode childNode in doc2.ChildNodes)
		{
			CompareLower(childNode);
		}
	}

	private void CompareLower(XmlNode NodeName)
	{
		foreach (XmlNode childNode in NodeName.ChildNodes)
		{
			if (Operators.CompareString(childNode.Name, "#text", TextCompare: false) != 0)
			{
				string xpath = CreatePath(childNode);
				if (doc1.SelectNodes(xpath).Count != 0)
				{
					CompareLower(childNode);
					doc1.Save(Doc1Path);
				}
			}
		}
	}

	private string CreatePath(XmlNode Node)
	{
		string text = "/" + Node.Name;
		while (Operators.CompareString(Node.ParentNode.Name, "#document", TextCompare: false) != 0)
		{
			text = "/" + Node.ParentNode.Name + text;
			Node = Node.ParentNode;
		}
		return "/" + text;
	}
}
