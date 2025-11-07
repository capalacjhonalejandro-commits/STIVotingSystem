using MongoDB.Bson;
using MongoDB.Driver;
using System.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STIvotingSystem
{
    public partial class addSomeone : Form
    {
        private MongoClient client;
        private IMongoDatabase databaseEvent;
        private IMongoDatabase databaseSection;
        private IMongoCollection<BsonDocument> collection1;
        private string candidate;
        private string collec;
        private string selectedImagePath = string.Empty;
        private string selectedImageName = string.Empty;
        public addSomeone(string a, string b)
        {
            InitializeComponent();

            string connectionString = "mongodb://localhost:27017";
            client = new MongoClient(connectionString);

            string passed = a;
            string theEvent = b;
            candidate = passed;
            collec = theEvent;

            label1.Text = "Add " + a;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {


            string col = candidate;
            string eee = collec;
            string newName = nameTxt.Text;
            string newParty = partyTxt.Text;
            databaseEvent = client.GetDatabase("Events");
            collection1 = databaseEvent.GetCollection<BsonDocument>(eee);

            string originalFileName = selectedImageName;

            string destinationDirectory = Path.Combine(Application.StartupPath, "C:\\votingPhots");
            //string newFileName = Path.GetFileName(selectedImagePath);
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(originalFileName);
            string destinationPath = Path.Combine(destinationDirectory, uniqueFileName);

            File.Copy(selectedImagePath, destinationPath, true);

            if (!newName.Equals(""))
            {
                IMongoCollection<BsonDocument> newData = databaseEvent.GetCollection<BsonDocument>(col);

                var newCan = new BsonDocument
            {
                { col, newName},
                { "party", newParty },
                { "imageReference", destinationPath }

            };

                editForms ef = new editForms(eee);
                await collection1.InsertOneAsync(newCan);

                ef.candidates1(eee);






                this.Close();

                MessageBox.Show("Add Successfully");
            }
            else
            {
                MessageBox.Show("Please enter a name");
            }




        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {

                    selectedImagePath = openFile.FileName;
                    selectedImageName = openFile.SafeFileName;


                    pictureDisplay.Image = Image.FromFile(selectedImagePath);

                    

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
