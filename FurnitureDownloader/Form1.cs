using Newtonsoft.Json.Linq;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Diagnostics;

namespace FurnitureDownloader
{
	public partial class Form1 : Form
	{
		private dynamic configuration;
		private int roomItemsCount = 0, wallItemsCount = 0;
		private bool roomItemsContext = true, wallItemsContext = true;
		public static Form1 programa;
		delegate void SetTextCallback(string texto);
		int filestodownload = 0, filesdownloaded = 0, errordownloads = 0;
		bool downloadFinished;
		string finalFolder;

		public Form1()
		{
			InitializeComponent();
			logTextBox.Text = "Welcome to PHB Furniture Downloader!\n";
			loadSettings();
		}

		private void richTextBox1_TextChanged(object sender, EventArgs e)
		{
			try
			{
				XmlDocument doc = new XmlDocument();
				doc.LoadXml(richTextBox1.Text);
				labelRoomItemsContext.Text = "Context: OK!";
				labelRoomItemsContext.ForeColor = Color.Black;
				XmlNodeList roomItems = doc.SelectNodes("//roomitemtypes//furnitype");
				labelRoomItems.Text = $"Room Items: {roomItems.Count}";
				roomItemsCount = roomItems.Count;
				roomItemsContext = true;
			}
			catch
			{
				labelRoomItemsContext.Text = "Context: ERROR!";
				labelRoomItemsContext.ForeColor = Color.Red;
				roomItemsContext = false;
			}
		}

		private void richTextBox2_TextChanged(object sender, EventArgs e)
		{
			try
			{
				XmlDocument doc = new XmlDocument();
				doc.LoadXml(richTextBox2.Text);
				labelContextWall.Text = "Context: OK!";
				labelContextWall.ForeColor = Color.Black;
				XmlNodeList wallItems = doc.SelectNodes("//wallitemtypes//furnitype");
				labelWallItems.Text = $"Wall Items: {wallItems.Count}";
				wallItemsCount = wallItems.Count;
				wallItemsContext = true;
			}
			catch
			{
				labelContextWall.Text = "Context: ERROR!";
				labelContextWall.ForeColor = Color.Red;
				wallItemsContext = false;
			}
		}

