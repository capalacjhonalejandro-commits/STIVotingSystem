using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace STIvotingSystem
{
    public partial class AdminMenu : Form
    {
        private MongoClient client;
        private IMongoDatabase database;
        private IMongoDatabase Admindatabase;
        private IMongoCollection<BsonDocument> collection1;
        private IMongoCollection<BsonDocument> collection2;
        private IMongoCollection<BsonDocument> collection3;
        private IMongoCollection<BsonDocument> adminCollection;
        private string user;
        public AdminMenu(string passed)
        {
            InitializeComponent();

            string connectionString = "mongodb://localhost:27017";
            client = new MongoClient(connectionString);
            database = client.GetDatabase("Events");
            Admindatabase = client.GetDatabase("admin");

            user = passed;

        }


        private async void refreshBtn_Click(object sender, EventArgs e)
        {
            var collectionNames = await database.ListCollectionNames().ToListAsync();


            string[] col = new string[3];

            col = collectionNames.ToArray();

            if (col.Length == 3)
            {
                string db1 = col[0];
                string db2 = col[1];
                string db3 = col[2];

                collection1 = database.GetCollection<BsonDocument>(db1);
                collection2 = database.GetCollection<BsonDocument>(db2);
                collection3 = database.GetCollection<BsonDocument>(db3);
                adminCollection = Admindatabase.GetCollection<BsonDocument>("adminUset");


                var filter = Builders<BsonDocument>.Filter.Exists("Date");

                var dateData1 = await collection1.Find(filter).FirstOrDefaultAsync();
                var dateData2 = await collection2.Find(filter).FirstOrDefaultAsync();
                var dateData3 = await collection3.Find(filter).FirstOrDefaultAsync();

                date1.Text = dateData1["Date"].AsString;
                date2.Text = dateData2["Date"].AsString;
                date3.Text = dateData3["Date"].AsString;


                var adminFilter = Builders<BsonDocument>.Filter.And(
                     Builders<BsonDocument>.Filter.Eq("User", user),
                     Builders<BsonDocument>.Filter.Eq("security", "super")
                );

                var foundUser = await adminCollection.Find(adminFilter).FirstOrDefaultAsync();

                if (foundUser != null)
                {
                    date1.Show();
                    event1.Text = col[0];
                    event1.Show();
                    onBtn1.Show();
                    editbtn1.Show();
                    archivebtn1.Show();
                    resultBtn1.Show();
                    act1.Show();

                    date2.Show();
                    event2.Text = col[1];
                    event2.Show();
                    onBtn2.Show();
                    editbtn2.Show();
                    archivebtn2.Show();
                    resultBtn2.Show();
                    act2.Show();

                    date3.Show();
                    event3.Text = col[2];
                    event3.Show();
                    onBtn3.Show();
                    editbtn3.Show();
                    archivebtn3.Show();
                    resultBtn3.Show();
                    act3.Show();
                }
                else
                {
                    date1.Show();
                    event1.Text = col[0];
                    event1.Show();
                    onBtn1.Show();
                    resultBtn1.Show();
                    act1.Show();

                    date2.Show();
                    event2.Text = col[1];
                    event2.Show();
                    onBtn2.Show();
                    resultBtn2.Show();
                    act2.Show();

                    date3.Show();
                    event3.Text = col[2];
                    event3.Show();
                    onBtn3.Show();
                    resultBtn3.Show();
                    act3.Show();
                }


            }
            else if (col.Length == 2)
            {
                string db1 = col[0];
                string db2 = col[1];

                collection1 = database.GetCollection<BsonDocument>(db1);
                collection2 = database.GetCollection<BsonDocument>(db2);
                adminCollection = Admindatabase.GetCollection<BsonDocument>("adminUset");


                var filter = Builders<BsonDocument>.Filter.Exists("Date");

                var dateData1 = await collection1.Find(filter).FirstOrDefaultAsync();
                var dateData2 = await collection2.Find(filter).FirstOrDefaultAsync();

                date1.Text = dateData1["Date"].AsString;
                date2.Text = dateData2["Date"].AsString;

                var adminFilter = Builders<BsonDocument>.Filter.And(
                                     Builders<BsonDocument>.Filter.Eq("User", user),
                                     Builders<BsonDocument>.Filter.Eq("security", "super")
                                );

                var foundUser = await adminCollection.Find(adminFilter).FirstOrDefaultAsync();

                if (foundUser != null)
                {
                    date1.Show();
                    event1.Text = col[0];
                    event1.Show();
                    onBtn1.Show();
                    editbtn1.Show();
                    archivebtn1.Show();
                    resultBtn1.Show();
                    act1.Show();

                    date2.Show();
                    event2.Text = col[1];
                    event2.Show();
                    onBtn2.Show();
                    editbtn2.Show();
                    archivebtn2.Show();
                    resultBtn2.Show();
                    act2.Show();

                    date3.Hide();

                    event3.Hide();
                    onBtn3.Hide();
                    editbtn3.Hide();
                    archivebtn3.Hide();
                    resultBtn3.Hide();
                    act3.Hide();
                }
                else
                {
                    date1.Show();
                    event1.Text = col[0];
                    event1.Show();
                    onBtn1.Show();
                    resultBtn1.Show();
                    act1.Show();

                    date2.Show();
                    event2.Text = col[1];
                    event2.Show();
                    onBtn2.Show();
                    resultBtn2.Show();
                    act2.Show();

                    event3.Hide();
                    onBtn3.Hide();
                    editbtn3.Hide();
                    archivebtn3.Hide();
                    resultBtn3.Hide();
                    act3.Hide();
                }


            }
            else if (col.Length == 1)
            {
                string db1 = col[0];

                collection1 = database.GetCollection<BsonDocument>(db1);
                adminCollection = Admindatabase.GetCollection<BsonDocument>("adminUset");

                var filter = Builders<BsonDocument>.Filter.Exists("Date");

                var dateData1 = await collection1.Find(filter).FirstOrDefaultAsync();

                date1.Text = dateData1["Date"].AsString;

                var adminFilter = Builders<BsonDocument>.Filter.And(
                                     Builders<BsonDocument>.Filter.Eq("User", user),
                                     Builders<BsonDocument>.Filter.Eq("security", "super")
                                );

                var foundUser = await adminCollection.Find(adminFilter).FirstOrDefaultAsync();

                if (foundUser != null)
                {
                    date1.Show();
                    event1.Text = col[0];
                    event1.Show();
                    onBtn1.Show();
                    editbtn1.Show();
                    archivebtn1.Show();
                    resultBtn1.Show();
                    act1.Show();

                    date2.Hide();

                    event2.Hide();
                    onBtn2.Hide();
                    editbtn2.Hide();
                    archivebtn2.Hide();
                    resultBtn2.Hide();
                    act2.Hide();

                    date3.Hide();

                    event3.Hide();
                    onBtn3.Hide();
                    editbtn3.Hide();
                    archivebtn3.Hide();
                    resultBtn3.Hide();
                    act3.Hide();
                }
                else
                {
                    date1.Show();
                    event1.Text = col[0];
                    event1.Show();
                    onBtn1.Show();
                    resultBtn1.Show();
                    act1.Show();

                    date2.Hide();

                    event2.Hide();
                    onBtn2.Hide();
                    editbtn2.Hide();
                    archivebtn2.Hide();
                    resultBtn2.Hide();
                    act2.Hide();

                    date3.Hide();

                    event3.Hide();
                    onBtn3.Hide();
                    editbtn3.Hide();
                    archivebtn3.Hide();
                    resultBtn3.Hide();
                    act3.Hide();
                }


            }
            else
            {
                event1.Text = "No Events.";
                event1.Show();
            }


        }

        private void button17_Click(object sender, EventArgs e)
        {
            addEvent add = new addEvent();
            add.ShowDialog();

        }

        private void resultBtn1_Click(object sender, EventArgs e)
        {

        }

        private void editbtn1_Click(object sender, EventArgs e)
        {
            editForms edit = new editForms(event1.Text);
            edit.Show();
        }
    }


}
