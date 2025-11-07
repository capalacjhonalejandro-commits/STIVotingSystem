using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic.ApplicationServices;
using MongoDB.Bson;
using MongoDB.Driver;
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
    public partial class editForms : Form
    {

        private MongoClient client;
        private IMongoDatabase databaseEvent;
        private IMongoDatabase databaseSections;
        private IMongoDatabase databaseCandidates;
        private IMongoCollection<BsonDocument> collectionSec;
        private IMongoCollection<BsonDocument> collectionEvent;
        private string evntName;

        public editForms(string eventName)
        {
            InitializeComponent();

            string connectionString = "mongodb://localhost:27017";
            client = new MongoClient(connectionString);
            databaseEvent = client.GetDatabase("Events");

            evntName = eventName;

            eventId.Text = evntName;

            candidates1(eventName);
            candidate2(eventName);

        }

        public async void candidates1(string e)
        {
            databaseSections = client.GetDatabase("Section");
            databaseCandidates = client.GetDatabase("Events");

            collectionSec = databaseSections.GetCollection<BsonDocument>(e);

            long num = await CountMe(e);

            if (num == 1)
            {

                var label1Filter = Builders<BsonDocument>.Filter.Exists("1");

                var found = await collectionSec.Find(label1Filter).FirstOrDefaultAsync();

                if (found != null)
                {
                    string eventN = label1.Text;
                    string lbl1 = found["1"].AsString;
                    label1.Text = lbl1;
                    label1.Show();
                    button2.Show();
                    button3.Show();

                    string[] namesLbl1;

                    var filter = Builders<BsonDocument>.Filter.Exists(eventN);

                    collectionSec = databaseCandidates.GetCollection<BsonDocument>(e);

                    List<BsonDocument> collectionDocuments = await collectionSec.Find(filter).ToListAsync();

                    List<string> namesList = new List<string>();

                    foreach (var document in collectionDocuments)
                    {

                        if (document.Contains(eventN))
                        {

                            string presidentName = document[eventN].AsString;
                            namesList.Add(presidentName);
                        }
                    }

                    namesLbl1 = namesList.ToArray();

                    if (namesLbl1.Length == 1)
                    {
                        string name1 = namesLbl1[0];

                        label2.Text = name1;

                        label2.Show();
                        button4.Show();
                        label3.Hide();
                        button5.Hide();
                        label5.Hide();
                        button7.Hide();
                        label4.Hide();
                        button6.Hide();
                    }
                    else if (namesLbl1.Length == 2)
                    {
                        string name1 = namesLbl1[0];
                        string name2 = namesLbl1[1];

                        label2.Text = name1;
                        label3.Text = name2;

                        label2.Show();
                        button4.Show();
                        label3.Show();
                        button5.Show();
                        label5.Hide();
                        button7.Hide();
                        label4.Hide();
                        button6.Hide();
                    }
                    else if (namesLbl1.Length == 3)
                    {
                        string name1 = namesLbl1[0];
                        string name2 = namesLbl1[1];
                        string name3 = namesLbl1[2];

                        label2.Text = name1;
                        label3.Text = name2;
                        label5.Text = name3;

                        label2.Show();
                        button4.Show();
                        label3.Show();
                        button5.Show();
                        label5.Show();
                        button7.Show();
                        label4.Hide();
                        button6.Hide();
                    }
                    else if (namesLbl1.Length == 4)
                    {
                        string name1 = namesLbl1[0];
                        string name2 = namesLbl1[1];
                        string name3 = namesLbl1[2];
                        string name4 = namesLbl1[3];

                        label2.Text = name1;
                        label3.Text = name2;
                        label5.Text = name3;
                        label4.Text = name4;

                        label2.Show();
                        button4.Show();
                        label3.Show();
                        button5.Show();
                        label5.Show();
                        button7.Show();
                        label4.Show();
                        button6.Show();
                    }
                    else
                    {
                        MessageBox.Show("No data");
                        label2.Hide();
                        button4.Hide();
                        label3.Hide();
                        button5.Hide();
                        label5.Hide();
                        button7.Hide();
                        label4.Hide();
                        button6.Hide();
                    }


                }

            }
            else
            {
                label1.Text = "No inputs";
                label1.Show();
                button2.Hide();
                button3.Hide();
                label2.Hide();
                button4.Hide();
                label3.Hide();
                button5.Hide();
                label5.Hide();
                button7.Hide();
                label4.Hide();
                button6.Hide();
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            string eventN = label1.Text;
            string eve = eventId.Text;
            string[] namesLbl1;

            databaseCandidates = client.GetDatabase("Events");

            var filter = Builders<BsonDocument>.Filter.Exists(eventN);

            List<BsonDocument> collectionDocuments = await collectionSec.Find(filter).ToListAsync();

            List<string> namesList = new List<string>();

            foreach (var document in collectionDocuments)
            {

                if (document.Contains(eventN))
                {

                    string presidentName = document[eventN].AsString;
                    namesList.Add(presidentName);
                }
            }

            namesLbl1 = namesList.ToArray();

            if (namesList.Count == 4)
            {
                MessageBox.Show("Already full");
            }
            else
            {
                addSomeone some = new addSomeone(eventN, eve);
                some.ShowDialog();

            }

        }

        private async void button3_Click(object sender, EventArgs e)
        {
            string rems = label1.Text;
            rem(rems);
            string eventN = eventId.Text;
            databaseSections = client.GetDatabase("Section");
            collectionSec = databaseSections.GetCollection<BsonDocument>(eventN);
            var filter1 = Builders<BsonDocument>.Filter.Exists("1");

            var result2 = await collectionSec.DeleteOneAsync(filter1);

            //this.Close();

            //task tom event number - deleted event
        }

        public async void rem(string tobeRem)
        {
            string eventN = eventId.Text;
            databaseEvent = client.GetDatabase("Events");
            collectionEvent = databaseEvent.GetCollection<BsonDocument>(eventN);
            databaseSections = client.GetDatabase("Section");
            collectionSec = databaseSections.GetCollection<BsonDocument>(eventN);
            var filter1 = Builders<BsonDocument>.Filter.Exists(tobeRem);
            var result = await collectionEvent.DeleteManyAsync(filter1);
            var result2 = await collectionSec.DeleteOneAsync(filter1);

            MessageBox.Show($"Successfully deleted {result.DeletedCount} documents that contained the " + tobeRem + " field.");

            candidates1(eventId.Text);

            //this.Close();
        }

        private void button26_Click(object sender, EventArgs e)
        {
            candidates1(eventId.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string eventN = eventId.Text;
            databaseEvent = client.GetDatabase("Events");
            collectionEvent = databaseEvent.GetCollection<BsonDocument>(eventN);
        }

        private async Task<long> CountMe(string e)
        {
            databaseSections = client.GetDatabase("Section");

            collectionSec = databaseSections.GetCollection<BsonDocument>(e);
            var counter = new BsonDocument();

            long docCount = await collectionSec.CountDocumentsAsync(counter);

            return docCount;
        }

        private async void removeThis(string r, string n)
        {


            databaseEvent = client.GetDatabase("Events");
            collectionEvent = databaseEvent.GetCollection<BsonDocument>(eventId.Text);

            var filter1 = Builders<BsonDocument>.Filter.Eq(r, n);

            var result = await collectionEvent.DeleteOneAsync(filter1);

            if (result.DeletedCount > 0)
            {
                Console.WriteLine($"Successfully removed the user: {n}");

                MessageBox.Show($"Successfully removed the user: {n}");
            }
            else
            {
                Console.WriteLine($"No user found with username: {n}");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string name = label2.Text;
            string running = label1.Text;

            removeThis(running, name);
        }

        public async void candidate2(string e)
        {
            databaseSections = client.GetDatabase("Section");
            databaseCandidates = client.GetDatabase("Events");

            collectionSec = databaseSections.GetCollection<BsonDocument>(e);

            long num = await CountMe(e);

            if (num == 1)
            {

                var label1Filter = Builders<BsonDocument>.Filter.Exists("2");

                var found = await collectionSec.Find(label1Filter).FirstOrDefaultAsync();

                if (found != null)
                {
                    string eventN = label1.Text;
                    string lbl1 = found["2"].AsString;
                    running2.Text = lbl1;
                    running2.Show();
                    addC2.Show();
                    Removec2.Show();

                    string[] namesLbl1;

                    var filter = Builders<BsonDocument>.Filter.Exists(eventN);

                    collectionSec = databaseCandidates.GetCollection<BsonDocument>(e);

                    List<BsonDocument> collectionDocuments = await collectionSec.Find(filter).ToListAsync();

                    List<string> namesList = new List<string>();

                    foreach (var document in collectionDocuments)
                    {

                        if (document.Contains(eventN))
                        {

                            string presidentName = document[eventN].AsString;
                            namesList.Add(presidentName);
                        }
                    }

                    namesLbl1 = namesList.ToArray();

                    if (namesLbl1.Length == 1)
                    {
                        string name1 = namesLbl1[0];

                        ca1.Text = name1;

                        ca1.Show();
                        bu1.Show();
                        ca2.Hide();
                        bu2.Hide();
                        ca3.Hide();
                        bu3.Hide();
                        ca4.Hide();
                        bu4.Hide();
                    }
                    else if (namesLbl1.Length == 2)
                    {
                        string name1 = namesLbl1[0];
                        string name2 = namesLbl1[1];

                        ca1.Text = name1;
                        ca2.Text = name2;

                        ca1.Show();
                        bu1.Show();
                        ca2.Show();
                        bu2.Show();
                        ca3.Hide();
                        bu3.Hide();
                        ca4.Hide();
                        bu4.Hide();
                    }
                    else if (namesLbl1.Length == 3)
                    {
                        string name1 = namesLbl1[0];
                        string name2 = namesLbl1[1];
                        string name3 = namesLbl1[2];

                        ca1.Text = name1;
                        ca2.Text = name2;
                        ca3.Text = name3;

                        ca1.Show();
                        bu1.Show();
                        ca2.Show();
                        bu2.Show();
                        ca3.Show();
                        bu3.Show();
                        ca4.Hide();
                        bu4.Hide();
                    }
                    else if (namesLbl1.Length == 4)
                    {
                        string name1 = namesLbl1[0];
                        string name2 = namesLbl1[1];
                        string name3 = namesLbl1[2];
                        string name4 = namesLbl1[3];

                        ca1.Text = name1;
                        ca2.Text = name2;
                        ca3.Text = name3;
                        ca4.Text = name4;

                        ca1.Show();
                        bu1.Show();
                        ca2.Show();
                        bu2.Show();
                        ca3.Show();
                        bu3.Show();
                        ca4.Show();
                        bu4.Show();
                    }
                    else
                    {
                        MessageBox.Show("No data");
                        ca1.Hide();
                        bu1.Hide();
                        ca2.Hide();
                        bu2.Hide();
                        ca3.Hide();
                        bu3.Hide();
                        ca4.Hide();
                        bu4.Hide();
                    }


                }

            }
            else
            {
                label1.Text = "No inputs";
                label1.Show();
                button2.Hide();
                button3.Hide();
                label2.Hide();
                button4.Hide();
                label3.Hide();
                button5.Hide();
                label5.Hide();
                button7.Hide();
                label4.Hide();
                button6.Hide();
            }

        }
    }


}