		private void loadSettings()
		{
			if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory.ToString(), "configuration.json")))
			{
				try
				{
					StreamReader configFile = new StreamReader(Path.Combine(AppDomain.CurrentDomain.BaseDirectory.ToString(), "configuration.json"));
					configuration = JObject.Parse(configFile.ReadToEnd());
					configFile.Close();
				} catch {
					MessageBox.Show("Error loading configuration.json file.");
				}
			} else {
				StreamWriter newconfigFile = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory.ToString(), "configuration.json"));
				newconfigFile.Write(Convert.ToString(getDefaultSettings()));
				newconfigFile.Close();
				configuration = getDefaultSettings();
				MessageBox.Show("Welcome to PHB Furniture Downloader!");
			}

			catalogPagesSQL.Text = Convert.ToString(configuration.sql.catalogPages);
			catalogItemsSQL.Text = Convert.ToString(configuration.sql.catalogItems);
			ItemsBaseSQL.Text = Convert.ToString(configuration.sql.itemsBase);
			SwfFileUrl.Text = Convert.ToString(configuration.url.swf);
			IconFileUrl.Text = Convert.ToString(configuration.url.icon);
			checkBoxGenXML.Checked = Convert.ToBoolean(configuration.services.xml);
			checkBoxGenSQL.Checked = Convert.ToBoolean(configuration.services.sql);
			checkBoxDownloadIcon.Checked = Convert.ToBoolean(configuration.services.down_icon);
			checkBoxDownloadSwf.Checked = Convert.ToBoolean(configuration.services.down_swf);
		}

		private JObject getDefaultSettings()
		{
			dynamic newSettings = new JObject();
			dynamic sqlSettings = new JObject();
			dynamic urlSettings = new JObject();
			dynamic enabledServices = new JObject();
			sqlSettings.catalogPages = "INSERT INTO `catalog_pages` (`id`, `caption`, `page_text2`) VALUES ('%pageId%', 'PHBFDOWN-%rand%', 'Powered by PHB');";
			sqlSettings.catalogItems = "INSERT INTO `catalog_items` (`item_ids`, `page_id`, `catalog_name`, `offer_id`) VALUES ('%id%', '%pageId%', '%classname%', '%rentofferid%');";
			sqlSettings.itemsBase = "INSERT INTO `items_base` (`id`, `sprite_id`, `public_name`, `item_name`, `type`, `width`, `length`, `allow_stack`, `allow_sit`, `allow_lay`) VALUES ('%id%', '%id%', '%name%', '%classname%', '%type%', '%x%', '%y%', '%canstandon%', '%cansiton%', '%canlayon%');";
			urlSettings.swf = "https://images.habbo.com/dcr/hof_furni/%revision%/%classname%.swf";
			urlSettings.icon = "https://images.habbo.com/dcr/hof_furni/%revision%/%classname%_icon.png";
			enabledServices.xml = true;
			enabledServices.sql = true;
			enabledServices.down_icon = true;
			enabledServices.down_swf = true;
			newSettings.sql = sqlSettings;
			newSettings.url = urlSettings;
			newSettings.services = enabledServices;
			return newSettings;
		}

		private void saveSettings_Click(object sender, EventArgs e)
		{
			dynamic newSettings = new JObject();
			dynamic sqlSettings = new JObject();
			dynamic urlSettings = new JObject();
			dynamic enabledServices = new JObject();
			sqlSettings.catalogPages = catalogPagesSQL.Text;
			sqlSettings.catalogItems = catalogItemsSQL.Text;
			sqlSettings.itemsBase = ItemsBaseSQL.Text;
			urlSettings.swf = SwfFileUrl.Text;
			urlSettings.icon = IconFileUrl.Text;
			enabledServices.xml = checkBoxGenXML.Checked;
			enabledServices.sql = checkBoxGenSQL.Checked;
			enabledServices.down_icon = checkBoxDownloadIcon.Checked;
			enabledServices.down_swf = checkBoxDownloadSwf.Checked;
			newSettings.sql = sqlSettings;
			newSettings.url = urlSettings;
			newSettings.services = enabledServices;
			StreamWriter newconfigFile = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory.ToString(), "configuration.json"));
			newconfigFile.Write(Convert.ToString(newSettings));
			newconfigFile.Close();
			configuration = newSettings;
			MessageBox.Show("Settings Saved!");
		}

		private void buttonDefaultSettings_Click(object sender, EventArgs e)
		{
			StreamWriter newconfigFile = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory.ToString(), "configuration.json"));
			newconfigFile.Write(Convert.ToString(getDefaultSettings()));
			newconfigFile.Close();
			configuration = getDefaultSettings();
			catalogPagesSQL.Text = Convert.ToString(configuration.sql.catalogPages);
			catalogItemsSQL.Text = Convert.ToString(configuration.sql.catalogItems);
			ItemsBaseSQL.Text = Convert.ToString(configuration.sql.itemsBase);
			SwfFileUrl.Text = Convert.ToString(configuration.url.swf);
			IconFileUrl.Text = Convert.ToString(configuration.url.icon);
			checkBoxGenXML.Checked = Convert.ToBoolean(configuration.services.xml);
			checkBoxGenSQL.Checked = Convert.ToBoolean(configuration.services.sql);
			checkBoxDownloadIcon.Checked = Convert.ToBoolean(configuration.services.down_icon);
			checkBoxDownloadSwf.Checked = Convert.ToBoolean(configuration.services.down_swf);
		}

		private int CurrentTimestamp()
		{
			var ts = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0));
			var unixTime = ts.TotalSeconds;
			return Convert.ToInt32(unixTime);
		}

		private void label13_Click(object sender, EventArgs e)
		{

		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}

		private void aboutTable_Click(object sender, EventArgs e)
		{

		}

		public void SendLog(string texto)
		{
			SetTextCallback d = new SetTextCallback(logTextBox.AppendText);
			Invoke(d, new object[] { $"{texto}\n" });
		}

		private void Finished(string a)
		{
			if (downloadFinished == true) return;
			downloadFinished = true;
			SendLog($"Finished downloads! {filestodownload} files.");
			MessageBox.Show($"Finished {filesdownloaded/2} items!\n{filesdownloaded} downloads with {errordownloads} errors", "Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
			downloadButton.Enabled = true;
			Process.Start(new ProcessStartInfo()
			{
				FileName = Path.GetDirectoryName(finalFolder),
				UseShellExecute = true,
				Verb = "open"
			});
		}

		private void downloadButton_Click(object sender, EventArgs e)
		{

			downloadFinished = false;
			filestodownload = 0;
			filesdownloaded = 0;
			errordownloads = 0;

			try
			{
				if (!wallItemsContext)
				{
					MessageBox.Show("Context error in wall items!");
					return;
				}

				if (!roomItemsContext)
				{
					MessageBox.Show("Context error in room items!");
					return;
				}

				if (roomItemsCount == 0 && wallItemsCount == 0)
				{
					MessageBox.Show("No items to download!");
					return;
				}

				SendLog("Starting...");
				downloadButton.Enabled = false;
				tabControl1.SelectedTab = logTable;

				finalFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory.ToString(), $"downloads/{CurrentTimestamp()}/");
				Directory.CreateDirectory(finalFolder);
				Directory.CreateDirectory(Path.Combine(finalFolder, "icons"));
				Directory.CreateDirectory(Path.Combine(finalFolder, "swf"));

				string sqlGenerated, roomXmlGenerated = "", wallXmlGenerated = "";
				int pageId = new Random().Next(1, 10000);

				sqlGenerated = Convert.ToString(configuration.sql.catalogPages).Replace("%pageId%", Convert.ToString(pageId)).Replace("%rand%", Convert.ToString(new Random().Next(1, 999999))).Replace("%timestamp%", CurrentTimestamp().ToString()) + "\n\n";


				for(int i = 0; i < 2; i++)
				{
					string nodePath, sqlType;
					RichTextBox box;

					if (i == 0)
					{
						nodePath = "//roomitemtypes//furnitype";
						sqlType = "s";
						box = richTextBox1;
					}
					else
					{
						nodePath = "//wallitemtypes//furnitype";
						sqlType = "i";
						box = richTextBox2;
					}

					XmlDocument room = new XmlDocument();
					room.LoadXml(box.Text);
					XmlNodeList roomItems = room.SelectNodes(nodePath);
					foreach (XmlNode item in roomItems)
					{
						filestodownload++;
						filestodownload++;

						string ciGen = Convert.ToString(configuration.sql.catalogItems).Replace("%pageId%", Convert.ToString(pageId)).Replace("%rid%", Convert.ToString(new Random().Next(1, 999999))).Replace("%timestamp%", CurrentTimestamp().ToString()).Replace("%type%", sqlType);
						string ibGen = Convert.ToString(configuration.sql.itemsBase).Replace("%pageId%", Convert.ToString(pageId)).Replace("%rid%", Convert.ToString(new Random().Next(1, 999999))).Replace("%timestamp%", CurrentTimestamp().ToString()).Replace("%type%", sqlType);
						string uS = Convert.ToString(configuration.url.swf);
						string uI = Convert.ToString(configuration.url.icon);

						if (item.Attributes["id"] != null)
						{
							ciGen = ciGen.Replace("%id%", Convert.ToString(item.Attributes["id"].Value));
							ibGen = ibGen.Replace("%id%", Convert.ToString(item.Attributes["id"].Value));
						}

						if (item.Attributes["classname"] != null)
						{
							ciGen = ciGen.Replace("%classname%", Convert.ToString(item.Attributes["classname"].Value));
							ibGen = ibGen.Replace("%classname%", Convert.ToString(item.Attributes["classname"].Value));
							uS = uS.Replace("%classname%", Convert.ToString(item.Attributes["classname"].Value).Split("*")[0]);
							uI = uI.Replace("%classname%", Convert.ToString(item.Attributes["classname"].Value).Replace("*", "_"));
						}

						if (item["name"] != null)
						{
							ciGen = ciGen.Replace("%name%", Convert.ToString(item["name"].InnerText));
							ibGen = ibGen.Replace("%name%", Convert.ToString(item["name"].InnerText));
						}

						if (item["rentofferid"] != null)
						{
							ciGen = ciGen.Replace("%rentofferid%", Convert.ToString(item["rentofferid"].InnerText));
							ibGen = ibGen.Replace("%rentofferid%", Convert.ToString(item["rentofferid"].InnerText));
						} else
						{
							ciGen = ciGen.Replace("%rentofferid%", "-1");
							ibGen = ibGen.Replace("%rentofferid%", "-1");
						}

						if (item["revision"] != null)
						{
							ciGen = ciGen.Replace("%revision%", Convert.ToString(item["revision"].InnerText));
							ibGen = ibGen.Replace("%revision%", Convert.ToString(item["revision"].InnerText));
							uS = uS.Replace("%revision%", Convert.ToString(item["revision"].InnerText));
							uI = uI.Replace("%revision%", Convert.ToString(item["revision"].InnerText));
						}

						if (item["xdim"] != null)
						{
							ciGen = ciGen.Replace("%x%", Convert.ToString(item["xdim"].InnerText));
							ibGen = ibGen.Replace("%x%", Convert.ToString(item["xdim"].InnerText));
						} else
						{
							ciGen = ciGen.Replace("%x%", "1");
							ibGen = ibGen.Replace("%x%", "1");
						}

						if (item["ydim"] != null)
						{
							ciGen = ciGen.Replace("%y%", Convert.ToString(item["ydim"].InnerText));
							ibGen = ibGen.Replace("%y%", Convert.ToString(item["ydim"].InnerText));
						} else
						{
							ciGen = ciGen.Replace("%y%", "1");
							ibGen = ibGen.Replace("%y%", "1");
						}

						if (item["furniline"] != null)
						{
							ciGen = ciGen.Replace("%furniline%", Convert.ToString(item["furniline"].InnerText));
							ibGen = ibGen.Replace("%furniline%", Convert.ToString(item["furniline"].InnerText));
						}

						if (item["canlayon"] != null)
						{
							ciGen = ciGen.Replace("%canlayon%", Convert.ToString(item["canlayon"].InnerText));
							ibGen = ibGen.Replace("%canlayon%", Convert.ToString(item["canlayon"].InnerText));
						}
						else
						{
							ciGen = ciGen.Replace("%canlayon%", "0");
							ibGen = ibGen.Replace("%canlayon%", "0");
						}

						if (item["cansiton"] != null)
						{
							ciGen = ciGen.Replace("%cansiton%", Convert.ToString(item["cansiton"].InnerText));
							ibGen = ibGen.Replace("%cansiton%", Convert.ToString(item["cansiton"].InnerText));
						}
						else
						{
							ciGen = ciGen.Replace("%cansiton%", "0");
							ibGen = ibGen.Replace("%cansiton%", "0");
						}

						if (item["canstandon"] != null)
						{
							ciGen = ciGen.Replace("%canstandon%", Convert.ToString(item["canstandon"].InnerText));
							ibGen = ibGen.Replace("%canstandon%", Convert.ToString(item["canstandon"].InnerText));
						}
						else
						{
							ciGen = ciGen.Replace("%canstandon%", "1");
							ibGen = ibGen.Replace("%canstandon%", "1");
						}

						if (item["specialtype"] != null)
						{
							ciGen = ciGen.Replace("%specialtype%", Convert.ToString(item["specialtype"].InnerText));
							ibGen = ibGen.Replace("%specialtype%", Convert.ToString(item["specialtype"].InnerText));
						}

						sqlGenerated += ciGen + "\n" + ibGen + "\n\n";

						if (sqlType == "s")
						{
							roomXmlGenerated +=
								$"<furnitype id=\"{Convert.ToString(item.Attributes["id"].Value)}\" classname=\"{Convert.ToString(item.Attributes["classname"].Value)}\">\n" +
								"<partcolors></partcolors>\n" +
								$"<name>{item["name"].InnerText}</name>\n" +
								$"<description>{Convert.ToString(item["description"].InnerText)}</description>\n";
							if (item["partcolors"] != null)
							{
								roomXmlGenerated += $"<partcolors>{Convert.ToString(item["partcolors"].InnerXml)}</partcolors>\n";
							}
							roomXmlGenerated +=
								"<adurl/>\n" +
								$"<offerid>917690</offerid><rentofferid>-1</rentofferid><rentbuyout>0</rentbuyout>\n" +
								"</furnitype>\n";
						}
						else 
						{
							wallXmlGenerated +=
								$"<furnitype id=\"{Convert.ToString(item.Attributes["id"].Value)}\" classname=\"{Convert.ToString(item.Attributes["classname"].Value)}\">\n" +
								"<partcolors></partcolors>\n" +
								$"<name>{item["name"].InnerText}</name>\n" +
								$"<description>{Convert.ToString(item["description"].InnerText)}</description>\n" +
								"<adurl/>\n" +
								$"<offerid>917690</offerid><rentofferid>-1</rentofferid><rentbuyout>0</rentbuyout>\n" +
								"</furnitype>\n";
						}

						Task downSwf = new Task(() => downloadFile(uS, Path.Combine(finalFolder, $"swf/{Convert.ToString(item.Attributes["classname"].Value)}.swf")));
						downSwf.Start();

						Task downIcon = new Task(() => downloadFile(uI, Path.Combine(finalFolder, $"icons/{Convert.ToString(item.Attributes["classname"].Value).Replace("*", "_")}_icon.png")));
						downIcon.Start();

					}

				}

				StreamWriter furnidataFile = new StreamWriter(Path.Combine(finalFolder, "items.xml"));
				furnidataFile.Write($"<roomitemtypes>\n{roomXmlGenerated}</roomitemtypes>\n\n<wallitemtypes>\n{wallXmlGenerated}</wallitemtypes>");
				furnidataFile.Close();

				StreamWriter sqlFile = new StreamWriter(Path.Combine(finalFolder, "items.sql"));
				sqlFile.Write(sqlGenerated);
				sqlFile.Close();

			} catch (Exception exceptionError) {
				MessageBox.Show(exceptionError.ToString());
				downloadButton.Enabled = true;
			}

		}

		private void downloadFile(string url, string path)
		{
			filesdownloaded++;
			using (var client = new WebClient())
			{
				try
				{
					SendLog($"Downloading from {url}");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					client.DownloadFile(url, path);
				}
				catch (Exception e)
				{
					Debug.WriteLine(e);
					errordownloads++;
					SendLog($"Error downloading from {url}");
				}
			}


			if (filesdownloaded == filestodownload)
			{
				SetTextCallback d = new SetTextCallback(Finished);
				Invoke(d, new object[] { "" });
			}

		}
	}
}
