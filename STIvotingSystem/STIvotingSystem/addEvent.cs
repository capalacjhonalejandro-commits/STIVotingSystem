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

    public partial class addEvent : Form
    {

        private MongoClient client;
        private IMongoDatabase databaseEvent;
        private IMongoDatabase databaseSection;
        private IMongoCollection<BsonDocument> collection1;
        public addEvent()
        {
            InitializeComponent();

            string connectionString = "mongodb://localhost:27017";
            client = new MongoClient(connectionString);
            databaseEvent = client.GetDatabase("Events");
            databaseSection = client.GetDatabase("Sections");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string newEvent = eventTxt.Text;

            DateTime today = DateTime.Today;

            string date = today.ToString("MMMM dd, yyyy");

            IMongoCollection<BsonDocument> newCollection = databaseEvent.GetCollection<BsonDocument>(newEvent);

            var dateDocument = new BsonDocument
            {
                {"Date", date }
            };

            newCollection.InsertOne(dateDocument);

            this.Close();
        }
    }
}
